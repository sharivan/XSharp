using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace XSharp.Engine.Demos;

/// <summary>Controller input indexed by simulation tick, with an optional XSharp starting state.</summary>
public sealed class DemoMovie
{
    public const int MaximumFrames = 2_000_000;
    private readonly Keys[] frames;
    private readonly byte[] initialState;
    public int FrameCount => frames.Length;
    public Keys this[int frame] => frames[frame];
    public IReadOnlyDictionary<string, string> Headers { get; }
    public Guid? EngineBuild { get; }
    public long InitialFrame { get; }
    public bool HasInitialState => initialState.Length > 0;
    public ReadOnlyMemory<byte> InitialState => initialState;

    public DemoMovie(IEnumerable<Keys> frames, IReadOnlyDictionary<string, string> headers = null,
        byte[] initialState = null, Guid? engineBuild = null, long initialFrame = 0)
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
        EngineBuild = engineBuild;
        InitialFrame = initialFrame;
        Headers = new ReadOnlyDictionary<string, string>(headers == null
            ? new Dictionary<string, string>() : headers.ToDictionary(pair => pair.Key, pair => pair.Value));
    }

    internal static void ValidateKeys(Keys keys)
    {
        if (((int)keys & ~4095) != 0)
            throw new ArgumentOutOfRangeException(nameof(keys), "Unsupported controller buttons.");
    }
}
