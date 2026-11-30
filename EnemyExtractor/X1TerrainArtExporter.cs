using System.Security.Cryptography;
using System.Text.Json;

namespace XSharp.Tools.Enemies;

/// <summary>Terrain actor2B art from source resources, including per-stage palette
/// bindings. No dependence on a live stage having loaded the fragment graphics.</summary>
public static class X1TerrainArtExporter
{
    public static void Export(RomImage rom, string output)
    {
        if (rom.Sha1 != "449A00631208FBCC8D58209E66D0D488674B7FB1")
            throw new InvalidDataException("Unsupported terrain-art ROM revision.");
        var contexts = SpriteExtractor.ResourceContexts(rom);
        var pixels = new byte[17 * 32 * 32 * 4];
        var frames = new List<object>();
        int index = 0;
        foreach (int stage in new[] { 1, 2, 3, 4, 5 })
        {
            int gfx = stage == 1 ? 0x46 : stage == 2 ? 0x76 : 0x77, sheet = stage == 1 ? 0x43 : 0x7F;
            var bindings = contexts[gfx].Where(c => stage == 1 || c.Level == stage).ToArray();
            int[] palettes = bindings.Select(c => c.PaletteIndex).Distinct().ToArray();
            if (palettes.Length != 1 || bindings.Any(c => !c.PaletteBindingValid))
                throw new InvalidDataException("Ambiguous native debris palette.");
            int descriptor = rom.Profile.Graphics + gfx * 5, size = rom.Number(descriptor, 2), source = rom.Number(descriptor + 2, 3);
            byte[] raw = GraphicsDecoder.Decompress(rom.RawBytes, rom.Offset(source), size, "x1").Bytes;
            var tiles = GraphicsDecoder.Tiles4Bpp(raw);
            var palette = SpriteExtractor.ReadPalette(rom, palettes[0]);
            var colors = GraphicsDecoder.Palette(palette.Raw);
            for (int image = stage == 1 ? 9 : 0; image < (stage == 1 ? 10 : 4); image++, index++)
            {
                int table = rom.Number(0x8D8000 + sheet * 3, 3), address = rom.Number(table + image * 3, 3), count = rom.Number(address);
                if (count is < 1 or > 32)
                    throw new InvalidDataException("Invalid terrain assembly.");
                var parts = new List<SpritePart>();
                for (int part = 0; part < count; part++)
                {
                    byte[] b = rom.Read(address + 1 + part * 4, 4);
                    parts.Add(new(unchecked((sbyte) b[0]), unchecked((sbyte) b[1]), b[2], b[3], (b[3] & 32) != 0 ? 16 : 8));
                }
                var composed = SpriteExtractor.Compose(new SpriteFrame(image, address, parts), tiles, colors);
                if (composed.MissingTiles.Length != 0)
                    throw new InvalidDataException("Missing native fragment tiles.");
                int left = 15 - composed.Origin[0], top = 15 - composed.Origin[1];
                if (left < 0 || top < 0 || left + composed.Width > 32 || top + composed.Height > 32)
                    throw new InvalidDataException("Fragment exceeds atlas cell.");
                int opaque = 0;
                for (int y = 0; y < composed.Height; y++)
                    for (int x = 0; x < composed.Width; x++)
                    {
                        int src = (y * composed.Width + x) * 4;
                        if (composed.Pixels[src + 3] != 0)
                            opaque++;
                        Array.Copy(composed.Pixels, src, pixels, ((top + y) * 17 * 32 + index * 32 + left + x) * 4, 4);
                    }
                if (opaque == 0)
                    throw new InvalidDataException("Empty terrain image.");
                frames.Add(new
                {
                    index,
                    stage,
                    gfx,
                    sheet,
                    image,
                    assemblyAddress = $"{address:X6}",
                    assemblyBytes = Convert.ToHexString(rom.Read(address, 1 + count * 4)),
                    graphicsSource = $"{source:X6}",
                    graphicsSize = size,
                    graphicsSha256 = Convert.ToHexStringLower(SHA256.HashData(raw)),
                    paletteIndex = palettes[0],
                    paletteAddress = $"{palette.Address:X6}",
                    paletteBytes = Convert.ToHexString(palette.Raw),
                    resourceRecords = bindings.Select(c => new { c.Level, c.LoadSet, address = $"{c.RecordAddress:X6}" }),
                    opaquePixels = opaque
                });
            }
        }
        Directory.CreateDirectory(output);
        string png = Path.Combine(output, "X1TerrainDebris.png");
        PngWriter.Write(png, 17 * 32, 32, pixels);
        File.WriteAllText(Path.Combine(output, "X1TerrainDebris.art.json"), JsonSerializer.Serialize(new
        {
            schema = 1,
            romSha1 = rom.Sha1,
            method = "Native assembly plus decompressed source graphics; palette selected from unambiguous stage resource bindings. No scene VRAM substitutions.",
            pngSha256 = Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(png))),
            frames
        }, new JsonSerializerOptions { WriteIndented = true }) + "\n", new System.Text.UTF8Encoding(false));
    }
}
