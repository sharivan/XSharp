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

    public void ValidateStart(int startFrame, int initialDelay, int horizontalStep)
    {
        if ((uint)startFrame >= Frames.Length || initialDelay < 0)
            throw new InvalidDataException("Invalid palette start frame or delay.");
        if (horizontalStep < 0 || (horizontalStep > 0 && (initialDelay != 0 || LoopFrame != -1)))
            throw new InvalidDataException("Horizontal palette steps need a positive spacing and a single pass with no time delay.");
    }

    public void Validate()
    {
        if (Frames is not { Length: >= 1 and <= 2048 } || LoopFrame < -1 || LoopFrame >= Frames.Length)
            throw new InvalidDataException("Invalid palette animation sequence.");
        int count = Frames[0]?.Colors?.Length ?? 0;
        if (count is < 1 or > 256 || FirstColor < 0 || FirstColor > 256 - count)
            throw new InvalidDataException("Invalid palette animation color range.");
        foreach (var frame in Frames)
            if (frame?.Colors?.Length != count || frame.Duration is < 1 or > ushort.MaxValue)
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
    // Negative Remaining marks the first observation, zero the armed state.
    // Keep the same two fields in snapshots as a time-driven sequence.
    public void ResetHorizontal(int startFrame) => Reset(startFrame, 1);

    public bool AdvanceHorizontal(PaletteAnimationData data, int startFrame, int step, int offset, out bool finished)
    {
        if (step <= 0) throw new ArgumentOutOfRangeException(nameof(step));
        if (Remaining < 0)
        {
            Remaining = 0;
            finished = offset > 0;
            return false;
        }

        int next = Started ? Frame + 1 : Frame;
        finished = next >= data.Frames.Length;
        if (finished || offset < (long)(next - startFrame + 1) * step) return false;
        // Catch up one write per update, even after a large jump forward.
        Frame = next;
        Remaining = data.Frames[next].Duration;
        finished = next == data.Frames.Length - 1;
        return true;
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
