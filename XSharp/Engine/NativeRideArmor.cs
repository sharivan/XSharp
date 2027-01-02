using System;
using System.Buffers.Binary;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.NativeObjectArt;

namespace XSharp.Engine;

// Selector order at $3F:D589, shared by groups 1E, 22, 3B and 3C.
internal enum RidePose
{
    Idle, Walk, Punch, Jump, Land, AirPunch, Dash, DashEnd, DashPunch, Board, Open,
    Drill, DrillDash, DrillRelease, DrillRecovery, Swim, Shoot, AirShot, DashShot, Fall = 0x1A
}

internal sealed class RideArmorArt
{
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

    // Compatibility for numeric events in packages predating the named
    // station entity. $03:D6C4 relocates the deck using $06:B0BC and
    // $06:B0F4. Only use rows with a station event in the source stage.
    // Modern packages carry their own editable centre and selector offset.
    internal static (Vector Center, int SelectorOffset)? LegacyX3Deck(int stage) => stage switch
    {
        1 => (new(1712, 432), -88),
        2 => (new(1360, 656), 56),
        3 => (new(4784, 1168), -88),
        4 => (new(2992, 624), -88),
        5 => (new(2896, 896), 56),
        6 => (new(352, 896), 56),
        8 => (new(3136, 624), 56),
        10 => (new(4016, 400), -88),
        11 or 14 => (new(1712, 1392), -88),
        _ => null
    };

    private RideArmorStation AddLegacyRideArmorStation(Vector anchor)
    {
        if (LegacyX3Deck(CurrentStage) is not { } deck) return null;
        RideArmorStation station = Entities.Create<RideArmorStation>(new
        {
            Origin = anchor,
            StationCenter = deck.Center,
            SelectorOffsetX = deck.SelectorOffset,
            SpawnOnNear = true,
            SpawnOnCameraColumn = true
        });
        station.Place();
        return station;
    }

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

        void Register(string name, Group[] groups)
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
        // $06:D91E uses the same GFX $18, group $1A, selector 2. The
        // current controller selects a pose by age instead of playing a loop.
        var spray = CreateSpriteSheet(XSharp.Engine.Entities.Effects.CurrentParticle.Sheet, true, true)
            .AddFrameSquence("Original");
        foreach (var pose in poses) spray.Add(pose);
        sequence.Clear();
        foreach (int pose in new[] { 3, 4, 5, 4, 0, 1, 2, 1 })
            sequence.AddRepeated(poses[pose], 5);
        sequence.LoopFromFrame = 20;
    }

    internal void UploadObjectGroup(SpriteSheet sheet, Group group, ReadOnlySpan<int> durations = default)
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
                var cell = sequence.AddFrame(f.X, f.Y, i % columns * stride + 1, i / columns * rows + 1, f.Width, f.Height,
                    durations.IsEmpty ? 1 : durations[i], durations.IsEmpty && i == 0);
                if (CurrentGame == XSharp.Engine.Content.OriginalGame.X2)
                {
                    cell.X2Pieces = f.Pieces;
                    cell.X2Owners = f.Owners;
                }
            }
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }
}
