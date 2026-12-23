using System;
using System.Collections.Generic;
using System.Text;

namespace Lumi2D.Resources
{
    internal interface IPackageSource : IDisposable
    {
        int ReadAt(long offset, Span<byte> buffer);
    }
}
