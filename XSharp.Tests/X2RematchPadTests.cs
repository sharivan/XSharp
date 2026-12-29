using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static LevelPackage RematchPadPackage(bool native = true, bool markers = true, ushort stage = 12,
        bool includeExit = true)
    {
        using var source = OpenCameraPackage("12", "X2");
        var fixture = LevelPackageTests.Fixture();
        foreach (string name in new[] { "level.json", "events/native.json" })
        {
            using var stream = source.GetEntry(name)!.Open();
            fixture[name] = JsonNode.Parse(stream)!;
        }
        fixture["level.json"]["nativeControllers"] = native;
        fixture["level.json"]["stageId"] = stage;
        // Exercise the same rows with a foreign selector and its neighbors.
        var records = fixture["events/native.json"].AsArray();
        var pads = records.Where(row => row!["type"]!.GetValue<int>() == 1 &&
            row["id"]!.GetValue<int>() == 0x40).ToArray();
        Assert.Equal(9, pads.Length);
        var exit = Assert.Single(records.Where(row => row!["type"]!.GetValue<int>() == 0 &&
            row["id"]!.GetValue<int>() == 14));
        if (!includeExit)
            records.Remove(exit);
        if (!markers)
            foreach (var row in pads) records.Remove(row);
        foreach (int selector in new[] { 0, 10, 0x89 })
        {
            var neighbor = pads[0]!.DeepClone();
            neighbor["subtype"] = selector;
            records.Add(neighbor);
        }
        using var archive = LevelPackageTests.Archive(fixture);
        return LevelPackage.Read(archive);
    }

    [Theory]
    [InlineData(true, 12, 9)]
    [InlineData(false, 12, 0)]
    [InlineData(true, 11, 0)]
    public void X2RematchPadMarkersAreRegisteredOnlyForTheNineTransportSelectors(bool native, ushort stage, int expected)
    {
        int Count(bool markers) => LevelEntityLoader.Prepare(RematchPadPackage(native, markers, stage)).Count;
        Assert.Equal(expected, Count(true) - Count(false));
    }

    [Theory]
    [InlineData(true, 12, 1)]
    [InlineData(false, 12, 0)]
    [InlineData(true, 11, 0)]
    public void X2RematchAllClearIsASeparatePlacementInTheHub(bool native, ushort stage, int expected)
    {
        int Count(bool exit) => LevelEntityLoader.Prepare(RematchPadPackage(native, false, stage, exit)).Count;
        Assert.Equal(expected, Count(true) - Count(false));
    }
}
