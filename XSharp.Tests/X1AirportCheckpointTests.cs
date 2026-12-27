using System.Text.Json.Nodes;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class AirportCheckpointProbe : MMXCore
    {
        internal void Read(ushort stage, byte family, byte id)
        {
            var payload = new byte[0x40000];
            "MEGAMAN X "u8.CopyTo(payload.AsSpan(0x7FC0));
            payload[0x7FDC] = payload[0x7FDD] = 0xFF;
            Assert.True(LoadNewRom(new MemoryStream(payload)));
            Assert.Equal(1, CheckROM());
            SetLevel(stage, 0);
            eventTable[0].Add(new() { type = 2, eventId = 0x0B, eventSubId = 1 });
            eventTable[1].Add(new() { type = family, eventId = id });
            LoadCheckpoints();
        }
    }

    [Theory]
    [InlineData(5, 3, 0x48, 3)]
    [InlineData(5, 0, 0x48, 2)]
    [InlineData(5, 3, 0x50, 2)]
    [InlineData(4, 3, 0x48, 2)]
    public void X1AirportExportCountsTheBoardingCheckpoint(int stage, int family, int id, int count)
    {
        using var probe = new AirportCheckpointProbe();
        probe.Read((ushort)stage, (byte)family, (byte)id);
        Assert.Equal(count, probe.CheckpointCount);
    }

    [Fact]
    public void X1AirportLegacyArchiveProvidesThePhysicalBoardingCheckpoint()
    {
        var package = airport.Value;
        var original = package.Entries["checkpoints/checkpoints.json"].GetRawText();
        var loader = new JsonLevelLoader(package);
        Assert.Equal(3, loader.CheckpointCount);
        loader.ValidateCheckpoint(2);
        Assert.Throws<ArgumentOutOfRangeException>(() => loader.ValidateCheckpoint(3));
        Assert.Equal(new LevelResourceState(4, 0, 1), loader.ResourcesFor(1));
        Assert.Equal(new LevelResourceState(7, 0, 1), loader.ResourcesFor(2));
        var arrival = package.ForResources(loader.ResourcesFor(2));
        Assert.Same(package.ForResources(new(6, 0, 1)), arrival);
        var selected = new JsonLevelLoader(arrival, package);
        Assert.Equal(3, selected.CheckpointCount);
        PrepareEventSpawning();
        InstallAirportCheckpoints(selected);
        var point = engine.Checkpoints[2].Target;
        Assert.Equal(2, point.Point);
        Assert.Equal(new Vector(6800, 0), point.CharacterPos);
        Assert.Equal(new Vector(6672, 0), point.CameraPos);
        Assert.Equal(new Vector(768, 0), point.BackgroundPos);
        Assert.Equal(new Box(6656, 0, 768, 271), point.Hitbox);
        Assert.Equal(16u, point.Scroll);
        Assert.Equal(18, point.TeleportCollisionDelay);
        Assert.Equal(original, package.Entries["checkpoints/checkpoints.json"].GetRawText());
    }

    [Theory]
    [InlineData("explicit", 3)]
    [InlineData("foreign", 2)]
    [InlineData("disabled", 2)]
    [InlineData("detached", 2)]
    [InlineData("wrong-type", 2)]
    [InlineData("missing-neighbor", 2)]
    [InlineData("authored-state", 2)]
    [InlineData("authored-arrival", 2)]
    public void X1AirportCompatibilityRequiresAnUnmodifiedBoardingContract(string edit, int count)
    {
        var source = airport.Value.Entries;
        var records = LevelPackageTests.Fixture();
        foreach (var key in new[] { "level.json", "checkpoints/checkpoints.json" })
            records[key] = JsonNode.Parse(source[key].GetRawText())!;
        var marker = JsonNode.Parse(source["events/native.json"][97].GetRawText())!;
        var point = Assert.Single(source["entities/entities.json"].EnumerateArray(), p =>
            p.GetProperty("ClassName").GetString() == "original_object" &&
            p.GetProperty("Properties").GetProperty("id").GetInt32() == 0x48);
        records["entities/entities.json"] = new JsonArray(JsonNode.Parse(point.GetRawText()));
        records["events/native.json"] = new JsonArray(marker);
        var index = new JsonArray();
        foreach (int obj in new[] { 0, 4, 6, 8 })
            index.Add(new JsonObject { ["objectTile"] = obj, ["backgroundTile"] = 0,
                ["palette"] = obj == 0 ? 0 : 1, ["path"] = null });
        records["resources/index.json"] = index;
        var points = records["checkpoints/checkpoints.json"].AsArray();
        switch (edit)
        {
            case "explicit":
                var authored = points[1]!.DeepClone();
                authored["id"] = 2;
                points.Add(authored);
                break;
            case "foreign": records["level.json"]["sourceSha1"] = new string('0', 40); break;
            case "disabled": records["level.json"]["nativeControllers"] = false; break;
            case "detached": marker["x"] = 0; break;
            case "wrong-type": marker["type"] = 0; break;
            case "missing-neighbor": index.RemoveAt(3); break;
            case "authored-state":
            case "authored-arrival":
                index.Add(new JsonObject { ["objectTile"] = 7, ["backgroundTile"] = 0,
                    ["palette"] = edit == "authored-arrival" ? 1 : 0, ["path"] = null });
                break;
        }
        using var archive = LevelPackageTests.Archive(records);
        var package = LevelPackage.Read(archive);
        Assert.Equal(edit == "authored-arrival", package.AvailableResourceStates.Contains(new LevelResourceState(7, 0, 1)));
        var loader = new JsonLevelLoader(package);
        Assert.Equal(count, loader.CheckpointCount);
        if (edit == "explicit")
            Assert.Equal(loader.ResourcesFor(1), loader.ResourcesFor(2));
    }

    private void InstallAirportCheckpoints(JsonLevelLoader loader)
    {
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        var type = typeof(Checkpoint);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        loader.ApplyCheckpoints(engine);
    }
}
