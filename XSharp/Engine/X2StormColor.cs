using System;
using System.IO;
using XSharp.Engine.Content;

namespace XSharp.Engine;

/// <summary>The weather owner latches the two BG3 scroll registers, the
/// palette ramp and the last transfer. Page zero is the arrival image.</summary>
public readonly record struct X2StormFrame(byte X, byte Y, byte Palette, bool Leaving, byte Page);

public interface IX2StormDisplay
{
    X2StormFrame? StormFrame { get; }
}

public interface IX2StormTransfer
{
    /// <summary>Zero before the first request, then pages one through four.</summary>
    byte SubmittedPage { get; }
}

public interface IX2StormLight
{
    byte? FixedLight { get; }
}

/// <summary>Mode 1 BG3. The $68 map at VRAM word $0C00 consists of
/// a repeated 4 by 4 block, verified when the local bank is prepared.</summary>
internal sealed class X2StormRain
{
    private const int Side = 32;
    private readonly byte[] indices = new byte[5 * Side * Side];
    private readonly int[] secondary = new int[256 * 224];

    internal X2StormRain(ReadOnlySpan<byte> bank)
    {
        if (bank.Length != 896) throw new InvalidDataException("Invalid X2 rain tile bank.");
        for (int page = 0; page < 5; page++)
        {
            int start = page == 0 ? 0 : 256 + 128 * (page - 1);
            for (int y = 0; y < Side; y++)
                for (int x = 0; x < Side; x++)
                {
                    int tile = 4 * (y >> 3) + (x >> 3);
                    int at = start + 16 * tile + 2 * (y & 7);
                    int bit = 7 - (x & 7);
                    indices[Side * (Side * page + y) + x] =
                        (byte)((bank[at] >> bit & 1) | (bank[at + 1] >> bit & 1) << 1);
                }
        }
    }

    internal static void Colors(Span<int> colors, byte level, bool leaving)
    {
        // $07:FDCD publishes the previous ramp values in CGRAM 13..15.
        // The three RGB triplets saturate and fade independently.
        int Channel(int peak)
        {
            int value = leaving ? System.Math.Max(0, peak + level - 15) :
                System.Math.Min(peak, level);
            return (value << 3) | (value >> 2);
        }
        int Color(int r, int g, int b) =>
            unchecked((int)0xFF000000) | Channel(r) << 16 | Channel(g) << 8 | Channel(b);
        colors[0] = 0;
        colors[1] = Color(14, 12, 15);
        colors[2] = Color(12, 10, 13);
        colors[3] = Color(11, 9, 12);
    }

    internal ReadOnlyMemory<int> Build(X2StormFrame frame)
    {
        if (frame.Page > 4 || frame.Palette > 15)
            throw new ArgumentOutOfRangeException(nameof(frame));
        Span<int> palette = stackalloc int[4];
        Colors(palette, frame.Palette, frame.Leaving);
        for (int y = 0; y < Side; y++)
        {
            // Screen row zero is visible scanline one. Index zero selects
            // the fixed color, while opaque black contributes zero.
            int line = Side * (Side * frame.Page + ((y + 1 + frame.Y) & 31));
            var row = secondary.AsSpan(256 * y, 256);
            for (int x = 0; x < Side; x++)
                row[x] = palette[indices[line + ((x + frame.X) & 31)]];
            for (int width = Side; width < 256; width *= 2)
                row[..width].CopyTo(row[width..]);
        }
        for (int y = Side; y < 224; y += Side)
            secondary.AsSpan(0, 256 * Side).CopyTo(secondary.AsSpan(y * 256));
        return secondary;
    }
}

public abstract partial class BaseEngine
{
    private X2StormRain stormRain;
    private X2SpongeSky spongeSky;
    private X2SkyFrame? sunlight;

    internal void PrepareStormRain()
    {
        if (spongeSky == null && typeof(BaseEngine).Assembly.GetManifestResourceStream("X2.SpongeWeather.bin") is { } data)
        {
            using (data) spongeSky = new X2SpongeSky(data);
        }
        const string path = "Objects/X2/StormRain.bin";
        if (stormRain != null || !AssetExistsForPrecache(path)) return;
        using var stream = OpenAssetForPrecache(path);
        Span<byte> bank = stackalloc byte[896];
        stream.ReadExactly(bank);
        if (stream.ReadByte() != -1) throw new InvalidDataException("Unexpected X2 rain tile data.");
        stormRain = new X2StormRain(bank);
    }

    private bool ConfigureX2StormColor()
    {
        if (CurrentGame != OriginalGame.X2 || CurrentStage != 2 ||
            CurrentLevelPackage is { NativeControllersEnabled: false }) return false;
        X2StormFrame? display = null;
        int priority = int.MinValue;
        byte light = 0;
        foreach (var entity in Entities)
        {
            if (!entity.Alive || entity.MarkedToRemove || IsInterfaceEntity(entity)) continue;
            if (spongeSky != null && entity is IX2SkyDisplay { SkyFrame: { } sky })
            {
                if (sky.Fog)
                {
                    snesColor.Configure(0x13, 0, 0, 0, 0, 0, 0, 2, 0x13, 0, 0, 0, snesWindowOne, snesWindowTwo);
                    snesColor.SetSubscreen(spongeSky.BuildFog(sky));
                }
                else
                {
                    sunlight = sky;
                    byte k = (byte)(12 - sky.Level);
                    snesColor.Configure(0x13, 0, 0, 0, 0, 0, 0, 0, 0x13, k, k, (byte)(k / 2), snesWindowOne, snesWindowTwo);
                }
                return true;
            }
            if (entity is IX2StormDisplay { StormFrame: { } frame })
                display = frame;
            if (entity is IX2StormLight { FixedLight: byte value } && entity.ControllerPriority >= priority)
            {
                priority = entity.ControllerPriority;
                light = value;
            }
        }
        if (!display.HasValue || stormRain == null) return false;
        // $07:FA81 selects BG3 on the secondary screen. Only BG1,
        // BG2 and OBJ palettes 4..7 take part in this addition.
        snesColor.Configure(0x1B, 0, 0, 0, 0, 0, 0, 2, 0x13,
            light, light, light, snesWindowOne, snesWindowTwo);
        snesColor.SetSubscreen(stormRain.Build(display.Value));
        return true;
    }
}
