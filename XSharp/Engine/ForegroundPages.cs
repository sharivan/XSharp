using System;
using System.IO;
using System.Reflection;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

/// <summary>Extra BG1 tiles, split at the same priority boundary as the stage map.</summary>
public interface IForegroundPageSource
{
    bool TryGetForegroundPage(int layer, out SpriteSheet.Frame frame, out Vector origin);
}

public abstract partial class BaseEngine
{
    private void DrawForegroundPages(int layer)
    {
        World.RenderForeground(layer);
        if (Editing) return;
        foreach (var actor in aliveEntities)
            if (actor is IForegroundPageSource source && actor is Sprite { Alive: true, MarkedToRemove: false } sprite &&
                !IsInterfaceEntity(sprite) && source.TryGetForegroundPage(layer, out var frame, out var origin))
                sprite.CurrentAnimation?.Render(this, frame, origin, sprite.DefaultDirection);
    }

    internal static NativeObjectArt.Group ReadCarryArmHull(Stream stream)
    {
        using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, true);
        int[] colors = new int[128];
        foreach (int row in new[] { 0, 3, 7 })
            NativeObjectArt.ReadColors(reader).CopyTo(colors, 16 * row);
        int count = reader.ReadUInt16();
        if (count is < 1 or > 1024)
            throw new InvalidDataException("Invalid BG1 tile count.");
        byte[] tiles = reader.ReadBytes(count * 32);
        ushort[][] pages = [new ushort[1024], new ushort[1024]];
        for (int cell = 0; cell < 12 * 32; cell++)
        {
            ushort word = reader.ReadUInt16();
            if ((word & 1023) >= count || (word >> 10 & 7) is not (0 or 3 or 7))
                throw new InvalidDataException("Invalid BG1 cell.");
            if ((word & 1023) != 0)
                pages[word >> 13 & 1][cell] = word;
        }
        if (stream.ReadByte() != -1)
            throw new InvalidDataException("Unexpected data after BG1 rows.");
        return new("Original", Array.ConvertAll(pages, page =>
            NativeObjectArt.ReadBackgroundPage(page, colors, tiles, 0, 0, 0)));
    }

    public void PrecacheCarryArmHull(Assembly assembly, string key, string path)
    {
        if (GetSpriteSheetByName(key) != null) return;
        RequireAssetPrecache(path);
        using var stream = assembly.GetManifestResourceStream(path)
            ?? throw new InvalidDataException($"Missing background resource {path}.");
        var group = ReadCarryArmHull(stream);
        UploadObjectGroup(CreateSpriteSheet(key, true, true), group);
    }
}
