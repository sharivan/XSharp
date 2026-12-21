using System;
using System.Buffers.Binary;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;

namespace XSharp.Engine;

// Selector order at $3F:D589, shared by groups 1E, 22, 3B and 3C.
internal enum RidePose
{
    Idle, Walk, Punch, Jump, Land, AirPunch, Dash, DashEnd, DashPunch, Board, Open,
    Drill, DrillDash, DrillRelease, DrillRecovery, Swim, Shoot, AirShot, DashShot, Fall = 0x1A
}

internal sealed class RideArmorArt
{
    internal sealed record Frame(int X, int Y, int Width, int Height, int[] Pixels);
    internal sealed record Group(string Name, Frame[] Frames);
    internal sealed record SelectorRow(int Y, int Icon, int[] Cursor);
    internal Group Selector { get; }
    internal SelectorRow[] Rows { get; }
    internal Group Deck { get; }
    internal Group[] Vehicles { get; }
    internal Group[] Drill { get; }
    internal Group[] Shots { get; }
    internal byte[] Scripts { get; }

    internal RideArmorArt(Stream source)
    {
        using var reader = new BinaryReader(source, System.Text.Encoding.UTF8, true);
        if (reader.ReadUInt32() != 0x41523358 || reader.ReadByte() != 3)
            throw new InvalidDataException("Unknown Ride Armor format.");

        Deck = ReadGroup(reader, "Original", 1, ReadTiles());
        byte[] chassis = ReadTiles();
        Vehicles = new Group[4];
        Drill = new Group[2];
        Shots = new Group[2];
        string[] names = ["Chimera", "Kangaroo", "Hawk", "Frog"];
        for (int model = 0; model < names.Length; model++)
        {
            byte[] tiles = [.. chassis, .. ReadTiles()];
            var palette = ReadColors(reader);
            Vehicles[model] = ReadGroup(reader, names[model], 54, tiles, palette);
            if (model == 1)
            {
                Drill[0] = ReadGroup(reader, "Head", 4, tiles, palette);
                Drill[1] = ReadGroup(reader, "Shaft", 6, tiles, palette);
            }
            else if (model >= 2)
                Shots[model - 2] = ReadGroup(reader, names[model], model == 2 ? 3 : 16, tiles, palette);
        }
        Scripts = new byte[0x3FD722 - 0x3FD589];
        source.ReadExactly(Scripts);

        Selector = ReadGroup(reader, "StationSelector", 20, ReadTiles());
        Span<byte> table = stackalloc byte[22];
        source.ReadExactly(table);
        Span<byte> scripts = stackalloc byte[0x3F9816 - 0x3F9784];
        source.ReadExactly(scripts);
        Rows = new SelectorRow[4];
        for (int row = 0; row < Rows.Length; row++)
        {
            if (table[14 + row] != 1 << row)
                throw new InvalidDataException("Unexpected Ride Armor inventory mask.");
            int[] cursor = new int[16];
            for (int tick = 0; tick < cursor.Length; tick++)
                cursor[tick] = Image(scripts, table[18 + row], tick);
            Rows[row] = new(BinaryPrimitives.ReadInt16LittleEndian(table[(row * 2)..]),
                Image(scripts, table[10 + row], 0), cursor);
        }

        byte[] ReadTiles()
        {
            byte[] tiles = new byte[reader.ReadUInt16()];
            source.ReadExactly(tiles);
            return tiles;
        }
    }

    internal static Group[] ReadWeaponEffects(Stream source)
    {
        using var reader = new BinaryReader(source, System.Text.Encoding.UTF8, true);
        if (reader.ReadUInt32() != 0x58463358 || reader.ReadByte() != 1)
            throw new InvalidDataException("Unknown X3 weapon effect format.");
        // GFX $0A starts at OBJ tile $80. Keep the absolute tile indices.
        byte[] tiles = new byte[256 * 32];
        source.ReadExactly(tiles.AsSpan(128 * 32));
        var colors = ReadColors(reader);
        var impact = ReadGroup(reader, "Impact", 3, tiles, colors);
        var vapor = ReadGroup(reader, "HawkVapor", 6, tiles, colors);
        byte[] bubbles = new byte[32 * 32];
        source.ReadExactly(bubbles.AsSpan(9 * 32, 32));
        source.ReadExactly(bubbles.AsSpan(25 * 32, 32));
        return [impact, vapor, ReadGroup(reader, "Original", 6, bubbles, colors)];
    }

    private static int[] ReadColors(BinaryReader reader)
    {
        var colors = new int[16];
        for (int i = 0; i < colors.Length; i++)
        {
            int c = reader.ReadUInt16();
            colors[i] = unchecked((int)0xFF000000) | (c & 31) << 19 | (c >> 5 & 31) << 11 | (c >> 10 & 31) << 3;
        }
        return colors;
    }

    private static Group ReadGroup(BinaryReader reader, string name, int count, byte[] tiles, int[] colors = null)
    {
        colors ??= ReadColors(reader);
        var frames = new Frame[count];
        for (int i = 0; i < count; i++)
            frames[i] = ReadFrame(reader, tiles, colors);
        return new(name, frames);
    }

    private static Frame ReadFrame(BinaryReader reader, byte[] tiles, int[] colors)
    {
        int count = reader.ReadByte();
        if (count is 0 or > 128)
            throw new InvalidDataException("Invalid Ride Armor assembly.");
        Span<(int Flags, int X, int Y, int Tile, int Size)> parts = stackalloc (int, int, int, int, int)[count];
        int left = 128, top = 128, right = -128, bottom = -128;
        for (int i = 0; i < count; i++)
        {
            int flags = reader.ReadByte(), x = reader.ReadSByte(), y = reader.ReadSByte();
            int size = (flags & 32) == 0 ? 8 : 16;
            parts[i] = (flags, x, y, reader.ReadByte(), size);
            left = System.Math.Min(left, x);
            top = System.Math.Min(top, y);
            right = System.Math.Max(right, x + size);
            bottom = System.Math.Max(bottom, y + size);
        }

        int width = right - left, height = bottom - top;
        if (width > 96 || height > 64)
            throw new InvalidDataException("Invalid Ride Armor frame bounds.");
        int[] pixels = new int[width * height];
        // Lower OBJ numbers win. Color zero lets the previous part show through.
        for (int i = count - 1; i >= 0; i--)
        {
            var part = parts[i];
            for (int y = 0; y < part.Size; y++)
            for (int x = 0; x < part.Size; x++)
            {
                int sx = (part.Flags & 64) == 0 ? x : part.Size - 1 - x;
                int sy = (part.Flags & 128) == 0 ? y : part.Size - 1 - y;
                int tile = part.Tile + sx / 8 + sy / 8 * 16;
                int row = 32 * tile + (sy & 7) * 2, shift = 7 - (sx & 7);
                int index = (tiles[row] >> shift & 1) | (tiles[row + 1] >> shift & 1) << 1 |
                    (tiles[row + 16] >> shift & 1) << 2 | (tiles[row + 17] >> shift & 1) << 3;
                if (index != 0)
                    pixels[(part.Y - top + y) * width + part.X - left + x] = colors[index];
            }
        }
        return new(-left, -top, width, height, pixels);
    }

    internal static int Image(ReadOnlySpan<byte> scripts, RidePose selector, int age) =>
        Image(scripts, (int)selector, age);

    private static int Image(ReadOnlySpan<byte> scripts, int selector, int age)
    {
        int start = BinaryPrimitives.ReadUInt16LittleEndian(scripts.Slice(2 * selector));
        int offset = start, elapsed = 0;
        while (true)
        {
            int duration = scripts[offset];
            if (duration == 0) throw new InvalidDataException("Zero duration Ride Armor pose.");
            elapsed += duration;
            if (age < elapsed) return scripts[offset + 2];
            offset += 3;
            if ((scripts[offset - 2] & 0x80) == 0) continue;
            int loop = offset + (sbyte)scripts[offset];
            if (loop < start || loop >= offset || (offset - loop) % 3 != 0)
                throw new InvalidDataException("Invalid Ride Armor pose loop.");
            int period = 0;
            for (int i = loop; i < offset; i += 3) period += scripts[i];
            age = (age - elapsed) % period;
            offset = loop;
            elapsed = 0;
        }
    }
}

public abstract partial class BaseEngine
{
    internal RideArmorArt.SelectorRow[] RideArmorRows { get; private set; }
    internal byte[] RideArmorScripts { get; private set; }

    internal void PrecacheRideArmorArt()
    {
        using var stream = OpenAssetForPrecache("Objects/X3/RideArmor.bin");
        var art = new RideArmorArt(stream);
        RideArmorScripts = art.Scripts;
        RideArmorRows = art.Rows;
        Register(nameof(RideArmorStation), [art.Deck, art.Selector]);
        Register(nameof(ChimeraRideArmor), art.Vehicles);
        Register(nameof(X3KangarooDrill), art.Drill);
        Register(nameof(X3RideArmorShot), art.Shots);

        void Register(string name, RideArmorArt.Group[] groups)
        {
            if (GetSpriteSheetByName(name) != null) return;
            var sheet = CreateSpriteSheet(name, true, true);
            foreach (var group in groups)
                UploadObjectGroup(sheet, group);
        }
    }

    internal const string X3WeaponEffects = "X3 Weapon Effects";

    internal void PrecacheX3WeaponEffects()
    {
        const string path = "Objects/X3/WeaponEffects.bin";
        if (GetSpriteSheetByName(X3WeaponEffects) != null || !AssetExistsForPrecache(path)) return;
        using var stream = OpenAssetForPrecache(path);
        var groups = RideArmorArt.ReadWeaponEffects(stream);
        var sheet = CreateSpriteSheet(X3WeaponEffects, true, true);
        UploadObjectGroup(sheet, groups[0], [4, 2, 1]);
        UploadObjectGroup(sheet, groups[1]);

        // $3F:AB50 enters through 0A/0B/0C/0B, then loops 07/08/09/08.
        var bubbles = CreateSpriteSheet(FrostBubbleSheet, true, true);
        UploadObjectGroup(bubbles, groups[2]);
        var sequence = bubbles.GetFrameSequence("Original");
        var poses = Enumerable.Range(0, 6).Select(i => sequence[i]).ToArray();
        sequence.Clear();
        foreach (int pose in new[] { 3, 4, 5, 4, 0, 1, 2, 1 })
            sequence.AddRepeated(poses[pose], 5);
        sequence.LoopFromFrame = 20;
    }

    private void UploadObjectGroup(SpriteSheet sheet, RideArmorArt.Group group, ReadOnlySpan<int> durations = default)
    {
        int columns = System.Math.Min(group.Frames.Length, 8);
        int stride = group.Frames.Max(f => f.Width) + 2, rows = group.Frames.Max(f => f.Height) + 2;
        int width = columns * stride, height = (group.Frames.Length + columns - 1) / columns * rows;
        var texture = CreateAtlasSource(width, height);
        sheet.CurrentTexture = texture;
        try
        {
            var rect = texture.LockRectangle();
            try
            {
                int[] pixels = new int[width * height];
                for (int i = 0; i < group.Frames.Length; i++)
                {
                    var frame = group.Frames[i];
                    int start = (i / columns * rows + 1) * width + i % columns * stride + 1;
                    for (int y = 0; y < frame.Height; y++)
                        Array.Copy(frame.Pixels, y * frame.Width, pixels, start + y * width, frame.Width);
                }
                for (int y = 0; y < height; y++)
                    Marshal.Copy(pixels, y * width, rect.DataPointer + y * rect.Pitch, width);
            }
            finally { texture.UnlockRectangle(); }

            var sequence = sheet.AddFrameSquence(group.Name);
            for (int i = 0; i < group.Frames.Length; i++)
            {
                var f = group.Frames[i];
                sequence.AddFrame(f.X, f.Y, i % columns * stride + 1, i / columns * rows + 1, f.Width, f.Height,
                    durations.IsEmpty ? 1 : durations[i], durations.IsEmpty && i == 0);
            }
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }
}
