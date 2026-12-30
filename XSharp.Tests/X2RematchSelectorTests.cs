using System.Text.Json.Nodes;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.LevelSandbox;
using Xunit;

namespace XSharp.Tests;

public sealed class X2RematchSelectorTests
{
    private sealed class RematchSourceFact : FactAttribute
    {
        public RematchSourceFact()
        {
            if (!typeof(LevelPackage).Assembly.GetManifestResourceNames().Contains("Levels/X2/RematchRooms.bin"))
                Skip = "Build with the supported X2 checkpoint rows for the legacy export.";
        }
    }

    private static string Levels => Path.Combine(NativeLevelAnimationTests.Root, "XSharp.LevelSandbox", "Assets", "Levels");

    [RematchSourceFact]
    public void TheCatalogAndOpenFileOfferTheEntranceAndHubButKeepEightInternalDestinations()
    {
        string root = Levels;
        string path = NativeStageFiles.Resolve(Path.Combine(root, "X2", "12.xlevel"));
        var catalog = new SandboxLevelCatalog(root);
        var listed = Assert.IsType<SandboxLevel>(catalog.Find(path));
        var opened = new SandboxLevelCatalog(Path.Combine(root, "X2")).AddFile(path);
        var loader = new JsonLevelLoader(LevelPackage.Read(path));
        Assert.Equal(10, loader.CheckpointCount);
        foreach (var entry in new[] { listed, opened })
        {
            Assert.Equal(OriginalGame.X2, entry.Game);
            Assert.Equal(12, entry.Stage);
            Assert.Equal(2, entry.CheckpointCount);
            Assert.True(entry.HasCheckpoint(0));
            Assert.True(entry.HasCheckpoint(1));
            for (ushort i = 2; i < 10; i++)
            {
                loader.ValidateCheckpoint(i);
                Assert.False(entry.HasCheckpoint(i));
            }
        }
    }

    [Theory]
    [InlineData("native", true)]
    [InlineData("custom", false)]
    [InlineData("foreign", false)]
    [InlineData("no-pad", false)]
    public void OnlyANativeDirectoryWithAllNinePadsReservesInternalDestinations(string variant, bool expected)
    {
        var root = LevelPackage.Read(NativeStageFiles.Resolve(Path.Combine(Levels, "X2", "12.xlevel")));
        var records = LevelPackageTests.Fixture();
        foreach (var key in new[] { "level.json", "checkpoints/checkpoints.json", "events/native.json",
            "resources/index.json", "palettes/ForegroundPalette.json", "palettes/BackgroundPalette.json" })
            records[key] = JsonNode.Parse(root.Entries[key].GetRawText())!;
        var points = records["checkpoints/checkpoints.json"].AsArray();
        while (points.Count < 10)
        {
            var next = points[0]!.DeepClone();
            next["id"] = points.Count;
            points.Add(next);
        }
        if (variant == "custom") points[1]!.AsObject().Remove("nativeRecord");
        if (variant == "foreign") records["level.json"]["sourceSha1"] = new string('0', 40);
        if (variant == "no-pad") records["events/native.json"][3]!["id"] = 0x41;
        using var archive = LevelPackageTests.Archive(records);
        var level = LevelPackage.Read(archive);
        Assert.Equal(expected, level.HasX2RematchHub);
        Assert.Equal(10, level.Entries["checkpoints/checkpoints.json"].GetArrayLength());
    }
}
