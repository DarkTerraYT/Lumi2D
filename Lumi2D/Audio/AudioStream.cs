using Lumi2D.Audio.Streams;
using Lumi2D.Core;
using NAudio.SoundFont;
using Silk.NET.OpenAL;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;

namespace Lumi2D.Audio
{
    internal abstract class AudioStream : IDisposable
    {
        private const int BufferCount = 4;

        private readonly uint _source;
        private readonly uint[] _buffers;
        private readonly uint[] _scratch = new uint[BufferCount];
        private readonly short[] _pcm;
        private object _lock = new();
        private bool _eof;

        private readonly AudioDevice _device;

        protected FileStream _stream;

        public abstract int SampleRate { get; }
        public abstract int Channels { get; }
        public int FramesPerRead { get; }
        public bool Loop { get; set; }
        public bool Finished { get; private set; }
        private readonly Queue<int> _queuedFrames = new();   // frames in each queued buffer, oldest first
        private long _playedFrames;

        public virtual long TotalFrames => -1;

        private long _readPos;
        private long _knownLength = -1;

        public float Time
        {
            get
            {
                lock (_lock)
                {
                    _device.AL.GetSourceProperty(_source, GetSourceInteger.SampleOffset, out int offset);
                    long frame = _playedFrames + offset;
                    long length = TotalFrames >= 0 ? TotalFrames : _knownLength;
                    if (Loop && length > 0) frame %= length;
                    return (float)frame / SampleRate;
                }
            }
        }

        public AudioStream(AudioDevice device, string filePath, uint source, int framesPerRead)
        {
            _device = device;
            _source = source;
            _stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            FramesPerRead = framesPerRead;
            _pcm = new short[framesPerRead];
            _buffers = device.AL.GenBuffers(BufferCount);
        }

        public abstract int Read(Span<short> dst);
        public abstract void Seek(long frame);

        public virtual void Dispose()
        {
            lock(_lock)
            {
                _device.AL.SourceStop(_source);
                ClearQueue();
                _device.AL.DeleteBuffers(_buffers);
                _stream.Dispose();
            }
        }

        private bool Fill(uint buffer)
        {
            int total = 0;
            while (total < _pcm.Length)
            {
                int n = Read(_pcm.AsSpan(total));
                if (n == 0)
                {
                    if (_readPos > 0)
                    {
                        _knownLength = _readPos;
                    }
                    if (!Loop) break;
                    Seek(0);
                    n = Read(_pcm.AsSpan(total));
                    if (n == 0) break;
                }
                total += n;
                _readPos += n;
            }
            long abs = 0;
            for (int i = 0; i < total; i++) abs += Math.Abs((int)_pcm[i]);

            if (total == 0) return false;
            _device.AL.BufferData(buffer, Silk.NET.OpenAL.BufferFormat.Mono16, _pcm, SampleRate);
            _queuedFrames.Enqueue(total);
            return true;
        }

        public unsafe void Prepare()
        {
            lock (_lock)
            {
                var al = _device.AL;
                int count = 0;
                foreach (uint buffer in _buffers)
                {
                    if (Fill(buffer))
                    {
                        _scratch[count++] = buffer;
                    }
                    else
                    {
                        _eof = true;
                        break;
                    }
                }

                if (count > 0)
                {
                    fixed (uint* ptr = _scratch)
                    {
                        al.SourceQueueBuffers(_source, count, ptr);
                    }
                }
            }
        }

        public unsafe void Update()
        {
            lock (_lock)
            {
                if (Finished) return;
                var al = _device.AL;

                al.GetSourceProperty(_source, GetSourceInteger.BuffersProcessed, out int processed);
                if (processed > 0)
                {
                    fixed (uint* ptr = _scratch)
                    {
                        al.SourceUnqueueBuffers(_source, processed, ptr);
                    }

                    int requeue = 0;

                    for (int i = 0; i < processed; i++)
                    {
                        uint buffer = _scratch[i];
                        _playedFrames += _queuedFrames.Dequeue();
                        bool ok = false;
                        if (!_eof && Fill(buffer))
                        {
                            _scratch[requeue++] = buffer;
                            ok = true;
                        }
                        else
                        {
                            _eof = true;
                        }
                    }

                    if (requeue > 0)
                    {
                        fixed (uint* ptr = _scratch)
                        {
                            al.SourceQueueBuffers(_source, requeue, ptr);
                        }
                    }
                }

                al.GetSourceProperty(_source, GetSourceInteger.BuffersQueued, out int queued);
                al.GetSourceProperty(_source, GetSourceInteger.SourceState, out int state);

                if (_eof && queued == 0)
                    Finished = true;
                else if (!_eof && queued > 0 && state == (int)SourceState.Stopped)
                    al.SourcePlay(_source);
            }
        }
        public void Restart(long frame)
        {
            lock (_lock)
            {
                _device.AL.SourceStop(_source);
                ClearQueue();
                Seek(frame);
                _eof = false;
                Finished = false;
            }
            _queuedFrames.Clear();
            _playedFrames = frame;
            Prepare();
            _device.AL.SourcePlay(_source);
        }

        private void ClearQueue()
        {
            var al = _device.AL;
            al.GetSourceProperty(_source, GetSourceInteger.BuffersQueued, out int queued);
            if (queued > 0) al.SourceUnqueueBuffers(_source, _scratch.AsSpan(0, queued).ToArray());
        }


        public static AudioStream Create(AudioDevice device, string file, uint source, int framesPerRead = 4096)
        {
            string ext = Path.GetExtension(file)?.ToLowerInvariant() ?? "none";
            return ext switch
            {
                ".wav" => new WavAudioStream(device, file, source, framesPerRead),
                ".mp3" => new Mp3AudioStream(device, file, source, framesPerRead),
                ".ogg" => new VorbisAudioStream(device, file, source, framesPerRead),
                _ => throw new NotSupportedException($"Audio format \"{ext}\" is not supported!"),
            };
        }

        public static bool IsSupported(string filePath)
        {
            string ext = Path.GetExtension(filePath)?.ToLowerInvariant() ?? "none";
            return ext switch
            {
                ".wav" or ".mp3" or ".ogg" => true,
                _ => false,
            };
        }
    }
}
