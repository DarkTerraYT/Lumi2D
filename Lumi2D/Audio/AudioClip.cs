using System;
using System.Collections.Generic;
using System.Text;

namespace Lumi2D.Audio
{
    /// <summary>
    /// Stores/streams audio data
    /// </summary>
    public sealed partial class AudioClip : IDisposable
    {
        internal readonly uint Handle;

        /// <summary>
        /// Advanced: The handle to the OpenAL buffer. Any state manually changed you own. Note: for streamed clips this is always 0 as the audio stream handles the buffers.
        /// </summary>
        public uint NativeHandle => Handle;

        /// <summary>
        /// Whether or not to stream the file data.
        /// </summary>
        public bool Stream { get; }

        internal AudioStream OpenStream(uint source) => AudioStream.Create(_device, _filePath!, source);

        private string? _filePath;

        /// <summary>
        /// The file path of this audio clip if it's streamed. Null otherwise.
        /// </summary>
        public string? FilePath => _filePath;

        private readonly AudioDevice _device;

        private bool _mono = false;

        /// <summary>
        /// If this audio clip was already disposed.
        /// </summary>
        public bool Disposed { get; private set; }

        /// <summary>
        /// Creates an audio clip from the provided pcm data and frequency
        /// </summary>
        /// <param name="device">The audio device</param>
        /// <param name="pcm">Raw PCM data (16-bit)</param>
        /// <param name="sampleRate">Audio frequency</param>
        /// <param name="channels">How many channels the audio has (must be 1 or 2 for mono/stereo)</param>
        /// <exception cref="ObjectDisposedException">If device is disposed</exception>
        /// <exception cref="ArgumentException">If audio is not mono/stereo or pcm data is not a whole number of frames.</exception>
        public unsafe AudioClip(AudioDevice device, ReadOnlySpan<short> pcm, int sampleRate, int channels)
        {
            if (device.Disposed)
            {
                throw new ObjectDisposedException("device");
            }
            if (channels is < 1 or > 2)
            {
                throw new ArgumentException("Only mono or stereo audio is supported.", nameof(channels));
            }
            if (pcm.Length % channels != 0)
            {
                throw new ArgumentException("PCM length must be a whole number of frames. (length should be a multiple of channels.)", nameof(pcm));
            }

            _device = device;
            Stream = false;

            Handle = device.AL.GenBuffer();
            fixed (short* ptr = pcm)
            {
                device.AL.BufferData(Handle, channels == 2 ? Silk.NET.OpenAL.BufferFormat.Stereo16 : Silk.NET.OpenAL.BufferFormat.Mono16, ptr, pcm.Length * sizeof(short), sampleRate);
            }
            _mono = channels == 1;
        }

        /// <summary>
        /// Creates a streamed audio clip from a file. Forces the audio to be mono and 16 bit for simplicity. Note: WAV and OGG are recommended due to restraints with MP3 files.
        /// </summary>
        /// <param name="device">The audio device</param>
        /// <param name="filePath">The .wav, .mp3, or .ogg audio file.</param>
        /// <exception cref="ObjectDisposedException">If the audio device is disposed</exception>
        /// <exception cref="FileNotFoundException">If the file doesn't exist</exception>
        /// <exception cref="NotSupportedException">If the file isn't .wav, .mp3 or .ogg</exception>
        public AudioClip(AudioDevice device, string filePath)
        {
            if (device.Disposed)
            {
                throw new ObjectDisposedException("device");
            }
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Audio file not found: {filePath}");
            }
            if (!AudioStream.IsSupported(filePath))
            {
                throw new NotSupportedException($"Audio format \"{Path.GetExtension(filePath) ?? "none"}\" is not supported!");
            }
            _device = device;
            Handle = _device.AL.GenBuffer();
            Stream = true;
            _filePath = filePath;
        }

        /// <summary>
        /// Sets the buffer data if this clip isn't streamed. 
        /// </summary>
        /// <param name="pcm">PCM data. Should have the same number of channels the clip was created with</param>
        /// <param name="sampleRate">The sample rate of the data</param>
        public unsafe void SetData(ReadOnlySpan<short> pcm, int sampleRate)
        {
            if (Stream) return;
            fixed (short* ptr = pcm) 
            {
                _device.AL.BufferData(Handle, _mono ? Silk.NET.OpenAL.BufferFormat.Mono16 : Silk.NET.OpenAL.BufferFormat.Stereo16, ptr, pcm.Length * sizeof(short), sampleRate);
            }
        }

        /// <inheritdoc/>
        /// <exception cref="ObjectDisposedException">If the audio device is disposed</exception>
        public void Dispose()
        {
            if (Disposed)
            {
                return;
            }
            if (_device.Disposed)
            {
                throw new ObjectDisposedException("device");
            }
            if (!Stream) _device.AL.DeleteBuffer(Handle);
            Disposed = true;
        }
    }
}
