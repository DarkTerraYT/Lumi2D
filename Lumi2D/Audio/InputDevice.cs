
using Lumi2D.Core;
using Silk.NET.OpenAL;
using Silk.NET.OpenAL.Extensions.EXT;

namespace Lumi2D.Audio
{
	/// <summary>
	/// Represents an input device such as a microphone
	/// </summary>
    public sealed unsafe class InputDevice : IDisposable
	{
		private Device* _handle;
		private AudioDevice _device;

		private int _availableSamples = 0;
		private readonly short[] _capture = new short[BufferSize];
		private readonly short[] _buffer = new short[SampleRate * 2];
        private readonly object _lock = new();
        private int _readPos, _count;

        /// <summary>
        /// How many times unread audio was discarded because read wasn't called often enough.
        /// </summary>
        public int Overruns { get; private set; }

		/// <summary>
		/// The number of available samples
		/// </summary>
        public int Available { get { lock (_lock) return _count; } }

        private const int BufferSize = 8192;
		/// <summary>
		/// The sample rate of the input device's audio
		/// </summary>
		public const uint SampleRate = 48000;

        /// <summary>
        /// Creates an input device using the os default input device
        /// </summary>
        /// <param name="device">The audio device</param>
        public InputDevice(AudioDevice device) : this(device, null) { }
		/// <summary>
		/// Creates an input device that uses the provided input device
		/// </summary>
		/// <param name="device"></param>
		/// <param name="inputDeviceName"></param>
        public InputDevice(AudioDevice device, string? inputDeviceName)
        {
            _device = device;
            if (_device.Capture != null)
			{
				_handle = _device.Capture.CaptureOpenDevice(inputDeviceName, SampleRate, BufferFormat.Mono16, BufferSize);
				_device.Capture.CaptureStart(_handle);
                _device.AddInputDevice(this);
				Logger.Info($"Successfully created audio device for device {GetDeviceName()}", "Lumi2D");
            }
        }

		/// <summary>
		/// Sets the device to the one with the provided name or the default if null.
		/// </summary>
		/// <param name="name">Name of device or null for default</param>
		/// <returns>If the switch was successful</returns>
		public bool SetDevice(string? name)
		{
			if (_device.Capture != null)
			{
				lock (_lock)
				{
					if (_handle != null)
					{
						Device* tmp = _device.Capture.CaptureOpenDevice(name, SampleRate, BufferFormat.Mono16, BufferSize);
						if (tmp == null)
						{
							Logger.Error($"Failed to get input device {name}!", "Lumi2D");
							return true;
						}
						_device.Capture.CaptureCloseDevice(_handle);
						_handle = tmp;
						return true;
					}
				}
			}
			return false;
		}

		/// <summary>
		/// Gets the name of the current device or "none" if it doesn't exist.
		/// </summary>
		/// <returns></returns>
		public string GetDeviceName()
		{
			if (_device.Capture != null)
			{
				lock (_lock)
				{
					if (_handle != null)
					{
						if (_device.ALC.TryGetExtension(null, out CaptureEnumerationEnumeration ext))
						{
							return ext.GetString(_handle, Silk.NET.OpenAL.Extensions.EXT.Enumeration.GetCaptureEnumerationContextString.CaptureDeviceSpecifier);
						}
					}
				}
			}
			return "none";
		}

		internal void Update()
		{
			if (_device.Capture == null) return;
			_availableSamples = _device.Capture.GetAvailableSamples(_handle);
			while (_availableSamples > 0)
            {
                int n = Math.Min(_availableSamples, _capture.Length);
                fixed (short* ptr = _capture)
				{
					_device.Capture.CaptureSamples(_handle, ptr, _availableSamples);
				}
				Push(_capture.AsSpan(0, n));
				_availableSamples -= n;
			}
		}

		private void Push(ReadOnlySpan<short> src)
		{
			lock (_lock)
			{
				if (src.Length >= _buffer.Length)
                {
                    src = src[^_buffer.Length..];
                    _readPos = 0; _count = 0; Overruns++;
                }
                int overflow = _count + src.Length - _buffer.Length;
                if (overflow > 0)                             // drop the oldest unread samples
                {
                    _readPos = (_readPos + overflow) % _buffer.Length;
                    _count -= overflow; Overruns++;
                }

				int write = (_readPos + _count) % _buffer.Length;
				int first = Math.Min(src.Length, _buffer.Length - write);
				src[..first].CopyTo(_buffer.AsSpan(write));
				src[first..].CopyTo(_buffer);
				_count += src.Length;
            }
		}

		/// <summary>
		/// Fills the provided buffer with audio samples captured from the input device
		/// </summary>
		/// <param name="dst">The buffer</param>
		/// <returns>Number of samples read</returns>
		public int Read(Span<short> dst)
		{
			lock (_lock)
			{
				int n = Math.Min(dst.Length, _count);
				int first = Math.Min(n, _buffer.Length - _readPos);
				_buffer.AsSpan(_readPos, first).CopyTo(dst);
                _buffer.AsSpan(0, n - first).CopyTo(dst[first..]);
				_readPos = (_readPos + n) % _buffer.Length;
				_count -= n;
                return n;
			}
		}

		/// <summary>
		/// Starts capturing data
		/// </summary>
		public void Mute()
		{
			if (_handle != null) 
                _device.Capture?.CaptureStop(_handle);
        }

		/// <summary>
		/// Stops capturing input data
		/// </summary>
		public void Unmute()
        {
            if (_handle != null)
                _device.Capture?.CaptureStart(_handle);
        }

		/// <inheritdoc/>
        public void Dispose()
        {
            _device.RemoveInputDevice(this);
            lock (_lock)
			{
				if (_handle != null)
				{
					Mute();
					_device.Capture?.CaptureCloseDevice(_handle);
				}
			}
        }
    }
}