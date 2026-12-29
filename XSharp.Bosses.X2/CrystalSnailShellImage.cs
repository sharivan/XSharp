using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Bosses.X2;

[Serializable]
internal readonly record struct CrystalSnailBand(int Angle, bool Plume);

[Serializable]
internal readonly record struct CrystalSnailShellImage(
    bool Rotated, CrystalSnailBand Top, CrystalSnailBand Middle, CrystalSnailBand Bottom)
{
    internal CrystalSnailShellImage With(int index, CrystalSnailBand next) => index switch
    {
        0 => this with { Rotated = true, Top = next },
        1 => this with { Rotated = true, Middle = next },
        2 => this with { Rotated = true, Bottom = next },
        _ => throw new ArgumentOutOfRangeException(nameof(index))
    };
}

/// <summary>One indexed 48×48 picture per shell pose in a loaded sheet.
/// The ordinary body, detached shell and rings use separate, immutable frames.</summary>
internal sealed class CrystalSnailShellPixels
{
    private const int Width = 48, Pivot = 24;
    private static readonly ConditionalWeakTable<SpriteSheet, CrystalSnailShellPixels> Sheets = new();
    private static readonly int[] Sine = BuildSine();
    private readonly byte[] source = new byte[2 * Width * Width];
    private readonly byte[] page = new byte[Width * Width];
    private readonly CrystalSnailShellImage[] shown = new CrystalSnailShellImage[2];
    private readonly ITexture[] textures;

    private CrystalSnailShellPixels(ITexture shell, ITexture plume, byte[] packed)
    {
        textures = [shell, plume];
        for (int i = 0; i < source.Length; i++)
            source[i] = PaletteIndex(packed, i);
    }

    // The CX4 coefficients are signed Q12, truncated toward zero.
    // Even zero rotation samples the source with cosine 4095, not 4096.
    private static int[] BuildSine()
    {
        var sine = new int[512];
        for (int i = 0; i < sine.Length; i++)
            sine[i] = System.Math.Clamp((int)(4096 * System.Math.Sin(i * System.Math.PI / 256)), -4095, 4095);
        return sine;
    }

    internal static byte PaletteIndex(byte[] packed, int pixel)
    {
        int index = packed[pixel >> 1] >> (4 * (pixel & 1)) & 15;
        // Both reds in $05:B640 have a single entry in the sheet.
        return (byte)(index switch { 6 => 4, > 6 => index - 1, _ => index });
    }

    internal static void Attach(SpriteSheet sheet, SpriteSheet.FrameSequence body, byte[] packed)
    {
        static bool Indexed(ITexture? texture) =>
            texture is { Format: Format.L8, Width: >= Width, Height: >= Width };
        Sheets.Remove(sheet);
        if (Indexed(body[50].Texture) && Indexed(body[51].Texture))
            Sheets.Add(sheet, new(body[50].Texture, body[51].Texture, packed));
    }

    internal static bool Available(SpriteSheet? sheet) => sheet != null && Sheets.TryGetValue(sheet, out _);

    internal static void Present(SpriteSheet sheet, int pose, CrystalSnailShellImage image)
    {
        if (pose is 50 or 51 && Sheets.TryGetValue(sheet, out var pixels))
            pixels.Draw(pose - 50, image);
    }

    private void Draw(int target, CrystalSnailShellImage image)
    {
        if (shown[target] == image) return;
        if (image.Rotated)
        {
            Sample(image.Top, 0);
            Sample(image.Middle, 16);
            Sample(image.Bottom, 32);
        }
        else
            Array.Copy(source, target * page.Length, page, 0, page.Length);

        // Each frame owns a cropped, indexed texture. Keep any backend
        // padding clear and use the actual row pitch on every upload.
        var texture = textures[target];
        var region = texture.LockRectangle();
        try
        {
            for (int y = 0; y < Width; y++)
                Marshal.Copy(page, y * Width, region.DataPointer + y * region.Pitch, Width);
        }
        finally { texture.UnlockRectangle(); }
        shown[target] = image;
    }

    private void Sample(CrystalSnailBand band, int start)
    {
        int sin = Sine[band.Angle & 511], cos = Sine[(band.Angle + 128) & 511];
        int pageStart = band.Plume ? page.Length : 0;
        for (int y = start; y < start + 16; y++)
        for (int x = 0; x < Width; x++)
        {
            int dx = x - Pivot, dy = y - Pivot;
            int u = Pivot + ((dx * cos - dy * sin) >> 12);
            int v = Pivot + ((dx * sin + dy * cos) >> 12);
            page[y * Width + x] = (uint)u < Width && (uint)v < Width
                ? source[pageStart + v * Width + u] : (byte)0;
        }
    }
}
