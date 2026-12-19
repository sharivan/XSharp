using System.Text.Json;

namespace XSharp.Tools.Enemies;

/// <summary>Passing traffic ($82:F54D, X1 USA). Stage load 0 supplies all three models.</summary>
public static class X1HighwayCarArtExporter
{
    public static void Export(RomImage rom, string output)
    {
        if (rom.Profile.Game != "x1")
            throw new InvalidDataException("Highway traffic requires Mega Man X USA.");
        var resources = SpriteExtractor.ResourceContexts(rom);
        var models = new List<object>();
        var data = rom.Data.ToArray();
        Directory.CreateDirectory(output);
        foreach (var (name, model) in new[] { ("Standard", 0), ("Compact", 1), ("Damaged", 2) })
        {
            int graphics = rom.Number(0x86DE9B + model);
            int assembly = 0x3A + model;
            var resource = resources[graphics].Single(r => r.Level == 0 && r.LoadSet == 0);
            int entry = rom.Profile.Graphics + graphics * 5;
            var stream = GraphicsDecoder.Decompress(data, rom.Offset(rom.Number(entry + 2, 3)), rom.Number(entry, 2), "x1");
            var palette = GraphicsDecoder.Palette(SpriteExtractor.ReadPalette(rom, resource.PaletteIndex).Raw);
            var frames = SpriteExtractor.Frames(rom, assembly).Frames;
            if (frames.Count != (model == 2 ? 3 : 2))
                throw new InvalidDataException($"Unexpected highway traffic assembly {assembly:X2}.");
            var sheet = SpriteExtractor.ComposeSheet(frames, GraphicsDecoder.Tiles4Bpp(stream.Bytes), palette);
            if (sheet.Frames.Any(f => f.MissingTiles.Length > 0))
                throw new InvalidDataException($"Missing {name} highway traffic tiles.");
            var canvas = sheet.Canvas;
            PngWriter.Write(Path.Combine(output, $"HighwayCar{name}.png"), canvas.Width, canvas.Height, canvas.Pixels);
            models.Add(new
            {
                Name = name,
                Graphics = graphics,
                Assembly = assembly,
                resource.RecordAddress,
                resource.PaletteIndex,
                Palette = palette.Select(c => new int[] { c.R, c.G, c.B, c.A }),
                Frames = sheet.Frames.Select(f => new
                {
                    f.Left, f.Top, f.Width, f.Height, f.Origin,
                    Pieces = frames[f.Index].Parts.SelectMany(p => new[] { p.X, p.Y, p.Size })
                })
            });
        }
        File.WriteAllText(Path.Combine(output, "HighwayCars.json"),
            JsonSerializer.Serialize(new { rom.Sha1, Models = models }) + "\n");
    }
}
