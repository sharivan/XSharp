using XSharp.Engine.Graphics;

namespace XSharp.LevelEditing;

/// <summary>A device-independent preview using the runtime's exact tag order and tick durations.</summary>
public sealed class SpriteAnimationClip
{
    private readonly SpriteAnimationSheet sheet;
    private readonly SpriteAnimationSequence sequence;

    internal SpriteAnimationClip(SpriteAnimationSheet sheet, string tag)
    {
        this.sheet = sheet;
        sequence = sheet.Sequences[tag];
        Animated = sequence.FrameIndices.Any(index => index != sequence.FrameIndices[0]);
    }

    public string Tag => sequence.Name;
    public bool Animated { get; }

    /// <summary>Source frame index, including finite holds and loops. Tick zero is the first displayed pose.</summary>
    public int FrameIndexAtTick(long tick)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(tick);
        var indices = sequence.FrameIndices;
        int loop = sequence.LoopFromFrame;
        if (tick >= indices.Count)
            tick = loop < 0 ? indices.Count - 1 : loop + (tick - loop) % (indices.Count - loop);
        return indices[(int) tick];
    }

    /// <summary>Origin-relative crop bounds. Viewports can cull hidden sprites without materializing their pixels.</summary>
    public CameraRegion BoundsAtTick(long tick) => sheet.Bounds(FrameIndexAtTick(tick));

    /// <summary>Frames and their straight-alpha ARGB pixels are shared read-only by all clips of this sheet.</summary>
    public EntitySpriteFrame FrameAtTick(long tick) => sheet.Frame(FrameIndexAtTick(tick));

    public EntitySpriteFrame FrameAt(long elapsedMilliseconds)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(elapsedMilliseconds);
        const int rate = SpriteAnimationManifest.TicksPerSecond;
        return FrameAtTick(elapsedMilliseconds / 1000 * rate + elapsedMilliseconds % 1000 * rate / 1000);
    }
}

/// <summary>One decoded atlas across all active tags. Crop individual frames only when displayed.</summary>
internal sealed class SpriteAnimationSheet
{
    private readonly SpriteAnimationManifest animation;
    private readonly uint[] pixels;
    private readonly int stride;
    private readonly EntitySpriteFrame?[] frames;
    internal IReadOnlyDictionary<string, SpriteAnimationSequence> Sequences { get; }

    internal SpriteAnimationSheet(SpriteAnimationManifest animation, int stride, uint[] pixels)
    {
        this.animation = animation;
        this.stride = stride;
        this.pixels = pixels;
        frames = new EntitySpriteFrame?[animation.Frames.Count];
        Sequences = animation.BuildSequences().ToDictionary(sequence => sequence.Name, StringComparer.Ordinal);
    }

    internal CameraRegion Bounds(int index)
    {
        var frame = animation.Frames[index];
        return new(-frame.PivotX, -frame.PivotY, animation.Width, animation.Height);
    }

    internal EntitySpriteFrame Frame(int index)
    {
        lock (frames)
        {
            if (frames[index] is { } existing) return existing;
            var frame = animation.Frames[index];
            int width = animation.Width, height = animation.Height;
            var crop = new uint[width * height];
            for (int y = 0; y < height; y++)
                Array.Copy(pixels, (frame.Y + y) * stride + frame.X, crop, y * width, width);
            return frames[index] = new EntitySpriteFrame(width, height, frame.PivotX, frame.PivotY, crop);
        }
    }
}
