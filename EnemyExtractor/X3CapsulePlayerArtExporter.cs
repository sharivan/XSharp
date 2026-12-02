using System.Text.Json;

namespace XSharp.Tools.Enemies;

/// <summary>Ordinary X3 capsule exit pose and its crystal glint. Uses the raw
/// player DMA descriptors, not arbitrary scene VRAM or an authored atlas crop.</summary>
public static class X3CapsulePlayerArtExporter
{
    public static void Export(RomImage rom, string output)
    {
        if (rom.Profile.Game != "x3") throw new InvalidDataException("Expected X3 USA.");
        var tiles = Enumerable.Range(0, 512).Select(_ => new byte[64]).ToArray();
        var available = new bool[512];
        int table = rom.Number(0x06B268, 2);
        int pointer = 0x050000 | ((table + rom.Number(0x050000 | (table + 80 * 2), 2)) & 65535);
        var uploads = new List<object>();
        for (int index = 0; ; index++, pointer += 6)
        {
            if (index >= 32) throw new InvalidDataException("Unterminated player pose upload.");
            int bytes = rom.Number(pointer) * 16, source = rom.Number(pointer + 1, 3), target = rom.Number(pointer + 4, 2);
            if (bytes == 0) throw new InvalidDataException("Capsule pose needs retained VRAM rather than a complete upload.");
            X3CapsuleArtExporter.Upload(tiles, available, rom.Read(source, bytes), [new(pointer, 0, bytes, target & 0x7FFF)]);
            uploads.Add(new { Address = pointer, Source = source, ByteCount = bytes, DestinationWord = target & 0x7FFF });
            if ((target & 0x8000) != 0) break;
        }
        var parts = new[] { ("Base", 0), ("Helmet", 0x18), ("Arms", 0x5D), ("Body", 0x5E), ("Legs", 0x5F) };
        var frames = new List<SpriteFrame>();
        foreach (var (part, sheet) in parts)
        {
            var source = SpriteExtractor.Frames(rom, sheet).Frames[80];
            frames.Add(RightFacing(source with { Index = frames.Count }));
        }
        var palette = Palette(rom, 0x100, player: true);
        Write("ArmorCapsulePlayerX3", 0, frames, tiles, palette, new { Image = 80, Table = table, Uploads = uploads,
            Layers = parts.Select((part, index) => new { part.Item1, SpriteAssembly = part.Item2, Frame = index }) });

        // Scene32 actor10/subtype22 selects sprite A3/animation0.9B is a
        // temporary runtime mapping, not graphics ID9B:04:B127 requests upload16.
        int definition = 0x86D8DE + 0x22 * 4;
        if (!rom.Read(definition, 4).SequenceEqual(new byte[] { 0x9B, 0xA3, 0, 0 }))
            throw new InvalidDataException("Unexpected capsule crystal definition.");
        tiles = Enumerable.Range(0, 512).Select(_ => new byte[64]).ToArray(); available = new bool[512];
        int request = 0x060000 | rom.Number(0x0697AD + 0x16, 2);
        var crystalUploads = new List<object>();
        for (int row = request; ; row += 7)
        {
            if (row - request > 224) throw new InvalidDataException("Unterminated crystal graphics request.");
            int count = rom.Number(row, 2);
            if ((count & 1) != 0) break;
            int destination = rom.Number(row + 2, 2), source = rom.Number(row + 4, 3);
            //04:B14D assigns tile offset10. Normalize the uploads by the same
            //16 tiles so geometry can be composed without a scene VRAM layout.
            X3CapsuleArtExporter.Upload(tiles, available, rom.Read(source, count),
                [new(row, 0, count, destination - 0x100)]);
            crystalUploads.Add(new { Address = row, Source = source, ByteCount = count, DestinationWord = destination });
        }
        frames = SpriteExtractor.Frames(rom, 0xA3).Frames.Select(RightFacing).ToList();
        Write("ArmorCapsuleCrystalX3", 0xA3, frames, tiles, Palette(rom, 0xE4, false),
            new { Definition = definition, GraphicsRequest = 0x16, TileOffset = 0x10, Uploads = crystalUploads });

        void Write(string name, int assembly, IReadOnlyList<SpriteFrame> source, byte[][] pixels, Rgba[] colors, object provenance)
        {
            var composed = SpriteExtractor.ComposeSheet(source, pixels, colors);
            foreach (var frame in composed.Frames)
                if (frame.MissingTiles.Length != 0) throw new InvalidDataException("Unresolved capsule player/crystal frame.");
            // A tile inside the array may still be absent from the actual uploads.
            foreach (var frame in source)
                foreach (var part in frame.Parts)
                    for (int y = 0; y < part.Size / 8; y++) for (int x = 0; x < part.Size / 8; x++)
                        if (!available[part.Tile + x + y * 16]) throw new InvalidDataException("Unloaded capsule player/crystal tile.");
            Directory.CreateDirectory(output);
            PngWriter.Write(Path.Combine(output, name + ".png"), composed.Canvas.Width, composed.Canvas.Height, composed.Canvas.Pixels);
            File.WriteAllText(Path.Combine(output, name + ".json"), JsonSerializer.Serialize(new
            {
                Schema = 1, Game = "X3", RomSha1 = rom.Sha1, SpriteAssembly = assembly,
                Palette = colors.Select(c => new[] { (int)c.R, c.G, c.B, c.A }), Frames = composed.Frames, Source = provenance,
                Facing = "Right-facing native attributes40 projected into the engine's right-facing atlas convention."
            }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        }
    }
    private static SpriteFrame RightFacing(SpriteFrame frame) => frame with
    { Parts = frame.Parts.Select(part => part with { X = -part.X - part.Size, Flags = part.Flags ^ 0x40 }).ToArray() };
    private static Rgba[] Palette(RomImage rom, int resource, bool player)
    {
        var raw = X3CapsulePaletteExporter.Read(rom, resource).Writes[0].Colors;
        return raw.Select((value, index) =>
        {
            byte Expand(int c) => (byte)(player ? c << 3 : (c << 3) | (c >> 2));
            return new Rgba(Expand(value & 31), Expand(value >> 5 & 31), Expand(value >> 10 & 31), index == 0 ? (byte)0 : (byte)255);
        }).ToArray();
    }
}
