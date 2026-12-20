using System;
using System.Collections.Generic;
using System.Text;

namespace Lumi2D.Core
{
    /// <summary>
    /// Log levels
    /// </summary>
    public enum LogLevel
    {
        /// <summary>
        /// 
        /// </summary>
        Verbose,
        /// <summary>
        /// 
        /// </summary>
        Debug,
        /// <summary>
        /// 
        /// </summary>
        Info,
        /// <summary>
        /// 
        /// </summary>
        Warning,
        /// <summary>
        /// 
        /// </summary>
        Error,
        /// <summary>
        /// 
        /// </summary>
        Fatal,
    }

    /// <summary>
    /// Thread safe logger
    /// </summary>
    public static class Logger
    {
        static Logger()
        {
            StartTime = DateTime.Now;
            AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
        }

        private static void OnProcessExit(object? sender, EventArgs e)
        {
            lock (_lock)
            {
                if (_writer != null)
                {
                    if (!Directory.Exists(LogDirectory))
                    {
                        Directory.CreateDirectory(LogDirectory);
                    }
                    if (File.Exists(Path.Combine(LogDirectory, "latest.log")))
                    {
                        using StreamReader reader = new StreamReader(_stream!, leaveOpen: true);
                        _stream!.Position = 0;
                        string txt = reader.ReadToEnd();
                        if (!string.IsNullOrEmpty(txt)) 
                        {
                            File.WriteAllText(Path.Combine(LogDirectory, $"{StartTime:yy-MM-dd_hh-mm-ss-ff}.log"), txt);
                        }
                    }
                    _writer.Dispose();
                }
                _stream?.Dispose();
            }
        }

        private static readonly IReadOnlyDictionary<LogLevel, ConsoleColor> Colors = new Dictionary<LogLevel, ConsoleColor>()
        {
            [LogLevel.Verbose] = ConsoleColor.DarkGray,
            [LogLevel.Debug] = ConsoleColor.Gray,
            [LogLevel.Info] = ConsoleColor.White,
            [LogLevel.Warning] = ConsoleColor.Yellow,
            [LogLevel.Error] = ConsoleColor.Red,
            [LogLevel.Fatal] = ConsoleColor.DarkRed
        };

        /// <summary>
        /// The minimum log level to print. Any level lower than this will not be printed
        /// </summary>
        public static LogLevel MinimumLevel = LogLevel.Verbose;

        private static DateTime StartTime;

        private static StreamWriter? _writer;
        private static FileStream? _stream;
        private static object _lock = new();

        /// <summary>
        /// Gets or sets the current log directory. Will not remove the old folder but will move the current log into the new folder if it exists.
        /// </summary>
        public static string LogDirectory
        {
            get;
            set
            {
                if (_writer != null)
                {
                    lock (_lock)
                    {
                        if (!Directory.Exists(value))
                        {
                            Directory.CreateDirectory(value);
                        }
                        string newLatestPath = Path.Combine(value, "latest.log");
                        _stream!.Position = 0;
                        using StreamReader reader = new StreamReader(_stream!, leaveOpen: true);
                        string text = reader.ReadToEnd();
                        _writer.Dispose();
                        _stream.Dispose();
                        _stream = new FileStream(Path.Combine(LogDirectory, "latest.log"), FileMode.Create, FileAccess.ReadWrite);
                        _writer = new StreamWriter(_stream, leaveOpen: true);
                        _writer.WriteLine(text);
                    }
                }
                field = value;
            }
        } = "logs";

        /// <summary>
        /// Gets or sets whether or not to write the log to a file. While this is false nothing will be written to the log file. When set to true for the first time the log file is created in <see cref="LogDirectory"/>.
        /// </summary>
        public static bool WriteToFile
        {
            get;
            set
            {
                if (field == false && value && _writer == null)
                {
                    if (!Directory.Exists(LogDirectory))
                    {
                        Directory.CreateDirectory(LogDirectory);
                    }
                    lock (_lock)
                    {
                        _stream = new FileStream(Path.Combine(LogDirectory, "latest.log"), FileMode.Create, FileAccess.ReadWrite);
                        _writer = new StreamWriter(_stream);
                    }
                }
                field = value;
            }
        } = false;

        /// <summary>
        /// Logs a message with the provided level and tag.
        /// </summary>
        public static void Log(LogLevel level, object msg, object? tag = null)
        {
            string levelStr = level.ToString().ToUpperInvariant();
            string? tagStr = tag?.ToString();
            string msgStr = msg?.ToString() ?? "null";

            string timeStr = DateTime.Now.ToString("HH:mm:ss:ff");

            StringBuilder sb = new StringBuilder();
            sb.Append($"[{timeStr}] [{levelStr}] ");
            if (tagStr != null)
            {
                sb.Append($"[{tagStr}] ");
            }
            sb.Append(msgStr);
            if (Colors.TryGetValue(level, out ConsoleColor c))
                Console.ForegroundColor = c;
            Console.WriteLine(sb.ToString());
            Console.ResetColor();
            if (WriteToFile)
            {
                lock (_lock)
                {
                    if (_writer != null)
                    {
                        _writer.WriteLineAsync(sb);
                    }
                }
            }
        }

        /// <summary>
        /// Logs a message with the Verbose level.
        /// </summary>
        public static void Verbose(object msg, object? tag = null) => Log(LogLevel.Verbose, msg, tag);

        /// <summary>
        /// Logs a message with the Debug level.
        /// </summary>
        public static void Debug(object msg, object? tag = null) => Log(LogLevel.Debug, msg, tag);

        /// <summary>
        /// Logs a message with the Info level.
        /// </summary>
        public static void Info(object msg, object? tag = null) => Log(LogLevel.Info, msg, tag);

        /// <summary>
        /// Logs a message with the Warning level.
        /// </summary>
        public static void Warn(object msg, object? tag = null) => Log(LogLevel.Warning, msg, tag);

        /// <summary>
        /// Logs a message with the Error level.
        /// </summary>
        public static void Error(object msg, object? tag = null) => Log(LogLevel.Error, msg, tag);

        /// <summary>
        /// Logs a message with the Fatal level.
        /// </summary>
        public static void Fatal(object msg, object? tag = null) => Log(LogLevel.Fatal, msg, tag);

        /// <summary>
        /// Logs a crash into a crash file. Always writes the file even if <see cref="WriteToFile"/> is false.
        /// </summary>
        public static void Crash(object msg)
        {
            Fatal(msg);
            if (!Directory.Exists(LogDirectory))
            {
                Directory.CreateDirectory(LogDirectory);
            }
            File.WriteAllText(Path.Combine(LogDirectory, "crash_" + DateTime.Now.ToString("yy-MM-dd_hh-mm-ss-ff") + ".txt"), msg?.ToString() ?? "null");
        }
    }
}
