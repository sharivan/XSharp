using System.IO;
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
