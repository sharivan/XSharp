using System;
using System.IO;
using XSharp.Engine.Graphics;

namespace XSharp.Engine.Players;

/// <summary>X1 $0F uses nine existing OBJ cells. Four mirrored copies of one
/// quadrant share a center row and column in a native burst.</summary>
internal static class X1ChameleonStingPresentation
{
    // Sprites.X.Weapons.png. Each crop is unflipped and retains all transparent
    // OBJ margins. The sheet's assembled circles omit the one-pixel overlap.
    private static readonly (byte Tile, int Left, int Top, int Size)[] Crops =
    [
        (0x22, 397, 787, 16), (0x24, 431, 791, 16), (0x25, 439, 791, 8),
        (0x26, 451, 783, 16), (0x28, 485, 783, 16), (0x2A, 519, 791, 8),
        (0x2B, 538, 791, 8), (0x35, 439, 799, 8), (0x3A, 554, 791, 8)
    ];

    internal readonly record struct Part(int Crop, int X, int Y, int Size, bool Mirror, bool Flip);
    private static readonly Part[][] Left = Prepare(false);
    private static readonly Part[][] Right = Prepare(true);

    internal static ReadOnlySpan<Part> Frame(int image, bool right) => (right ? Right : Left)[image];

    private static Part[][] Prepare(bool right)
    {
        var objects = X1ChameleonStingData.Objects;
        var result = new Part[objects.Length][];
        for (int image = 0; image < objects.Length; image++)
        {
            var entries = objects[image];
            var parts = result[image] = new Part[entries.Length];
            for (int i = 0; i < entries.Length; i++)
            {
                var (x, y, tile, flags) = entries[i];
                int crop = Array.FindIndex(Crops, c => c.Tile == tile);
                int size = (flags & 0x20) == 0 ? 8 : 16;
                if (crop < 0 || Crops[crop].Size != size)
                    throw new InvalidDataException($"Unmapped Chameleon Sting OBJ ${tile:X2}.");
                // $80:D6BD mirrors the OBJ position and inverts horizontal flip.
                // Draw back to front because the first native OBJ wins overlaps.
                parts[entries.Length - 1 - i] = new(crop, right ? -x - size : x, y, size,
                    right ^ ((flags & 0x40) != 0), (flags & 0x80) != 0);
            }
        }
        return result;
    }

    internal static void Bind(SpriteSheet sheet)
    {
        foreach (var crop in Crops)
            sheet.AddFrame(crop.Left, crop.Top, crop.Size, crop.Size);
        var sequence = sheet.AddFrameSquence("Original");
        // Keep the animation cursor in native image order. RenderAnimation
        // submits all the pieces for that image, including the frontmost one.
        foreach (var parts in Left)
            sequence.Add(sheet.GetFrame(parts[^1].Crop));
    }
}
