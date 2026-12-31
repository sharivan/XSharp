using System;
using System.IO;
using System.Runtime.InteropServices;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal static NativeObjectArt.Group ReadStageEffect(Stream stream, bool lift)
    {
        using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, true);
        var colors = NativeObjectArt.ReadColors(reader);
        byte[] tiles;
        if (lift)
            tiles = reader.ReadBytes(29 * 32);
        else
        {
            // X2 $00:AE37, transfer list $2A:FD8B. The bottom two tiles
            // of the heavy piece start in the next OBJ row.
            tiles = new byte[18 * 32];
            stream.ReadExactly(tiles, 0, 6 * 32);
            stream.ReadExactly(tiles, 16 * 32, 2 * 32);
        }
        return NativeObjectArt.ReadGroup(reader, "Original", lift ? 9 : 3, tiles, colors);
    }

    internal static NativeObjectArt.Group ReadElectricDischarge(Stream stream)
    {
        using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, true);
        var colors = NativeObjectArt.ReadColors(reader);
        // $90:F165 uses a 16x16 part plus tiles 0..3 and $10.
        var tiles = new byte[18 * 32];
        stream.ReadExactly(tiles, 0, 4 * 32);
        stream.ReadExactly(tiles, 16 * 32, 2 * 32);
        return NativeObjectArt.ReadGroup(reader, "Original", 3, tiles, colors);
    }

    internal void PrecacheElectricDischarge()
    {
        if (GetSpriteSheetByName(ElectricArc.Sheet) != null) return;
        using var stream = OpenAssetForPrecache("Objects/X1/ElectricDischarge.bin");
        UploadObjectGroup(CreateSpriteSheet(ElectricArc.Sheet, true, true), ReadElectricDischarge(stream));
    }

    internal void PrecacheMagneticScrap()
    {
        if (GetSpriteSheetByName(MagneticScrap.Sheet) != null) return;
        using var stream = OpenAssetForPrecache("Objects/X2/MagneticScrap.bin");
        var group = ReadStageEffect(stream, false);
        UploadObjectGroup(CreateSpriteSheet(MagneticScrap.Sheet, true, true), group);
    }

    // $08:CB85 uses OBJ $B7, pose 0, with the $D6 transfer bank.
    internal void PrecacheVileTransporter()
    {
        if (GetSpriteSheetByName(nameof(VileTransporter)) != null) return;
        using var stream = OpenAssetForPrecache("Objects/X3/VileTransporter.bin");
        UploadObjectGroup(CreateSpriteSheet(nameof(VileTransporter), true, true), new("Original", [ReadVileTransporter(stream)]));
    }

    internal static NativeObjectArt.Frame ReadVileTransporter(Stream stream)
    {
        using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, true);
        var colors = NativeObjectArt.ReadColors(reader);
        var tiles = reader.ReadBytes(704);
        return NativeObjectArt.ReadFrame(reader, tiles, colors, 64, 96);
    }

    internal static byte[] ReadVileFloor(Stream stream)
    {
        using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, true);
        int[] indices = new int[16];
        // $3C:B33F copies the current stage bank 1 to OBJ bank 6.
        for (int i = 1; i < indices.Length; i++) indices[i] = 16 + i;
        var pose = NativeObjectArt.ReadFrame(reader, reader.ReadBytes(128), indices, 16, 16);
        if ((pose.X, pose.Y, pose.Width, pose.Height) != (8, 8, 16, 16))
            throw new InvalidDataException("Unexpected Vile floor assembly.");
        return Array.ConvertAll(pose.Pixels, index => (byte)index);
    }

    internal void PrecacheVileFloor()
    {
        if (GetSpriteSheetByName(nameof(VileFloor)) != null) return;
        using var stream = OpenAssetForPrecache("Objects/X3/VileFloor.bin");
        var indices = ReadVileFloor(stream);
        var sheet = CreateSpriteSheet(nameof(VileFloor), true, true);
        var texture = CreateEmptyTexture(16, 16);
        try
        {
            var row = texture.LockRectangle();
            try
            {
                for (int y = 0; y < 16; y++)
                    Marshal.Copy(indices, y * 16, IntPtr.Add(row.DataPointer, y * row.Pitch), 16);
            }
            finally { texture.UnlockRectangle(); }
            var frame = sheet.AddPreparedFrame(texture, new Box(8, 8, 0, 0, 16, 16));
            sheet.AddFrameSquence("Original").Add(frame);
        }
        catch
        {
            texture.Dispose();
            throw;
        }
    }

    private byte[] gravityPlatformScript;
    internal const int GravityPlatformAnimations = 0x3FA047;

    internal static (NativeObjectArt.Group Deck, byte[] Script) ReadGravityPlatform(Stream stream)
    {
        using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, true);
        var colors = NativeObjectArt.ReadColors(reader);
        // Scatter list $08:DBE6 transfers nine tiles, then eight at the start
        // of the next OBJ row. The two rows are not consecutive in VRAM.
        var tiles = new byte[24 * 32];
        stream.ReadExactly(tiles, 0, 9 * 32);
        stream.ReadExactly(tiles, 16 * 32, 8 * 32);
        var deck = NativeObjectArt.ReadGroup(reader, "Original", 7, tiles, colors);
        var script = new byte[0x6B];
        stream.ReadExactly(script);
        return (deck, script);
    }

    internal int ReadGravityPlatformAnimation(int address, bool single)
    {
        var data = gravityPlatformScript.AsSpan(address - GravityPlatformAnimations);
        return single ? data[0] : System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(data);
    }

    internal void PrecacheCrawfishDebris()
    {
        if (GetSpriteSheetByName(nameof(X3CrawfishFloorFragment)) != null) return;
        using var stream = OpenAssetForPrecache("Objects/X3/CrawfishDebris.bin");
        using var reader = new BinaryReader(stream);
        var colors = NativeObjectArt.ReadColors(reader);
        var tiles = reader.ReadBytes(1024);
        var group = NativeObjectArt.ReadGroup(reader, "Original", 6, tiles, colors);
        UploadObjectGroup(CreateSpriteSheet(nameof(X3CrawfishFloorFragment), true, true), group);
    }

    internal void PrecacheGravityPlatform()
    {
        if (GetSpriteSheetByName(nameof(X3GravityWellPlatform)) != null) return;
        using var stream = OpenAssetForPrecache("Objects/X3/GravityWellPlatform.bin");
        var (deck, script) = ReadGravityPlatform(stream);
        gravityPlatformScript = script;
        UploadObjectGroup(CreateSpriteSheet(nameof(X3GravityWellPlatform), true, true), deck);
    }

    internal static (NativeObjectArt.Group Hornet, NativeObjectArt.Group Beetle) ReadShaftLift(Stream stream)
    {
        using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, true);
        var hornet = NativeObjectArt.ReadColors(reader);
        var beetle = NativeObjectArt.ReadColors(reader);
        var tiles = reader.ReadBytes(960);
        long assembly = stream.Position;
        var first = NativeObjectArt.ReadGroup(reader, "Hornet", 3, tiles, hornet, maxHeight: 48);
        stream.Position = assembly;
        return (first, NativeObjectArt.ReadGroup(reader, "Beetle", 3, tiles, beetle, maxHeight: 48));
    }

    internal void PrecacheShaftLift()
    {
        if (GetSpriteSheetByName(nameof(ShaftLift)) != null) return;
        using var stream = OpenAssetForPrecache("Objects/X3/ShaftLift.bin");
        var (hornet, beetle) = ReadShaftLift(stream);
        var sheet = CreateSpriteSheet(nameof(ShaftLift), true, true);
        UploadObjectGroup(sheet, hornet);
        UploadObjectGroup(sheet, beetle);
    }

    internal void PrecacheVileLift()
    {
        if (GetSpriteSheetByName(nameof(VileLift)) != null) return;
        using var stream = OpenAssetForPrecache("Objects/X3/VileLift.bin");
        using var reader = new BinaryReader(stream);
        var colors = NativeObjectArt.ReadColors(reader);
        var tiles = reader.ReadBytes(1024);
        var frames = new NativeObjectArt.Frame[4];
        for (int i = 0; i < frames.Length; i++)
            frames[i] = NativeObjectArt.ReadFrame(reader, tiles, colors, 96, 96);
        UploadObjectGroup(CreateSpriteSheet(nameof(VileLift), true, true), new("Original", frames));
    }

    internal void PrecacheX3VerticalLift()
    {
        if (GetSpriteSheetByName(nameof(VerticalLift)) != null) return;
        using var stream = OpenAssetForPrecache("Objects/X3/VerticalLift.bin");
        var group = ReadStageEffect(stream, true);
        UploadObjectGroup(CreateSpriteSheet(nameof(VerticalLiftMotor), true, true), new("Original", group.Frames[4..]));
        var deck = CreateSpriteSheet(nameof(VerticalLift), true, true);
        UploadObjectGroup(deck, new("Wide", group.Frames[..4]));
        var wide = deck.GetFrameSequence("Wide");
        wide.Hitbox = new Box(-32, -8, 64, 16);
        var narrow = deck.AddFrameSquence("Narrow");
        narrow.Hitbox = new Box(-18, -8, 36, 16);
        for (int i = 0; i < 4; i++) narrow.Add(wide[i]);
    }
}
