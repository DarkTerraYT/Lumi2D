using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lumi2D.Resources
{
    internal sealed class FileSource(SafeFileHandle handle, bool ownHandle, long byteOffset) : IPackageSource
    {
        public void Dispose()
        {
            if (ownHandle) handle.Dispose();
        }

        public int ReadAt(long offset, Span<byte> buffer) => RandomAccess.Read(handle, buffer, offset + byteOffset);
    }
}
