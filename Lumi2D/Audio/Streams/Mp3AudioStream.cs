using NLayer;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lumi2D.Audio.Streams
{
    internal sealed class Mp3AudioStream : AudioStream
    {
        private MpegFile _file;
        private float[] _buffer;

        public Mp3AudioStream(AudioDevice device, string filePath, uint source, int framesPerRead) : base(device, filePath, source, framesPerRead)
        {
            _file = new MpegFile(_stream);
            Channels = _file.Channels;
            SampleRate = _file.SampleRate;
            _buffer = new float[Channels * framesPerRead];
        }

        public override int SampleRate { get; }

        public override int Channels { get; }

        public override int Read(Span<short> dst)
        {
            int max = Math.Min(dst.Length, _buffer.Length / Channels);
            int total = _file.ReadSamples(_buffer.AsSpan(0, max * Channels));
            int n = total / Channels;
            float inv = 1f / Channels;

            for (int frame = 0; frame < n; frame++)
            {
                float sum = 0f;
                int start = frame * Channels;
                for (int channel = 0; channel < Channels; channel++)
                {
                    sum += _buffer[start + channel];
                }

                dst[frame] = (short)(Math.Clamp(sum * inv, -1f, 1f) * 32767f);
            }

            return n;
        }

        public override void Seek(long frame)
        {
            _file.Position = frame * Channels;
        }
    }
}
