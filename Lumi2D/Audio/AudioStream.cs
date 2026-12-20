using System;
using System.Collections.Generic;
using System.Text;

namespace Lumi2D.Audio
{
    internal class AudioStream : IDisposable
    {
        private uint _buffer;
        private FileStream _stream;

        public AudioStream(string filePath, uint buffer)
        {
            _buffer = buffer;
            _stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        }

        public void Dispose()
        {
            _stream.Dispose();
        }

        internal void Update()
        {
        }
    }
}
