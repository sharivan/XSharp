using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;

namespace XSharp.Engine.Demos;

public enum DemoSource { Unknown, XSharp, BizHawk }
public enum DemoStart { InputsOnly, XSharpSnapshot, CoreState, SaveRam, PowerOn }

public sealed record DemoConsoleCommand(int Frame, string Command);

/// <summary>Controller input indexed by simulation tick, with an optional XSharp starting state.</summary>
public sealed class DemoMovie
{
    public IReadOnlyList<DemoConsoleCommand> ConsoleCommands
    {
        get;
    }
    public BizHawkStart BizHawk { get; internal init; }
    public DemoSource Source { get; internal init; }
    public DemoStart Start { get; internal init; }
    public string Core => Headers.GetValueOrDefault("Core", "unspecified");
    public string StartEntry { get; internal init; }
    public string Description => $"{Source} / {Core} / {Start}" +
        (StartEntry == null ? "" : $" ({StartEntry})") + $" / {FrameCount} inputs" +
        (BizHawk is { } s ? $" / {s.Game} stage {s.Stage} player ({s.PlayerX256 / 256.0}, {s.PlayerY256 / 256.0})" : "");

    public const int MaximumFrames = 2_000_000;
    private readonly Keys[] frames;
    private readonly byte[] initialState;
    public int FrameCount => frames.Length;
    public Keys this[int frame] => frames[frame];
    public IReadOnlyDictionary<string, string> Headers
    {
        get;
    }
    public Guid? EngineBuild
    {
        get;
    }
    public long InitialFrame
    {
        get;
    }
    public bool HasInitialState => initialState.Length > 0;
    public ReadOnlyMemory<byte> InitialState => initialState;

    public DemoMovie(IEnumerable<Keys> frames, IReadOnlyDictionary<string, string> headers = null,
        byte[] initialState = null, Guid? engineBuild = null, long initialFrame = 0, IEnumerable<DemoConsoleCommand> consoleCommands = null)
    {
        ArgumentNullException.ThrowIfNull(frames);
        this.frames = frames.Take(MaximumFrames + 1).ToArray();
        if (this.frames.Length > MaximumFrames)
            throw new ArgumentException("The demo exceeds the supported frame count.", nameof(frames));
        foreach (var keys in this.frames)
            ValidateKeys(keys);
        if (initialFrame < 0)
            throw new ArgumentOutOfRangeException(nameof(initialFrame));
        if (initialState?.Length > 256 * 1024 * 1024)
            throw new ArgumentException("The initial state exceeds the supported size.", nameof(initialState));
        if (headers != null)
            foreach (var header in headers)
                if (string.IsNullOrEmpty(header.Key) || header.Key.Any(char.IsWhiteSpace) || header.Value == null || header.Value.IndexOfAny(['\r', '\n']) >= 0)
                    throw new ArgumentException("Invalid demo header.", nameof(headers));
        this.initialState = initialState?.ToArray() ?? [];
        var events = consoleCommands?.Take(100001).ToArray() ?? [];
        if (events.Length > 100000 || events.Any(e => e == null || e.Frame < 0 || e.Frame >= this.frames.Length || string.IsNullOrEmpty(e.Command) || e.Command.Length > 16384)
            || events.Zip(events.Skip(1), (a, b) => a.Frame <= b.Frame).Any(ordered => !ordered))
            throw new ArgumentException("Invalid console command timeline.", nameof(consoleCommands));
        ConsoleCommands = Array.AsReadOnly(events);
        if (events.Length != 0 && this.initialState.Length == 0)
            throw new ArgumentException("Console events require an XSharp initial state.", nameof(consoleCommands));
        try
        {
            if (events.Any(e => XSharp.CommandConsole.CommandParser.Parse(e.Command).Count != 1))
                throw new ArgumentException("A console movie event must contain one command.", nameof(consoleCommands));
        }
        catch (XSharp.CommandConsole.ConsoleCommandException ex) { throw new ArgumentException("Malformed console movie event.", nameof(consoleCommands), ex); }
        Source = HasInitialState ? DemoSource.XSharp : DemoSource.Unknown;
        Start = HasInitialState ? DemoStart.XSharpSnapshot : DemoStart.InputsOnly;
        EngineBuild = engineBuild;
        InitialFrame = initialFrame;
        Headers = new ReadOnlyDictionary<string, string>(headers == null
            ? new Dictionary<string, string>() : headers.ToDictionary(pair => pair.Key, pair => pair.Value));
    }

    internal DemoMovie TakeBizHawkInputs(int count)
    {
        if (Source != DemoSource.BizHawk || Start != DemoStart.CoreState || BizHawk == null)
            throw new InvalidDataException("A playback prefix requires a supported BizHawk starting state.");
        if (count <= 0 || count > FrameCount)
            throw new InvalidDataException($"Expected between 1 and {FrameCount} movie inputs.");
        return count == FrameCount ? this : new DemoMovie(frames.Take(count), Headers)
        {
            Source = Source,
            Start = Start,
            StartEntry = StartEntry,
            BizHawk = BizHawk
        };
    }

    /// <summary>Replay consecutive recordings as a single input stream, importing only the first core state.</summary>
    internal static DemoMovie JoinBizHawkInputs(IEnumerable<DemoMovie> clips)
    {
        ArgumentNullException.ThrowIfNull(clips);
        using var iterator = clips.GetEnumerator();
        if (!iterator.MoveNext())
            throw new InvalidDataException("Expected at least one BizHawk recording.");
        var first = iterator.Current;

        // Read and validate every segment before the controller captures or changes
        // the live world. The constructor bounds the aggregate number of inputs.
        IEnumerable<Keys> Inputs()
        {
            int segment = 0;
            do
            {
                segment++;
                var clip = iterator.Current;
                if (clip is not { Source: DemoSource.BizHawk, Start: DemoStart.CoreState, BizHawk: not null, FrameCount: > 0 })
                    throw new InvalidDataException($"Segment {segment} requires a supported BizHawk state and at least one input.");
                if (clip.BizHawk.Game != first.BizHawk.Game || clip.BizHawk.Stage != first.BizHawk.Stage ||
                    clip.Core != first.Core || !string.Equals(clip.Headers.GetValueOrDefault("SHA1"),
                        first.Headers.GetValueOrDefault("SHA1"), StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException($"Segment {segment} uses a different stage, ROM or core.");
                foreach (var input in clip.frames)
                    yield return input;
            } while (iterator.MoveNext());
        }

        return new DemoMovie(Inputs(), first?.Headers)
        {
            Source = DemoSource.BizHawk,
            Start = DemoStart.CoreState,
            StartEntry = first.StartEntry,
            BizHawk = first.BizHawk
        };
    }

    internal static void ValidateKeys(Keys keys)
    {
        if (((int) keys & ~4095) != 0)
            throw new ArgumentOutOfRangeException(nameof(keys), "Unsupported controller buttons.");
    }
}
