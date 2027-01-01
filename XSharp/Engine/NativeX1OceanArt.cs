using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    /// <summary>Read the bounded pose group prepared from an X1 stage load set.
    /// Tiles and part records use the shared object compositor.</summary>
    internal static NativeObjectArt.Group ReadX1OceanGroup(Stream stream) => ReadObjectGroup(stream);

    internal static NativeObjectArt.Group ReadObjectGroup(Stream stream, int maxHeight = 64, int maxWidth = 96) =>
        ReadObjectGroup(stream, maxHeight, maxWidth, indexed: false);

    private static NativeObjectArt.Group ReadObjectGroup(Stream stream, int maxHeight, int maxWidth, bool indexed)
    {
        using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, true);
        int count = reader.ReadUInt16(), size = reader.ReadUInt16();
        if (count is < 1 or > 256 || size == 0 || size % 32 != 0)
            throw new InvalidDataException("Invalid object group header.");
        var tiles = reader.ReadBytes(size);
        var colors = NativeObjectArt.ReadColors(reader);
        var group = NativeObjectArt.ReadGroup(reader, "Original", count, tiles, colors, maxHeight, maxWidth);
        if (stream.ReadByte() != -1)
            throw new InvalidDataException("Unexpected data after object poses.");
        return indexed ? group with { Palette = colors } : group;
    }

    public static int[] ReadX1ObjectPalette(Stream source)
    {
        using var reader = new BinaryReader(source, System.Text.Encoding.UTF8, true);
        reader.ReadUInt16(); // pose count
        int bytes = reader.ReadUInt16();
        source.Seek(bytes, SeekOrigin.Current);
        return NativeObjectArt.ReadColors(reader);
    }

    /// <summary>Apply scattered OBJ transfers to a legacy atlas while preserving
    /// its sequence indices, crop positions, pivots and shared palette.</summary>
    public static void CopyX1ObjectPoses(Stream source, ITexture texture, ReadOnlySpan<Box> crops)
    {
        var frames = ReadX1OceanGroup(source).Frames;
        if (texture.Format != Format.A8R8G8B8 || frames.Length != crops.Length)
            throw new InvalidDataException("Incompatible X1 object atlas.");
        for (int i = 0; i < frames.Length; i++)
        {
            var box = crops[i];
            var frame = frames[i];
            if (box.Left < 0 || box.Top < 0 || box.Right > texture.Width || box.Bottom > texture.Height ||
                box.Width != frame.Width || box.Height != frame.Height ||
                box.Origin.X - box.Left != frame.X || box.Origin.Y - box.Top != frame.Y)
                throw new InvalidDataException($"Invalid X1 object crop for image {i}.");
        }

        var rect = texture.LockRectangle();
        try
        {
            for (int i = 0; i < frames.Length; i++)
            {
                var frame = frames[i];
                var address = rect.DataPointer + crops[i].Top.Floor() * rect.Pitch + 4 * crops[i].Left.Floor();
                for (int y = 0; y < frame.Height; y++)
                    Marshal.Copy(frame.Pixels, y * frame.Width, address + y * rect.Pitch, frame.Width);
            }
        }
        finally { texture.UnlockRectangle(); }
    }

    public void PrecacheX1OceanGroup(Assembly assembly, string key, int group) =>
        PrecacheX1ObjectGroup(assembly, key, $"X1Ocean.{group:X2}.bin");

    public void PrecacheX1ObjectGroup(Assembly assembly, string key, string path) =>
        PrecacheObjectGroup(assembly, key, path);

    public void PrecacheObjectGroup(Assembly assembly, string key, string path, int maxHeight = 64, int maxWidth = 96) =>
        PrecacheGroup(assembly, key, path, stream => ReadObjectGroup(stream, maxHeight, maxWidth));

    /// <summary>Keep the transfer's base row for indexed crops that switch palettes in play.</summary>
    public void PrecacheIndexedObjectGroup(Assembly assembly, string key, string path, int maxHeight = 64, int maxWidth = 96) =>
        PrecacheGroup(assembly, key, path, stream => ReadObjectGroup(stream, maxHeight, maxWidth, indexed: true));

    public void PrecacheTransferredObjectGroup(Assembly assembly, string key, string path, int count, int alternatePaletteAt) =>
        PrecacheGroup(assembly, key, path, stream => NativeObjectArt.ReadTransfers(stream, count, 256, alternatePaletteAt));

    private void PrecacheGroup(Assembly assembly, string key, string path, System.Func<Stream, NativeObjectArt.Group> read)
    {
        if (GetSpriteSheetByName(key) != null)
            return;
        RequireAssetPrecache(path);
        using var source = assembly.GetManifestResourceStream(path)
            ?? throw new InvalidDataException($"Missing object resource {path}.");
        var art = read(source);
        var sheet = CreateSpriteSheet(key, true, true);
        if (art.Palette != null) sheet.CurrentPalette = PrecacheObjectPalette(key, art.Palette);
        UploadObjectGroup(sheet, art);
    }
}
