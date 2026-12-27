using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static readonly Lazy<LevelPackage> OstrichArrival = new(() => PalettePackage("X2", 7));

    [Theory]
    [InlineData("Half,Half,Hold", 0x10, BackgroundFollowMode.Hold)]
    [InlineData("Half,Half,Hold", 0x00, BackgroundFollowMode.Half)]
    [InlineData("Half,Half,Hold,Full", 0x10, BackgroundFollowMode.Full)]
    public void X2OstrichArrivalRecoversOnlyTheOmittedBackgroundProgram(
        string modes, int selector, BackgroundFollowMode expected)
    {
        PrepareEventSpawning();
        Set("customLevel", new JsonLevelLoader(OstrichArrival.Value));
        Set("<CurrentStage>k__BackingField", (ushort)7);
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(Checkpoint), typeof(BackgroundFollow) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var point = engine.AddCheckpoint(3, new Box(6056, 792, 1880, 224), (6120, 792),
            (6056, 792), (0, 256), (0, 0), (uint)selector, 8);
        engine.RecordRespawnCheckpoint(point);
        var follow = engine.Entities.Create<BackgroundFollow>(new { CheckpointModes = modes }).Target;
        follow.Reset();
        Assert.Equal(expected, follow.Mode);
        Assert.Equal(new Vector(0, 256), follow.BackgroundCameraPosition);
    }

    [Theory]
    [InlineData(7, false, 4, 3)]
    [InlineData(7, false, 3, 2)]
    [InlineData(7, true, 4, 2)]
    [InlineData(12, true, 4, 2)]
    [InlineData(8, false, 4, 2)]
    public void X2OstrichArrivalCommitsTheRespawnPointOnRoomAdmissionWithoutReloading(
        int stage, bool rematch, int count, int expected)
    {
        PrepareEventSpawning();
        Set("customLevel", new JsonLevelLoader(OstrichArrival.Value));
        Set("<CurrentStage>k__BackingField", (ushort)stage);
        Set("<CurrentResourceState>k__BackingField", new LevelResourceState(9, 0, 2));
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(Checkpoint), typeof(OverdriveOstrich), typeof(BossHealthHUD) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        for (ushort i = 0; i < count; i++)
            engine.AddCheckpoint(i, new Box(0, 0, 512, 224), (64, 0), (0, 0), (0, 0), (0, 0), 0);
        engine.RecordRespawnCheckpoint(engine.Checkpoints[2]);
        var camera = engine.Camera.Origin;
        var player = Target();
        var body = engine.Entities.Create<OverdriveOstrich>(new { Rematch = rematch }).Target;
        body.Control.Initialize((150, 120), rematch);
        var ready = new OverdriveOstrichControl.Input(150, 100, 0, 0, 1, Grounded: true);
        var first = body.Control.Advance(ready, _ => throw new InvalidOperationException(), () => 0);
        Assert.Equal(OverdriveOstrichControl.Request.LockPlayer, first.Room);
        player.InputLocked = true;
        var busy = body.Control.Advance(ready with { RoomBusy = true }, _ => throw new InvalidOperationException(), () => 0);
        Assert.Equal(OverdriveOstrichControl.Request.None, busy.Room);
        Assert.Same(engine.Checkpoints[2].Target, engine.CurrentCheckpoint);
        typeof(OverdriveOstrich).GetMethod("OnThink", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(body, null);
        Assert.Equal(OverdriveOstrichControl.State.Approach, body.Control.Mode);
        Assert.Same(engine.Checkpoints[expected].Target, engine.CurrentCheckpoint);
        Assert.Equal(camera, engine.Camera.Origin);
        Assert.Equal(new LevelResourceState(9, 0, 2), engine.CurrentResourceState);
    }

    private sealed class OstrichArrivalProbe : MMXCore
    {
        internal void Read(ushort stage, byte family, byte id, byte subtype)
        {
            byte[] payload = new byte[0x40000];
            "MEGAMAN X2"u8.CopyTo(payload.AsSpan(0x7FC0));
            payload[0x7FDC] = payload[0x7FDD] = 0xFF;
            Assert.True(LoadNewRom(new MemoryStream(payload)));
            Assert.Equal(2, CheckROM());
            SetLevel(stage, 0);
            eventTable[0].Add(new() { type = 2, eventId = 0x0B, eventSubId = 2 });
            eventTable[1].Add(new() { type = family, eventId = id, eventSubId = subtype });
            LoadCheckpoints();
        }
    }

    [Theory]
    [InlineData(7, 3, 0x35, 0, 4)]
    [InlineData(7, 1, 0x35, 0x40, 3)]
    [InlineData(7, 3, 0x35, 2, 3)]
    [InlineData(7, 3, 0x3E, 0, 3)]
    [InlineData(12, 3, 0x35, 0, 3)]
    public void X2OstrichArrivalExportCountsOnlyTheArenaBody(int stage, int family, int id, int subtype, int count)
    {
        using var probe = new OstrichArrivalProbe();
        probe.Read((ushort)stage, (byte)family, (byte)id, (byte)subtype);
        Assert.Equal(count, probe.CheckpointCount);
    }

    [Fact]
    public void X2OstrichArrivalProvidesTheMissingArenaRecordAndItsReloadResources()
    {
        var package = OstrichArrival.Value;
        string source = package.Entries["checkpoints/checkpoints.json"].GetRawText();
        var loader = new JsonLevelLoader(package);
        Assert.Equal(4, loader.CheckpointCount);
        loader.ValidateCheckpoint(3);
        Assert.Throws<ArgumentOutOfRangeException>(() => loader.ValidateCheckpoint(4));
        Assert.Equal(new LevelResourceState(9, 0, 4), loader.ResourcesFor(2));
        Assert.Equal(new LevelResourceState(0, 0, 2), loader.ResourcesFor(3));
        var selected = package.ForResources(loader.ResourcesFor(3));
        Assert.Equal(package.ForResources(new(9, 0, 2)).Entries["tilemaps/BackgroundTilemap.json"].GetRawText(),
            selected.Entries["tilemaps/BackgroundTilemap.json"].GetRawText());
        var restart = new JsonLevelLoader(selected, package);
        Assert.Equal(4, restart.CheckpointCount);
        PrepareEventSpawning();
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        actions[typeof(Checkpoint).AssemblyQualifiedName!] = new(typeof(Checkpoint)) { Called = true };
        restart.ApplyCheckpoints(engine);
        foreach (var entry in engine.Checkpoints)
        {
            engine.spawnedEntities.Remove(entry.Target);
            FinishSpawn(entry.Target);
        }
        var point = engine.Checkpoints[3].Target;
        Assert.Equal(new Vector(6120, 792), point.CharacterPos);
        Assert.Equal(new Vector(6056, 792), point.CameraPos);
        Assert.Equal(new Box(6056, 792, 1880, 224), point.Hitbox);
        Assert.Equal(new Vector(0, 256), point.BackgroundPos);
        Assert.Equal(Vector.NULL_VECTOR, point.ForceBackground);
        Assert.Equal(0x10u, point.Scroll);
        Assert.Equal(8, point.TeleportCollisionDelay);
        Assert.Equal(source, package.Entries["checkpoints/checkpoints.json"].GetRawText());
    }

    [Theory]
    [InlineData("matched", 4)]
    [InlineData("foreign", 3)]
    [InlineData("disabled", 3)]
    [InlineData("detached", 3)]
    [InlineData("wrong-type", 3)]
    [InlineData("other-role", 3)]
    [InlineData("missing-neighbor", 3)]
    [InlineData("explicit", 4)]
    public void X2OstrichArrivalRetainsAuthoredPointsAndRejectsUnrelatedObjects(string edit, int count)
    {
        var source = OstrichArrival.Value.Entries;
        var records = LevelPackageTests.Fixture();
        foreach (var key in new[] { "level.json", "checkpoints/checkpoints.json" })
            records[key] = JsonNode.Parse(source[key].GetRawText())!;
        var marker = JsonNode.Parse(source["events/native.json"][99].GetRawText())!;
        var body = JsonNode.Parse(source["entities/entities.json"][90].GetRawText())!;
        records["entities/entities.json"] = new JsonArray(body);
        records["events/native.json"] = new JsonArray(marker);
        var index = new JsonArray();
        foreach (int obj in new[] { 1, 9 })
            index.Add(new JsonObject { ["objectTile"] = obj, ["backgroundTile"] = 0, ["palette"] = 2, ["path"] = null });
        records["resources/index.json"] = index;
        var points = records["checkpoints/checkpoints.json"].AsArray();
        switch (edit)
        {
            case "explicit":
                var authored = points[1]!.DeepClone();
                authored["id"] = 3;
                points.Add(authored);
                break;
            case "foreign": records["level.json"]["sourceSha1"] = new string('0', 40); break;
            case "disabled": records["level.json"]["nativeControllers"] = false; break;
            case "detached": marker["x"] = 0; break;
            case "wrong-type": marker["type"] = 1; break;
            case "other-role": marker["subtype"] = 2; break;
            case "missing-neighbor": index.RemoveAt(1); break;
        }
        using var archive = LevelPackageTests.Archive(records);
        var package = LevelPackage.Read(archive);
        var loader = new JsonLevelLoader(package);
        Assert.Equal(count, loader.CheckpointCount);
        Assert.Equal(edit == "matched", package.AvailableResourceStates.Contains(new LevelResourceState(0, 0, 2)));
        if (edit == "explicit") Assert.Equal(loader.ResourcesFor(1), loader.ResourcesFor(3));
    }
}
