using System.IO;
using System.Reflection;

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
