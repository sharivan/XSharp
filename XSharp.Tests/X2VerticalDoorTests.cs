using System.Buffers.Binary;
using System.Text.Json.Nodes;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private BossDoor PrepareX2VerticalDoor(byte subtype = 2, bool native = true, bool originalSlots = true,
        byte selector = 7, bool horizontal = false)
    {
        PrepareEventSpawning();
        PrepareMovieInventory(OriginalGame.X2);
        engine.UseOriginalObjectSlots = originalSlots;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(BossDoor).AssemblyQualifiedName!] =
            new(typeof(BossDoor)) { Called = true };
        PrepareFacingSprite<BossDoorSprite>("BoosDoor", "Closed", 1);
        var sheet = Get<List<SpriteSheet>>("spriteSheets").Last();
        foreach (string name in new[] { "Opening", "PlayerCrossing", "Closing" })
            sheet.AddFrameSquence(name).AddFrame(new Box(0, 0, 32, 48), new Box(-8, -23, 32, 48));

        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        fixture["level.json"]["stageId"] = 2;
        fixture["level.json"]["nativeControllers"] = native;
        fixture["events/native.json"] = new JsonArray(new JsonObject
        {
            ["type"] = 0, ["id"] = selector, ["subtype"] = subtype, ["x"] = 312, ["y"] = 135
        });
        var properties = new JsonObject
        {
            ["origin"] = new JsonObject { ["x"] = 312, ["y"] = 135 },
            ["secondDoor"] = (subtype & 128) != 0
        };
        if (horizontal) properties["Orientation"] = "HORIZONTAL";
        fixture["entities/entities.json"].AsArray().Add(new JsonObject
        {
            ["ClassName"] = "boss_door",
            ["Properties"] = properties
        });
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var apply in LevelEntityLoader.Prepare(LevelPackage.Read(archive)))
            apply(engine);
        engine.CompleteGameplaySpawns();
        return Assert.Single(engine.Entities.OfType<BossDoor>());
    }

    [Fact]
    public void X2VerticalDoorSharesTheStageBankAndRetiresBeforeCameraScroll()
    {
        var door = PrepareX2VerticalDoor();
        var panel = Assert.Single(engine.Entities.OfType<BossDoorSprite>());
        var stage = Assert.Single(engine.Entities.OfType<X2VerticalDoor>());
        var scan = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        var ram = new byte[8192];
        ram[0x1518 + 7] = 71;
        BinaryPrimitives.WriteInt16LittleEndian(ram.AsSpan(0x1518 + 28), 317);
        pool.RestoreVacantRecords(ram);
        scan.OnCameraUpdated();
        Assert.False(stage.Spawning);
        engine.Camera.SetOrigin(159, 128, false);
        scan.OnCameraUpdated();
        Assert.False(stage.Spawning);
        engine.Camera.SetOrigin(160, 128, false);
        scan.OnCameraUpdated();
        Assert.True(stage.Spawning);
        Assert.Equal(0x1518, stage.CameraEventSlotAddress);
        Assert.Equal(15, pool.FreeCount);
        Assert.Equal(X2VerticalDoor.DoorPhase.Pending, stage.Phase);
        engine.CompleteGameplaySpawns();
        TickRecoveryActor(stage);
        Assert.Equal(X2VerticalDoor.DoorPhase.Contact, stage.Phase);
        Assert.False(stage.StartsBossBattle);
        Assert.False(stage.KeepsSlotOffscreen);
        Assert.Equal(new Vector(312, FixedSingle.FromSubpixels(135 * 256 + 71)), stage.Origin);
        Assert.Equal(new Vector(312, 135), door.Origin);
        engine.Camera.SetOrigin(121, 128, false); // Relative X = 319.
        TickRecoveryActor(stage);
        Assert.False(stage.MarkedToRemove);
        engine.Camera.SetOrigin(120, 128, false); // Relative X = 320.
        TickRecoveryActor(stage);
        Assert.True(stage.KilledOnOffscreen);
        Assert.Equal(16, pool.FreeCount);
        Assert.Equal(71, pool.VacantRecord(0)[7]);
        Assert.Equal(312, BinaryPrimitives.ReadUInt16LittleEndian(pool.VacantRecord(0)[26..]));
        Assert.Equal(317, BinaryPrimitives.ReadUInt16LittleEndian(pool.VacantRecord(0)[28..]));
        FinishRemoval(stage);
        Assert.True(door.Alive && panel.Alive);
        Assert.Same(door, panel.Door);
        engine.Camera.SetOrigin(128, 128, false);
        scan.OnCameraUpdated();
        engine.Camera.SetOrigin(160, 128, false);
        scan.OnCameraUpdated();
        Assert.True(stage.Spawning);
        Assert.Equal(X2VerticalDoor.DoorPhase.Pending, stage.Phase);
        Assert.Same(panel, Assert.Single(engine.Entities.OfType<BossDoorSprite>()));
    }

    [Fact]
    public void X2VerticalDoorDelaysContactUntilSetupThenFollowsThePanel()
    {
        var door = PrepareX2VerticalDoor();
        var stage = Assert.Single(engine.Entities.OfType<X2VerticalDoor>());
        engine.Camera.SetOrigin(160, 128, false);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.False(stage.AdmitsContact);
        engine.CompleteGameplaySpawns();
        Assert.False(stage.AdmitsContact);
        TickRecoveryActor(stage);
        Assert.True(stage.AdmitsContact);
        door.Open();
        Assert.False(stage.AdmitsContact);
        Assert.Equal(X2VerticalDoor.DoorPhase.Opening, stage.Phase);
        TickRecoveryActor(Assert.Single(engine.Entities.OfType<BossDoorSprite>()));
        Assert.Equal(X2VerticalDoor.DoorPhase.Crossing, stage.Phase);
        stage.EnterPanelState(BossDoorState.CLOSING);
        Assert.Equal(new Vector(328, 135), stage.Origin);
        stage.EnterPanelState(BossDoorState.READY);
        Assert.True(stage.MarkedToRemove);
        Assert.False(stage.KilledOnOffscreen);
        Assert.Equal(0, stage.CameraEventSlotAddress);
    }

    [Fact]
    public void X2VerticalDoorRetriesAFullBankOnlyOnColumnReentry()
    {
        PrepareX2VerticalDoor();
        var stage = Assert.Single(engine.Entities.OfType<X2VerticalDoor>());
        var scan = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        for (int i = 0; i < 16; i++) Assert.True(pool.TryAllocate(1000 + i, out _));
        scan.OnCameraUpdated();
        engine.Camera.SetOrigin(160, 128, false);
        scan.OnCameraUpdated();
        Assert.False(stage.Spawning);
        pool.Release(1001, (0, 0));
        scan.OnCameraUpdated();
        Assert.False(stage.Spawning);
        engine.Camera.SetOrigin(128, 128, false);
        scan.OnCameraUpdated();
        engine.Camera.SetOrigin(160, 128, false);
        scan.OnCameraUpdated();
        Assert.True(stage.Spawning);
        Assert.Equal(0x1548, stage.CameraEventSlotAddress);
    }

    [Theory]
    [InlineData(false, true, 7, false)]
    [InlineData(true, false, 7, false)]
    [InlineData(true, true, 0x11, false)]
    [InlineData(true, true, 7, true)]
    public void X2VerticalDoorRequiresAnEnabledMatchingPlacement(bool native, bool slots, byte selector, bool horizontal)
    {
        var door = PrepareX2VerticalDoor(native: native, originalSlots: slots, selector: selector, horizontal: horizontal);
        Assert.Empty(engine.Entities.OfType<X2VerticalDoor>());
        Assert.True(door.Alive);
    }

    [Theory]
    [InlineData(7, true)]
    [InlineData(0x87, false)]
    public void X2VerticalDoorRetainsTheExactExceptionParameter(byte subtype, bool retired)
    {
        PrepareX2VerticalDoor(subtype);
        var stage = Assert.Single(engine.Entities.OfType<X2VerticalDoor>());
        engine.Camera.SetOrigin(160, 128, false);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        TickRecoveryActor(stage);
        Assert.Equal(!retired, stage.KeepsSlotOffscreen);
        Assert.Equal(!retired, stage.StartsBossBattle);
        engine.Camera.SetOrigin(530, 128, false);
        TickRecoveryActor(stage);
        Assert.Equal(retired, stage.KilledOnOffscreen);
    }

    [Theory]
    [InlineData(0, 2, true)]
    [InlineData(2, 2, true)]
    [InlineData(4, 2, false)]
    [InlineData(2, 0x82, false)]
    public void X2VerticalDoorRestoresOnlyAUniquePendingOrReadyRecord(byte routine, byte parameter, bool restored)
    {
        PrepareX2VerticalDoor();
        var door = Assert.Single(engine.Entities.OfType<X2VerticalDoor>());
        var ram = new byte[8192];
        var slot = ram.AsSpan(0x1578, 48);
        slot[0] = 1;
        slot[1] = routine;
        slot[4] = 20;
        BinaryPrimitives.WriteUInt16LittleEndian(slot[5..], 312);
        slot[8] = 135;
        slot[10] = 7;
        slot[11] = parameter;
        BinaryPrimitives.WriteUInt16LittleEndian(slot[26..], 312);
        X2VerticalDoorImport.Restore(engine, ram, SpawnImportedActor);
        Assert.Equal(restored, door.Spawning || door.Alive);
        if (!restored) return;
        Assert.Equal(0x1578, door.CameraEventSlotAddress);
        Assert.Equal(routine == 0 ? X2VerticalDoor.DoorPhase.Pending : X2VerticalDoor.DoorPhase.Contact, door.Phase);
        Assert.Equal(routine == 0, door.Spawning);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(312 * 256 + 20), 135), door.Origin);
    }
}
