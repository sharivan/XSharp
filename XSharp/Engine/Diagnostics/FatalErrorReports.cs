using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace XSharp.Engine.Diagnostics;

/// <summary>Best-effort local reports. Hosts opt in once at startup.</summary>
public static class FatalErrorReports
{
    private sealed class Report
    {
        internal string? Path;
        internal string? Context;
    }

    private static readonly ConditionalWeakTable<Exception, Report> Reports = new();
    private static int installed;

    internal static void RecordContext(Exception error, string context)
    {
        var report = Reports.GetOrCreateValue(error);
        Interlocked.CompareExchange(ref report.Context, context, null);
    }

    public static void Install()
    {
        if (Interlocked.Exchange(ref installed, 1) == 0)
            AppDomain.CurrentDomain.UnhandledException += (_, args) =>
            {
                if (args.ExceptionObject is Exception error) Capture(error);
            };
    }

    public static string? Capture(Exception error)
    {
        try
        {
            string directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "XSharp", "Crashes");
            return Write(error, directory, Environment.GetEnvironmentVariable("XSHARP_CRASH_DUMP") == "1");
        }
        catch (Exception) { return null; }
    }

    internal static string? Write(Exception error, string directory, bool dump)
    {
        try
        {
            var report = Reports.GetOrCreateValue(error);
            lock (report)
            {
                if (report.Path != null) return report.Path;
                Directory.CreateDirectory(directory);
                var now = DateTime.UtcNow;
                var host = Assembly.GetEntryAssembly()?.GetName().Name ?? "XSharp";
                string path = Path.Combine(directory, $"{host}-{now:yyyyMMdd-HHmmss-fffffff}-{Environment.ProcessId}-{Guid.NewGuid():N}.log");
                using (var log = new StreamWriter(new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.Read)))
                {
                    log.WriteLine($"UTC {now:O} | {host} | PID {Environment.ProcessId} | managed thread {Environment.CurrentManagedThreadId}");
                    log.WriteLine($"{RuntimeInformation.OSDescription} | {RuntimeInformation.ProcessArchitecture} | {RuntimeInformation.FrameworkDescription}");
                    log.WriteLine($"XSharp {typeof(BaseEngine).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion}");
                    log.WriteLine($"HRESULT 0x{error.HResult:X8}");
                    try { log.WriteLine(error.ToString()); }
                    catch (Exception) { log.WriteLine(error.GetType().FullName); }
                    for (Exception? cause = error; cause != null; cause = cause.InnerException)
                        if (Reports.TryGetValue(cause, out var entry) && entry.Context is { } context)
                            log.WriteLine(context);
                    log.Flush();
                    if (BaseEngine.Engine is { } engine)
                    {
                        try
                        {
                            log.WriteLine($"Renderer {engine.GetType().FullName} | frame {engine.FrameCounter}");
                            log.WriteLine($"Game {engine.CurrentGame} | level {engine.CurrentLevel} | checkpoint {engine.CurrentCheckpoint?.Point}");
                            if (engine.Player is { } player)
                                log.WriteLine($"Player {player.Origin} | velocity {player.Velocity}");
                        }
                        catch (Exception) { log.WriteLine("Engine state unavailable."); }
                    }
                }
                report.Path = path;
                if (dump && OperatingSystem.IsWindows())
                    WriteSnapshot(path);
                return path;
            }
        }
        catch (Exception) { return null; }
    }

    private static void WriteSnapshot(string log)
    {
        // MiniDumpNormal. Keep the completed text report even if DbgHelp fails.
        try
        {
            string path = Path.ChangeExtension(log, ".dmp");
            using var process = System.Diagnostics.Process.GetCurrentProcess();
            using var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            if (!MiniDumpWriteDump(process.Handle, process.Id, file.SafeFileHandle, 0, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero))
            {
                int code = Marshal.GetLastWin32Error();
                file.Dispose();
                File.Delete(path);
                File.AppendAllText(log, $"MiniDumpWriteDump failed: 0x{code:X8}{Environment.NewLine}");
            }
        }
        catch (Exception e) { File.AppendAllText(log, $"Snapshot unavailable: {e.GetType().Name}{Environment.NewLine}"); }
    }

    [DllImport("dbghelp.dll", SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern bool MiniDumpWriteDump(IntPtr process, int processId, SafeFileHandle file,
        uint type, IntPtr exception, IntPtr streams, IntPtr callback);
}
