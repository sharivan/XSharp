using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.TurnCannon;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (HoverPlatform Platform, SnesObjectPoolController Bank, Player Player) PrepareMovingCannon(
        int variant, bool native = true, byte contact = 0x80, bool defer = false)
    {
        PrepareEventSpawning();
        Floor();
        var player = Target();
        player.Origin = (FixedSingle.FromSubpixels(200 * 256 + 0xC8), 80);
        player.Velocity = Vector.NULL_VECTOR;
        engine.UseOriginalObjectSlots = native;
        engine.PlayerProfile = PlayerProfile.X1Strict;
        PrepareFacingSprite<HoverPlatform>("HoverPlatform", "Moving", 1);
        PrepareFacingSprite<TurnCannon>("TurnCannon", "TurningToShotDiagonallyMobile", 64);
        Get<Dictionary<string, int>>("precachedPalettesByName")["TurnCannonPalette"] = 0;
        foreach (var sequence in new[] { "TurningToShotDiagonallyFixed", "ShootingDiagonallyFixed", "ShootingDiagonallyMobile",
            "TurningToShotHorizontallyFixed", "TurningToShotHorizontallyMobile", "ShootingHorizontallyFixed", "ShootingHorizontallyMobile" })
        {
            var track = Get<List<SpriteSheet>>("spriteSheets")[^1].AddFrameSquence(sequence);
            for (int i = 0; i < 70; i++) track.AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        }
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0xE68, 64, 15);
        var ram = new byte[8192];
        ram[0xE68 + 4] = 0x36;
        ram[0xE68 + 7] = 0x32;
        ram[0xE68 + 0x2C] = contact;
        ram[0xEA8 + 4] = 1;
        ram[0xEA8 + 7] = 0x4A;
        if (native) slots.Pool.RestoreVacantRecords(ram);
        var platform = Assert.IsType<HoverPlatform>(engine.AddObjectEvent(0x16, (ushort)variant, (86, 109)));
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        if (!defer)
        {
            scanner.OnCameraUpdated();
            engine.CompleteGameplaySpawns();
        }
        return (platform, slots, player);
    }

    private static void TickPlatform(HoverPlatform lift)
    {
        StepScenery(lift);
        if (lift.TurnCannon is { Alive: true } child)
            StepScenery(child);
        lift.PostThink();
        lift.TurnCannon?.PostThink();
    }

    [Theory]
    [InlineData(1, 0x80, 1)]
    [InlineData(1, 0, 0)]
    [InlineData(0x81, 0x80, -2)]
    public void X1HoverPlatformConsumesInheritedContactOnceUsingWholePixelDisplacement(int variant, byte contact, int delta)
    {
        var (lift, slots, player) = PrepareMovingCannon(variant, contact: contact);
        var previous = player.Origin;
        Assert.Equal(0xE68, lift.CameraEventSlotAddress);
        var cannon = Assert.IsType<TurnCannon>(lift.TurnCannon);
        Assert.Equal(0xEA8, cannon.CameraEventSlotAddress);
        TickPlatform(lift);
        Assert.Equal(previous, player.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(86 * 256 + 54), FixedSingle.FromSubpixels(109 * 256 + 50)), lift.Origin);
        for (int tick = 1; tick <= 2; tick++)
        {
            TickPlatform(lift);
            Assert.Equal(previous + (delta, 0), player.Origin);
            Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
            Assert.Equal(0, slots.Pool.ReadRetainedByte(lift.Index, 0x2C));
            Assert.Equal(FixedSingle.FromSubpixels(lift.Origin.X.Floor() * 256 + 1), cannon.Origin.X);
            Assert.Equal(FixedSingle.FromSubpixels(92 * 256 + 0x4A), cannon.Origin.Y);
        }
        lift.Kill();
        Assert.False(slots.Pool.TryGetOwnedSlot(lift.Index, out _));
        Assert.False(slots.Pool.TryGetOwnedSlot(cannon.Index, out _));
    }

    [Fact]
    public void X1HoverPlatformWithCannonReversesAtTheWallThenStopsAfterTheLastMoveBeforeFiring()
    {
        var (lift, _, _) = PrepareMovingCannon(1);
        engine.World.ForegroundLayout.AddMap((128, 96), CollisionData.SOLID);
        for (int age = 0; age <= 52; age++)
        {
            TickPlatform(lift);
            int x = age < 18 ? 86 * 256 + 54 + age * 384 : 111 * 256 + 54 - System.Math.Min(age - 18, 32) * 384;
            Assert.Equal(FixedSingle.FromSubpixels(x), lift.Origin.X);
            Assert.Equal(age >= 18 ? Direction.LEFT : Direction.RIGHT, lift.Direction);
            Assert.Equal(age >= 18 ? Direction.RIGHT : Direction.LEFT, lift.TurnCannon.Direction);
            Assert.Equal(age >= 50, lift.Paused);
            Assert.Equal(FixedSingle.FromSubpixels(age >= 18 ? -384 : 384), lift.Velocity.X);
        }
    }

    [Fact]
    public void X1HoverPlatformClearsInheritedSupportWithoutDraggingAGroundedPlayer()
    {
        var (lift, bank, player) = PrepareMovingCannon(1);
        player.CreateResources();
        player.WorldCollider.CheckCollisionWithWorld = true;
        player.Origin = (200, 192 - (player.CollisionBox.Bottom - player.Origin.Y));
        var before = player.Origin;
        Assert.True(player.HasFloorContact);
        TickPlatform(lift);
        TickPlatform(lift);
        Assert.Equal(before, player.Origin);
        Assert.Equal(0, bank.Pool.ReadRetainedByte(lift.Index, 0x2C));
    }

    [Fact]
    public void X1HoverPlatformRemainsQueuedDuringHeartAcquisition()
    {
        var (lift, bank, player) = PrepareMovingCannon(1, defer: true);
        player.Health = 11;
        engine.HealthCapacity = 16;
        engine.StartHeartTankAcquiring();
        Assert.True(engine.Freezing);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.True(lift.Spawning);
        Assert.False(lift.Alive);
        Assert.True(bank.Pool.IsVacant(1));
        Assert.Null(lift.TurnCannon);
        // Complete both health intervals and the one-update release.
        for (int step = 1; step <= 3; step++)
        {
            engine.Unfreeze();
            Assert.Equal(step < 3, engine.Freezing);
            engine.CompleteGameplaySpawns();
            Assert.Equal(step < 3, lift.Spawning);
        }
        Assert.True(lift.Alive);
        Assert.True(lift.TurnCannon.Alive);
        TickPlatform(lift);
        Assert.Equal(FixedSingle.FromSubpixels(86 * 256 + 54), lift.Origin.X);
    }

    [Fact]
    public void X1HoverPlatformInAnUnboundedWorldKeepsTheRegularMovementPath()
    {
        var (lift, _, player) = PrepareMovingCannon(1, native: false);
        var before = player.Origin;
        TickPlatform(lift);
        Assert.Equal(new Vector(87.5, 109), lift.Origin);
        Assert.Equal(0, lift.CameraEventSlotAddress);
        Assert.Equal(0, lift.TurnCannon.CameraEventSlotAddress);
        Assert.Equal(before, player.Origin);
    }

    [Fact]
    public void X1HoverPlatformCarriesPendingSpeedButInitializesWithItsOwnTravelSpeed()
    {
        var (lift, bank, _) = PrepareMovingCannon(1, defer: true);
        var ram = new byte[8192];
        ram[0xE68 + 0x1B] = 1;
        bank.Pool.RestoreVacantRecords(ram);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.Equal(new Vector(1, 0), lift.Velocity);
        engine.CompleteGameplaySpawns();
        TickPlatform(lift);
        Assert.Equal(new Vector(1.5, 0), lift.Velocity);
    }

    private TurnCannon StartX1CannonVolley(int shots, int effects, bool diagonal)
    {
        var (lift, _, _) = PrepareMovingCannon(1);
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        actions[typeof(TurnCannonShot).AssemblyQualifiedName!] = new PrecacheAction(typeof(TurnCannonShot)) { Called = true };
        Get<List<SpriteSheet>>("spriteSheets")[^1].AddFrameSquence("Shot")
            .AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        PrepareFacingSprite<TurnCannonSmoke>("TombotDust", "Expand", 6);
        var rounds = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        var dust = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        var ram = new byte[8192];
        ram[0x1428 + 4] = 0x30;
        ram[0x1428 + 7] = 0xD8;
        ram[0x1468 + 4] = 0x40;
        ram[0x1468 + 7] = 0x88;
        ram[0x1928 + 7] = 0x80;
        ram[0x1948 + 7] = 0xC0;
        rounds.RestoreVacantRecords(ram);
        dust.RestoreVacantRecords(ram);
        for (int i = 0; i < 8 - shots; i++)
            Assert.True(rounds.TryAllocate(5000 + i, out _));
        for (int i = 0; i < 31 - effects; i++)
            Assert.True(dust.TryAllocate(6000 + i, out _));
        typeof(TurnCannon).GetMethod(diagonal ? "ShootDiagonally" : "ShootHorizontally",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.Invoke(lift.TurnCannon, null);
        return lift.TurnCannon;
    }

    [Theory]
    [InlineData(0, 31, true, 0, 0)]
    [InlineData(1, 31, true, 1, 1)]
    [InlineData(8, 0, true, 1, 0)]
    [InlineData(8, 1, true, 2, 1)]
    [InlineData(8, 31, true, 2, 2)]
    [InlineData(0, 31, false, 0, 0)]
    [InlineData(8, 0, false, 1, 0)]
    [InlineData(8, 1, false, 2, 1)]
    [InlineData(8, 31, false, 2, 2)]
    public void X1TurnCannonAllocatesFirstShotThenSmokeAndStopsAtTheFirstFullBank(
        int shots, int effects, bool diagonal, int expectedShots, int expectedEffects)
    {
        StartX1CannonVolley(shots, effects, diagonal);
        var fired = engine.Entities.OfType<TurnCannonShot>().OrderBy(s => s.CameraEventSlotAddress).ToArray();
        Assert.Equal(expectedShots, fired.Length);
        Assert.Equal(expectedEffects, engine.Entities.OfType<IX1SmallPoolEffect>().Count());
        for (int i = 0; i < fired.Length; i++)
        {
            Assert.Equal(0x1428 + (8 - shots + i) * 64, fired[i].CameraEventSlotAddress);
            Assert.Equal(i == 0 ? -1 : 1, fired[i].Velocity.X.Signal);
            Assert.True(fired[i].Spawning);
        }
    }

    [Fact]
    public void X1TurnCannonRetainsEachSlotsFractionsAndMovesOnlyAfterProjectileInitialization()
    {
        var cannon = StartX1CannonVolley(8, 31, true);
        var shots = engine.Entities.OfType<TurnCannonShot>().OrderBy(s => s.CameraEventSlotAddress).ToArray();
        var dust = engine.Entities.OfType<IX1SmallPoolEffect>().OrderBy(s => s.NativeSlot).Cast<Sprite>().ToArray();
        Assert.Equal(2, dust.Length);
        Assert.Equal(cannon.PixelOrigin + (-12, -10.5), dust[0].Origin);
        Assert.Equal(cannon.PixelOrigin + (12, -10.25), dust[1].Origin);
        Assert.Equal(cannon.PixelOrigin + (-8.8125, -7.15625), shots[0].Origin);
        Assert.Equal(cannon.PixelOrigin + (9.25, -7.46875), shots[1].Origin);
        engine.CompleteGameplaySpawns();
        foreach (var shot in shots)
        {
            var position = shot.Origin;
            var speed = shot.Velocity;
            StepScenery(shot);
            shot.PostThink();
            Assert.Equal(position, shot.Origin);
            StepScenery(shot);
            shot.PostThink();
            Assert.Equal(position + speed, shot.Origin);
        }
    }

    [Fact]
    public void X1TurnCannonControllerOwnsTheFrameThroughPostThink()
    {
        var (lift, _, _) = PrepareMovingCannon(1);
        for (int age = 0; age < 81; age++)
        {
            TickPlatform(lift);
            var frame = TurnCannonCycle.Sample(age);
            Assert.Equal(frame.State, lift.TurnCannon.State);
            Assert.Equal(frame.PhaseFrame, lift.TurnCannon.CurrentAnimation.CurrentFrame);
        }
    }

    [Fact]
    public void X1HoverPlatformWithoutACannonDoesNotClaimAChildSlot()
    {
        var (lift, bank, _) = PrepareMovingCannon(0);
        Assert.False(lift.HasTurnCannon);
        Assert.Null(lift.TurnCannon);
        Assert.Equal(0xE68, lift.CameraEventSlotAddress);
        Assert.True(bank.Pool.IsVacant(1));
    }
}
