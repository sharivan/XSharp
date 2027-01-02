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

    // A 32x32 packed square rotates in four 8-line passes. The low three
    // bits record whether the angle advanced before each subsequent strip.
    public void PrecacheStripRotations(string path, string name, int firstAngle, int step, int count)
    {
        if (GetSpriteSheetByName(name) != null) return;
        using var reader = new BinaryReader(OpenAssetForPrecache(path));
        var colors = NativeObjectArt.ReadColors(reader);
        var pixels = reader.ReadBytes(512);
        if (pixels.Length != 512 || reader.BaseStream.ReadByte() != -1)
            throw new InvalidDataException($"Unexpected packed rotation bank in {path}.");
        var rotations = new byte[count][];
        for (int i = 0; i < count; i++)
            rotations[i] = RotateObject(pixels, firstAngle + step * i);
        var frames = new NativeObjectArt.Frame[8 * count];
        for (int i = 0; i < frames.Length; i++)
        {
            var indices = ComposeRotation(rotations, i);
            frames[i] = new(16, 16, 32, 32, Array.ConvertAll(indices, c => c == 0 ? 0 : colors[c]));
        }
        var sheet = CreateSpriteSheet(name, true, true);
        sheet.CurrentPalette = PrecacheObjectPalette(name, colors);
        UploadObjectGroup(sheet, new("Original", frames));
    }

    internal static byte[] ComposeRotation(byte[][] rotations, int frame)
    {
        int angle = frame >> 3;
        var result = new byte[1024];
        for (int row = 0; row < 4; row++)
        {
            if (row != 0 && (frame & (1 << (row - 1))) != 0 && angle < rotations.Length - 1)
                angle++;
            Array.Copy(rotations[angle], row * 256, result, row * 256, 256);
        }
        return result;
    }

    internal static byte[] RotateObject(byte[] packed, int angle)
    {
        double theta = angle * System.Math.PI / 256;
        var (sin, cos) = System.Math.SinCos(theta);
        var result = new byte[1024];
        for (int y = -16; y < 16; y++)
        for (int x = -16; x < 16; x++)
        {
            int u = (int)System.Math.Floor(16 + cos * x - sin * y);
            int v = (int)System.Math.Floor(16 + sin * x + cos * y);
            if ((uint)u >= 32 || (uint)v >= 32) continue;
            result[(y + 16) * 32 + x + 16] = (byte)(packed[v * 16 + u / 2] >> ((u & 1) * 4) & 15);
        }
        return result;
    }

    // Single-palette 4bpp background pages with a movable world anchor.
    // Trim transparent margins without shifting the original scroll origin.
    public void PrecacheBackgroundPages(string sheet, byte[] data, int firstTile, int tileCount,
        ushort[][] pages, int anchorX, int anchorY)
        => PrecacheBackgroundPages(sheet, data, firstTile, tileCount, pages, anchorX, anchorY, false);

    public void PrecacheBackgroundPages(string sheet, byte[] data, int firstTile, int tileCount,
        ushort[][] pages, int anchorX, int anchorY, bool indexed)
    {
        if (GetSpriteSheetByName(sheet) != null) return;
        using var reader = new BinaryReader(new MemoryStream(data, false));
        var colors = NativeObjectArt.ReadColors(reader);
        var tiles = reader.ReadBytes(checked(tileCount * 32));
        var frames = new NativeObjectArt.Frame[pages.Length];
        for (int i = 0; i < pages.Length; i++)
            frames[i] = NativeObjectArt.ReadBackgroundPage(pages[i], colors, tiles, firstTile, anchorX, anchorY);
        var target = CreateSpriteSheet(sheet, true, true);
        if (indexed) target.CurrentPalette = PrecacheObjectPalette(sheet, colors);
        UploadObjectGroup(target, new("Original", frames));
    }

    /// <summary>Read a standalone CGRAM row for an existing indexed sheet.</summary>
    public Graphics.Palette PrecacheObjectPalette(string name, string path)
        => PrecacheObjectPalette(name, path, null);

    private Stream OpenObjectAsset(string path, System.Reflection.Assembly fallback)
        => fallback == null || AssetExistsForPrecache(path)
            ? OpenAssetForPrecache(path)
            : fallback.GetManifestResourceStream(path);

    /// <summary>Use the actor's embedded row when the host has no mounted copy.</summary>
    public Graphics.Palette PrecacheObjectPalette(string name, string path, System.Reflection.Assembly fallback)
    {
        using var stream = OpenObjectAsset(path, fallback);
        if (stream == null) return null;
        using var reader = new BinaryReader(stream);
        var colors = NativeObjectArt.ReadColors(reader);
        if (reader.BaseStream.ReadByte() != -1)
            throw new InvalidDataException($"Unexpected OBJ palette size in {path}.");
        return PrecacheObjectPalette(name, colors);
    }

    private Graphics.Palette PrecacheObjectPalette(string name, int[] palette)
    {
        var colors = Array.ConvertAll(palette, color => XSharp.Graphics.Color.FromBgra(unchecked((uint)color)));
        colors[0] = new XSharp.Graphics.Color(colors[0].R, colors[0].G, colors[0].B, (byte)0);
        return PrecachePalette(name, colors, raiseExceptionIfNameAlreadyExists: false);
    }

    // Contiguous OBJ transfers followed by one shared assembly directory.
    // The caller owns the animation data following the last assembly.
    public byte[] PrecacheObjectBank(string path, string[] sheetNames, int tileCount, int poseCount, int scriptLength,
        int dynamicTileCount = 0, int maxHeight = 64)
        => PrecacheObjectBank(path, sheetNames, tileCount, poseCount, scriptLength, dynamicTileCount, maxHeight, 0);

    /// <summary>Keep the first sheets indexed when their palettes change during play.
    /// Other sheets (for example independent projectiles) keep their original RGB pixels.</summary>
    public byte[] PrecacheObjectBank(string path, string[] sheetNames, int tileCount, int poseCount, int scriptLength,
        int dynamicTileCount, int maxHeight, int indexedSheetCount)
        => PrecacheObjectBank(path, sheetNames, tileCount, poseCount, scriptLength,
            dynamicTileCount, maxHeight, indexedSheetCount, 96);

    /// <summary>Contiguous banks normally fit 96 pixels. A wider assembly
    /// must opt in without widening the bounds on any other bank.</summary>
    public byte[] PrecacheObjectBank(string path, string[] sheetNames, int tileCount, int poseCount, int scriptLength,
        int dynamicTileCount, int maxHeight, int indexedSheetCount, int maxWidth)
        => PrecacheObjectBank(path, sheetNames, tileCount, poseCount, scriptLength,
            dynamicTileCount, maxHeight, indexedSheetCount, maxWidth, null);

    /// <summary>Prefer a mounted bank. An actor library can supply its own optional
    /// copy without mounting unrelated resources or overriding a host package.</summary>
    public byte[] PrecacheObjectBank(string path, string[] sheetNames, int tileCount, int poseCount, int scriptLength,
        int dynamicTileCount, int maxHeight, int indexedSheetCount, int maxWidth, System.Reflection.Assembly fallback)
        => PrecacheObjectBank(path, sheetNames, tileCount, poseCount, scriptLength,
            dynamicTileCount, maxHeight, indexedSheetCount, maxWidth, fallback, false);

    /// <summary>Normalize a bank drawn for the opposite facing direction
    /// to its host's convention. The host still controls runtime flips.</summary>
    public byte[] PrecacheObjectBank(string path, string[] sheetNames, int tileCount, int poseCount, int scriptLength,
        int dynamicTileCount, int maxHeight, int indexedSheetCount, int maxWidth, System.Reflection.Assembly fallback,
        bool mirrorHorizontally)
    {
        if ((uint)indexedSheetCount > sheetNames.Length)
            throw new ArgumentOutOfRangeException(nameof(indexedSheetCount));
        using var stream = OpenObjectAsset(path, fallback);
        if (stream == null) return [];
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
            var group = dynamicTileCount == 0
                ? NativeObjectArt.ReadGroup(poses, "Original", poseCount, tiles, palettes[i], maxHeight, maxWidth)
                : ReadDynamicGroup(poses, poseCount, dynamicTileCount, tiles, palettes[i]);
            if (directory.Length - directory.Position != scriptLength)
                throw new InvalidDataException($"Unexpected animation bank size in {path}.");
            if (GetSpriteSheetByName(sheetNames[i]) != null) continue;
            // The X3 equipment page consumes unmirrored pose 0 of group $4A.
            if (sheetNames[i] == XSharp.Engine.Entities.Player.X3ZeroBodySheet)
            {
                var pose = group.Frames[0];
                zeroMenuPose = pose with { Pixels = (int[])pose.Pixels.Clone() };
            }
            var sheet = CreateSpriteSheet(sheetNames[i], true, true);
            if (i < indexedSheetCount)
                sheet.CurrentPalette = PrecacheObjectPalette(sheetNames[i], palettes[i]);
            if (mirrorHorizontally)
            {
                for (int pose = 0; pose < group.Frames.Length; pose++)
                {
                    var frame = group.Frames[pose];
                    for (int y = 0; y < frame.Height; y++)
                        Array.Reverse(frame.Pixels, y * frame.Width, frame.Width);
                    if (frame.Owners != null)
                        for (int y = 0; y < frame.Height; y++)
                            Array.Reverse(frame.Owners, y * frame.Width, frame.Width);
                    if (frame.Pieces != null)
                        for (int j = 0; j < frame.Pieces.Length; j++)
                            frame.Pieces[j] = frame.Pieces[j].Mirror();
                    group.Frames[pose] = frame with { X = frame.Width - frame.X };
                }
            }
            UploadObjectGroup(sheet, group);
        }
        return poses.ReadBytes(scriptLength);
    }

    /// <summary>SNES OBJ selection precedes comparison to the background.
    /// A low-priority cutout that wins the OAM test still hides the object
    /// under it, even where an opaque BG pixel wins the final comparison.
    /// Bake each relative mask once. The independent cutout keeps its own pass.</summary>
    public void PrecacheObjectMasks(string path, string coverName, int coverTiles, int poseCount,
        string bodyName, string sequence, int bodyTiles)
    {
        using var reader = new BinaryReader(OpenAssetForPrecache(path));
        var colors = NativeObjectArt.ReadColors(reader);
        var masks = NativeObjectArt.ReadGroup(reader, "Original", poseCount,
            reader.ReadBytes(coverTiles * 32), colors);
        var body = NativeObjectArt.ReadFrame(reader, reader.ReadBytes(bodyTiles * 32), colors);
        if (GetSpriteSheetByName(coverName) == null)
        {
            var cover = CreateSpriteSheet(coverName, true, true);
            cover.CurrentPalette = PrecacheObjectPalette(coverName, colors);
            UploadObjectGroup(cover, masks);
        }
        var sheet = GetSpriteSheetByName(bodyName);
        if (sheet == null || sheet.ContainsFrameSequence(sequence)) return;
        var frames = new NativeObjectArt.Frame[poseCount];
        for (int i = 0; i < poseCount; i++)
            frames[i] = NativeObjectArt.ExcludeMask(body, masks.Frames[i]);
        UploadObjectGroup(sheet, new(sequence, frames));
    }

    // Each pose has a private list of direct VRAM transfers followed by the
    // normal OBJ assembly. Reject references to uninitialized tiles.
    private static NativeObjectArt.Group ReadDynamicGroup(BinaryReader reader, int count, int dynamicTiles,
        byte[] fixedTiles, int[] colors)
    {
        var page = new byte[dynamicTiles * 32 + fixedTiles.Length];
        fixedTiles.CopyTo(page, dynamicTiles * 32);
        var ready = new bool[page.Length / 32];
        Array.Fill(ready, true, dynamicTiles, fixedTiles.Length / 32);
        var frames = new NativeObjectArt.Frame[count];
        for (int i = 0; i < count; i++)
        {
            Array.Clear(ready, 0, dynamicTiles);
            int length;
            while ((length = reader.ReadByte()) != 0)
            {
                int first = reader.ReadByte();
                if (first + length > dynamicTiles) throw new InvalidDataException("Invalid OBJ transfer.");
                reader.BaseStream.ReadExactly(page.AsSpan(first * 32, length * 32));
                Array.Fill(ready, true, first, length);
            }
            frames[i] = NativeObjectArt.ReadFrame(reader, page, colors, 192, 192, ready);
        }
        return new("Original", frames);
    }
}
