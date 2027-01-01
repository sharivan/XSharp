using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Sound;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.GunVolt;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(94, false)]
    [InlineData(95, true)]
    [InlineData(96, false)]
    [InlineData(96, true)]
    public void X1AirportFallUsesThePreviousTopContactAndSixteenQuietTicks(int index, bool slots)
    {
        var deck = Assert.IsType<X1FallingPlatform>(AdmitAirport(index, slots));
        var origin = deck.Origin;
        var player = engine.Player;
        player.Origin = origin - (1, 24);
        TickRecoveryActor(deck);
        Assert.True(deck.Visible);
        Assert.Equal(X1AirportPrograms.LiftSheet, deck.SpriteSheetName);
        Assert.Equal(Direction.NONE, deck.GetPlayerSolidContact(player).BlockingSides);
        player.Origin = origin - (30, 23);
        TickRecoveryActor(deck);
        Assert.Equal(Direction.DOWN, deck.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(2, deck.Phase);
        player.Origin = origin - (50, 23);
        TickRecoveryActor(deck);
        Assert.Equal(4, deck.Phase);
        for (int delay = 16; delay > 0; delay--)
        {
            Assert.Equal(delay, deck.Delay);
            TickRecoveryActor(deck);
            Assert.Equal(origin, deck.Origin);
        }
        for (int step = 1; step <= 4; step++)
        {
            TickRecoveryActor(deck);
            Assert.Equal(FixedSingle.FromSubpixels(64 * step), deck.Velocity.Y);
            Assert.Equal(origin + (0, FixedSingle.FromSubpixels(32 * step * (step + 1))), deck.Origin);
        }
    }

    [Theory]
    [InlineData(94)]
    [InlineData(95)]
    [InlineData(96)]
    public void X1AirportRejectedSupportRearmsOnAnotherCameraPass(int index)
    {
        var deck = Assert.IsType<X1FallingPlatform>(AdmitAirport(index, true));
        var marker = deck.Origin;
        engine.Player.Origin = marker;
        TickRecoveryActor(deck);
        Assert.True(deck.MarkedToRemove);
        Assert.True(deck.KilledOnOffscreen);
        FinishRemoval(deck);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var camera = engine.Camera.Origin;
        engine.Camera.SetOrigin(camera.X - 64, camera.Y, false);
        scanner.OnCameraUpdated();
        engine.Player.Origin = marker - (1, 80);
        engine.Camera.SetOrigin(camera.X, camera.Y, false);
        scanner.OnCameraUpdated();
        Assert.True(deck.Spawning);
        engine.CompleteGameplaySpawns();
        TickRecoveryActor(deck);
        Assert.Equal(2, deck.Phase);
        Assert.True(deck.Visible);
        Assert.Equal(marker, deck.Origin);
    }

    [Fact]
    public void X1AirportLastSupportSeesTheCrossingOnItsNextVisit()
    {
        var deck = Assert.IsType<X1FallingPlatform>(AdmitAirport(96, false));
        TickRecoveryActor(deck);
        engine.Camera.SetOrigin(5712, 208, false);
        engine.Player.Origin = (5712, 120);
        TickRecoveryActor(deck);
        TickRecoveryActor(deck);
        Assert.Equal(2, deck.Phase);
        engine.Player.Origin += (1, 0);
        TickRecoveryActor(deck);
        Assert.Equal(2, deck.Phase);
        TickRecoveryActor(deck);
        Assert.Equal(4, deck.Phase);
        Assert.Equal(16, deck.Delay);
    }

    [Theory]
    [InlineData(39, -1, true, 31)]
    [InlineData(46, 1, true, 31)]
    [InlineData(39, 1, true, 30)]
    [InlineData(39, -1, false, 0)]
    [InlineData(39, 1, true, 0)]
    [InlineData(46, -1, true, 0)]
    [InlineData(46, 1, false, 0)]
    public void X1AirportGlassAcceptsOneFreshPelletFromEitherSide(int index, int side, bool slots, int occupied)
    {
        var glass = Assert.IsType<X1AirportGlass>(AdmitAirport(index, slots));
        TickRecoveryActor(glass);
        PrepareBusterSheet();
        PrepareEnemyExplosion();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        engine.Player.Direction = side < 0 ? Direction.RIGHT : Direction.LEFT;
        var shot = (BusterLemon)engine.ShootLemon(engine.Player, engine.Player.Origin, false, 42).Target;
        engine.spawnedEntities.Remove(shot);
        FinishSpawn(shot);
        shot.CheckTouchingEntities = shot.KillOnOffscreen = false;
        var layout = engine.World.ForegroundLayout;
        var anchor = glass.PixelOrigin - (8, 48);
        var left = layout.GetMapFrom(anchor - (16, 0) + Consts.WORLD_OFFSET);
        var right = layout.GetMapFrom(anchor + (16, 0) + Consts.WORLD_OFFSET);
        var before = layout.GetMapFrom(anchor + Consts.WORLD_OFFSET);
        for (int i = 0; i < occupied; i++)
            Assert.NotNull(engine.CreateExplosionEffect((100, 100), ExplosionEffectSound.NONE, OriginalGame.X1).Target);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        shot.Origin = glass.Origin + (13 * side, 0);
        TickRecoveryActor(glass);
        Assert.False(glass.Cleared);
        Assert.DoesNotContain(requests, r => r.Command == 0x1B);
        Assert.Equal((FixedSingle)2, glass.Health);
        Assert.Same(before, layout.GetMapFrom(anchor + Consts.WORLD_OFFSET));
        shot.Origin = glass.Origin + (12 * side, 0);
        TickRecoveryActor(glass);
        Assert.True(glass.Cleared);
        Assert.True(glass.MarkedToRemove);
        Assert.False(glass.Respawnable);
        Assert.Equal((FixedSingle)1, glass.Health);
        Assert.NotSame(before, layout.GetMapFrom(anchor + Consts.WORLD_OFFSET));
        Assert.Same(left, layout.GetMapFrom(anchor - (16, 0) + Consts.WORLD_OFFSET));
        Assert.Same(right, layout.GetMapFrom(anchor + (16, 0) + Consts.WORLD_OFFSET));
        Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", index == 39 ? 10 : 43),
            layout.GetMapFrom(anchor + Consts.WORLD_OFFSET));
        Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", index == 39 ? 20 : 48),
            layout.GetMapFrom(anchor + (0, 80) + Consts.WORLD_OFFSET));
        var sounds = requests.Where(r => r.Command == 0x1B).ToArray();
        if (occupied == 31)
        {
            Assert.Empty(sounds);
            Assert.Empty(engine.Entities.OfType<X1AirportShatter>());
            return;
        }
        var cue = Assert.Single(sounds);
        Assert.Equal(OriginalGame.X1, cue.Game);
        Assert.Equal("Common", cue.Context);
        Assert.Equal(typeof(X1AirportGlass).FullName, cue.Source);
        var debris = Assert.Single(engine.Entities.OfType<X1AirportShatter>());
        Assert.Equal(new Vector(1912, 604), debris.Origin);
        Assert.Equal(index == 39 ? Direction.LEFT : Direction.RIGHT, debris.Direction);
        engine.spawnedEntities.Remove(debris);
        FinishSpawn(debris);
        engine.Camera.SetOrigin(1912, 604, false);
        long start = engine.FrameCounter;
        for (int t = 0; t <= 9; t++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, start + t);
            TickRecoveryActor(debris);
            Assert.Equal(t == 9, debris.MarkedToRemove);
            Assert.Equal(t is > 0 and < 9, debris.Visible);
            if (debris.Visible) Assert.Equal(6 + System.Math.Min(3, t / 2), debris.CurrentAnimation.CurrentFrame);
        }
        Assert.Single(requests, r => r.Command == 0x1B);
    }

    [Theory]
    [InlineData(44)]
    [InlineData(97)]
    public void X1AirportChildAllocationDoesNotRetryOrKeepThePlayerLocked(int index)
    {
        var actor = AdmitAirport(index, true);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0xE68, 64, 15).Pool;
        for (int i = 0; i < 14; i++)
            Assert.True(pool.TryAllocate(1000 + i, out _));
        Assert.False(pool.HasFree);
        TickRecoveryActor(actor);
        if (actor is X1AirportGlass controller)
        {
            Assert.Null(controller.Guard);
            pool.ReleaseController(1000);
            engine.Camera.SetOrigin(200, 320, false);
            TickRecoveryActor(controller);
            Assert.False(controller.MarkedToRemove);
            Assert.Null(controller.Guard);
            Assert.Empty(engine.Entities.OfType<GunVolt>());
            return;
        }
        var deck = Assert.IsType<EagleBoarding>(actor);
        engine.Player.Origin = deck.Origin + (0, 2);
        TickRecoveryActor(deck);
        Assert.True(engine.Player.IsEncounterHeldBy(deck));
        for (int i = 0; i < 411; i++)
            TickRecoveryActor(deck);
        Assert.Equal(EagleBoarding.Step.Release, deck.Phase);
        Assert.False(engine.Player.InputLocked);
        pool.ReleaseController(1000);
        TickRecoveryActor(deck);
        Assert.True(deck.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<Eagle>());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1AirportGuardLossStartsTheCenterAndEightPairsOfMapPrograms(bool slots)
    {
        var controller = Assert.IsType<X1AirportGlass>(AdmitAirport(44, slots));
        engine.Camera.SetOrigin(controller.Origin.X, controller.Origin.Y, false);
        TickRecoveryActor(controller);
        var guard = Assert.Single(engine.Entities.OfType<GunVolt>());
        Assert.Same(guard, controller.Guard);
        Assert.Equal(controller.Origin - (0, 6), guard.Origin);
        engine.CompleteGameplaySpawns();
        var layout = engine.World.ForegroundLayout;
        var origin = controller.PixelOrigin - (16, 72);
        var before = layout.GetMapFrom(origin + Consts.WORLD_OFFSET);
        TickRecoveryActor(controller);
        Assert.Same(guard, controller.Guard);
        guard.Kill();
        for (int tick = 0; tick < 55; tick++)
        {
            TickRecoveryActor(controller);
            Assert.False(controller.MarkedToRemove);
            Assert.Same(tick < 7 ? before : engine.ResolveLevelMap("ForegroundTilemap", 13),
                layout.GetMapFrom(origin + Consts.WORLD_OFFSET));
        }
        TickRecoveryActor(controller);
        Assert.True(controller.MarkedToRemove);
        Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", 10), layout.GetMapFrom(origin - (240, 0) + Consts.WORLD_OFFSET));
        Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", 43), layout.GetMapFrom(origin + (256, 0) + Consts.WORLD_OFFSET));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X1AirportUpperGateAndLowerEntranceShareOneBoardingActor(bool gateRoute, bool slots)
    {
        var deck = Assert.IsType<EagleBoarding>(AdmitAirport(97, slots));
        var player = engine.Player;
        TickRecoveryActor(deck);
        Assert.Equal(new Vector(6208, 352), deck.Origin);
        Assert.Equal(EagleBoarding.Step.Waiting, deck.Phase);
        foreach (var (x, layer) in new[] { (0x14FF, 0), (0x1500, 1), (0x191F, 1), (0x1920, 0) })
        {
            player.Origin = (x, 250);
            TickRecoveryActor(deck);
            Assert.Equal(layer, player.Layer);
        }
        var marker = airport.Value.Entries["events/native.json"][99];
        Assert.True(engine.Content.TryCreateEntity("logic_airport_gate", engine, AirportPosition(marker), out var entity));
        var gate = Assert.IsType<X1AirportGate>(entity);
        engine.Camera.SetOrigin((gate.Origin.X.Floor() & ~31) - 128, 232, false);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.True(gate.Alive);
        engine.Camera.SetOrigin(6104, 232, false);
        TickRecoveryActor(gate);
        Assert.Equal(2, gate.Phase);
        if (gateRoute)
            CrossAirportGate(gate, deck);

        player.Origin = deck.Origin + (-45, 2);
        TickRecoveryActor(deck);
        Assert.False(deck.BoardingStarted);
        player.Origin = deck.Origin + (0, 9);
        TickRecoveryActor(deck);
        Assert.False(deck.BoardingStarted);
        player.Origin = deck.Origin + (0, 1);
        TickRecoveryActor(deck);
        Assert.False(deck.BoardingStarted);
        player.Origin += (0, 1);
        TickRecoveryActor(deck);
        Assert.Equal(EagleBoarding.Step.Folding, deck.Phase);
        Assert.Equal(1, player.Layer);
        Assert.Same(engine.Checkpoints[2].Target, engine.CurrentCheckpoint);
        Assert.True(player.IsEncounterHeldBy(deck));
        if (!gateRoute)
        {
            TickRecoveryActor(gate);
            Assert.True(gate.MarkedToRemove);
            Assert.False(gate.Respawnable);
        }

        for (int visit = 1; visit <= 410; visit++)
        {
            TickRecoveryActor(deck);
            Assert.Equal(visit < 350 ? 0 : 1, player.Layer);
            int x = 6208 - 2 * System.Math.Clamp(visit - 79, 0, 80);
            int y = 352 - System.Math.Clamp(visit - 16, 0, 63) - System.Math.Clamp(visit - 159, 0, 68);
            Assert.Equal(new Vector(x, y), deck.Origin);
            Assert.Equal(y >= 288, deck.Visible);
            Assert.Equal(x, player.Origin.X.Floor());
            // Both the upper gate and the lower entrance reach the same
            // replacement shape. Folding keeps the last offset for one
            // visit. The first rise resolves against $86:D2A0.
            int riderOffset = visit <= 16 ? new[] { 0, 5, 9, 13 }[System.Math.Min(3, visit / 4)] : 14;
            Assert.Equal(y - riderOffset, player.Origin.Y.Floor());
            if (visit == 16)
                Assert.Equal(5984, engine.CameraConstraintsBox.Left.Floor());
            if (visit == 229)
                Assert.Equal(47, engine.CameraConstraintsBox.Top.Floor());
            if (visit == 290)
                Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", 315),
                    engine.World.ForegroundLayout.GetMapFrom(new Vector(6096, 32) + Consts.WORLD_OFFSET));
        }
        Assert.Equal(EagleBoarding.Step.Handoff, deck.Phase);
        Assert.Empty(engine.Entities.OfType<Eagle>());
        TickRecoveryActor(deck);
        var boss = Assert.Single(engine.Entities.OfType<Eagle>());
        Assert.True(boss.Spawning);
        Assert.False(player.IsEncounterHeldBy(deck));
        Assert.True(player.InputLocked);
        TickRecoveryActor(deck);
        Assert.True(deck.MarkedToRemove);
        Assert.False(boss.MarkedToRemove);

        // Move the isolated camera to the requested limits. Dispatch the
        // actual boss through admission, landing on the rewritten terrain,
        // its health fill and release of the player's input lock.
        engine.Camera.LeftTop = (5984, 47);
        Assert.Equal(new Vector(5984, 47), engine.Camera.LeftTop);
        engine.spawnedEntities.Remove(boss);
        FinishSpawn(boss);
        TickRecoveryActor(boss);
        Assert.True(engine.BossBattle);
        Assert.Same(boss, engine.Boss);
        for (int i = 1; i < 60; i++)
            TickRecoveryActor(boss);
        Assert.False(boss.Visible);
        TickRecoveryActor(boss);
        Assert.True(boss.Visible);
        Assert.Equal(new Vector(6192, 47), boss.Origin);
        for (int i = 0; i < 400 && player.InputLocked; i++)
            TickRecoveryActor(boss);
        Assert.False(player.InputLocked);
        Assert.False(player.Invincible);
        Assert.Equal((FixedSingle)32, boss.Health);
    }

    private void CrossAirportGate(X1AirportGate gate, EagleBoarding deck)
    {
        var player = engine.Player;
        player.Origin = gate.Origin + (-1, 12);
        TickRecoveryActor(gate);
        Assert.Equal(2, gate.Phase);
        player.Origin = gate.Origin + (20, 12);
        TickRecoveryActor(gate);
        Assert.Equal(2, gate.Phase);
        player.Origin = gate.Origin + (19, 27);
        var speed = new Vector(-1.5, 0);
        player.Velocity = speed;
        TickRecoveryActor(gate);
        Assert.Equal(4, gate.Phase);
        Assert.True(player.IsEncounterHeldBy(gate));
        Assert.False(deck.MarkedToRemove);
        var map = gate.PixelOrigin - (0, 16) + Consts.WORLD_OFFSET;
        Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", 365), engine.World.ForegroundLayout.GetMapFrom(map));
        for (int i = 0; i < 52; i++)
            TickRecoveryActor(gate);
        Assert.Equal(6, gate.Phase);
        for (int i = 0; i < 100 && gate.Phase == 6; i++)
            TickRecoveryActor(gate);
        Assert.Equal(8, gate.Phase);
        Assert.Equal(16, (gate.PixelOrigin.X - player.PixelOrigin.X).Floor());
        for (int i = 0; i < 84; i++)
            TickRecoveryActor(gate);
        Assert.Equal(10, gate.Phase);
        Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", 129), engine.World.ForegroundLayout.GetMapFrom(map));
        Assert.Equal(speed, player.Velocity);
        Assert.False(player.IsEncounterHeldBy(gate));
        Assert.True(gate.MarkedToRemove);
    }
}
