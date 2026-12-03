using System.Security.Cryptography;
using System.Text.Json;

namespace XSharp.Tools.Enemies;

/// <summary>Portable X2 body/Dr. Light extraction from the native sprite records,
/// resident tile64 resource and reviewed E4 palette. No scene logic is inferred.</summary>
public static class X2CapsuleArtExporter
{
    public static int Export(RomImage rom, string output)
    {
        if (rom.Profile.Game != "x2") throw new InvalidDataException("X2 capsule art requires X2 USA.");
        var prepared = new List<(string Name, RgbaCanvas Canvas, object Metadata)>();
        var contexts = SpriteExtractor.ResourceContexts(rom);
        foreach (var (name, actor, assembly, graphics, count) in new[]
        {
            ("ArmorCapsuleBodyX2", 0x4D, 0x88, 0x88, 14),
            ("ArmorCapsuleHologramX2", 0x5C, 0x89, 0x89, 11)
        })
        {
            int record = rom.Profile.Sprites + (actor - 1) * 2;
            if (rom.Number(record) != assembly || rom.Number(record + 1) != graphics ||
                !contexts.TryGetValue(graphics, out var bindings) ||
                !bindings.Any(c => c.PaletteBindingValid && c.PaletteIndex == 0xE4))
                throw new InvalidDataException("Unreviewed X2 capsule sprite/palette association.");
            int descriptor = rom.Profile.Graphics + graphics * 5;
            int source = rom.Number(descriptor + 2, 3), size = rom.Number(descriptor + 5, 2);
            byte[] decoded = GraphicsDecoder.Decompress(rom.Data.ToArray(), rom.Offset(source), size, "x2").Bytes;
            var resident = GraphicsDecoder.Tiles4Bpp(decoded);
            var tiles = Enumerable.Range(0, 64 + resident.Length).Select(_ => new byte[64]).ToArray();
            Array.Copy(resident, 0, tiles, 64, resident.Length);
            var (table, frames) = SpriteExtractor.Frames(rom, assembly);
            if (frames.Count != count) throw new InvalidDataException("Unexpected X2 capsule frame count.");
            foreach (var frame in frames)
                foreach (var part in frame.Parts)
                    for (int y = 0; y < part.Size / 8; y++) for (int x = 0; x < part.Size / 8; x++)
                    {
                        int tile = part.Tile + x + y * 16;
                        if (tile < 64 || tile >= tiles.Length)
                            throw new InvalidDataException($"Unresolved X2 capsule tile {name}/{frame.Index}/{tile}.");
                    }
            var (paletteAddress, raw) = SpriteExtractor.ReadPalette(rom, 0xE4);
            var colors = Enumerable.Range(0, 16).Select(i =>
            {
                int color = raw[i * 2] | raw[i * 2 + 1] << 8;
                static byte Expand(int value) => (byte)((value << 3) | (value >> 2));
                return new Rgba(Expand(color & 31), Expand(color >> 5 & 31), Expand(color >> 10 & 31), i == 0 ? (byte)0 : (byte)255);
            }).ToArray();
            var composed = SpriteExtractor.ComposeSheet(frames, tiles, colors);
            if (composed.Frames.Any(f => f.MissingTiles.Length != 0)) throw new InvalidDataException("Incomplete X2 capsule atlas.");
            prepared.Add((name, composed.Canvas, new
            {
                Schema = 1, Game = "X2", RomSha1 = rom.Sha1, Actor = actor, SpriteAssembly = assembly,
                GraphicsId = graphics, GraphicsSource = source, GraphicsBytes = size,
                GraphicsSha256 = Convert.ToHexString(SHA256.HashData(decoded)), TileBias = 64,
                PaletteIndex = 0xE4, PaletteAddress = paletteAddress, PaletteSha256 = Convert.ToHexString(SHA256.HashData(raw)),
                Palette = colors.Select(c => new[] { (int)c.R, c.G, c.B, c.A }).ToArray(),
                FrameTable = table, Frames = composed.Frames,
                Fidelity = "Original OAM geometry, resident tile64 graphics and E4 scene palette. Body/NPC art only; overlays, particles, dialogue and live scene comparison are separate."
            }));
        }
        // Resolve both complete atlases before modifying the destination.
        Directory.CreateDirectory(output);
        foreach (var (name, canvas, metadata) in prepared)
        {
            PngWriter.Write(Path.Combine(output, name + ".png"), canvas.Width, canvas.Height, canvas.Pixels);
            File.WriteAllText(Path.Combine(output, name + ".json"), JsonSerializer.Serialize(metadata,
                new JsonSerializerOptions { WriteIndented = true }) + "\n");
        }
        return prepared.Count;
    }
}
