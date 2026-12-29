using System.Text.Json.Nodes;
using System.Reflection;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public sealed class X3DopplerRoomTests
{
    private sealed class DopplerCheckpointProbe : MMXCore
    {
        public void Load(ushort stage, byte type, byte pad)
        {
            byte[] payload = new byte[0x80000];
            "MEGAMAN X3"u8.CopyTo(payload.AsSpan(0x7FC0));
            payload[0x7FDC] = payload[0x7FDD] = 0xFF;
            Assert.True(LoadNewRom(new MemoryStream(payload)));
            Assert.Equal(3, CheckROM());
            SetLevel(stage, 0);
            eventTable[0].Add(new() { type = 2, eventId = 0x0B, eventSubId = 2 });
            eventTable[1].Add(new() { type = type, eventId = 0x0D, eventSubId = pad });
            LoadCheckpoints();
        }
    }

    [Theory]
    [InlineData(12, 0, 1, 9)]
    [InlineData(12, 0, 8, 9)]
    [InlineData(12, 0, 0, 3)]
    [InlineData(12, 0, 9, 3)]
    [InlineData(12, 3, 1, 3)]
    [InlineData(11, 0, 1, 3)]
    public void ExportReadsTheAdditionalRoomPointersOnlyForDopplerPads(ushort stage, byte type, byte pad, int count)
    {
        using var probe = new DopplerCheckpointProbe();
        probe.Load(stage, type, pad);
        Assert.Equal(count, probe.CheckpointCount);
    }

    [Fact]
    public void DopplerSelectionIsOptionalInExistingSessionsAndCannotReferToACompletedRoom()
    {
        static DemoGameManager NewSession() => new("doppler", new LevelDefinition("stage", () => new MemoryStream()));
        var session = NewSession();
        string original = session.CaptureState();
        Assert.DoesNotContain("Doppler", original);
        session.Context.DopplerCompletionMask = 0x55;
        session.Context.DopplerPad = 8;
        var restored = NewSession();
        restored.RestoreState(session.CaptureState());
        Assert.Equal(0x55, restored.Context.DopplerCompletionMask);
        Assert.Equal(8, restored.Context.DopplerPad);
        foreach (byte invalid in new byte[] { 1, 7, 9, 255 })
        {
            session.Context.DopplerPad = invalid;
            Assert.Throws<InvalidDataException>(() => restored.RestoreState(session.CaptureState()));
            Assert.Equal(8, restored.Context.DopplerPad);
        }
        restored.RestoreState(original);
        Assert.Equal(0, restored.Context.DopplerCompletionMask);
        Assert.Equal(0, restored.Context.DopplerPad);
        Assert.Equal(original, restored.CaptureState());
    }

    [Fact]
    public void DopplerThresholdsIncludeBothEdgesOfTheStandingPlayerBox()
    {
        const int x = 864, y = 1230;
        for (int dx = -10; dx <= 10; dx++)
        for (int dy = -36; dy <= 38; dy++)
            Assert.Equal(dx is >= -8 and <= 8 && dy is >= -33 and <= 35,
                DopplerPad.Touches((x, y), new Box(x + dx - 6, y + dy - 15, 12, 28)));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DopplerMovementRetainsThePreviousCoordinateAtBothCounterTransitions(bool odd)
    {
        int x = 0;
        for (int visit = 1; visit <= 48; visit++, odd = !odd)
        {
            var movement = DopplerPad.Motion(visit, odd);
            Assert.Equal(visit == 24, movement.Hide);
            Assert.Equal(visit == 48, movement.Transfer);
            if (visit is 24 or 48)
            {
                Assert.Null(movement.Offset);
                Assert.Equal((odd ? 1 : -1) * (visit == 24 ? 23 : 24), x);
            }
            else
            {
                x = (odd ? -1 : 1) * System.Math.Min(visit, 24);
                Assert.Equal(x, movement.Offset);
            }
        }
    }
}

public partial class CommonEnemyIntegrationTests
{
    private static readonly Lazy<LevelPackage> DopplerHubStage = new(() => PalettePackage("X3", 12));

    [Fact]
    public void LegacyDopplerRoomsHaveTheirOwnResourceSelectorsAndLeaveTheSourceUnchanged()
    {
        var root = DopplerHubStage.Value;
        var original = root.Entries["checkpoints/checkpoints.json"].GetRawText();
        Assert.True(JsonLevelLoader.HasLegacyDopplerRooms(root));
        Assert.False(JsonLevelLoader.HasLegacyDopplerRooms(PalettePackage("X3", 11)));
        var loader = new JsonLevelLoader(root);
        Assert.Equal(9, loader.CheckpointCount);
        loader.ValidateCheckpoint(8);
        Assert.Throws<ArgumentOutOfRangeException>(() => loader.ValidateCheckpoint(9));
        var selected = new JsonLevelLoader(root.ForResources(loader.ResourcesFor(7)), root);
        Assert.Equal(9, selected.CheckpointCount);
        PrepareEventSpawning();
        InstallIntroCheckpoints(selected);
        (int Left, int Top)[] rooms = [(3840, 1024), (3328, 1024), (3072, 1024), (2816, 1024), (2560, 1280), (3840, 768)];
        for (ushort point = 3; point <= 8; point++)
        {
            var (left, top) = rooms[point - 3];
            var checkpoint = engine.Checkpoints[point].Target;
            bool buffalo = point == 4;
            Assert.Equal(point, checkpoint.Point);
            Assert.Equal(new Vector(left + 48, top), checkpoint.CharacterPos);
            Assert.Equal(new Vector(left, top), checkpoint.CameraPos);
            Assert.Equal(buffalo ? new Vector(1280, 512) : new Vector(256, 256), checkpoint.BackgroundPos);
            Assert.Equal(buffalo ? new Vector(-384, 0) : new Vector(128, 0), checkpoint.ForceBackground);
            Assert.Equal(new Box(left, top, buffalo ? 512 : 256, 224), checkpoint.Hitbox);
            Assert.Equal(0u, checkpoint.Scroll);
            Assert.Equal(12, checkpoint.TeleportCollisionDelay);
            Assert.Equal(point == 7 ? new LevelResourceState(16, 0, 2) : new LevelResourceState(2, 0, 0),
                selected.ResourcesFor(point));
        }
        Assert.Equal(original, root.Entries["checkpoints/checkpoints.json"].GetRawText());
    }

    [Theory]
    [InlineData("complete", 9)]
    [InlineData("explicit", 4)]
    [InlineData("foreign", 3)]
    [InlineData("disabled", 3)]
    [InlineData("missing-pad", 3)]
    [InlineData("duplicate-pad", 3)]
    [InlineData("detached", 3)]
    [InlineData("wrong-type", 3)]
    [InlineData("missing-neighbor", 3)]
    [InlineData("authored-selector", 3)]
    public void LegacyDopplerRoomsRequireTheNativeControllerAndPreserveAuthoredPoints(string edit, int count)
    {
        var source = DopplerHubStage.Value.Entries;
        var records = LevelPackageTests.Fixture();
        foreach (string key in new[] { "level.json", "checkpoints/checkpoints.json" })
            records[key] = JsonNode.Parse(source[key].GetRawText())!;
        var bosses = new JsonArray();
        foreach (var body in source["entities/entities.json"].EnumerateArray())
            if (body.GetProperty("ClassName").GetString() == "original_object" &&
                body.GetProperty("Properties").GetProperty("id").GetInt32() is >= 0x52 and <= 0x59)
                bosses.Add(JsonNode.Parse(body.GetRawText()));
        records["entities/entities.json"] = bosses;
        var markers = new JsonArray();
        foreach (var marker in source["events/native.json"].EnumerateArray())
        {
            int id = marker.GetProperty("id").GetInt32();
            int type = marker.GetProperty("type").GetInt32();
            if (type == 3 && id is >= 0x52 and <= 0x59 || type == 0 && id == 13)
                markers.Add(JsonNode.Parse(marker.GetRawText()));
        }
        records["events/native.json"] = markers;
        var states = new JsonArray();
        foreach (var (obj, palette) in new[] { (1, 0), (2, 0), (3, 0), (2, 2), (3, 2) })
            if (edit != "missing-neighbor" || (obj, palette) != (3, 2))
                states.Add(new JsonObject { ["objectTile"] = obj, ["backgroundTile"] = 0,
                    ["palette"] = palette, ["path"] = null });
        records["resources/index.json"] = states;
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
            case "missing-pad": markers.RemoveAt(0); break;
            case "duplicate-pad": markers.Add(markers[0]!.DeepClone()); break;
            case "detached": bosses[0]!["Properties"]!["origin"]!["x"] = "200"; break;
            case "wrong-type": markers[0]!["type"] = 3; break;
            case "authored-selector":
                states.Add(new JsonObject { ["objectTile"] = 16, ["backgroundTile"] = 0,
                    ["palette"] = 1, ["path"] = null });
                break;
        }

        using var file = LevelPackageTests.Archive(records);
        var package = LevelPackage.Read(file);
        Assert.Equal(edit == "complete", package.AvailableResourceStates.Contains(new LevelResourceState(16, 0, 2)));
        var loader = new JsonLevelLoader(package);
        Assert.Equal(count, loader.CheckpointCount);
        if (edit == "explicit") Assert.Equal(loader.ResourcesFor(1), loader.ResourcesFor(3));
    }

    private void PrepareDopplerHub()
    {
        PrepareEventSpawning();
        EncounterTerrain(DopplerHubStage.Value, new Box(800, 1280, 144, 128));
        engine.Content.RegisterModule(new X3BossesModule());
        foreach (Type type in new[] { typeof(DopplerPad), typeof(DopplerHubPatch), typeof(DopplerRejectedCandidate), typeof(BossHealthHUD),
            typeof(BlastHornet), typeof(BlizzardBuffalo), typeof(ToxicSeahorse), typeof(NeonTiger), typeof(VoltCatfish),
            typeof(GravityBeetle), typeof(TunnelRhino), typeof(CrushCrawfish) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new(type) { Called = true };
    }

    [Fact]
    public void EveryDopplerRetryRebuildsThePanelStateFromTheArrivingRoom()
    {
        PrepareDopplerHub();
        Set("respawning", true);
        for (ushort point = 0; point <= 8; point++)
        foreach (bool gameOver in new[] { false, true })
        {
            Set("gameOver", gameOver);
            engine.DopplerCompletionMask = 0x7F;
            engine.InitializeDopplerHubDoors();
            Assert.True(engine.DopplerHubLocked);
            Assert.Equal(gameOver || point == 0 ? point : (ushort)1, engine.PrepareDopplerProgress(12, point));
            Assert.Equal(gameOver ? 0 : 0x7F, engine.DopplerCompletionMask);
            Assert.False(engine.DopplerHubLocked);
        }
    }

    [Fact]
    public void ARejectedHubReturnKeepsTheRematchAndItsTrack()
    {
        PrepareDopplerHub();
        var route = DopplerRoute.Select(8)!.Value;
        Set("customCheckpoint", (ushort)route.Checkpoint);
        engine.ActiveDopplerRematch = route;
        engine.DopplerCompletionMask = 0x7F;
        PrepareFacingSprite<Boss>("X3.CrushCrawfish", "Body", 1);
        Get<Dictionary<string, int>>("precachedPalettesByName")["X3.CrushCrawfish"] = 0;
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, route.Actor, engine, 0, (2944, 1152), out var placed));
        var actor = Assert.IsType<CrushCrawfish>(placed);
        var player = Target();
        int commands = 0;
        engine.NativeMusicRequested += (_, _) => commands++;
        var pending = new RoomTransferProbe(() => Assert.Fail());
        Assert.True(engine.RequestRoomTransfer(pending));
        typeof(BaseEngine).GetMethod("FinishDopplerRematch", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(engine, [actor, player]);
        Assert.Same(pending, Get<IRoomTransferSource>("pendingTransport"));
        Assert.Equal(0, commands);
        Assert.Equal(0x7F, engine.DopplerCompletionMask);
        Assert.Equal(route, engine.ActiveDopplerRematch);
    }

    [Fact]
    public void RespawnKeepsCompletedRoomsButNewSessionsAndLevelChangesDoNot()
    {
        PrepareDopplerHub();
        var manager = new DemoGameManager("doppler", new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.DopplerCompletionMask = 0xF0;
        engine.ActiveDopplerRematch = DopplerRoute.Select(3);
        Assert.Equal(0xF0, manager.Context.DopplerCompletionMask);
        Assert.Equal(3, manager.Context.DopplerPad);
        Set("respawning", true);
        engine.PrepareDopplerProgress(12, 0);
        Assert.Null(engine.ActiveDopplerRematch);
        Assert.Equal(0xF0, engine.DopplerCompletionMask);
        Set("respawning", false);
        engine.PrepareDopplerProgress(12, 0);
        Assert.Equal(0, engine.DopplerCompletionMask);
        engine.DopplerCompletionMask = 0xFF;
        engine.PrepareDopplerProgress(11, 1);
        Assert.Equal(0, engine.DopplerCompletionMask);
        Assert.Equal(0, manager.Context.DopplerPad);
    }

    [Theory]
    [InlineData(1, 3, 4, 0x53, typeof(BlastHornet))]
    [InlineData(2, 4, 5, 0x52, typeof(BlizzardBuffalo))]
    [InlineData(3, 6, 7, 0x57, typeof(ToxicSeahorse))]
    [InlineData(4, 6, 11, 0x56, typeof(NeonTiger))]
    [InlineData(5, 5, 8, 0x58, typeof(VoltCatfish))]
    [InlineData(6, 6, 6, 0x59, typeof(GravityBeetle))]
    [InlineData(7, 8, 10, 0x55, typeof(TunnelRhino))]
    [InlineData(8, 6, 9, 0x54, typeof(CrushCrawfish))]
    public void DopplerRoomRequiresBothSelectorsAndPreservesTheOrderOfRejectedSlots(
        byte pad, byte point, byte room, byte actor, Type expected)
    {
        PrepareDopplerHub();
        string sheetName = "X3." + expected.Name;
        PrepareFacingSprite<Boss>(sheetName, "Body", 1);
        if (expected == typeof(BlastHornet))
            Get<List<SpriteSheet>>("spriteSheets").Last().AddFrameSquence("Wings")
                .AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        Get<Dictionary<string, int>>("precachedPalettesByName")[sheetName] = 0;
        var route = new DopplerRoute(pad, point, room, actor);
        Assert.Equal(route, DopplerRoute.Select(pad));
        Assert.Equal(route, DopplerRoute.ForActor(actor));
        Set("customCheckpoint", (ushort)point);
        Sprite? Place(ushort id, ushort variant = 0)
        {
            Assert.True(engine.Content.TryCreate(OriginalGame.X3, id, engine, variant, (2944, 1152), out var placed));
            return placed;
        }
        Assert.Null(Place(actor));
        engine.ActiveDopplerRematch = route;
        Assert.Null(Place(actor, 1));
        Set("customCheckpoint", (ushort)7);
        Assert.Null(Place(actor));
        Set("customCheckpoint", (ushort)point);
        engine.DopplerCompletionMask = route.Mask;
        Assert.Null(Place(actor));
        engine.DopplerCompletionMask = 0;
        byte[] records = [0x56, 0x59, 0x54, 0x57, 0x53, 0x58, 0x52, 0x55];
        foreach (var id in records)
        {
            var placed = Place(id);
            if (id == actor)
            {
                var selected = Assert.IsAssignableFrom<Boss>(placed);
                Assert.IsType(expected, selected);
                Assert.Equal(pad, selected.RematchPad);
                Assert.True(selected.SpawnOnCameraColumn);
            }
            else if (point == 6 && id is 0x56 or 0x59 or 0x54 or 0x57)
                Assert.IsType<DopplerRejectedCandidate>(placed);
            else
                Assert.Null(placed);
        }
        Assert.Null(engine.Boss);
        Assert.Single(engine.Entities.OfType<Boss>());
        Assert.Equal(point == 6 ? 3 : 0, engine.Entities.OfType<DopplerRejectedCandidate>().Count());
    }

    [Fact]
    public void DopplerPadsRejectInvalidCompletedAndUnavailableTransfers()
    {
        PrepareDopplerHub();
        Assert.Null(DopplerRoute.Select(0));
        Assert.Null(DopplerRoute.Select(9));
        Assert.Null(DopplerRoute.ForActor(0x51));
        Assert.False(engine.TryEnterDopplerRoom(0));
        engine.DopplerCompletionMask = 2;
        Assert.False(engine.TryEnterDopplerRoom(2));
        Assert.False(engine.TryEnterDopplerRoom(3));
        Assert.Null(engine.ActiveDopplerRematch);
        Assert.Equal(2, engine.DopplerCompletionMask);
        foreach (byte pad in new byte[] { 0, 2, 8, 9 }) engine.AddDopplerPad(pad, (864, 1232));
        var pads = engine.Entities.OfType<DopplerPad>().ToArray();
        Assert.Equal(new byte[] { 2, 8 }, pads.Select(p => p.Pad));
        foreach (var pad in pads)
        {
            pad.Spawn();
            FinishSpawn(pad);
            TickRecoveryActor(pad);
        }
        Assert.True(pads[0].MarkedToRemove);
        Assert.False(pads[1].MarkedToRemove);
        // The pad alone cannot set the room bit. The dispenser samples it once.
        Assert.False(((IX3RoomDoorLock)pads[1]).BlocksRoomDoor);
        engine.InitializeDopplerHubDoors();
        Assert.True(((IX3RoomDoorLock)pads[1]).BlocksRoomDoor);
        engine.DopplerCompletionMask = 0xFF;
        Assert.True(((IX3RoomDoorLock)pads[1]).BlocksRoomDoor);
        engine.InitializeDopplerHubDoors();
        Assert.False(((IX3RoomDoorLock)pads[1]).BlocksRoomDoor);
    }
}
