using System;
using System.Collections.Generic;
using System.Text;

namespace Lumi2D.Resources
{
    internal class StreamSource : IPackageSource
    {
        private readonly Stream _stream;
        private readonly long _origin;
        private readonly bool _leaveOpen;

        private readonly Lock _lock = new Lock();

        public StreamSource(Stream stream, long origin, bool leaveOpen)
        {
            _stream = stream;
            _origin = origin;
            _leaveOpen = leaveOpen;
        }

        public void Dispose()
        {
            if (!_leaveOpen)
                _stream.Dispose();
        }

        public int ReadAt(long offset, Span<byte> buffer)
        {
            lock (_lock)
            {
                _stream.Position = _origin + offset;
                return _stream.Read(buffer);
            }
        }
    }
}
