using System.IO;
using System.Reflection;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    /// <summary>Read the bounded pose group prepared from an X1 stage load set.
    /// Tiles and part records use the shared object compositor.</summary>
    internal static NativeObjectArt.Group ReadX1OceanGroup(Stream stream)
    {
        using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, true);
        int count = reader.ReadUInt16(), size = reader.ReadUInt16();
        if (count is < 1 or > 256 || size == 0 || size % 32 != 0)
            throw new InvalidDataException("Invalid X1 ocean group header.");
        var group = NativeObjectArt.ReadGroup(reader, "Original", count, reader.ReadBytes(size));
        if (stream.ReadByte() != -1)
            throw new InvalidDataException("Unexpected data after X1 ocean poses.");
        return group;
    }

    public void PrecacheX1OceanGroup(Assembly assembly, string key, int group)
    {
        if (GetSpriteSheetByName(key) != null)
            return;
        string path = $"X1Ocean.{group:X2}.bin";
        RequireAssetPrecache(path);
        using var source = assembly.GetManifestResourceStream(path)
            ?? throw new InvalidDataException($"Missing X1 ocean poses {group:X2}.");
        var art = ReadX1OceanGroup(source);
        UploadObjectGroup(CreateSpriteSheet(key, true, true), art);
    }
}
