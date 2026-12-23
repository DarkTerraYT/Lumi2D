using Lumi2D.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lumi2D.Resources
{
    internal class EntryStream : Stream
    {
        private IPackageSource _source;
        public EntryStream(IPackageSource source, long offset, long size)
        {
            _source = source;
            Length = size;
            _offset = offset;
        }

        public override bool CanRead => true;

        public override bool CanSeek => true;

        public override bool CanWrite => false;

        public override long Length { get; }

        private readonly long _offset;

        private long _position = 0;

        public override long Position {
            get => _position;
            set
            {
                Seek(value, SeekOrigin.Begin); 
            }
        }

        public override void Flush()
        {
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            int n = Math.Min(Math.Min((int)Math.Clamp(Length, int.MinValue, int.MaxValue), buffer.Length - offset), count);
            return _source.ReadAt(_offset, buffer.AsSpan(offset, count));
        }

        public override long Seek(long offset, SeekOrigin origin)
        {
            switch (origin)
            {
                case SeekOrigin.Begin:
                    _position = offset;
                    break;
                case SeekOrigin.Current:
                    _position = Position + offset;
                    break;
                case SeekOrigin.End:
                    _position = Length - offset;
                    break;
                default:
                    throw new ArgumentException();
            }
            return Position;
        }

        public override void SetLength(long value)
        {
            throw new NotSupportedException("Cannot write to an entry stream.");
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
            throw new NotSupportedException("Cannot write to an entry stream.");
        }
    }
}
