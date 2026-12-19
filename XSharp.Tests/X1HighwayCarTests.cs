using XSharp.Enemies.X1;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X1HighwayCarTests
{
    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to the pinned local original ROM.";
        }
    }

    [Fact]
    public void TrafficModelsRetainAllSevenAssemblyOriginsAndObjectCounts()
    {
        var models = HighwayCar.Models;
        Assert.Equal(["Standard", "Compact", "Damaged"], models.Select(model => model.Name));
        Assert.All(models, model => Assert.Equal(16, model.Palette.Length));
        (int, int, int, int, int)[] expected =
        [
            (80, 36, 44, 17, 23), (80, 37, 44, 18, 26),
            (106, 46, 57, 22, 41), (106, 47, 57, 23, 41),
            (80, 48, 41, 25, 24), (80, 49, 41, 26, 26), (80, 48, 41, 25, 26)
        ];
        Assert.Equal(expected, models.SelectMany(m => m.Frames).Select(f =>
            (f.Width, f.Height, f.Origin[0], f.Origin[1], f.Pieces.Length / 3)));
    }

    [SourceRomFact]
    public void RebuiltTrafficAssetsMatchEmbeddedResources()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        var folder = Directory.CreateTempSubdirectory("xsharp-highway-");
        try
        {
            X1HighwayCarArtExporter.Export(rom, folder.FullName);
            foreach (var file in new[] { "HighwayCars.json", "HighwayCarStandard.png",
                         "HighwayCarCompact.png", "HighwayCarDamaged.png" })
            {
                using var embedded = typeof(HighwayCar).Assembly.GetManifestResourceStream(
                    "XSharp.Enemies.X1.Assets.Enemies." + file);
                Assert.NotNull(embedded);
                var path = Path.Combine(folder.FullName, file);
                if (file.EndsWith(".json"))
                {
                    using var reader = new StreamReader(embedded);
                    Assert.Equal(File.ReadAllText(path), reader.ReadToEnd().ReplaceLineEndings("\n"));
                }
                else
                {
                    using var bytes = new MemoryStream();
                    embedded.CopyTo(bytes);
                    Assert.Equal(File.ReadAllBytes(path), bytes.ToArray());
                }
            }
        }
        finally
        {
            folder.Delete(true);
        }
    }
}
