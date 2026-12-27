using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void IntroCarrierCheckpointRequiresTheOriginalPlacementAndNeverOverridesAuthoredPoints()
    {
        // Use the shipped identities with a tiny map and an in-package graphics state.
        var source = IntroCheckpointPackage().Entries;
        var carrier = source["entities/entities.json"].EnumerateArray().Single(e =>
            e.GetProperty("ClassName").GetString() == "logic_road_attacker_carrier");
        var native = source["events/native.json"].EnumerateArray().Single(e =>
            e.GetProperty("type").GetInt32() == 2 && e.GetProperty("id").GetInt32() == 0x0E);
        var fixture = LevelPackageTests.Fixture();
        var header = fixture["level.json"];
        header["game"] = "X1";
        header["stageId"] = 0;
        header["id"] = "X1/00";
        header["sourceSha1"] = source["level.json"].GetProperty("sourceSha1").GetString();
        var definitions = source["checkpoints/checkpoints.json"];
        var points = new JsonArray(JsonNode.Parse(definitions[0].GetRawText()), JsonNode.Parse(definitions[1].GetRawText()));
        fixture["checkpoints/checkpoints.json"] = points;

        JsonLevelLoader Load()
        {
            using var archive = LevelPackageTests.Archive(fixture);
            return new JsonLevelLoader(LevelPackage.Read(archive));
        }

        fixture["resources/index.json"] = JsonNode.Parse("""
            [{"objectTile":7,"backgroundTile":1,"palette":3,"path":null}]
            """)!;
        Assert.Equal(2, Load().CheckpointCount);
        fixture["events/native.json"] = new JsonArray(JsonNode.Parse(native.GetRawText()));
        Assert.Equal(2, Load().CheckpointCount);
        fixture["entities/entities.json"].AsArray().Add(JsonNode.Parse(carrier.GetRawText()));
        Assert.Equal(3, Load().CheckpointCount);
        header["nativeControllers"] = false;
        Assert.Equal(2, Load().CheckpointCount);
        header["nativeControllers"] = true;
        header["id"] = "custom";
        Assert.Equal(2, Load().CheckpointCount);
        header["id"] = "X1/00";

        var authored = points[1]!.DeepClone();
        authored["id"] = 2;
        points.Add(authored);
        var explicitLoader = Load();
        Assert.Equal(3, explicitLoader.CheckpointCount);
        Assert.Equal(new LevelResourceState(5, 0, 1), explicitLoader.ResourcesFor(2));
        points.RemoveAt(2);
        fixture.Remove("resources/index.json");
        Assert.Equal(2, Load().CheckpointCount);
    }
}
