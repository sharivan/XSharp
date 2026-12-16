using System;
using System.IO;

namespace XSharp.Engine.Levels;

/// <summary>A device-independent, precached palette program. Durations count simulation updates.</summary>
[XSharp.Serialization.Serializable]
public sealed class PaletteAnimationData
{
    public int FirstColor { get; set; }
    /// <summary>Zero-based loop target, or -1 to hold the last palette.</summary>
    public int LoopFrame { get; set; }
    public PaletteAnimationFrame[] Frames { get; set; } = [];

    public void Validate()
    {
        if (Frames.Length is < 1 or > 2048 || LoopFrame < -1 || LoopFrame >= Frames.Length || FirstColor < 0)
            throw new InvalidDataException("Invalid palette animation sequence.");
        int count = Frames[0].Colors.Length;
        if (count == 0 || FirstColor + count > 256)
            throw new InvalidDataException("Palette animation exceeds the palette.");
        foreach (var frame in Frames)
            if (frame.Duration is < 1 or > ushort.MaxValue || frame.Colors.Length != count)
                throw new InvalidDataException("Invalid palette animation frame.");
    }
}

[XSharp.Serialization.Serializable]
public sealed class PaletteAnimationFrame
{
    public int Duration { get; set; }
    public ushort[] Colors { get; set; } = [];
}

/// <summary>The shared X1/X2/X3 decrement, next-record and relative-loop semantics.</summary>
[XSharp.Serialization.Serializable]
public sealed class PaletteSequenceControl
{
    public int Frame { get; private set; }
    public int Remaining { get; private set; }
    public bool Started => Remaining > 0;
    public void Reset() => Reset(0, 0);
    public void Reset(int startFrame, int delay)
    {
        if (startFrame < 0) throw new ArgumentOutOfRangeException(nameof(startFrame));
        if (delay < 0) throw new ArgumentOutOfRangeException(nameof(delay));
        Frame = startFrame;
        // Keep the two-field snapshot contract. Negative ticks precede the first write.
        Remaining = -delay;
    }
    public void Restore(PaletteAnimationData data, int frame, int remaining)
    {
        if (frame < 0 || frame >= data.Frames.Length || remaining < 1 || remaining > data.Frames[frame].Duration)
            throw new ArgumentOutOfRangeException(nameof(frame));
        Frame = frame; Remaining = remaining;
    }
    public bool Advance(PaletteAnimationData data, bool running)
    {
        if (!running) return false;
        if (Remaining < 0) { Remaining++; return false; }
        if (!Started) { Remaining = data.Frames[Frame].Duration; return true; }
        if (Remaining == 1 && Frame == data.Frames.Length - 1 && data.LoopFrame == -1) return false;
        if (--Remaining != 0) return false;
        if (++Frame == data.Frames.Length) Frame = data.LoopFrame;
        Remaining = data.Frames[Frame].Duration;
        return true;
    }
}
