using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static LevelPackage X2HunterPanelPackage(int stage, bool native, bool includePanels, bool withBody)
    {
        using var source = OpenCameraPackage(stage.ToString("00"), "X2");
        var fixture = LevelPackageTests.Fixture();
        foreach (string name in new[] { "level.json", "events/native.json" })
        {
            using var stream = source.GetEntry(name)!.Open();
            fixture[name] = JsonNode.Parse(stream)!;
        }
        fixture["level.json"]["nativeControllers"] = native;
        var records = fixture["events/native.json"].AsArray();
        foreach (var row in records.ToArray())
        {
            int type = row!["type"]!.GetValue<int>(), id = row["id"]!.GetValue<int>();
            if (!includePanels && type == 0 && id == 0x11 || !withBody && type == 3 && id == 0x36)
                records.Remove(row);
        }
        using var archive = LevelPackageTests.Archive(fixture);
        return LevelPackage.Read(archive);
    }

    [Theory]
    [InlineData(1, true, true, 1)]
    [InlineData(2, true, true, 1)]
    [InlineData(3, true, true, 0)]
    [InlineData(4, true, true, 1)]
    [InlineData(5, true, true, 2)]
    [InlineData(6, true, true, 1)]
    [InlineData(7, true, true, 1)]
    [InlineData(8, true, true, 1)]
    [InlineData(1, false, true, 0)]
    [InlineData(5, true, false, 0)]
    public void X2HunterPanelsFollowTheNativeRoomAndStaySeparateFromOrdinaryDoors(
        int stage, bool native, bool body, int expected)
    {
        int Count(bool panels) => LevelEntityLoader.Prepare(X2HunterPanelPackage(stage, native, panels, body)).Count;
        Assert.Equal(expected, Count(true) - Count(false));
    }
}
