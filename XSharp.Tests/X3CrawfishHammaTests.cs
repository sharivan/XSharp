using System.Linq;
using XSharp.Enemies.Common;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CrawfishCameraPinsTheApproachThenOpensTheShaftAndRollsBackOnlyOnCancellation(bool interrupt)
    {
        X3CameraBoundsController camera = null;
        var original = new Box(0, 0, 2048, 2048);
        var (body, player) = PrepareHammaHammaEntrance(beforeSpawn: pilot =>
        {
            PrepareFacingSprite<X3CameraBoundsController>("CameraStub", "Original", 1);
            engine.Camera.FocusOn = pilot;
            engine.Camera.NoConstraints = false;
            engine.CameraConstraintsBox = original;
            camera = engine.Entities.Create<X3CameraBoundsController>().Target;
            camera.Spawn();
            FinishSpawn(camera);
            camera.PreThink();
            camera.DoFrame();
            camera.PostThink();
            Assert.Equal(original, camera.RequestedSceneBounds);
        });
        var tight = new Box(1280, 768, engine.Camera.Width, engine.Camera.Height);
        var shaft = new Box(1280, 768, engine.Camera.Width, engine.Camera.Height + 864);
        Assert.Equal(tight, camera.RequestedSceneBounds);
        AdvanceHammaHamma(body, 143);
        Assert.Equal(tight, camera.RequestedSceneBounds);
        AdvanceHammaHamma(body, 1);
        Assert.Equal(shaft, camera.RequestedSceneBounds);
        if (!interrupt)
        {
            AdvanceHammaHamma(body, 165);
            Assert.False(player.InputLocked);
        }
        body.Kill();
        FinishRemoval(body);
        Assert.Equal(interrupt ? original : shaft, camera.RequestedSceneBounds);
        Assert.False(player.InputLocked);
    }

    [Fact]
    public void CrawfishEntranceCannotClearAnExistingInputLock()
    {
        var (body, player) = PrepareHammaHammaEntrance(beforeSpawn: p => p.InputLocked = true);
        Assert.Null(engine.GetPlayerControlSource(player));
        body.Kill();
        FinishRemoval(body);
        Assert.True(player.InputLocked);
    }

    [Theory]
    [InlineData(1316, -1)]
    [InlineData(1308, 1)]
    public void CrawfishApproachKeepsStoredSpeedWhileHoldingTheLedge(int start, int signal)
    {
        var (body, player) = PrepareHammaHammaEntrance();
        // Cover the control independently of the camera and world sweep.
        var control = new X3PlayerApproachControl();
        player.ReleaseSceneInput(body);
        control.Begin(engine, body, 1312);
        var (first, _) = control.Tick(start, false, (3, -4), Direction.RIGHT);
        Assert.Equal(Vector.NULL_VECTOR, first.Motion);
        Assert.Equal(Vector.NULL_VECTOR, first.Velocity);
        var (air, _) = control.Tick(start, false, first.Velocity, Direction.RIGHT);
        Assert.Equal(new Vector(0, 0.25), air.Motion);
        Assert.Equal(air.Motion, air.Velocity);
        var (ground, _) = control.Tick(start, true, (0, 3.5), Direction.RIGHT);
        Assert.Equal(Vector.NULL_VECTOR, ground.Motion);
        Assert.Equal(new Vector(0, 3.5), ground.Velocity);
        var (turn, direction) = control.Tick(start, true, ground.Velocity, Direction.RIGHT);
        Assert.Equal(signal == -1 ? Direction.LEFT : Direction.RIGHT, direction);
        Assert.Equal(PlayerState.WALK, turn.Pose);
        Assert.Equal(Vector.NULL_VECTOR, turn.Motion);
        var velocity = new Vector(FixedSingle.FromSubpixels(signal * 0x178), 3.5);
        Assert.Equal(velocity, turn.Velocity);
        var (walk, _) = control.Tick(1312 - signal * 2, true, velocity, direction);
        Assert.Equal(new Vector(velocity.X, 0), walk.Motion);
        Assert.Equal(velocity, walk.Velocity);
        for (int i = 0; i < 3; i++)
        {
            var (hold, facing) = control.Tick(1312 - signal, true, velocity, direction);
            Assert.Equal(Direction.RIGHT, facing);
            Assert.Equal(PlayerState.STAND, hold.Pose);
            Assert.Equal(Vector.NULL_VECTOR, hold.Motion);
            Assert.Equal(velocity, hold.Velocity);
        }
    }

    [Theory]
    [InlineData(RideArmorModels.Chimera, false)]
    [InlineData(RideArmorModels.Kangaroo, true)]
    [InlineData(RideArmorModels.Hawk, false)]
    public void CrawfishApproachDrivesMountedChassisAndReleasesBoth(RideArmorModels model, bool interrupt)
    {
        ChimeraRideArmor armor = null;
        var (body, player) = PrepareHammaHammaEntrance(beforeSpawn: pilot =>
        {
            PrepareRideArmor();
            armor = engine.Entities.Create<ChimeraRideArmor>().Target;
            armor.Spawn();
            FinishSpawn(armor);
            Assert.True(armor.DeployAtStation(pilot, model, (1317, 911)));
            armor.StationHeld = false;
            armor.ApplySolidContact(pilot, Direction.DOWN, 0, 0);
        });
        Assert.True(player.InputLocked);
        Assert.Null(engine.GetPlayerControlSource(player));
        Assert.Same(armor, player.MountedVehicle);
        for (int tick = 0; tick < 8; tick++)
        {
            Assert.True(armor.StationHeld);
            armor.ApplySolidContact(player, Direction.DOWN, 0, 0);
            AdvanceHammaHamma(armor, 1);
            Assert.Equal(FixedSingle.FromSubpixels(1317 * 256 - System.Math.Min(3, tick) * 0x130), armor.Origin.X);
        }
        if (interrupt)
        {
            body.Kill();
            FinishRemoval(body);
        }
        else
        {
            AdvanceHammaHamma(body, 309);
            Assert.False(body.Invincible);
        }
        Assert.False(armor.StationHeld);
        Assert.True(player.InputLocked); // MountVehicle still owns the pilot's lock.
        Assert.Same(armor, player.MountedVehicle);
    }

    [Fact]
    public void CrawfishFallShakesOnTheImpactAndEmitsTheSixteenOffsetExplosionsOnTheBreak()
    {
        var (body, _) = PrepareHammaHammaEntrance();
        var shake = Assert.IsAssignableFrom<ICameraShakeSource>(body);
        AdvanceHammaHamma(body, 166);
        Assert.False(shake.CameraShakeActive);
        AdvanceHammaHamma(body, 1);
        Assert.True(shake.CameraShakeActive);
        Assert.Empty(engine.Entities.OfType<X3SmallExplosionEffect>());
        AdvanceHammaHamma(body, 1);
        Assert.Equal(new Vector(0, 3), shake.CameraShakeOffset);
        var blasts = engine.Entities.OfType<X3SmallExplosionEffect>().ToArray();
        Assert.Equal(16, blasts.Length);
        Assert.Equal(new Vector(1328, 951), blasts.First().Origin);
        Assert.Equal(new Vector(1456, 967), blasts.Last().Origin);
        var pieces = engine.Entities.OfType<X3CrawfishFloorFragment>().ToArray();
        Assert.Equal(blasts.Select(b => b.Origin), pieces.Select(p => p.Origin));
        Assert.Equal(new byte[] { 4, 6, 5, 7, 5, 4, 6, 7, 5, 6, 4, 7, 5, 6, 7, 4 },
            pieces.Select(piece => piece.Selector));
        Assert.All(pieces, piece => Assert.Equal((byte)6, piece.OriginalObjectPalette));
        AdvanceHammaHamma(body, 15);
        Assert.False(shake.CameraShakeActive);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CrawfishLedgeOwnsInputUntilTheLastLandingOrCancellation(bool interrupt)
    {
        var (body, player) = PrepareHammaHammaEntrance();
        Assert.True(player.InputLocked);
        Assert.Same(body, engine.GetPlayerControlSource(player));
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithWorld))!.SetValue(player, false);
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithSolidSprites))!.SetValue(player, false);
        player.Velocity = (3, -4);
        var air = engine.GetPlayerControlSource(player).AdvancePlayerControl(player);
        Assert.Equal(Vector.NULL_VECTOR, air.Motion);
        Assert.Equal(Vector.NULL_VECTOR, air.Velocity);
        Assert.Equal(PlayerState.FALL, air.Pose);
        Assert.True(air.ResetMovement);
        if (interrupt)
        {
            body.Kill();
            FinishRemoval(body);
        }
        else
        {
            AdvanceHammaHamma(body, 308);
            Assert.True(player.InputLocked);
            Assert.True(body.Invincible);
            AdvanceHammaHamma(body, 1);
            Assert.False(body.Invincible);
            Assert.Equal(new Vector(1440, 1695), body.Origin);
            Assert.Same(body, engine.GetPlayerControlSource(player));
            var idle = engine.GetPlayerControlSource(player).AdvancePlayerControl(player);
            Assert.Equal(Vector.NULL_VECTOR, idle.Motion);
            Assert.Equal(PlayerState.STAND, idle.Pose);
        }
        Assert.False(player.InputLocked);
        Assert.Null(engine.GetPlayerControlSource(player));
    }

    [Fact]
    public void CrawfishDropReusesHelitsTerrainFlagUntilTheFirstCollision()
    {
        // The actor path clears the active header but keeps +$07 and +$2F.
        // The second use is the odd $2D placement. A fresh slot is covered
        // separately by HammaHammaEntranceBreaksThreeFloorsThenResumesTheGuard.
        var (body, player) = PrepareHammaHammaEntrance(reuseHelit: true);
        player.Origin = (1313, 927);
        Assert.True(body.IgnoresTriadThunderField);
        Assert.Equal(928.125, (double)body.Origin.Y);
        AdvanceHammaHamma(body, 144);
        Assert.Equal(new Vector(1440, 800.125), body.Origin);
        foreach (var (floor, steps, before, landing) in new[]
        {
            (944, 24, 926.625, 927.125), (1200, 46, 1174.625, 1183.125), (1424, 41, 1403.125, 1407.625)
        })
        {
            AdvanceHammaHamma(body, steps - 1);
            Assert.Equal(new Vector(1440, before), body.Origin);
            Assert.True(player.InputLocked);
            AdvanceHammaHamma(body, 1);
            Assert.False(body.IgnoresTriadThunderField);
            Assert.Equal(new Vector(1440, landing), body.Origin);
            Assert.Equal(new Vector(0, 5.5), body.Velocity);
            Assert.Equal(0xB7, engine.World.ForegroundLayout.GetMapFrom((1440, floor)).ID);
            AdvanceHammaHamma(body, 1);
            Assert.Equal(0, engine.World.ForegroundLayout.GetMapFrom((1440, floor)).ID);
        }
        AdvanceHammaHamma(body, 51);
        Assert.True(player.InputLocked);
        Assert.Equal(new Vector(1440, 1688.125), body.Origin);
        AdvanceHammaHamma(body, 1);
        Assert.Equal(new Vector(1440, 1695.625), body.Origin);
        Assert.False(player.InputLocked);
    }

    [Fact]
    public void CrawfishShatteringKeepsTheRunningAnimationButStopsNewAttacks()
    {
        var body = PrepareThrow(2);
        body.BreaksFloorOnDefeat = true;
        PrepareEnemyExplosion();
        AdvanceHammaHamma(body, 1);
        Assert.Equal(10, body.CurrentAnimation.CurrentFrame);
        body.Break();
        // $07:F2A8 still advances selector 04 under action 0C. The
        // initial 10,11,12 sequence loops every six visits through the wait.
        for (int tick = 1; tick <= 64; tick++)
        {
            AdvanceHammaHamma(body, 1);
            Assert.Equal(10 + (tick + 1) / 2 % 3, body.CurrentAnimation.CurrentFrame);
            Assert.Single(engine.Entities.OfType<HammaHammaMace>());
            Assert.False(body.CheckTouchingEntities);
        }
    }

    private sealed class CrawfishEffectProbe(byte queue) : Sprite
    {
        protected override byte? OriginalObjectQueue => queue;
    }

    [Fact]
    public void CrawfishBurstRetainsThePreviousEffectsQueueAndAdvancesTheSuppliedAnimation()
    {
        var (_, player) = PrepareHammaHammaEntrance();
        EnableX3ProjectileSlots();
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        byte[] queues = [6, 0xFF, 2, 0, 6];
        for (int n = 0; n < queues.Length; n++)
        {
            Assert.True(slots.TryAllocate(3000 + n, out _));
            slots.WriteRetainedByte(3000 + n, 0x12, queues[n]);
        }
        for (int n = 0; n < queues.Length; n++)
            slots.Release(3000 + n, (0.5, 0.75));
        PrepareFacingSprite<X3FloorExplosion>("Explosion", "Explosion", 22);
        player.Layer = 0;
        engine.EmitX3FloorBurst((1408, 896));
        var effects = engine.Entities.OfType<X3FloorExplosion>().ToArray();
        Assert.Equal(5, effects.Length);
        for (int i = 0; i < effects.Length; i++)
        {
            var effect = effects[i];
            FinishSpawn(effect);
            Assert.Equal(1, effect.Layer);
            Assert.Equal(1, effect.CurrentAnimation.CurrentFrame);
            Assert.Equal(1376.5 + 16 * i, (double)effect.Origin.X);
            foreach (byte marker in new byte[] { 0xFF, 0, 2, 4, 6, 8 })
            {
                int expected = Sprite.ObjectDrawGroup(queues[i]) >= Sprite.ObjectDrawGroup(marker) ? 0 : -1;
                Assert.Equal(expected, effect.GetSpawnPriority([new CrawfishEffectProbe(marker)]));
            }
        }
    }

    [Theory]
    [InlineData(2, true)]
    [InlineData(0, false)]
    public void CrawfishShieldGuardDefeatOpensOnlyItsOwnFourCells(byte variant, bool delayed)
    {
        PrepareEventSpawning();
        var player = Target();
        player.Origin = (4580, 2207);
        EncounterTerrain(PalettePackage("X3", 6), new Box(4352, 2048, 256, 256));
        engine.Camera.SetOrigin((4480, 2160), false);
        var definition = Prepare(typeof(HammaHamma));
        ContentEnemyRegistration.Register(engine.Content, OriginalGame.X3, [definition]);
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x2D, engine, variant, (4480, 2208), out var actor));
        var body = Assert.IsType<HammaHamma>(actor);
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        Assert.False(body.ScriptedEntrance);
        Assert.False(player.InputLocked);
        int Map(int x, int y = 2224) => engine.World.ForegroundLayout.GetMapFrom((x, y)).ID;
        Assert.Equal(0x268, Map(4448));
        PrepareEnemyExplosion();
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = 0;
        body.NothingDropOdd = 100;
        if (delayed)
        {
            foreach (var (column, remaining) in new[] { (2, 21), (4, 0) })
            {
                var shot = new Receiver02Shot(OriginalGame.X3, (byte) column, true);
                typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(shot, true);
                shot.Origin = body.Origin + (12, 0);
                shot.Hurt(body, 1);
                Assert.Equal(remaining, (int)body.Health);
            }
        }
        else body.Break();
        if (delayed)
        {
            Assert.False(body.MarkedToRemove);
            Assert.False(body.CheckTouchingEntities);
            for (int tick = 0; tick < 63; tick++)
            {
                AdvanceHammaHamma(body, 1);
                var bursts = engine.Entities.OfType<BossDefeatExplosion>().ToArray();
                Assert.Equal((tick / 16 + 1) * 5, bursts.Length);
                for (int j = 0; j < 5; j++)
                {
                    var effect = bursts[bursts.Length - 5 + j];
                    Assert.Equal(4448 + j * 16, effect.Origin.X.Floor());
                    Assert.InRange(effect.Origin.Y.Floor(), 2240, 2247);
                }
            }
            body.Break();
            AdvanceHammaHamma(body, 1);
            for (int x = 4448; x < 4512; x += 16)
                Assert.Equal(0x268, Map(x));
            Assert.False(body.MarkedToRemove);
            AdvanceHammaHamma(body, 1);
            // The patch and entry into mode 4/0 happen together. The
            // destruction routine creates its four parts on the next visit.
            Assert.Equal(0x266, Map(4448));
            Assert.False(body.MarkedToRemove);
            Assert.Empty(engine.Entities.OfType<X3ShatterPiece>());
            Assert.Equal(20, engine.Entities.OfType<BossDefeatExplosion>().Count());
            AdvanceHammaHamma(body, 1);
        }
        Assert.True(body.MarkedToRemove);
        var parts = engine.Entities.OfType<X3ShatterPiece>().ToArray();
        Assert.Equal(4, parts.Length);
        foreach (var part in parts) FinishSpawn(part);
        Assert.Equal(new[] { 26, 27, 28, 29 }, parts.Select(p => p.CurrentAnimation.CurrentFrame));
        for (int col = 0; col < 4; col++)
        {
            Assert.Equal(delayed ? 0x266 + col % 2 : 0x268, Map(4448 + 16 * col));
            Assert.Equal(0x263, Map(4448 + 16 * col, 2240));
        }
        Assert.Equal(0x1EF, Map(4432));
        Assert.Equal(0x1EA, Map(4512));
        Assert.False(player.InputLocked);
    }
}
