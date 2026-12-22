using Lumi2D.Core;
using Silk.NET.OpenAL;
using Silk.NET.OpenAL.Extensions.Creative;
using Silk.NET.OpenAL.Extensions.Enumeration;
using Silk.NET.OpenAL.Extensions.EXT;
using Silk.NET.OpenAL.Extensions.EXT.Enumeration;
using Silk.NET.OpenAL.Extensions.Soft;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lumi2D.Audio
{
    /// <summary>
    /// Creates and internally stores everything necessary for using audio within Lumi2D
    /// </summary>
    public sealed unsafe class AudioDevice : IDisposable
    {
        /// <summary>
        /// Advanced: Provides access to the OpenAL 1.1 API. Any state manually changed using this you own.
        /// </summary>
        public AL AL { get; }
        internal ALContext ALC { get; }
        internal Capture? Capture { get; }
        internal Device* Device { get; private set; }
        internal Context* Context { get; private set; }

        /// <summary>
        /// How many world units (by default pixels) is equal to one meter. Used only for the doppler effect, not panning or attenuation
        /// </summary>
        public float UnitsPerMeter
        {
            get;
            set
            {
                AL.SpeedOfSound(SpeedOfSound * value);
                field = value;
            }
        } = 1;

        private const float SpeedOfSound = 343.3f;

        /// <summary>
        /// How much to multiply every velocity. 0 (default) disables it, 1 is accurate to the real world.
        /// </summary>
        public float DopplerFactor
        {
            get;
            set
            {
                AL.DopplerFactor(value);
                field = value;
            }
        } = 0;

        private static AudioDevice? _current;

        /// <summary>
        /// The audio listener associated with this device.
        /// </summary>
        public AudioListener Listener { get; }

        /// <summary>
        /// If the audio device was disposed.
        /// </summary>
        public bool Disposed { get; private set; }

        private List<AudioStream> _streams = [];
        private List<InputDevice> _inputs = [];
        private object _streamLock = new();
        private object _inputLock = new();


        private Thread? _workerThread;
        private volatile bool _stopStreaming;
        private readonly ManualResetEventSlim _wake = new(false);

        internal void AddStream(AudioStream stream)
        {
            lock (_streamLock)
            {
                _streams.Add(stream);
            }
        }
        internal void RemoveStream(AudioStream stream)
        {
            lock (_streamLock)
            {
                _streams.Remove(stream);
            }
        }

        internal void AddInputDevice(InputDevice inputDevice)
        {
            lock (_inputLock)
            {
                _inputs.Add(inputDevice);
            }
        }

        internal void RemoveInputDevice(InputDevice inputDevice)
        {
            lock (_inputLock)
            {
                _inputs.Remove(inputDevice);
            }
        }

        private void UpdateStreamedAudio()
        {
            while (!_stopStreaming)
            {
                try
                {
                    lock (_streamLock)
                    {
                        for (int i = _streams.Count - 1; i >= 0; i-- )
                        {
                            _streams[i].Update();
                            if (_streams[i].Finished)
                            {
                                _streams.RemoveAt(i);
                            }
                        }
                    }
                }
                catch(Exception e)
                {
                    Logger.Error($"Audio streaming error: {e}", "Lumi2D");
                }
                try
                {
                    lock (_inputLock)
                    {
                        foreach (InputDevice input in _inputs)
                        {
                            input.Update();
                        }
                    }
                }
                catch (Exception e)
                {
                    Logger.Error($"Audio input error: {e}", "Lumi2D");
                }
                _wake.Wait(20);
            }
        }

        /// <summary>
        /// Creates an audio device
        /// </summary>
        public AudioDevice(string? deviceName = null)
        {
            if (_current?.Disposed == false)
            {
                throw new InvalidOperationException("Cannot have multiple active audio devices at once. Please use the one that already exists or dispose of it before making another.");
            }
            _current = this;
            AL = AL.GetApi(true);
            AL.DopplerFactor(0);
            ALC = ALContext.GetApi(true);
            Device = ALC.OpenDevice(deviceName);
            if (Device == null)
            {
                throw new InvalidOperationException("No audio device avaliable");
            }
            Context = ALC.CreateContext(Device, null);
            ALC.MakeContextCurrent(Context);
            Logger.Info($"Successfully created device {GetDeviceName()}", "Lumi2D");
            Logger.Info($"Audio Backend: {AL.GetStateProperty(StateString.Version)}", "Lumi2D");
            Logger.Info($"Audio Vendor: {AL.GetStateProperty(StateString.Vendor)}", "Lumi2D");
            Listener = new AudioListener(this);

            if (ALC.TryGetExtension(null, out Capture capture))
            {
                Capture = capture;
                Logger.Info("Successfully loaded OpenAL Capture");
            }
            else
            {
                Logger.Warn("OpenAL Capture is not available. Input devices will not work.", "Lumi2D");
            }

            _workerThread = new Thread(UpdateStreamedAudio)
            {
                Name = "Audio Streaming",
                IsBackground = true,
                Priority = ThreadPriority.AboveNormal
            };
            _workerThread.Start();
        }

        /// <summary>
        /// Sets the device to the one with the provided name, or the default if null.
        /// </summary>
        /// <param name="name">The name of the device or null for the default</param>
		/// <returns>If the switch was successful</returns>
        public bool SetDevice(string? name)
        {
            if (!ALC.TryGetExtension<ReopenDevices>(Device, out var reopen))
            {
                return false;
            }

            lock (_streamLock) // pause streaming thread until device switch is complete
            {
                return reopen.ReopenDevice(Device, name, null);
            }
        }

        /// <summary>
        /// Gets the name of the current device
        /// </summary>
        public string GetDeviceName() => ALC.GetContextProperty(Device, GetContextString.DeviceSpecifier);
        /// <summary>
		/// Gets every input device name or an empty list if the required extension is missing.
		/// </summary>
		public static IReadOnlyList<string> GetInputDevices()
        {
            ALContext alc = ALContext.GetApi(true);
            if (alc.TryGetExtension<CaptureEnumerationEnumeration>(null, out var ext))
            {
                return ext.GetStringList(GetCaptureContextStringList.CaptureDeviceSpecifiers).ToList();
            }
            return [];
        }
        /// <summary>
        /// Gets the name of the default input device or null if the required extension is missing
        /// </summary>
        public static string? GetDefaultInputDevice()
        {
            using var alc = ALContext.GetApi(true);

            return alc.TryGetExtension<CaptureEnumerationEnumeration>(null, out var c)
                ? c.GetString(null, GetCaptureEnumerationContextString.DefaultCaptureDeviceSpecifier)
                : null;
        }

        /// <summary>
        /// Gets every output device name or an empty list if the required extension(s) are missing
        /// </summary>
        public static IReadOnlyList<string> GetOutputDevices()
        {
            ALContext alc = ALContext.GetApi(true);
            if (alc.TryGetExtension<EnumerateAll>(null, out var all))
                return all.GetStringList(GetEnumerateAllContextStringList.AllDevicesSpecifier).ToList();
            if (alc.TryGetExtension<Enumeration>(null, out var enumeration))
            {
                return enumeration.GetStringList(GetEnumerationContextStringList.DeviceSpecifiers).ToList();
            }
            return [];
        }
        /// <summary>
        /// Gets the name of the default output device or null if the required extension(s) are missing
        /// </summary>
        public static string? GetDefaultOutputDevice()
        {
            var alc = ALContext.GetApi(true);
            if (alc.TryGetExtension<EnumerateAll>(null, out var all))
                return all.GetString(null, GetEnumerateAllContextString.DefaultAllDevicesSpecifier);
            if (alc.TryGetExtension<Enumeration>(null, out var enumeration))
            {
                return enumeration.GetString(null, GetEnumerationContextString.DefaultDeviceSpecifier);
            }
            return null;
        }
        /// <inheritdoc/>
        public void Dispose()
        {
            if (Disposed) return;

            _stopStreaming = true;
            _wake.Set();
            _workerThread?.Join();

            Disposed = true;
            ALC.MakeContextCurrent(null);
            ALC.DestroyContext(Context);
            ALC.CloseDevice(Device);
            AL.Dispose();
            ALC.Dispose();
        }
    }
}
