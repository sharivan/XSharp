using System.Security.Cryptography;
using System.Text.Json;

namespace XSharp.Tools.Enemies;

/// <summary>Portable raw-DMA/OAM export of ordinary capsule wait images. Each
/// image has independent base/helmet/arms/body/legs cells and verified residency.
/// The blink's zero descriptor intentionally inherits standing image0.</summary>
public static class CapsuleWaitArtExporter
{
    private static readonly int[] Images = [0, 1, 2, 27];
    private static readonly (string Name, int Assembly)[] Layers =
        [("Base", 0), ("Helmet", 0x18), ("Arms", 0x5D), ("Body", 0x5E), ("Legs", 0x5F)];
    internal sealed record Upload(int Address, int Source, int ByteCount, int DestinationWord, string Sha256);
    internal sealed record Pose(byte[][] Tiles, bool[] Available, Upload[] Uploads, int? InheritedImage);

    internal static Pose ReadPose(RomImage rom, int table, int image, int stride)
    {
        if (image is not (0 or 1 or 2 or 27) || stride is not (5 or 6))
            throw new InvalidDataException("Unsupported capsule wait image/descriptor.");
        return ReadRawPose(rom, table, image, stride, image == 2 ? 0 : null);
    }

    // Inheritance is supplied by the caller's reviewed animation path. A zero
    // upload descriptor is not permission to reuse an arbitrary previous pose.
    internal static Pose ReadRawPose(RomImage rom, int table, int image, int stride, int? inheritedImage = null,
        Func<int, int, byte[]>? readSource = null)
    {
        if (image is < 0 or > 255 || stride is not (5 or 6))
            throw new InvalidDataException("Unsupported raw player image/descriptor.");
        var tiles = Enumerable.Range(0, 512).Select(_ => new byte[64]).ToArray();
        var available = new bool[512]; var uploads = new List<Upload>();
        int Pointer(int pose) => (table & 0xFF0000) | ((table + rom.Number(table + pose * 2, 2)) & 65535);
        bool inherited = rom.Number(Pointer(image)) == 0;
        if (inherited && !inheritedImage.HasValue) throw new InvalidDataException("Unreviewed player-image residency dependency.");
        Apply(inherited ? inheritedImage.GetValueOrDefault() : image);
        return new(tiles, available, uploads.ToArray(), inherited ? inheritedImage : null);
        void Apply(int pose)
        {
            int pointer = Pointer(pose);
            for (int row = 0; row < 32; row++, pointer += stride)
            {
                if ((pointer & 65535) < 0x8000 || (pointer & 65535) > 65536 - stride)
                    throw new InvalidDataException("Wait DMA list leaves its ROM bank.");
                int bytes = rom.Number(pointer) * 16, source = rom.Number(pointer + 1, 3);
                int destination = stride == 5 ? rom.Number(pointer + 4) << 8 : rom.Number(pointer + 4, 2);
                if (bytes == 0) throw new InvalidDataException("Standing wait upload is incomplete.");
                byte[] raw = readSource == null ? rom.Read(source, bytes) : readSource(source, bytes);
                if (raw.Length != bytes) throw new InvalidDataException("Resolved DMA source is incomplete.");
                X3CapsuleArtExporter.Upload(tiles, available, raw, [new(pointer, 0, bytes, destination & 0x7FFF)]);
                uploads.Add(new(pointer, source, bytes, destination & 0x7FFF, Convert.ToHexString(SHA256.HashData(raw))));
                if ((destination & 0x8000) != 0) return;
            }
            throw new InvalidDataException("Unterminated wait DMA list.");
        }
    }

    public static void Export(RomImage rom, string output)
    {
        string game = rom.Profile.Game.ToUpperInvariant();
        int table = game switch { "X1" => 0x85A597, "X2" => 0x059609,
            "X3" => 0x050000 | rom.Number(0x06B268, 2), _ => throw new InvalidDataException("Unknown player source.") };
        int stride = game == "X1" ? 5 : 6;
        var poses = Images.Select(image => ReadPose(rom, table, image, stride)).ToArray();
        var assemblies = Layers.Select(layer => SpriteExtractor.Frames(rom, layer.Assembly).Frames).ToArray();
        var frames = new List<SpriteFrame>(); var sourceFrames = new List<object>();
        for (int pose = 0; pose < Images.Length; pose++)
        for (int layer = 0; layer < Layers.Length; layer++)
        {
            var frame = assemblies[layer][Images[pose]];
            if (frame.Parts.Any(p => (p.Flags & 14) != 0)) throw new InvalidDataException("Wait frame requires another palette bank.");
            foreach (var part in frame.Parts)
            for (int y = 0; y < part.Size / 8; y++) for (int x = 0; x < part.Size / 8; x++)
            {
                int tile = part.Tile + x + y * 16;
                if (tile < 0 || tile >= poses[pose].Available.Length || !poses[pose].Available[tile])
                    throw new InvalidDataException($"Unloaded wait tile {game}/{Images[pose]}/{Layers[layer].Name}/{tile}.");
            }
            int index = frames.Count;
            frames.Add(frame with { Index = index, Parts = frame.Parts.Select(p => p with { X = -p.X - p.Size, Flags = p.Flags ^ 0x40 }).ToArray() });
            sourceFrames.Add(new { Frame = index, Image = Images[pose], Layer = Layers[layer].Name,
                SpriteAssembly = Layers[layer].Assembly, AssemblyAddress = frame.Address });
        }
        // Distinct carrier colors preserve indices even when a native palette
        // duplicates whites. X3 swaps native white1/13 relative to Player.PALETTE.
        int[][] carrier = [[0,0,0], [224,224,224], [232,224,64], [240,64,16],
            [120,216,240], [80,160,240], [24,88,176], [0,128,248], [0,64,240],
            [32,48,128], [248,176,128], [184,96,72], [128,64,32], [240,240,240],
            [152,152,152], [24,24,24]];
        var colors = Enumerable.Range(0, 16).Select(i =>
        {
            int mapped = game == "X3" ? i switch { 1 => 13, 13 => 1, _ => i } : i;
            return new Rgba((byte)carrier[mapped][0], (byte)carrier[mapped][1], (byte)carrier[mapped][2], i == 0 ? (byte)0 : (byte)255);
        }).ToArray();
        var composed = SpriteExtractor.ComposeSheet(frames, index => poses[index / 5].Tiles, colors);
        if (composed.Frames.Any(frame => frame.MissingTiles.Length != 0)) throw new InvalidDataException("Incomplete wait atlas.");
        Directory.CreateDirectory(output); string name = "CapsuleWait" + game;
        string png = Path.Combine(output, name + ".png");
        PngWriter.Write(png, composed.Canvas.Width, composed.Canvas.Height, composed.Canvas.Pixels);
        var metadata = new
        {
            Schema = 1, Game = game, RomSha1 = rom.Sha1, SpriteAssembly = 0,
            Palette = colors.Select(c => new[] { (int)c.R, c.G, c.B, c.A }), Frames = composed.Frames,
            Source = new { Table = table, DescriptorBytes = stride, Images, Layers = sourceFrames,
                Poses = Images.Select((image, i) => new { Image = image, poses[i].InheritedImage, poses[i].Uploads }),
                PngSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(png))) },
            IndexEncoding = "Player.PALETTE carriers; X3 native white1/13 maps to13/1.",
            Facing = "Right-facing native attributes40 mirrored into the engine atlas convention.",
            Scope = "Ordinary idle/blink/air wait geometry and raw tiles. Timing and rendered-game equivalence are separate."
        };
        File.WriteAllText(Path.Combine(output, name + ".json"), JsonSerializer.Serialize(metadata, new JsonSerializerOptions { WriteIndented = true }) + "\n");
    }
}
