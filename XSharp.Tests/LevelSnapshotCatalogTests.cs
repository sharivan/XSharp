using System.Reflection;
using XSharp.Engine.IO;
using XSharp.LevelSandbox;
using Xunit;

namespace XSharp.Tests;

/// <summary>Compare prepared atlases with a fresh build from each package in the sandbox catalog.</summary>
public sealed class LevelSnapshotCatalogTests
{
    private const string DirectoryVariable = "XSHARP_TEST_LEVEL_CATALOG";

    private sealed class CatalogFactAttribute : FactAttribute
    {
        public CatalogFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(DirectoryVariable)))
                Skip = "Set " + DirectoryVariable + " to the sandbox Levels directory.";
        }
    }

    [CatalogFact]
    public void EveryLayoutKeepsItsPalettePixelsAndOffsetsAcrossSnapshots()
    {
        var catalog = new SandboxLevelCatalog(Environment.GetEnvironmentVariable(DirectoryVariable)!);
        Assert.NotEmpty(catalog.Levels);
        foreach (var level in catalog.Levels)
        {
            var package = LevelPackage.Read(level.Path).ForStageVariant(level.Variant, null);
            var loader = new JsonLevelLoader(package);
            loader.PrepareSnapshotAtlases();
            var field = typeof(JsonLevelLoader).GetField("snapshotAtlases", BindingFlags.Instance | BindingFlags.NonPublic)!;
            var prepared = Assert.IsType<Dictionary<LevelPackage, Dictionary<string, LevelAtlas>>>(field.GetValue(loader));
            var states = package.AvailableResourceStates.Select(package.ForResources).Distinct().ToArray();
            Assert.Equal(states.Length, prepared.Count);
            Assert.NotEmpty(prepared[package]);
            foreach (var (name, layout) in prepared[package])
            {
                // Determine the shared map-zero reservation from independent
                // constructors, including changes to the palette alpha.
                var fresh = states.ToDictionary(s => s, s => new LevelAtlas(s, layout.MapOffsets.Keys));
                bool reserve = fresh.Values.Any(atlas => atlas.ReservesEmptyMap);
                foreach (var (state, atlas) in fresh)
                {
                    var expected = reserve && !atlas.ReservesEmptyMap
                        ? new LevelAtlas(state, layout.MapOffsets.Keys, true) : atlas;
                    var actual = prepared[state][name];
                    Assert.Equal(expected.PaletteName, actual.PaletteName);
                    Assert.Equal(expected.ReservesEmptyMap, actual.ReservesEmptyMap);
                    Assert.Equal(expected.MapCount, actual.MapCount);
                    Assert.Equal(expected.MapOffsets.ToArray(), actual.MapOffsets.ToArray());
                    Assert.True(expected.Pixels.AsSpan().SequenceEqual(actual.Pixels),
                        $"Changed pixels in {level.Game} {level.Stage} {level.Variant} {name}.");
                }
            }
        }
    }
}
