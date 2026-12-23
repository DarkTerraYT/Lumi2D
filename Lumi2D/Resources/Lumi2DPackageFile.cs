using Lumi2D.Core;
using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO.Compression;
using System.Text;

namespace Lumi2D.Resources
{
    public sealed class Lumi2DPackageFile : IDisposable
    {
        public const string FileExt = ".l2dp";
        public const uint CurrentVersion = 1;

        public static readonly byte[] Signature = Encoding.UTF8.GetBytes("LUMI2DPAKG");

        public Lumi2DPackageFile(Dictionary<string, Lumi2DPackageEntry> entries, uint version, Stream stream, bool ownStream)
        {
            _streamOwned = ownStream;
            _source = new StreamSource(stream, stream.Position, ownStream);
            Entries = entries;
            Version = version;
        }
        public Lumi2DPackageFile(Dictionary<string, Lumi2DPackageEntry> entries, uint version, SafeFileHandle handle, long offset, bool ownHandle)
        {
            _streamOwned = ownHandle;
            _source = new FileSource(handle, ownHandle, offset);
            Entries = entries;
            Version = version;
        }

        /// <summary>
        /// A by-name dictionary of every entry in the file
        /// </summary>
        public IReadOnlyDictionary<string, Lumi2DPackageEntry> Entries { get; }

        private IPackageSource _source;
        private bool _streamOwned;
        /// <summary>
        /// The version of LumiPackage this is
        /// </summary>
        public uint Version { get; }

        /// <summary>
        /// Tries to get the stream from the package file. You cannot write or set the length of this stream. Note: compressed entries cannot be seeked, to fix this pass decompress as true but be aware that this will load the entire entry into memory.
        /// </summary>
        /// <param name="name">The asset name</param>
        /// <param name="stream">The found stream. You cannot write or set the length of this stream</param>
        /// <param name="decompress">Whether or not to decompress the stream if it's compressed. Note: this will load the entire entry into memory if compressed.</param>
        /// <returns>If the stream was successfully found</returns>
        public bool TryGetStream(string name, [NotNullWhen(true)] out Stream? stream, bool decompress = false)
        {
            if (Entries.TryGetValue(name, out Lumi2DPackageEntry entry))
            {
                Stream raw = new EntryStream(_source, (long)entry.Offset, (long)entry.StoredSize);
                if (!entry.Compressed)
                {
                    stream = raw;
                    return true;
                }

                DeflateStream deflate = new DeflateStream(raw, CompressionMode.Decompress);
                if (!decompress)
                {
                    stream = deflate;
                    return true;
                }
                else
                {
                    try
                    {
                        byte[] bytes = new byte[entry.Size];
                        deflate.ReadExactly(bytes);
                        stream = new MemoryStream(bytes, false);
                    }
                    catch (Exception e)
                    {
                        Logger.Error($"Failed to decompress stream for entry {name}. {e}");
                    }
                    finally
                    {
                        deflate.Dispose();
                    }
                }
            }

            stream = null;
            return false;
        }
        /// <summary>
        /// Tries to get the bytes of the requested asset. Note: For large assets you do not need loaded in all at once it is recommended to use <see cref="TryGetStream(string, out Stream?, bool)"/> instead. This method always decompresses the asset.
        /// </summary>
        /// <param name="name">The asset name</param>
        /// <param name="bytes">The found stream. You cannot write or set the length of this stream</param>
        /// <param name="decompress">Whether or not to decompress the stream if it's compressed. Note: this will load the entire entry into memory if compressed.</param>
        /// <returns>If the stream was successfully found</returns>
        public bool TryGetBytes(string name, [NotNullWhen(true)] out byte[]? bytes)
        {
            if (TryGetStream(name, out Stream? stream, true))
            {
                try
                {
                    bytes = new byte[stream.Length];
                    stream.ReadExactly(bytes, 0, (int)stream.Length);
                    return true;
                }
                catch(Exception e)
                {
                    Logger.Error($"Failed to read bytes for entry {name}. {e}");
                }
                finally
                {
                    stream.Dispose();
                }
            }

            bytes = null;
            return false;
        }

        /// <summary>
        /// Reads a LumiPackageFile from the disk
        /// </summary>
        /// <param name="file">The file path of the .lpkg file.</param>
        /// <returns>A LumiPackageFile or null if the file is invalid.</returns>
        public static Lumi2DPackageFile? Read(string file)
        {
            try
            {
                using FileStream stream = File.Open(file, FileMode.Open, FileAccess.Read);
                using BinaryReader reader = new BinaryReader(stream, Encoding.UTF8, false);
                stream.Seek(0, SeekOrigin.Begin);
                byte[] signature = reader.ReadBytes(Signature.Length);
                if (!signature.StartsWith(Signature))
                {
                    Logger.Error("LumiPackage file did not start with the \"LUMIPKG\" signature. Invalid file.");
                    return null;
                }
                uint version = reader.ReadUInt32();
                Dictionary<string, Lumi2DPackageEntry> entries;
                ulong dataStart;
                string? err;
                switch (version)
                {
                    case 1:
                        if ((err = ReadV1(reader, out dataStart, out entries)) != null)
                        {
                            Logger.Error($"Failed to load LumiPackage file. Message: {err}");
                            return null;
                        }
                        break;
                    default:
                        throw new InvalidDataException($"LumiPackage version {version} is unknown! Are you sure you loaded a LumiPackage file?");
                }
                reader.Close();
                stream.Close();
                return new Lumi2DPackageFile(entries, version, File.OpenHandle(file), (long)dataStart, true);
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to load LumiPackageFile! {e}");
            }
            return null;
        }

        /// <summary>
        /// Reads a LumiPackageFile from the provided stream. This stream must be seekable and readable.
        /// </summary>
        /// <param name="stream">The stream containing the file data. This stream must be seekable and readable.</param>
        /// <param name="ownStream">If the LumiPackageFile should own the stream and dispose the stream when its diposed</param>
        /// <returns>A LumiPackageFile or null if the file is invalid.</returns>
        public static Lumi2DPackageFile? Read(Stream stream, bool ownStream = false)
        {
            try
            {
                using BinaryReader reader = new BinaryReader(stream, Encoding.UTF8, false);
                stream.Seek(0, SeekOrigin.Begin);
                byte[] signature = reader.ReadBytes(Signature.Length);
                if (!signature.StartsWith(Signature))
                {
                    Logger.Error("LumiPackage file did not start with the \"LUMIPKG\" signature. Invalid file.");
                    return null;
                }
                uint version = reader.ReadUInt32();
                Dictionary<string, Lumi2DPackageEntry> entries;
                string? err;
                ulong dataStart;
                switch (version)
                {
                    case 1:
                        if ((err = ReadV1(reader, out dataStart, out entries)) != null)
                        {
                            Logger.Error($"Failed to load LumiPackage file. Message: {err}");
                            return null;
                        }
                        break;
                    default:
                        throw new InvalidDataException($"LumiPackage version {version} is unknown! Are you sure you loaded a LumiPackage file?");
                }

                stream.Seek((long)dataStart, SeekOrigin.Begin);
                return new Lumi2DPackageFile(entries, version, stream, ownStream);
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to load LumiPackageFile! {e}");
                if (ownStream)
                {
                    stream.Dispose();
                }
            }
            return null;
        }

        private static string? ReadV1(BinaryReader reader, out ulong dataStart, out Dictionary<string, Lumi2DPackageEntry> entries)
        {
            reader.BaseStream.Seek(Signature.Length + sizeof(uint), SeekOrigin.Begin);
            uint entryCount = reader.ReadUInt32();
            ulong entrySize = reader.ReadUInt64();
            dataStart = reader.ReadUInt64();

            entries = new Dictionary<string, Lumi2DPackageEntry>((int)entryCount);

            for (uint i = 0; i < entryCount; i++)
            {
                ushort length = reader.ReadUInt16();
                byte[] nameUtf8 = reader.ReadBytes(length);
                string name = Encoding.UTF8.GetString(nameUtf8);
                ulong size = reader.ReadUInt64();
                ulong compressedSize = reader.ReadUInt64();
                ulong offset = reader.ReadUInt64();
                bool compressed = reader.ReadBoolean();
                entries.Add(name, new Lumi2DPackageEntry { Name = name, Size = size, Offset = offset, StoredSize = compressedSize, Compressed = compressed });
                Logger.Info($"Loaded entry {name}!", "Lumi2D");
            }

            return null;
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            _source.Dispose();
        }
    }
}
