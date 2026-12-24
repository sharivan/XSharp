using System;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Graphics;

/// <summary>Precached assembly rectangles for X1 actors that cross a viewport edge.</summary>
public sealed class X1SpritePieces
{
    // The original OBJ anchor includes transparent margins omitted from some atlases.
    internal readonly record struct Part(SpriteSheet.Frame Frame, int X, int Y, int Size);
    internal readonly Part[] Parts;

    internal X1SpritePieces(Part[] parts) => Parts = parts;

    // $80:D76A rejects a whole OBJ based on its transformed top left.
    internal static bool Submitted(int x, int y, int width, int height) =>
        x >= -16 && x < width - 1 && y >= -15 && y < height;

    internal static (int X, int Y) Offset(Part part, bool mirror, bool flip) =>
        (mirror ? -part.X - part.Size : part.X, flip ? -part.Y - part.Size : part.Y);

    // Wholly offscreen pieces draw nothing in either path. Only a piece
    // starting on the last column can change an otherwise visible pixel.
    internal bool NeedsSplit(int originX, int width, bool mirror)
    {
        foreach (var part in Parts)
            if (originX + Offset(part, mirror, false).X == width - 1)
                return true;
        return false;
    }

    public readonly record struct Region(int X, int Y, int Size, Box Crop);

    // Flattened atlases may split one OBJ into several nonoverlapping regions.
    // The crop can come from a different atlas cell if a front layer hides it.
    // Its destination must still be inside the original OBJ.
    public static void PrepareLayers(SpriteSheet sheet, SpriteSheet.Frame pose, ReadOnlySpan<Region> layers)
    {
        if (layers.Length is 0 or > 128)
            throw new ArgumentException("Expected 1..128 X1 regions.", nameof(layers));
        foreach (var (x, y, size, crop) in layers)
            if (size is not (8 or 16) || crop.Width <= 0 || crop.Height <= 0 ||
                crop.Mins.X < x || crop.Mins.Y < y || crop.Maxs.X > x + size || crop.Maxs.Y > y + size)
                throw new ArgumentException("X1 crop outside its OBJ.", nameof(layers));

        var parts = new Part[layers.Length];
        for (int i = 0; i < parts.Length; ++i)
        {
            var (x, y, size, crop) = layers[i];
            var part = sheet.AddFrame(crop, pose.Hitbox);
            part.SourceBox = crop;
            parts[i] = new Part(part, x, y, size);
        }
        pose.X1Pieces = new X1SpritePieces(parts);
    }

    public static void Prepare(SpriteSheet sheet, SpriteSheet.Frame pose, int[] geometry, bool trimmed = false)
    {
        if (geometry.Length is 0 or > 384 || geometry.Length % 3 != 0)
            throw new ArgumentException("Expected 1..128 X1 pieces.", nameof(geometry));
        var parts = new Part[geometry.Length / 3];
        var source = pose.SourceBox;
        for (int i = 0; i < parts.Length; i++)
        {
            int x = geometry[i * 3], y = geometry[i * 3 + 1], size = geometry[i * 3 + 2];
            if (size is not (8 or 16) || x >= source.Maxs.X || y >= source.Maxs.Y ||
                x <= source.Mins.X - size || y <= source.Mins.Y - size ||
                !trimmed && (x < source.Mins.X || y < source.Mins.Y ||
                             x > source.Maxs.X - size || y > source.Maxs.Y - size))
                throw new ArgumentException("X1 piece outside its assembly frame.", nameof(geometry));
            var crop = new Box(source.Origin,
                (System.Math.Max(x, source.Mins.X.Floor()), System.Math.Max(y, source.Mins.Y.Floor())),
                (System.Math.Min(x + size, source.Maxs.X.Floor()), System.Math.Min(y + size, source.Maxs.Y.Floor())));
            var part = sheet.AddFrame(crop, pose.Hitbox);
            part.SourceBox = crop;
            parts[i] = new Part(part, x, y, size);
        }
        pose.X1Pieces = new X1SpritePieces(parts);
    }
}
