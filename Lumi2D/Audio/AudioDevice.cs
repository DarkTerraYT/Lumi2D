using Lumi2D.Core;
using Silk.NET.OpenAL;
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
        public ALContext ALC { get; }
        internal Device* Device { get; }
        internal Context* Context { get; }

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
        private object _streamLock = new();


        private Thread? _streamThread;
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
                _wake.Wait(20);
            }
        }

        /// <summary>
        /// Creates an audio device
        /// </summary>
        public AudioDevice()
        {
            if (_current?.Disposed == false)
            {
                throw new InvalidOperationException("Cannot have multiple active audio devices at once. Please use the one that already exists or dispose of it before making another.");
            }
            _current = this;
            AL = AL.GetApi(true);
            ALC = ALContext.GetApi(true);
            Device = ALC.OpenDevice(null);
            if (Device == null)
            {
                throw new InvalidOperationException("No audio device avaliable");
            }
            Context = ALC.CreateContext(Device, null);
            ALC.MakeContextCurrent(Context);
            Listener = new AudioListener(this);

            _streamThread = new Thread(UpdateStreamedAudio)
            {
                Name = "Audio Streaming",
                IsBackground = true,
                Priority = ThreadPriority.AboveNormal
            };
            _streamThread.Start();
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            if (Disposed) return;

            _stopStreaming = true;
            _wake.Set();
            _streamThread?.Join();

            Disposed = true;
            ALC.MakeContextCurrent(null);
            ALC.DestroyContext(Context);
            ALC.CloseDevice(Device);
            AL.Dispose();
            ALC.Dispose();
        }
    }
}
