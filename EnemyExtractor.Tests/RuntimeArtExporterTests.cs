using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class RuntimeArtExporterTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "xsharp-art-" + Guid.NewGuid().ToString("N"));
    private string Recipe => Path.Combine(root, "recipes.json");
    public RuntimeArtExporterTests()
    {
        string packet = Path.Combine(root, "x1", "01-test");
        Directory.CreateDirectory(packet);
        var frames = new[] { new { index = 0, left = 0, top = 0, width = 8, height = 8, origin = new[] { 4, 4 }, missing_tiles = Array.Empty<int>() } };
        File.WriteAllText(Path.Combine(packet, "sprites-diagnostic-grayscale.json"), JsonSerializer.Serialize(frames));
        PngWriter.Write(Path.Combine(packet, "sprites-diagnostic-grayscale.png"), 8, 8, new byte[8 * 8 * 4]);
        var hashes = Directory.GetFiles(packet).ToDictionary(p => Path.GetFileName(p)!, p => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))));
        File.WriteAllText(Path.Combine(packet, "manifest.json"), JsonSerializer.Serialize(new
        {
            game = "x1",
            event_id = 1,
            rom_sha1 = new string('A', 40),
            diagnostics = new[] { "Diagnostic palette" },
            artifacts_sha256 = hashes
        }));
        WriteRecipe("x1/01-test", 0);
    }
    private void WriteRecipe(string packet, int frame)
    {
        File.WriteAllText(Recipe, JsonSerializer.Serialize(new[] { new RuntimeArtRequest("TestEnemy", packet, "sprites-diagnostic-grayscale", [frame], [frame], [frame], [], [-4, -4, 4, 4]) }));
    }

    [Fact]
    public void RejectsMixedOriginalGameDynamicLayoutsBeforeCreatingOutput()
    {
        var request = new RuntimeArtRequest("TestEnemy", "x1/01-test", "sprites-diagnostic-grayscale",
            [0], [0], [0], [], [-4, -4, 4, 4], X1DynamicTileTable: 0x85A800, X2DynamicTileTable: 0x05A800);
        File.WriteAllText(Recipe, JsonSerializer.Serialize(new[] { request }));
        string output = Path.Combine(root, "out");
        Assert.Throws<InvalidDataException>(() => RuntimeArtExporter.Export(root, Recipe, output));
        Assert.False(Directory.Exists(output));
    }
    [Fact]
    public void ExportsNativeGeometryAndMatchingDiagnosticPalette()
    {
        string output = Path.Combine(root, "out");
        Assert.Equal(1, RuntimeArtExporter.Export(root, Recipe, output));
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(output, "TestEnemy.json")));
        Assert.Equal(16, doc.RootElement.GetProperty("Palette")[1][0].GetInt32());
        Assert.Equal(4, doc.RootElement.GetProperty("Frames")[0].GetProperty("OriginX").GetInt32());
        Assert.True(File.Exists(Path.Combine(output, "TestEnemy.png")));
    }
    [Fact]
    public void RejectsTamperedPacketsBeforeWritingResources()
    {
        File.AppendAllText(Path.Combine(root, "x1/01-test/sprites-diagnostic-grayscale.json"), " ");
        Assert.Throws<InvalidDataException>(() => RuntimeArtExporter.Export(root, Recipe, Path.Combine(root, "out")));
        Assert.False(Directory.Exists(Path.Combine(root, "out")));
    }
    [Fact]
    public void RejectsMissingFramesAndEscapingPackets()
    {
        WriteRecipe("x1/01-test", 1);
        Assert.Throws<InvalidDataException>(() => RuntimeArtExporter.Export(root, Recipe, Path.Combine(root, "out")));
        WriteRecipe("../elsewhere", 0);
        Assert.Throws<InvalidDataException>(() => RuntimeArtExporter.Export(root, Recipe, Path.Combine(root, "out")));
    }

    [Fact]
    public void RebuildsBiasedTilesFromCheckedOriginalArtifactsWithoutGuessingAPalette()
    {
        string packet = Path.Combine(root, "x1/01-test");
        byte[] raw = new byte[32];
        for (int y = 0; y < 8; y++)
            raw[y * 2] = 255;
        File.WriteAllBytes(Path.Combine(packet, "tiles.4bpp"), raw);
        File.WriteAllText(Path.Combine(packet, "assembly.json"), JsonSerializer.Serialize(new[] { new SpriteFrame(0, 0, new[] { new SpritePart(0, 0, 64, 0, 8) }) }));
        var hashes = Directory.GetFiles(packet).Where(p => Path.GetFileName(p) != "manifest.json")
            .ToDictionary(p => Path.GetFileName(p)!, p => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))));
        var rom = new RomImage(new byte[0x80000], RomImage.Profiles[0]);
        File.WriteAllText(Path.Combine(packet, "manifest.json"), JsonSerializer.Serialize(new
        {
            game = "x1",
            event_id = 1,
            graphics_id = 0,
            rom_sha1 = rom.Sha1,
            diagnostics = Array.Empty<string>(),
            artifacts_sha256 = hashes
        }));
        File.WriteAllText(Recipe, JsonSerializer.Serialize(new[] { new RuntimeArtRequest("TestEnemy", "x1/01-test", "sprites-diagnostic-grayscale", [0], [0], [0], [], [-4, -4, 4, 4], TileBias: 64) }));
        Assert.Throws<InvalidDataException>(() => RuntimeArtExporter.Export(root, Recipe, Path.Combine(root, "out")));
        Assert.Equal(1, RuntimeArtExporter.Export(root, Recipe, Path.Combine(root, "out"), rom));
        byte[] rebuilt = File.ReadAllBytes(Path.Combine(root, "out/TestEnemy.png"));
        Assert.NotEqual(File.ReadAllBytes(Path.Combine(packet, "sprites-diagnostic-grayscale.png")), rebuilt);
    }
    public void Dispose()
    {
        Directory.Delete(root, true);
    }
}
