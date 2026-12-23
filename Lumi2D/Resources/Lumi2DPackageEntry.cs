using System;
using System.Collections.Generic;
using System.Text;

namespace Lumi2D.Resources
{
    /// <summary>
    /// Stores info about an entry within a LumiPackage
    /// </summary>
    public struct Lumi2DPackageEntry
    {
        /// <summary>
        /// The name of this entry
        /// </summary>
        public string Name;
        /// <summary>
        /// The decompressed size of this entry in bytes
        /// </summary>
        public ulong Size;
        /// <summary>
        /// The size of this entry as stored within the file in bytes
        /// </summary>
        public ulong StoredSize;
        /// <summary>
        /// The offset after the header of where to find this entry (e.g. 0 is the first entry)
        /// </summary>
        public ulong Offset;
        /// <summary>
        /// If this was compressed with the DEFLATE compression algorithm
        /// </summary>
        public bool Compressed;

        public override string ToString()
        {
            return $"{Name}: Size={Size}, StoredSize={StoredSize}, Offset={Offset}, Compressed={Compressed}";
        }
    }
}
