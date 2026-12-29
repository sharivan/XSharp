using System;
using System.Collections.Concurrent;
using System.Threading;
using XSharp.CommandConsole;

namespace XSharp.Engine;

public enum EngineLogSeverity
{
    Information, Warning, Error
}
public sealed record EngineLogEntry(long Frame, EngineLogSeverity Severity, string Message, string Source);

public abstract partial class BaseEngine
{
    private readonly ConcurrentQueue<EngineLogEntry> engineLogs = new();
    private int queuedEngineLogs;
    private int droppedEngineLogs;
    /// <summary>Delivered on the engine thread when pending diagnostic messages reach the console.</summary>
    public event Action<EngineLogEntry> Logged;

    /// <summary>Thread-safe, bounded diagnostic output. Does not require graphics/audio or an open console.</summary>
    public void Log(string message, string source = null)
    {
        WriteLog(EngineLogSeverity.Information, message, source);
    }

    public void LogWarning(string message, string source = null)
    {
        WriteLog(EngineLogSeverity.Warning, message, source);
    }

    public void LogError(string message, string source = null)
    {
        WriteLog(EngineLogSeverity.Error, message, source);
    }

    public void WriteLog(EngineLogSeverity severity, string message, string source = null)
    {
        if (!Enum.IsDefined(severity))
            throw new ArgumentOutOfRangeException(nameof(severity));
        ArgumentNullException.ThrowIfNull(message);
        if (Interlocked.Increment(ref queuedEngineLogs) > 4096)
        {
            Interlocked.Decrement(ref queuedEngineLogs);
            Interlocked.Increment(ref droppedEngineLogs);
            return;
        }
        engineLogs.Enqueue(CreateLogEntry(severity, message, source));
    }

    // Modal windows can suspend the update loop. Their owner runs on
    // the engine thread and must deliver the failure before the next tick.
    public void LogModalError(string message, string source = null)
    {
        ArgumentNullException.ThrowIfNull(message);
        DrainEngineLogs();
        PublishLog(CreateLogEntry(EngineLogSeverity.Error, message, source));
    }

    private EngineLogEntry CreateLogEntry(EngineLogSeverity severity, string message, string source) =>
        new(FrameCounter, severity, message.Length > 32768 ? message[..32768] : message,
            source?.Length > 128 ? source[..128] : source);

    private void PublishLog(EngineLogEntry entry)
    {
        Console.Print($"[{entry.Severity}]" + (string.IsNullOrEmpty(entry.Source) ? " " : $" [{entry.Source}] ") + entry.Message,
            entry.Severity switch
            {
                EngineLogSeverity.Warning => ConsoleLineKind.Warning,
                EngineLogSeverity.Error => ConsoleLineKind.Error,
                _ => ConsoleLineKind.Text
            });
        if (Logged != null)
            foreach (Action<EngineLogEntry> listener in Logged.GetInvocationList())
                try
                {
                    listener(entry);
                }
                catch (Exception ex) { Console.Print("Log listener failed: " + ex.Message, ConsoleLineKind.Warning); }
    }

    private void DrainEngineLogs()
    {
        // Cap each drain as producers may keep writing from background jobs.
        for (int i = 0; i < 4096 && engineLogs.TryDequeue(out var entry); i++)
        {
            Interlocked.Decrement(ref queuedEngineLogs);
            PublishLog(entry);
        }
        int dropped = Interlocked.Exchange(ref droppedEngineLogs, 0);
        if (dropped != 0)
            Console.Print($"[Warning] Diagnostic queue full; {dropped} messages were dropped.", ConsoleLineKind.Warning);
    }
}
