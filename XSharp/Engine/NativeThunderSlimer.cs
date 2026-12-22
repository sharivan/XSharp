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

    internal static (NativeObjectArt.Group Body, NativeObjectArt.Group Goo, byte[] Scripts) ReadSlimer(Stream stream)
    {
        using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, true);
        var colors = NativeObjectArt.ReadColors(reader);
        var tiles = reader.ReadBytes(150 * 32);
        NativeObjectArt.Group Read(int count)
        {
            var frames = new NativeObjectArt.Frame[count];
            for (int i = 0; i < count; i++)
                frames[i] = NativeObjectArt.ReadFrame(reader, tiles, colors, 128, 160);
            return new("Original", frames);
        }
        var body = Read(32);
        var goo = Read(24);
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
        var art = ReadSlimer(stream);
        slimerScripts = art.Scripts;
        UploadObjectGroup(CreateSpriteSheet(SlimerSheet, true, true), art.Body);
        UploadObjectGroup(CreateSpriteSheet(SlimerGooSheet, true, true), art.Goo);
    }
}
