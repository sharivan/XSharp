using System;
using System.IO;
using System.Reflection;
using XSharp.CommandConsole;

namespace XSharp.Engine.Diagnostics;

/// <summary>One local log per desktop session, shared across graphics restarts.</summary>
public sealed class LocalWarningLog : IDisposable
{
    private readonly string directory;
    private readonly long maxBytes;
    private string path;
    private StreamWriter output;
    private bool stopped;

    public LocalWarningLog() : this(null, 2 * 1024 * 1024) { }

    internal LocalWarningLog(string directory, long maxBytes)
    {
        this.directory = directory;
        this.maxBytes = maxBytes;
    }

    public void Attach(BaseEngine engine)
    {
        // DrainEngineLogs delivers entries on the engine thread, even with
        // the developer console closed. Do no I/O for informational messages.
        engine.Logged += entry =>
        {
            if (stopped || entry.Severity == EngineLogSeverity.Information) return;
            try
            {
                if (output == null)
                {
                    string folder = directory ?? DefaultDirectory();
                    Directory.CreateDirectory(folder);
                    string host = Assembly.GetEntryAssembly()?.GetName().Name ?? "XSharp";
                    path = Path.Combine(folder, $"{host}-{DateTime.UtcNow:yyyyMMdd-HHmmss-fffffff}-{Environment.ProcessId}.log");
                    Open();
                }
                else if (output.BaseStream.Position >= maxBytes)
                {
                    output.Dispose();
                    File.Move(path, path + ".1", overwrite: true);
                    Open();
                }
                output.WriteLine($"{DateTime.UtcNow:O} [frame {entry.Frame}] [{entry.Severity}] [{Line(entry.Source)}] {Line(entry.Message)}");
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Security.SecurityException)
            {
                Dispose();
                // Sending a warning through the same sink would retry every frame.
                engine.Console.Print("Local warning log unavailable. " + error.Message, ConsoleLineKind.Warning);
            }
        };
    }

    private static string DefaultDirectory()
    {
        string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrEmpty(local)) throw new IOException("Local application data is unavailable.");
        return Path.Combine(local, "XSharp", "Logs");
    }

    private void Open() =>
        output = new StreamWriter(new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.Read))
            { AutoFlush = true };

    private static string Line(string value) =>
        value?.Replace("\r", "\\r").Replace("\n", "\\n") ?? string.Empty;

    public void Dispose()
    {
        stopped = true;
        try { output?.Dispose(); }
        catch (IOException) { }
        output = null;
    }
}
