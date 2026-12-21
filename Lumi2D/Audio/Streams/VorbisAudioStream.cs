using NVorbis;
using Silk.NET.OpenGL;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.WebRequestMethods;

namespace Lumi2D.Audio.Streams
{
    internal sealed class VorbisAudioStream : AudioStream
    {
        private VorbisReader _reader;
        private float[] _buffer;

        public VorbisAudioStream(AudioDevice device, string filePath, uint source, int framesPerRead) : base(device, filePath, source, framesPerRead)
        {
            _reader = new VorbisReader(_stream, false);
            TotalFrames = _reader.TotalSamples;
            SampleRate = _reader.SampleRate;
            Channels = _reader.Channels;
            _buffer = new float[Channels * framesPerRead];
        }

        public override void Dispose()
        {
            _reader.Dispose();
            base.Dispose();
        }

        public override long TotalFrames { get; }
        public override int SampleRate { get; }

        public override int Channels { get; }

        public override int Read(Span<short> dst)
        {
            int max = Math.Min(dst.Length, _buffer.Length / Channels);
            int total = _reader.ReadSamples(_buffer.AsSpan(0, max * Channels));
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
            _reader.SeekTo(frame);
        }
    }
}
