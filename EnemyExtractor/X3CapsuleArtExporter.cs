using System.Security.Cryptography;
using System.Text.Json;

namespace XSharp.Tools.Enemies;

/// <summary>Source-derived X3 ordinary capsule presentation. Reward sheets need
/// both the part-specific dynamic upload and the shared scatter-loaded effect.
/// This tool exports art only; it does not infer dialogue, collision or AI.</summary>
public static class X3CapsuleArtExporter
{
    public static int Export(RomImage rom, string output)
    {
        if (rom.Profile.Game != "x3")
            throw new InvalidDataException("Capsule presentation extraction requires X3 USA.");
        var prepared = new List<(string Name, RgbaCanvas Canvas, object Metadata)>();
        for (int index = 0; index < 4; index++)
        {
            string part = new[] { "Helmet", "Arms", "Body", "Legs" }[index];
            int sheet = 0x8D + index, graphics = 0x94 + index;
            int entry = 0x86F3C3 + (0x60 + index) * 2;
            int pointer = 0x860000 | rom.Number(entry, 2);
            if (rom.Number(pointer) != graphics || rom.Number(pointer + 5) != 255)
                throw new InvalidDataException("Unexpected X3 capsule part load list.");
            int bytes = rom.Number(pointer + 1, 2), destination = rom.Number(pointer + 3, 2) & 0x7FFF;
            var tiles = new byte[512][];
            var available = new bool[512];
            for (int tile = 0; tile < tiles.Length; tile++)
                tiles[tile] = new byte[64];
            Upload(tiles, available, Decode(rom, graphics), [new(pointer, 0, bytes, destination)]);
            // Resource98 is loaded by the capsule's temporary object load set12.
            // Its two scatter rows populate96..103 and112..118, not96..110.
            var shared = X3StageSpriteUploads.Read(rom, 0x98);
            Upload(tiles, available, Decode(rom, 0x98), shared);
            Prepare($"ArmorCapsule{part}OverlayX3", sheet, graphics, 0xE4, tiles, available,
                new
                {
                    part,
                    dynamicRequest = (0x60 + index) * 2,
                    dynamicList = pointer,
                    partUpload = new X3StageSpriteUpload(pointer, 0, bytes, destination),
                    sharedGraphics = 0x98,
                    sharedUploads = shared
                });
        }
        foreach (var (name, sheet, graphics, palette) in new[]
        {
            ("ArmorCapsuleBlueX3", 0x88, 0x88, 0xE4),
            ("ArmorCapsulePinkX3", 0x88, 0x88, 0xD4),
            ("ArmorCapsuleHologramX3", 0x89, 0x89, 0xE4)
        })
        {
            var tiles = new byte[512][];
            var available = new bool[512];
            for (int tile = 0; tile < tiles.Length; tile++)
                tiles[tile] = new byte[64];
            byte[] decoded = Decode(rom, graphics);
            Upload(tiles, available, decoded, [new(0, 0, decoded.Length, 0x6400)]);
            Prepare(name, sheet, graphics, palette, tiles, available, new
            {
                tileBias = 64
            });
        }
        // Resolve every sheet before writing. An unresolved resource must not
        // quietly replace an existing atlas with blank/missing effect frames.
        Directory.CreateDirectory(output);
        foreach (var item in prepared)
        {
            PngWriter.Write(Path.Combine(output, item.Name + ".png"), item.Canvas.Width, item.Canvas.Height, item.Canvas.Pixels);
            File.WriteAllText(Path.Combine(output, item.Name + ".json"), JsonSerializer.Serialize(item.Metadata,
                new JsonSerializerOptions { WriteIndented = true }) + "\n");
        }
        X3CapsulePaletteExporter.Export(rom, output);
        X3CapsulePlayerArtExporter.Export(rom, output);
        CapsuleWaitArtExporter.Export(rom, output);
        return prepared.Count + 2;

        void Prepare(string name, int sheet, int graphics, int palette, byte[][] tiles, bool[] available, object uploads)
        {
            var (table, frames) = SpriteExtractor.Frames(rom, sheet);
            foreach (var frame in frames)
                foreach (var part in frame.Parts)
                    for (int y = 0; y < part.Size / 8; y++)
                        for (int x = 0; x < part.Size / 8; x++)
                        {
                            int tile = part.Tile + x + y * 16;
                            if (tile >= available.Length || !available[tile])
                                throw new InvalidDataException($"Unresolved X3 capsule tile {name}/{frame.Index}/{tile}.");
                        }
            var (paletteAddress, raw) = SpriteExtractor.ReadPalette(rom, palette);
            var colors = Enumerable.Range(0, 16).Select(index =>
            {
                int color = raw[index * 2] | raw[index * 2 + 1] << 8;
                static byte Expand(int value) => (byte) ((value << 3) | (value >> 2));
                return new Rgba(Expand(color & 31), Expand(color >> 5 & 31), Expand(color >> 10 & 31), index == 0 ? (byte) 0 : (byte) 255);
            }).ToArray();
            var composed = SpriteExtractor.ComposeSheet(frames, tiles, colors);
            prepared.Add((name, composed.Canvas, new
            {
                Schema = 1,
                Game = "X3",
                RomSha1 = rom.Sha1,
                SpriteAssembly = sheet,
                GraphicsId = graphics,
                PaletteIndex = palette,
                PaletteAddress = paletteAddress,
                PaletteSha256 = Convert.ToHexString(SHA256.HashData(raw)),
                Palette = colors.Select(c => new[] { (int) c.R, c.G, c.B, c.A }).ToArray(),
                FrameTable = table,
                Frames = composed.Frames,
                Uploads = uploads,
                Fidelity = "Original geometry, tile uploads and selected palette. Dialogue, timing, collision and rendered-game equivalence are separate validations."
            }));
        }
    }

    internal static byte[] Decode(RomImage rom, int graphics)
    {
        int descriptor = rom.Profile.Graphics + graphics * 5;
        return GraphicsDecoder.Decompress(rom.Data.ToArray(), rom.Offset(rom.Number(descriptor + 2, 3)),
            rom.Number(descriptor + 5, 2), "x3").Bytes;
    }

    internal static void Upload(byte[][] tiles, bool[] available, byte[] decoded, IReadOnlyList<X3StageSpriteUpload> uploads)
    {
        foreach (var row in uploads)
        {
            int tile = (row.DestinationWord - 0x6000) / 16;
            if (row.SourceOffset < 0 || row.ByteCount <= 0 || row.SourceOffset % 32 != 0 || row.ByteCount % 32 != 0 ||
                row.SourceOffset + row.ByteCount > decoded.Length || row.DestinationWord < 0x6000 ||
                row.DestinationWord % 16 != 0 || tile + row.ByteCount / 32 > tiles.Length)
                throw new InvalidDataException($"Unreviewed X3 capsule tile upload: source{row.SourceOffset:X}+{row.ByteCount:X}/{decoded.Length:X}, destination{row.DestinationWord:X}.");
            var source = GraphicsDecoder.Tiles4Bpp(decoded.AsSpan(row.SourceOffset, row.ByteCount).ToArray());
            for (int index = 0; index < source.Length; index++)
            {
                tiles[tile + index] = source[index];
                available[tile + index] = true;
            }
        }
    }
}
