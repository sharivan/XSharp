using System;
using System.Collections.Generic;
using System.IO;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics.Snes;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

/// <summary>One OBJ relative to the anchor of its unreflected animation cell.</summary>
public readonly record struct X2ObjectPiece(int X, int Y, int Size)
{
    internal X2ObjectPiece Mirror() => this with { X = -X - Size };
}

/// <summary>Geometry for controllers whose atlas has already flattened the OBJ list.</summary>
public interface IX2ObjectLayout
{
    ReadOnlySpan<X2ObjectPiece> ObjectPieces { get; }
}

public abstract partial class BaseEngine
{
    [XSharp.Serialization.NotSerializable] private X2ObjectScanlines x2Rows;
    internal X2ObjectScanlines X2ObjectLimits { get; private set; }

    // Recover ownership from the original layout without changing the atlas or palette.
    public void PrecacheX2ObjectLayout(SpriteSheet.FrameSequence sequence, string path)
    {
        if (sequence == null || !AssetExistsForPrecache(path)) return;
        using var reader = new BinaryReader(OpenAssetForPrecache(path));
        var tiles = new byte[reader.ReadByte() * 32];
        if (reader.ReadByte() != sequence.Count)
            throw new InvalidDataException("Mismatched X2 object sequence.");
        for (int tile = 0; tile < tiles.Length; tile += 32)
        for (int y = 0; y < 16; y += 2)
            tiles[tile + y] = reader.ReadByte();
        int[] mask = [0, 1];
        for (int i = 0; i < sequence.Count; i++)
        {
            var cell = sequence[i];
            var layout = NativeObjectArt.ReadFrame(reader, tiles, mask);
            if (layout.Width != cell.BoundingBox.Width.Floor() || layout.Height != cell.BoundingBox.Height.Floor())
                throw new InvalidDataException("Mismatched X2 object dimensions.");
            cell.X2Pieces = layout.Pieces;
            cell.X2Owners = layout.Owners;
        }
    }

    private void PrepareX2ObjectLimits(int plane, bool worldOnly)
    {
        X2ObjectLimits = null;
        if (CurrentGame != OriginalGame.X2 || Editing || Camera.Width != 256 || Camera.Height != 224)
            return;

        var rows = x2Rows ??= new();
        rows.Reset();
        var queue = sprites[System.Math.Max(plane, 0)];
        // The painter visits frontmost objects last. The CX4 emits those first.
        for (int i = queue.Count - 1; i >= 0; i--)
        {
            var sprite = queue[i];
            if (!sprite.Alive || sprite.IsWorldGeometry || !sprite.Visible || sprite.ObjectPlane != plane ||
                sprite.MarkedToRemove && !sprite.RetainSubmittedImage || sprite.InvisibleOnNextFrame ||
                sprite == Player && !drawX || sprite.MultiAnimation)
                continue;
            if (worldOnly && (IsInterfaceEntity(sprite) || Stage.EntityLayer(sprite) != "actors" ||
                sprite == Player && !Demo.ShowPlayer)) continue;

            // The recoil spark submits its own pieces, but borrows the
            // player's animation for rendering. Its anchor never mirrors.
            if (sprite is Entities.Effects.X2RecoilSpark spark)
            {
                var point = WorldVectorToScreen(spark.PixelOrigin, false);
                rows.Submit(null, spark.SubmittedPieces, (int)point.X, (int)point.Y, false, false);
                continue;
            }
            if (sprite.CurrentAnimation is not { Visible: true, SubmittedCell: { } cell } animation)
                continue;
            ReadOnlySpan<X2ObjectPiece> pieces = cell.X2Pieces;
            if (pieces.IsEmpty && sprite is IX2ObjectLayout layout)
                pieces = layout.ObjectPieces;
            if (pieces.IsEmpty) continue;
            var anchor = WorldVectorToScreen(animation.DrawOrigin, false);
            bool mirror = animation.Mirrored || sprite.MirrorAnimationFromDirection && sprite.Direction != sprite.DefaultDirection;
            rows.Submit(animation, pieces, (int)anchor.X, (int)anchor.Y, mirror, animation.Flipped || sprite.UpsideDown);
        }
        if (rows.Evaluate()) X2ObjectLimits = rows;
    }
}

// Model the range pass and fetch pass separately. A transparent piece consumes
// the same time as a solid one. Only over-budget animations need split draws.
internal sealed class X2ObjectScanlines
{
    private readonly record struct Entry(Animation Animation, int Left, int Top, int Size,
        int LocalX, int LocalY, bool Mirror, bool Flip, int Part);
    internal readonly record struct Cut(Animation Animation, int X, int Y, int Width, int Part);
    private readonly Entry[] entries = new Entry[128 - 16]; // 16 HUD slots
    private readonly List<Cut> cuts = [];
    internal IReadOnlyList<Cut> Cuts => cuts;
    private int count;

    internal void Reset()
    {
        Array.Clear(entries, 0, count);
        count = 0;
        cuts.Clear();
    }

    internal void Submit(Animation animation, ReadOnlySpan<X2ObjectPiece> pieces, int x, int y, bool mirror, bool flip)
    {
        for (int i = 0; i < pieces.Length; i++)
        {
            var part = pieces[i];
            int top = y + (flip ? -part.Y - part.Size : part.Y);
            if (top is < -15 or > 223) continue;
            // CX4 stops at the last free OAM slot, even partway through
            // an assembly. Rejected pieces never enter either scanline pass.
            if (count == entries.Length)
            {
                for (int row = 0; row < part.Size; row++)
                    cuts.Add(new(animation, part.X, part.Y + row, part.Size, i));
                continue;
            }
            int left = x + (mirror ? -part.X - part.Size : part.X);
            left = ((left + 256) & 511) - 256;
            entries[count++] = new(animation, left, top, part.Size, part.X, part.Y, mirror, flip, i);
        }
    }

    internal bool Evaluate()
    {
        // At two columns per piece, 17 pieces cannot overflow either pass.
        if (count <= 17) return false;
        Span<byte> objects = stackalloc byte[224];
        Span<byte> columns = stackalloc byte[224];
        objects.Clear();
        columns.Clear();
        foreach (ref readonly var entry in entries.AsSpan(0, count))
        {
            if (entry.Left != -256 && entry.Left <= -entry.Size) continue;
            for (int y = System.Math.Max(0, entry.Top); y < System.Math.Min(224, entry.Top + entry.Size); y++)
                objects[y]++;
        }
        for (int i = count - 1; i >= 0; i--)
        {
            ref readonly var entry = ref entries[i];
            if (entry.Left != -256 && entry.Left <= -entry.Size) continue;
            for (int y = System.Math.Max(0, entry.Top); y < System.Math.Min(224, entry.Top + entry.Size); y++)
            {
                int end = objects[y]-- > 32 ? 0 : SnesTileRenderer.FetchEnd(entry.Left, entry.Size, ref columns[y]);
                if (end == entry.Size) continue;
                int row = y - entry.Top;
                cuts.Add(new(entry.Animation, entry.LocalX + (entry.Mirror ? 0 : end),
                    entry.LocalY + (entry.Flip ? entry.Size - 1 - row : row), entry.Size - end, entry.Part));
            }
        }
        return cuts.Count > 0;
    }

    internal bool DrawClipped(Animation animation, IRenderTarget target)
    {
        var box = animation.CurrentFrameBoundingBox;
        int left = box.Left.Floor(), top = box.Top.Floor();
        int width = box.Width.Floor(), height = box.Height.Floor();
        if ((uint)(width - 1) >= 256 || height <= 0) return false;
        var owners = animation.SubmittedCell.X2Owners;
        int first = height, last = -1;
        foreach (var cut in cuts)
            if (cut.Animation == animation && cut.Y >= top && cut.Y < top + height)
            {
                first = System.Math.Min(first, cut.Y - top);
                last = System.Math.Max(last, cut.Y - top);
            }
        if (last < 0) return false;
        if (first > 0) animation.RenderRegion(target, new Box(0, 0, width, first));
        Span<byte> removed = stackalloc byte[width];
        for (int y = first; y <= last; y++)
        {
            removed.Clear();
            foreach (var cut in cuts)
                if (cut.Animation == animation && cut.Y == top + y)
                {
                    int from = System.Math.Max(0, cut.X - left);
                    int to = System.Math.Min(width, cut.X + cut.Width - left);
                    for (int x = from; x < to; x++)
                        if (owners == null || owners[y * width + x] == cut.Part) removed[x] = 1;
                }
            for (int x = 0; x < width;)
            {
                while (x < width && removed[x] != 0) x++;
                int start = x;
                while (x < width && removed[x] == 0) x++;
                if (x > start) animation.RenderRegion(target, new Box(start, y, x - start, 1));
            }
        }
        if (last + 1 < height) animation.RenderRegion(target, new Box(0, last + 1, width, height - last - 1));
        return true;
    }
}
