using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.LevelEditing;

/// <summary>Initial presentation of one placed prop, independent of the atlas shared by its copies.</summary>
public readonly record struct SpriteAnimationPlacement(bool Mirrored, bool Flipped, NinetyRotation Rotation, bool Paused, bool Hidden)
{
    private static readonly EntityClassSchema schema = DisplayProperties();

    // Binding runs again after document edits. Only inspect the properties that
    // affect the pose, leaving unrelated gameplay fields to the package validator.
    private static EntityClassSchema DisplayProperties()
    {
        var prop = EntitySchema.Describe("prop_sprite", typeof(PropSprite));
        return prop with
        {
            Properties = prop.Properties.Where(p => p.Name is nameof(Sprite.DefaultDirection) or nameof(Sprite.Direction)
                or nameof(Sprite.MirrorAnimationFromDirection) or nameof(Sprite.UpsideDown)
                or nameof(Sprite.Rotation) or nameof(Sprite.Animating) or nameof(Sprite.Visible)).ToArray()
        };
    }

    internal static SpriteAnimationPlacement Read(JsonElement properties)
    {
        var values = EntitySchema.ReadProperties(schema, properties, rejectUnknown: false);
        // Spawn resets Direction to DefaultDirection before applying authored overrides.
        var baseline = values.GetValueOrDefault(nameof(Sprite.DefaultDirection)) is Direction initial ? initial : Direction.RIGHT;
        var facing = values.GetValueOrDefault(nameof(Sprite.Direction)) is Direction direction ? direction : baseline;
        return new(facing != baseline && values.GetValueOrDefault(nameof(Sprite.MirrorAnimationFromDirection)) is not false,
            values.GetValueOrDefault(nameof(Sprite.UpsideDown)) is true,
            values.GetValueOrDefault(nameof(Sprite.Rotation)) is NinetyRotation angle ? angle : NinetyRotation.ANGLE_0,
            values.GetValueOrDefault(nameof(Sprite.Animating)) is false,
            values.GetValueOrDefault(nameof(Sprite.Visible)) is false);
    }

    internal CameraRegion Transform(CameraRegion box)
    {
        // Animation.Render mirrors and flips about the pivot before rotating in screen coordinates.
        double w = box.Width, h = box.Height;
        double x = Mirrored ? -box.X - w : box.X, y = Flipped ? -box.Y - h : box.Y;
        return Rotation switch
        {
            NinetyRotation.ANGLE_90 => new(-y - h, x, h, w),
            NinetyRotation.ANGLE_180 => new(-x - w, -y - h, w, h),
            NinetyRotation.ANGLE_270 => new(y, -x - w, h, w),
            _ => new(x, y, w, h)
        };
    }
}

/// <summary>A device-independent preview using the runtime's exact tag order and tick durations.</summary>
public sealed class SpriteAnimationClip
{
    private readonly SpriteAnimationSheet sheet;
    private readonly SpriteAnimationSequence sequence;

    internal SpriteAnimationClip(SpriteAnimationSheet sheet, string tag, SpriteAnimationPlacement placement)
    {
        this.sheet = sheet;
        sequence = sheet.Sequences[tag];
        Placement = placement;
        Animated = !placement.Paused && sequence.FrameIndices.Any(index => index != sequence.FrameIndices[0]);
    }

    public string Tag => sequence.Name;
    public SpriteAnimationPlacement Placement { get; }
    public bool Animated { get; }

    /// <summary>Source frame index, including finite holds and loops. Tick zero is the first displayed pose.</summary>
    public int FrameIndexAtTick(long tick)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(tick);
        var indices = sequence.FrameIndices;
        if (Placement.Paused) return indices[0];
        int loop = sequence.LoopFromFrame;
        if (tick >= indices.Count)
            tick = loop < 0 ? indices.Count - 1 : loop + (tick - loop) % (indices.Count - loop);
        return indices[(int) tick];
    }

    /// <summary>Origin-relative crop bounds. Viewports can cull hidden sprites without materializing their pixels.</summary>
    public CameraRegion BoundsAtTick(long tick) => Placement.Transform(sheet.Bounds(FrameIndexAtTick(tick)));

    /// <summary>Untransformed ARGB pixels and pivots are shared read-only. Draw with Placement around the pivot.</summary>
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
