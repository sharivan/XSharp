using System.Text.Json.Nodes;
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;
using Step = XSharp.Objects.X1.X1CaveRoom.Step;

namespace XSharp.Tests;

public sealed class Rt55JArtTests
{
    [Theory]
    [InlineData(typeof(Rt55J), 0x16, 0x16, 0x30, 22, 96)]
    [InlineData(typeof(X1CaveBlock), 0x14, 0x12, 0x2C, 5, 64)]
    public void AllCellsMatchTheIndependentStageCompositor(Type type, int group, int graphics,
        int palette, int cells, int maxHeight)
    {
        using var stream = type.Assembly.GetManifestResourceStream($"X1Cave.{group:X2}.bin");
        Assert.NotNull(stream);
        X1OceanArtTests.CompareArt(stream, 2, group, graphics, palette, cells, maxHeight);
    }
}

public partial class CommonEnemyIntegrationTests
{
    private (X1CaveRoom Room, ArmorCapsule Capsule) EnterRt55JRoom(bool slots, bool preowned)
    {
        var (generator, scanner) = AdmitCave(19, slots, both: true);
        engine.Player.CapturePhysics(engine.PlayerPhysics);
        CaveVisit(generator, scanner, 1, 1216);
        engine.Content.RegisterModule(new X1BossesModule());
        Assert.Equal(typeof(Rt55J), engine.Content.GetDefaultActorType(OriginalGame.X1, 9));

        PrepareFacingSprite<ArmorCapsule>(X1CapsulePresentation.BodyKey, "Original", 14);
        PrepareFacingSprite<Rt55J>(Rt55J.Sheet, "Original", 22);
        PrepareFacingSprite<X1CaveBlock>(X1CaveBlock.Sheet, "Original", 5);
        PrepareFacingSprite<X1SmallExplosionEffect>("Explosion", "Explosion", 9);
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(X1CaveDebris), typeof(X1CapsulePlayerScene), typeof(Rt55JClaw),
            typeof(Rt55JLink), typeof(Rt55JDragDust), typeof(X1BossSmoke) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };

        var manager = new DemoGameManager("cave", new LevelDefinition("cave", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        if (preowned) Assert.True(manager.RecordArmorUpgrade(OriginalGame.X1, ArmorParts.Body, false));

        var placement = Assert.Single(cave.Value.Entries["entities/entities.json"].EnumerateArray()
            .Where(row => row.GetProperty("ClassName").GetString() == "func_capsule"));
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"] = new JsonArray(JsonNode.Parse(placement.GetRawText()));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var apply in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) apply(engine);
        var capsule = Assert.Single(engine.Entities.OfType<ArmorCapsule>());
        var camera = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var room = Assert.Single(engine.Entities.OfType<X1CaveRoom>());
        Assert.False(capsule.CanSpawnFromProximity());
        engine.Camera.LeftTop = (1279, 256);
        camera.OnCameraUpdated();
        engine.Camera.Left = 1280;
        camera.OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.True(room.Alive);
        engine.Player.Origin = (1583, 416);
        TickRecoveryActor(room);
        Assert.False(room.Entered);
        engine.Player.Origin += (1, 0);
        TickRecoveryActor(room);
        Assert.True(room.Entered);
        Assert.Equal((Step.Align, 0), (room.Phase, room.ReleaseDelay));
        Assert.Equal(PlayerState.CAPSULE_WAIT_REQUEST, engine.Player.State);
        Assert.False(generator.Suppressed);
        engine.Camera.LeftTop = (1535, 256);
        TickRecoveryActor(room);
        Assert.Equal(Step.Align, room.Phase);
        engine.Camera.LeftTop = (1536, 256);
        camera.OnCameraUpdated();
        Assert.False(capsule.Alive || capsule.Spawning);
        return (room, capsule);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1CaveSixPhysicalLandingsPrecedeTheFirstClawEvenWithBodyOwned(bool slots)
    {
        var (room, capsule) = EnterRt55JRoom(slots, true);
        List<(int, int)> settled = [];
        for (int visit = 2; visit <= 545; visit++)
        {
            AdvanceCave(visit, room, settled);
            Assert.False(capsule.Alive || capsule.Spawning);
            Assert.Equal(0, room.ReleaseDelay);
            switch (visit)
            {
                case 2:
                    Assert.Equal((Step.Seal, 6, 60), (room.Phase, room.Rows, room.Remaining));
                    break;
                case 61:
                    Assert.Empty(engine.Entities.OfType<X1CaveBlock>());
                    break;
                case 62:
                    var block = Assert.Single(engine.Entities.OfType<X1CaveBlock>());
                    Assert.Equal((true, new Vector(1552, 256)), (block.Spawning, block.PixelOrigin));
                    break;
                case 361:
                    Assert.Equal((Step.Seal, 1, 1), (room.Phase, room.Rows, room.Remaining));
                    break;
                case 362:
                    var body = Assert.Single(engine.Entities.OfType<Rt55J>());
                    Assert.Equal((Step.Battle, true, new Vector(1744, 224)), (room.Phase, body.Spawning, body.PixelOrigin));
                    Assert.Equal(slots ? 0xEA8 : 0, body.CameraEventSlotAddress);
                    break;
                case 408:
                    var landed = Assert.Single(engine.Entities.OfType<Rt55J>());
                    Assert.Equal((1744, 415, 16), (landed.Origin.X.Floor(), landed.Origin.Y.Floor(),
                        landed.Origin.Y.RawValue >> 8 & 255));
                    break;
                case 544:
                    Assert.True(Assert.Single(engine.Entities.OfType<Rt55JClaw>()).Spawning);
                    break;
                case 545:
                    var claw = Assert.Single(engine.Entities.OfType<Rt55JClaw>());
                    Assert.Equal(slots ? 0x1428 : 0, claw.CameraEventSlotAddress);
                    Assert.Equal(new Vector(1708, 426), claw.PixelOrigin);
                    var links = engine.Entities.OfType<Rt55JLink>().OrderBy(link => link.NativeSlot).ToArray();
                    Assert.Equal(10, links.Length);
                    Assert.Equal(Enumerable.Range(0, 10), links.Select(link => link.NativeSlot));
                    break;
            }
        }
        // Native allocation retains each vacated $1628 fraction. In the
        // unrestricted allocator a fresh object starts with zero fractions.
        // test_x1_rt55j_barrier.py isolates the two orders in the CPU probe.
        int second = slots ? 169 : 170;
        int third = slots ? 223 : 224;
        Assert.Equal([(115, 432), (second, 400), (third, 368), (276, 336), (326, 304), (375, 272)], settled);
    }

    private void AdvanceCave(int visit, X1CaveRoom room, List<(int, int)>? settled = null)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)visit);
        engine.CompleteGameplaySpawns();
        if (visit >= 363) engine.Player.Origin = (1664, 416);
        foreach (var actor in engine.Entities.Where(entity => entity.Alive && !entity.MarkedToRemove &&
            entity is X1CaveBlock or Rt55J or Rt55JClaw).OrderBy(entity => entity.ControllerPriority).ToArray())
        {
            TickRecoveryActor(actor);
            if (!actor.MarkedToRemove) continue;
            if (actor is X1CaveBlock block)
            {
                Assert.Equal(1552, block.PixelOrigin.X.Floor());
                settled?.Add((visit, block.PixelOrigin.Y.Floor()));
            }
            FinishRemoval(actor);
        }
        TickRecoveryActor(room);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1CaveChecksTheBossRecordThenCapsuleAdmissionThenOwnership(bool preowned)
    {
        var (room, capsule) = EnterRt55JRoom(true, preowned);
        for (int i = 2; i <= 409; i++) AdvanceCave(i, room);
        var body = Assert.Single(engine.Entities.OfType<Rt55J>());
        body.Control.Defeat();
        for (int i = 410; i <= 528; i++)
        {
            AdvanceCave(i, room);
            Assert.Equal(Step.Battle, room.Phase);
            Assert.False(capsule.Alive || capsule.Spawning);
        }
        AdvanceCave(529, room);
        Assert.Equal((Step.LoadCapsule, 96), (room.Phase, room.Remaining));
        for (int i = 530; i <= 624; i++) AdvanceCave(i, room);
        Assert.False(capsule.Alive || capsule.Spawning);
        AdvanceCave(625, room);
        Assert.True(capsule.Spawning);
        Assert.Equal((Step.Upgrade, 0, 0xEA8), (room.Phase, room.ReleaseDelay, capsule.CameraEventSlotAddress));
        AdvanceCave(626, room);
        if (preowned)
            Assert.True(capsule.MarkedToRemove || !capsule.Alive);
        else
        {
            Assert.True(capsule.Alive && !capsule.MarkedToRemove);
            for (int tick = 0; tick < 181; tick++)
                TickRecoveryActor(room);
            Assert.Equal((Step.Upgrade, 0), (room.Phase, room.ReleaseDelay));
            Assert.True(capsule.GrantConfiguredReward());
            TickRecoveryActor(room);
        }
        Assert.Equal((Step.Open, 535, 6), (room.Phase, room.ReleaseDelay, room.Rows));
        for (int elapsed = 1; elapsed < 535; elapsed++)
        {
            TickRecoveryActor(room);
            Assert.Equal(535 - elapsed, room.ReleaseDelay);
            int rows = elapsed < 180 ? 6 : System.Math.Max(0, 5 - (elapsed - 180) / 20);
            Assert.Equal(rows, room.Rows);
            Assert.False(room.MarkedToRemove);
        }
        TickRecoveryActor(room);
        Assert.True(room.MarkedToRemove);
        Assert.All(engine.Entities.OfType<X1CaveGenerator>(), source => Assert.True(source.Suppressed));
        Assert.False(room.CanSpawnFromProximity());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1CaveBoundsTheUnresolvedExitAfterRegularSlotExhaustion(bool bossRequest)
    {
        var (room, capsule) = EnterRt55JRoom(true, false);
        int request = bossRequest ? 362 : 625;
        for (int i = 2; i < request; i++)
        {
            AdvanceCave(i, room);
            if (i == 409) Assert.Single(engine.Entities.OfType<Rt55J>()).Control.Defeat();
        }
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15).Pool;
        int reserve = 1000;
        while (pool.HasFree) Assert.True(pool.TryAllocate(reserve++, out _));
        AdvanceCave(request, room);
        Assert.False(capsule.Alive || capsule.Spawning);
        Assert.Equal(Step.Open, room.Phase);
        if (bossRequest)
        {
            // $87:FBFE sets neither countdown. $87:FC64 first underflows.
            Assert.Equal((0, 0), (room.Rows, room.Remaining));
            for (int i = 1; i < 256; i++)
            {
                TickRecoveryActor(room);
                Assert.Equal((0, 256 - i), (room.Rows, room.Remaining));
            }
            // Managed recovery at the zero command. No claim is made
            // for the next native map program or the unmatched RTS.
            TickRecoveryActor(room);
        }
        Assert.Equal((6, bossRequest ? 20 : 2), (room.Rows, room.Remaining));
        int remaining = room.ReleaseDelay;
        Assert.Equal(bossRequest ? 375 : 357, remaining);
        for (int i = 0; i < remaining; i++) TickRecoveryActor(room);
        Assert.True(room.MarkedToRemove);
        Assert.Equal(0, room.ReleaseDelay);
        Assert.False(engine.Player.InputLocked);
    }

    [Fact]
    public void X1CaveEarlyRetirementReleasesTheWaitAndRestoresThePreviousCameraBounds()
    {
        var (room, _) = EnterRt55JRoom(true, false);
        var bounded = engine.CameraConstraintsBox;
        Assert.Equal(PlayerState.CAPSULE_WAIT_REQUEST, engine.Player.State);
        engine.Player.Health = 0;
        TickRecoveryActor(room);
        Assert.True(room.MarkedToRemove);
        FinishRemoval(room);
        Assert.False(engine.Player.InputLocked);
        Assert.NotEqual(bounded, engine.CameraConstraintsBox);
        Assert.False(room.Entered && room.Alive);
    }

    [Fact]
    public void X1CaveFailedItemAllocationRetriesOnlyThatRowOnTheFollowingVisit()
    {
        var (room, _) = EnterRt55JRoom(true, false);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16).Pool;
        int reserve = 1000;
        while (pool.HasFree) Assert.True(pool.TryAllocate(reserve++, out _));
        for (int i = 2; i <= 62; i++) AdvanceCave(i, room);
        Assert.Empty(engine.Entities.OfType<X1CaveBlock>());
        Assert.Equal((Step.Seal, 6, 1), (room.Phase, room.Rows, room.Remaining));
        pool.Release(1000, Vector.NULL_VECTOR);
        AdvanceCave(63, room);
        Assert.True(Assert.Single(engine.Entities.OfType<X1CaveBlock>()).Spawning);
        Assert.Equal((Step.Seal, 5, 60), (room.Phase, room.Rows, room.Remaining));
    }
}
