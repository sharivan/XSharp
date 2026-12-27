using System;
using System.Buffers.Binary;
using System.IO;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal const string SlimerSheet = "X1.ThunderSlimer";
    internal const string SlimerGooSheet = SlimerSheet + ".Goo";
    internal const int SlimerAnimations = 0xAFCB8C, GooAnimations = 0xAFCEE8;
    private byte[] slimerScripts;

    internal static (NativeObjectArt.Group Body, NativeObjectArt.Group Goo, byte[] Scripts) ReadSlimer(
        Stream stream, Stream projectilePalette)
    {
        using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, true);
        using var second = new BinaryReader(projectilePalette, System.Text.Encoding.UTF8, true);
        var colors = NativeObjectArt.ReadColors(reader);
        var projectileColors = NativeObjectArt.ReadColors(second);
        if (projectilePalette.ReadByte() != -1)
            throw new InvalidDataException("Unexpected data after the Thunder Slimer projectile palette.");
        var tiles = reader.ReadBytes(150 * 32);
        NativeObjectArt.Group Read(int count, int firstProjectile)
        {
            var frames = new NativeObjectArt.Frame[count];
            for (int i = 0; i < count; i++)
                frames[i] = NativeObjectArt.ReadFrame(reader, tiles, i < firstProjectile ? colors : projectileColors, 128, 160);
            return new("Original", frames);
        }
        // $82:F965 sets bit 1 of $7F:835C. $82:F96F masks it on the
        // body alone. $61 selectors 2 and 5 use frames 17..31. Group
        // $65 shares the projectile row, including $82:EDB9 sparks.
        var body = Read(32, 17);
        var goo = Read(24, 0);
        var scripts = new byte[0xCF96 - 0xCB8C];
        stream.ReadExactly(scripts.AsSpan(0, 0xCCB8 - 0xCB8C));
        stream.ReadExactly(scripts.AsSpan(GooAnimations - SlimerAnimations));
        return (body, goo, scripts);
    }

    internal int ReadSlimerAnimation(int address, bool single)
    {
        var source = slimerScripts.AsSpan(address - SlimerAnimations);
        return single ? source[0] : BinaryPrimitives.ReadUInt16LittleEndian(source);
    }

    internal void PrecacheSlimer()
    {
        if (GetSpriteSheetByName(SlimerSheet) != null) return;
        using var stream = OpenAssetForPrecache("Objects/X1/ThunderSlimer.bin");
        using var palette = OpenAssetForPrecache("Objects/X1/ThunderSlimerPalette.bin");
        var art = ReadSlimer(stream, palette);
        slimerScripts = art.Scripts;
        UploadObjectGroup(CreateSpriteSheet(SlimerSheet, true, true), art.Body);
        UploadObjectGroup(CreateSpriteSheet(SlimerGooSheet, true, true), art.Goo);
    }
}
