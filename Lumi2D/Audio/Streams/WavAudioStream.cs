using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace Lumi2D.Audio.Streams
{
    internal sealed class WavAudioStream : AudioStream
    {
        private WaveFileReader _reader;
        private ISampleProvider _samples;
        private float[] _buffer;

        public WavAudioStream(AudioDevice device, string filePath, uint source, int framesPerRead) : base(device, filePath, source, framesPerRead)
        {
            _reader = new WaveFileReader(_stream);
            _samples = _reader.ToSampleProvider();

            Channels = _reader.WaveFormat.Channels;
            SampleRate = _reader.WaveFormat.SampleRate;
            TotalFrames = _reader.SampleCount;
            _buffer = new float[Channels * framesPerRead];
        }

        public override long TotalFrames { get; }

        public override int SampleRate { get; }
        public override int Channels { get; }

        public override void Dispose()
        {
            _reader.Dispose();
            base.Dispose();
        }

        public override int Read(Span<short> dst)
        {
            int max = Math.Min(dst.Length, _buffer.Length / Channels);
            int total = _samples.Read(_buffer.AsSpan(0, max * Channels));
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
            frame = Math.Clamp(frame, 0, TotalFrames);
            _reader.Position = frame * _reader.WaveFormat.BlockAlign;
        }
    }
}
