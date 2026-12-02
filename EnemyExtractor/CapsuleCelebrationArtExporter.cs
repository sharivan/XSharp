using System.Text.Json;

namespace XSharp.Tools.Enemies;

/// <summary>Extracts the shared raised-arm capsule pose using each game's own
/// raw player uploads and base/helmet/arm/body/boot assembly layers.</summary>
public static class CapsuleCelebrationArtExporter
{
    public static void Export(RomImage rom, string output)
    {
        string game = rom.Profile.Game.ToUpperInvariant();
        int table = game switch { "X1" => 0x85A597, "X2" => 0x059609, _ => throw new InvalidDataException("Use the X3 capsule exporter for X3.") };
        int script = game == "X1" ? 0xAFA2C5 : 0x2FA41E;
        byte[] expected = [8, 0, 80, 1, 1, 80, 48, 0, 80, 32, 128, 80];
        if (!rom.Read(script, expected.Length).SequenceEqual(expected))
            throw new InvalidDataException("Unreviewed capsule celebration script.");
        int pointer = table + rom.Number(table + 80 * 2, 2);
        var tiles = Enumerable.Range(0, 512).Select(_ => new byte[64]).ToArray();
        var available = new bool[512];
        var uploads = new List<object>();
        for (int row = 0; ; row++, pointer += game == "X1" ? 5 : 6)
        {
            if (row == 32) throw new InvalidDataException("Unterminated celebration upload.");
            int count = rom.Number(pointer) * 16, source = rom.Number(pointer + 1, 3);
            int destination = game == "X1" ? rom.Number(pointer + 4) << 8 : rom.Number(pointer + 4, 2);
            if (count == 0) throw new InvalidDataException("Celebration requires retained tiles.");
            X3CapsuleArtExporter.Upload(tiles, available, rom.Read(source, count), [new(pointer, 0, count, destination & 0x7FFF)]);
            uploads.Add(new { Address = pointer, Source = source, ByteCount = count, DestinationWord = destination & 0x7FFF });
            if ((destination & 0x8000) != 0) break;
        }
        var layers = new[] { ("Base", 0), ("Helmet", 0x18), ("Arms", 0x5D), ("Body", 0x5E), ("Legs", 0x5F) };
        var frames = layers.Select((layer, index) =>
        {
            var frame = SpriteExtractor.Frames(rom, layer.Item2).Frames[80];
            if (frame.Parts.Any(p => (p.Flags & 14) != 0))
                throw new InvalidDataException("Celebration layer requires another palette bank.");
            foreach (var part in frame.Parts)
                for (int y = 0; y < part.Size / 8; y++) for (int x = 0; x < part.Size / 8; x++)
                    if (!available[part.Tile + x + y * 16]) throw new InvalidDataException("Missing celebration layer tile.");
            return frame with { Index = index, Parts = frame.Parts.Select(p => p with { X = -p.X - p.Size, Flags = p.Flags ^ 0x40 }).ToArray() };
        }).ToArray();
        var (paletteAddress, raw) = SpriteExtractor.ReadPalette(rom, 0x100);
        var nativePalette = Enumerable.Range(0, 16).Select(i =>
        {
            int color = BitConverter.ToUInt16(raw, i * 2);
            return new Rgba((byte)((color & 31) << 3), (byte)((color >> 5 & 31) << 3), (byte)((color >> 10 & 31) << 3), i == 0 ? (byte)0 : (byte)255);
        }).ToArray();
        // PNG colors carry index identity into Player.PALETTE. Native programs
        // may duplicate colors (X1 whites) or temporarily replace them (X2).
        // Baking those colors would merge indices or turn them transparent.
        int[][] carrier = [[0,0,0], [224,224,224], [232,224,64], [240,64,16],
            [120,216,240], [80,160,240], [24,88,176], [0,128,248], [0,64,240],
            [32,48,128], [248,176,128], [184,96,72], [128,64,32], [240,240,240],
            [152,152,152], [24,24,24]];
        var palette = carrier.Select((c,i) => new Rgba((byte)c[0], (byte)c[1], (byte)c[2], i == 0 ? (byte)0 : (byte)255)).ToArray();
        var composed = SpriteExtractor.ComposeSheet(frames, tiles, palette);
        if (composed.Frames.Any(f => f.MissingTiles.Length != 0)) throw new InvalidDataException("Incomplete celebration art.");
        Directory.CreateDirectory(output);
        string name = "CapsuleCelebration" + game;
        PngWriter.Write(Path.Combine(output, name + ".png"), composed.Canvas.Width, composed.Canvas.Height, composed.Canvas.Pixels);
        File.WriteAllText(Path.Combine(output, name + ".json"), JsonSerializer.Serialize(new
        {
            Schema = 1, Game = game, RomSha1 = rom.Sha1, SpriteAssembly = 0,
            Palette = palette.Select(c => new[] { (int)c.R, c.G, c.B, c.A }), Frames = composed.Frames,
            IndexEncoding = "Player.PALETTE carrier colors preserve native indices; scene palettes supply displayed colors.",
            Source = new { Image = 80, Table = table, Script = script, ScriptBytes = expected, PaletteAddress = paletteAddress,
                NativePalette = nativePalette.Select(c => new[] { (int)c.R, c.G, c.B, c.A }),
                Uploads = uploads, Layers = layers.Select((layer, i) => new { Name = layer.Item1, SpriteAssembly = layer.Item2, Frame = i,
                    AssemblyAddress = frames[i].Address }) }
        }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        CapsuleWaitArtExporter.Export(rom, output);
    }
}
