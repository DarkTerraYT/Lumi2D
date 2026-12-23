using Lumi2D.Resources;
using System.IO.Compression;
using System.Text;

namespace Lumi2D.Packer
{
    internal class Program
    {
        public enum Type
        {
            None,
            Directory,
            File,
            Alias,
            Out
        }

        public struct Source
        {
            public string Pattern;
            public string Directory;
            public string? Alias;
            public bool Recurssive;
            public bool Compress;
        }

        static void Main(string[] args)
        {
            List<Source> sources = [];
            string? outputPath = null;

            Source currentSource = new Source();
            Type type = Type.None;
            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i];
                switch (arg)
                {
                    case "--out":
                        type = Type.Out;
                        break;
                    case "--directory":
                        type = Type.Directory;
                        sources.Add(currentSource);
                        currentSource = new();
                        break;
                    case "--file":
                        type = Type.File;
                        sources.Add(currentSource);
                        currentSource = new();
                        break;
                    case "--alias":
                        type = Type.Alias;
                        break;
                    case "--no_recurse":
                        currentSource.Recurssive = false;
                        break;
                    case "--compress":
                        currentSource.Compress = true;
                        break;
                    case "--help":
                        PrintHelp();
                        break;
                    default:
                        {
                            if (type == Type.Out)
                            {
                                outputPath = arg;
                                type = Type.None;
                            }
                            else if (type == Type.Alias)
                            {
                                currentSource.Alias = arg;
                            }
                            else if (type == Type.File)
                            {
                                currentSource.Pattern = arg;
                                type = Type.None;
                            }
                            else if (type == Type.Directory)
                            {
                                if (arg.EndsWith(Path.DirectorySeparatorChar) || arg.EndsWith(Path.AltDirectorySeparatorChar) || Directory.Exists(arg))
                                {
                                    currentSource.Directory = arg;
                                }
                                else
                                {
                                    string? dir = Path.GetDirectoryName(arg);
                                    currentSource.Pattern = Path.GetFileName(arg);
                                    if (string.IsNullOrEmpty(dir))
                                    {
                                        currentSource.Directory = Directory.GetCurrentDirectory();
                                    }
                                    else
                                    {
                                        currentSource.Directory = dir;
                                    }
                                }
                                type = Type.None;
                            }
                            else
                            {
                                Console.WriteLine($"Unexpected argument: {arg}");
                            }
                            break;
                        }
                }
            }

            sources.Add(currentSource);

            if (outputPath == null)
            {
                Console.WriteLine("Missing --out argument!");
                return;
            }

            List<Lumi2DPackageEntry> entries = [];

            List<byte[]> data = [];

            foreach (var source in sources)
            {
                if (string.IsNullOrEmpty(source.Directory) && !string.IsNullOrEmpty(source.Pattern))
                {
                    try
                    {
                        if (!File.Exists(source.Pattern))
                        {
                            Console.WriteLine($"Failed to find file {source.Pattern}! Skipping.");
                            continue;
                        }

                        (byte[] bytes, Lumi2DPackageEntry entry) = GetFile(source.Pattern, source.Alias, source.Compress);
                        entry.Offset = (ulong)data.LongCount();
                        entries.Add(entry);
                        data.Add(bytes);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                    }
                }
                else if (!string.IsNullOrEmpty(source.Directory))
                {
                    string pattern;
                    if (string.IsNullOrEmpty(source.Pattern))
                    {
                        pattern = "*";
                    }
                    else
                    {
                        pattern = source.Pattern;
                    }

                    if (!Directory.Exists(source.Directory))
                    {
                        Console.WriteLine($"Directory {source.Directory} doesn't exist. Skipping.");
                        continue;
                    }
                    foreach (string file in Directory.EnumerateDirectories(source.Directory, pattern, source.Recurssive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly))
                    {
                        try
                        {
                            string? alias = null;
                            if (source.Alias != null)
                            {
                                alias = source.Alias + Path.GetRelativePath(source.Directory, file);
                            }
                            (byte[] bytes, Lumi2DPackageEntry entry) = GetFile(file, source.Alias, source.Compress);
                            entry.Offset = (ulong)data.LongCount();
                            entries.Add(entry);
                            data.Add(bytes);
                        }
                        catch(Exception e)
                        {
                            Console.WriteLine(e);
                        }
                    }
                }
            }
            var encoding = Encoding.UTF8;
            using MemoryStream entryDataStream = new MemoryStream();
            using (BinaryWriter entryDataWriter = new BinaryWriter(entryDataStream, Encoding.UTF8, true))
            {
                entryDataWriter.Seek(0, SeekOrigin.Begin); // technically stream position should be 0 but better safe than sorry
                foreach (var entry in entries)
                {
                    byte[] utf8 = encoding.GetBytes(entry.Name);
                    if (utf8.Length > ushort.MaxValue)
                    {
                        entryDataWriter.Write(ushort.MaxValue);
                        entryDataWriter.Write(utf8.AsSpan(0, ushort.MaxValue));
                    }
                    else
                    {
                        entryDataWriter.Write((ushort)utf8.Length);
                        entryDataWriter.Write(utf8);
                    }
                    entryDataWriter.Write(entry.Size);
                    entryDataWriter.Write(entry.StoredSize);
                    entryDataWriter.Write(entry.Offset);
                    entryDataWriter.Write(entry.Compressed);
                    Console.WriteLine($"Wrote entry {entry}");
                }
            }
            byte[] entryData = entryDataStream.ToArray();

            string? directory = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            using FileStream stream = File.Create(outputPath);
            using BinaryWriter writer = new BinaryWriter(stream, Encoding.UTF8, true);

            writer.Seek(0, SeekOrigin.Begin); // technically stream position should be 0 but better safe than sorry
            writer.Write(Lumi2DPackageFile.Signature); // l2dp signature to ensure this is a valid file
            writer.Write(1u); // version 1
            writer.Write((uint)entries.Count); // number of entries
            writer.Write((ulong)entryData.Length); // size of entry data
            writer.Write((ulong)(stream.Length + entryData.LongLength + 8L)); // Data start, +8 bytes due to the size of this
            writer.Write(entryData); // all entry data
            foreach (var bytes in data)
            {
                writer.Write(bytes);
            }
        }

        private static (byte[], Lumi2DPackageEntry) GetFile(string file, string? alias, bool compress)
        {

            byte[] all = File.ReadAllBytes(file);
            Lumi2DPackageEntry entry = new Lumi2DPackageEntry
            {
                Name = (alias ?? file).Replace('\\', '/'),
                Size = (ulong)all.Length,
            };
            if (compress)
            {
                using MemoryStream dst = new MemoryStream();
                using (DeflateStream deflate = new DeflateStream(dst, CompressionLevel.Optimal, true))
                {
                    deflate.Write(all);
                }
                byte[] compressed = dst.ToArray();
                entry.StoredSize = (ulong)compressed.Length;
                entry.Compressed = true;
                return (compressed, entry);
            }
            entry.StoredSize = (ulong)all.Length;
            return (all, entry);
        }

        private static void PrintHelp()
        {
            Console.WriteLine("This package is a dotnet tool to package files into Lumi2D's resource package file type, .l2dp. You can read about the file format here: https://github.com/DarkTerraYT/Lumi2D/wiki/.l2dp-File-Format\n" +
                "\n" +
                "To use this tool call `lumi2dpacker` in a command line. `lumi2dpacker` has these arguments:\n" +
                "\n" +
                "Mandatory arguments:\n" +
                "`--out`: Sets the output file. If the file is in a directory that doesn't exist, the directory is created, if the file already exists it is overwritten.\n" +
                "\n" +
                "These commands add new items:\n" +
                "**If none of these are called, then the packer will simply add no files.**\n" +
                "\n" +
                "`--directory`: Adds a directory to the packer. This supports .net search patterns (* and ?), if these search patterns are excluded then every file is added. Files are added recursively by default. Add `--no_recurse` after this argument to stop it from doing so, i.e. `--directory my_dir --no_recurse`\n" +
                "\n" +
                "`--file`: Adds a single file to the packer, i.e. `--file path/to/file.ext`\n" +
                "\n" +
                "These commands change behavior:\n" +
                "**These can be placed before or after the paths, just always after the original argument**\n" +
                "\n" +
                "`--alias`: Creates an alias to the file/directory. If this is called after `--file` then it will add the file with the alias name. If this is added after `--directory` it will replace the directory with that name." +
                " This may cause conflicts, so use with caution. " +
                "Examples: `--file my_text.txt --alias my_text` will add the file as `my_text` instead of `my_text.txt`, " +
                "for directories: `--directory my_dir --alias dir` will add the added files as `dir/file_name` instead of `my_dir/file_name`. Unlike `--compress` or `--no_recurse` this must go after the path\n" +
                "\n" +
                "`--no_recurse`: Stops a directory from adding recursively, has no effect on files. Example: `--directory my_dir  --no_recurse` will only add files within `my_dir` and not any directories under it\n" +
                "\n" +
                "`--compress`: Whether or not to use DEFLATE compression for each added file. Examples: `--file my_text.txt --compress` will add `my_text.txt` to the package as a compressed file " +
                "and `--directory my_dir --compress` will compress every added file from that directory as a compressed file\n" +
                "\n" +
                "Misc commands:\n" +
                "`--help`: prints everything you're reading now about these arguments.\n" +
                "\n" +
                "Example usage:\n" +
                "`lumi2dpacker --out assets.l2dp --directory res/textures/*.png --alias textures --file res/click.wav --alias click.wav`");
        }
    }
}
