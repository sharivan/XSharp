using System;
using System.IO;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // A single 32-column Mode 1 BG3 page. Keep the supplied palette indices,
    // flips and tile order when presenting only the visible rows.
    public void PrecacheBackgroundStrip(string path, string sheet, int tileCount, int rows)
    {
        if (GetSpriteSheetByName(sheet) != null) return;
        if (rows is < 1 or > 32) throw new ArgumentOutOfRangeException(nameof(rows));
        using var stream = OpenAssetForPrecache(path);
        using var reader = new BinaryReader(stream);
        var palette = NativeObjectArt.ReadColors(reader);
        var tiles = reader.ReadBytes(checked(tileCount * 16));
        var pixels = new int[256 * 8 * rows];
        for (int cell = 0; cell < 32 * rows; cell++)
        {
            int word = reader.ReadUInt16();
            int tile = word & 1023;
            int colors = (word >> 10 & 7) * 4;
            if (tile >= tileCount || colors >= palette.Length)
                throw new InvalidDataException($"Invalid background strip in {path}.");
            for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
            {
                int row = tile * 16 + 2 * ((word & 0x8000) == 0 ? y : 7 - y);
                int shift = (word & 0x4000) == 0 ? 7 - x : x;
                int index = (tiles[row] >> shift & 1) | (tiles[row + 1] >> shift & 1) << 1;
                if (index != 0) pixels[(cell / 32 * 8 + y) * 256 + cell % 32 * 8 + x] = palette[colors + index];
            }
        }
        UploadObjectGroup(CreateSpriteSheet(sheet, true, true),
            new("Original", [new(0, 0, 256, 8 * rows, pixels)]));
    }

    // Contiguous OBJ transfers followed by one shared assembly directory.
    // The caller owns the animation data following the last assembly.
    public byte[] PrecacheObjectBank(string path, string[] sheetNames, int tileCount, int poseCount, int scriptLength)
    {
        using var stream = OpenAssetForPrecache(path);
        using var reader = new BinaryReader(stream);
        var palettes = new int[sheetNames.Length][];
        for (int i = 0; i < palettes.Length; i++)
            palettes[i] = NativeObjectArt.ReadColors(reader);
        var tiles = reader.ReadBytes(checked(tileCount * 32));
        using var directory = new MemoryStream();
        stream.CopyTo(directory);
        using var poses = new BinaryReader(directory);
        for (int i = 0; i < palettes.Length; i++)
        {
            directory.Position = 0;
            var group = NativeObjectArt.ReadGroup(poses, "Original", poseCount, tiles, palettes[i]);
            if (directory.Length - directory.Position != scriptLength)
                throw new InvalidDataException($"Unexpected animation bank size in {path}.");
            if (GetSpriteSheetByName(sheetNames[i]) == null)
                UploadObjectGroup(CreateSpriteSheet(sheetNames[i], true, true), group);
        }
        return poses.ReadBytes(scriptLength);
    }
}
