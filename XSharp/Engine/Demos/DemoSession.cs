using System;
using System.Collections.Generic;
using System.Linq;

namespace XSharp.Engine.Demos;

public enum DemoMode
{
    Idle,
    Recording,
    Playback,
    Completed
}

/// <summary>Owns the input timeline independently of graphics, sound and the simulation implementation.</summary>
public sealed class DemoSession
{
    private readonly List<Keys> recordedFrames = [];
    private readonly List<DemoConsoleCommand> recordedCommands = [];
    private int consolePosition;
    private DemoMovie movie;
    private byte[] initialState;
    private Guid engineBuild;
    private long initialFrame;
    private IReadOnlyDictionary<string, string> headers;
    public DemoMode Mode
    {
        get; private set;
    }
    public int Position
    {
        get; private set;
    }
    public int FrameCount => Mode == DemoMode.Recording ? recordedFrames.Count : movie?.FrameCount ?? 0;
    public bool Active => Mode != DemoMode.Idle;

    public void BeginRecording(byte[] state, Guid build, long frame, IReadOnlyDictionary<string, string> metadata = null)
    {
        EnsureIdle();
        ArgumentNullException.ThrowIfNull(state);
        if (state.Length == 0)
            throw new ArgumentException("Recording requires an initial simulation state.", nameof(state));
        if (frame < 0)
            throw new ArgumentOutOfRangeException(nameof(frame));
        initialState = (byte[]) state.Clone();
        engineBuild = build;
        initialFrame = frame;
        headers = metadata == null ? null : new Dictionary<string, string>(metadata);
        recordedFrames.Clear();
        recordedCommands.Clear();
        Position = 0;
        Mode = DemoMode.Recording;
    }

    public void BeginPlayback(DemoMovie source, int startFrame = 0, bool inputsOnly = false)
    {
        EnsureIdle();
        ArgumentNullException.ThrowIfNull(source);
        if (startFrame < 0 || startFrame > source.FrameCount)
            throw new ArgumentOutOfRangeException(nameof(startFrame));
        movie = source;
        consolePosition = inputsOnly ? source.ConsoleCommands.Count : 0;
        Position = startFrame;
        Mode = Position == source.FrameCount ? DemoMode.Completed : DemoMode.Playback;
    }

    /// <summary>Call exactly once before each accepted simulation tick. A held frame-advance pause consumes nothing.</summary>
    public bool TryResolveInput(Keys liveInput, out Keys input)
    {
        input = Keys.NONE;
        switch (Mode)
        {
            case DemoMode.Completed:
                return false;
            case DemoMode.Playback:
                input = movie[Position++];
                if (Position == movie.FrameCount)
                    Mode = DemoMode.Completed;
                return true;
            case DemoMode.Recording:
                DemoMovie.ValidateKeys(liveInput);
                if (recordedFrames.Count == DemoMovie.MaximumFrames)
                    throw new InvalidOperationException("The demo reached its maximum frame count.");
                recordedFrames.Add(liveInput);
                Position++;
                break;
        }
        input = liveInput;
        return true;
    }

    /// <summary>Builds a snapshot without ending recording so a failed file write can be retried.</summary>
    public DemoMovie GetRecording()
    {
        if (Mode != DemoMode.Recording)
            throw new InvalidOperationException("No demo is being recorded.");
        return new DemoMovie(recordedFrames, headers, initialState, engineBuild, initialFrame, recordedCommands.Where(c => c.Frame < recordedFrames.Count));
    }

    public void RecordConsoleCommand(string command)
    {
        if (Mode != DemoMode.Recording)
            return;
        if (recordedCommands.Count >= 100000)
            throw new InvalidOperationException("Demo console event limit exceeded.");
        recordedCommands.Add(new(Position, command));
    }
    public IEnumerable<string> TakeConsoleCommands()
    {
        if (Mode != DemoMode.Playback)
            yield break;
        while (consolePosition < movie.ConsoleCommands.Count && movie.ConsoleCommands[consolePosition].Frame <= Position)
        {
            var command = movie.ConsoleCommands[consolePosition++];
            if (command.Frame == Position)
                yield return command.Command;
        }
    }

    public void Stop()
    {
        Mode = DemoMode.Idle;
        Position = 0;
        movie = null;
        initialState = null;
        headers = null;
        recordedFrames.Clear();
        recordedCommands.Clear();
        consolePosition = 0;
    }

    private void EnsureIdle()
    {
        if (Active)
            throw new InvalidOperationException("Stop the active demo before starting another session.");
    }
}
