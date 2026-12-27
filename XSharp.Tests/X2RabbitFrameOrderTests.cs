using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // Advance real player/controller dispatch and then the normal tail. The
    // manually spawned test bodies have already run both birth callbacks.
    private void PrepareRabbitFrame(Probe player, RabbitRideArmor armor)
    {
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX2;
        var alive = new EntitySet<Entity>();
        alive.Add(player);
        alive.Add(armor);
        Set("aliveEntities", alive);
        Set("spawnedEntities", new EntitySet<Entity>());
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
    }

    private void RabbitFrame(Probe player, RabbitRideArmor armor, Keys input, Action? beforeTail = null)
    {
        player.PushKeys(input);
        player.PreThink();
        armor.PreThink();
        engine.AdvanceEntityControllers(false);
        beforeTail?.Invoke();
        engine.CompleteEntityPostThink(player);
        engine.CompleteEntityPostThink(armor);
    }

    [Fact]
    public void X2RabbitBoardsAtTheLastSensorPixelBeforeThePlayerCanMoveOut()
    {
        var (player, armor) = RabbitArena();
        for (int tick = 1; tick <= 31; tick++)
            AdvanceRabbit(armor);
        Assert.Null(armor.Rider);
        player.Origin = armor.Origin + (12.75, 0.25);
        player.Fall();
        player.Velocity = (1, 1);
        PrepareRabbitFrame(player, armor);
        var expected = armor.Origin.RoundToFloor() + new Vector(0.75, 0.25);
        RabbitFrame(player, armor, Keys.RIGHT, () =>
        {
            Assert.Same(armor, player.MountedVehicle);
            Assert.Equal(expected, player.Origin);
        });
        Assert.Equal(expected, player.Origin);
        Assert.Equal(RabbitRideArmorState.Mounting, armor.Phase);
        Assert.Equal(0, armor.PhaseAge);
        Assert.Equal(new Vector(1, 1), player.Velocity);
    }

    [Fact]
    public void X2RabbitPublishesCurrentMotionBeforeActorsAndMovesOnlyOnce()
    {
        var (player, armor) = BoardRabbit();
        PrepareRabbitFrame(player, armor);
        var start = armor.Origin;
        var frame = armor.FrameCounter;
        RabbitFrame(player, armor, Keys.RIGHT);
        Assert.Equal(start, armor.Origin);
        for (int i = 1; i <= 6; i++)
        {
            var expected = start + new Vector(FixedSingle.FromSubpixels(i * 0x178), 0);
            RabbitFrame(player, armor, Keys.RIGHT, () =>
            {
                Assert.Equal(expected, armor.Origin);
                Assert.Equal(expected.RoundToFloor() + new Vector(0.5, 0.25), player.Origin);
            });
            Assert.Equal(expected, armor.Origin);
            Assert.Equal(frame + i + 1, armor.FrameCounter);
        }
    }

    // $00:CE92..CEA8 runs the vehicle and then the player, including $86.
    // The fixture keeps its independent rider fractions through both passes.
    [Theory]
    [InlineData(false, Keys.JUMP, 0, -0x513)]
    [InlineData(false, Keys.JUMP | Keys.RIGHT, 0x178, -0x513)]
    [InlineData(false, Keys.LEFT, -0x178, 0x40)]
    [InlineData(false, Keys.NONE, 0, 0x40)]
    [InlineData(true, Keys.JUMP | Keys.LEFT, -0x375, -0x513)]
    [InlineData(true, Keys.RIGHT, 0x375, 0x40)]
    public void X2RabbitConsumesReleaseAndSteeringOnTheEjectionVisit(
        bool dash, Keys launchInput, int vx, int vy)
    {
        var (player, armor) = BoardRabbit();
        PrepareRabbitFrame(player, armor);
        if (dash)
            RabbitFrame(player, armor, Keys.DASH);
        RabbitFrame(player, armor, Keys.UP | Keys.JUMP);
        Assert.Same(armor, player.MountedVehicle);
        Assert.Equal(RabbitRideArmorState.Dismounting, armor.Phase);
        var start = player.Origin;
        var velocity = new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy));
        RabbitFrame(player, armor, launchInput);
        Assert.Null(player.MountedVehicle);
        Assert.Null(armor.Rider);
        Assert.Equal(start + velocity, player.Origin);
        Assert.Equal(velocity, player.Velocity);
        Assert.Equal(FixedSingle.FromSubpixels(dash ? 0x375 : 0x178), player.AirSpeed);
        Assert.Equal(vy > 0, player.Falling);
    }

    [Theory]
    [InlineData(false, 814, false)]
    [InlineData(false, 815, true)]
    [InlineData(true, 816, false)]
    [InlineData(true, 817, true)]
    public void X2RabbitProbesTheInclusiveRightFootOfBothTerrainShapes(bool occupied, int x, bool supported)
    {
        // Translate the stage-eight platform's left edge from X=832 to 160.
        engine.World.ForegroundLayout.AddMap((160, 320), CollisionData.SOLID);
        var (player, armor) = RabbitArena(marker: false, placement: new Vector(160, 292));
        if (occupied)
        {
            player.Origin = armor.Origin;
            for (int i = 0; i < 34; i++)
                AdvanceRabbit(armor);
            Assert.Same(player, armor.Rider);
        }
        armor.Origin = (x - 672 + 0.75, 292.5);
        Assert.Equal(supported, armor.Landed);
    }

    private (Probe Player, RabbitRideArmor Armor) RabbitOnStage(int stage)
    {
        var level = LevelPackage.Read(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", $"{stage:00}.xlevel"));
        new JsonLevelLoader(level).ApplyGeometry(engine);
        Set("partition", new Partition<Entity>(new Box(0, 0, 2048, 2048), 8, 8));
        engine.Camera.Size = (256, 224);
        var origin = stage == 8 ? new Vector(800, 1696) : new Vector(1088, 872);
        engine.Camera.LeftTop = origin - (128, 128);
        var (player, armor) = RabbitArena(stage == 8 ? -1 : 0, placement: origin);
        player.Origin = armor.Origin;
        for (int tick = 1; tick <= 64; tick++)
            AdvanceRabbit(armor);
        Assert.Same(player, armor.Rider);
        return (player, armor);
    }

    [Fact]
    public void X2RabbitWalksOffTheStageEightShelfAndKeepsItsImpactVelocity()
    {
        var (player, armor) = RabbitOnStage(8);
        Assert.Equal(new Vector(832, 1684.5), armor.Origin);
        for (int t = 0; t <= 25; t++)
        {
            armor.ReadRiderInput(player, Keys.LEFT, t == 0 ? Keys.LEFT : Keys.NONE);
            AdvanceRabbit(armor);
            int horizontal = t - (t >= 12 ? 1 : 0) - (t >= 24 ? 1 : 0);
            int fall = System.Math.Clamp(t - 12, 0, 11);
            int y = t < 23 ? 1684 * 256 + 128 + 32 * fall * (fall + 1) : 1700 * 256;
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(832 * 256 - horizontal * 0x178),
                FixedSingle.FromSubpixels(y)), armor.Origin);
            Assert.Equal(FixedSingle.FromSubpixels(System.Math.Max(1, fall) * 64), armor.Velocity.Y);
            Assert.Equal(t < 11 || t >= 23, armor.Landed);
            Assert.Equal(t < 12 ? RabbitRideArmorState.Walking : t < 24
                ? RabbitRideArmorState.Falling : RabbitRideArmorState.Landing, armor.Phase);
            Assert.Equal(armor.Origin.RoundToFloor(), player.Origin);
        }
    }

    [Theory]
    [InlineData(48, 20, 32, 28)]
    [InlineData(48, 30, 32, 28)]
    [InlineData(48, 31, 32, 32)]
    [InlineData(16, 20, 0, 32)]
    [InlineData(16, 30, 0, 32)]
    public void X2RabbitSurvivingRideroidStillChecksBodyContactAfterTheWeapon(
        int health, int dx, int remaining, int armorHealth)
    {
        var (player, armor) = BoardRabbit();
        PrepareRabbitImpactSlots();
        var target = engine.Entities.Create<RideroidG>(new
        {
            Origin = armor.Origin + (dx, 16),
            StartsMounted = true
        }).Target;
        target.Spawn();
        target.CreateResources();
        target.NotifySpawn();
        target.PostSpawn();
        target.Health = health;
        target.ContactDamage = 4;
        // No body contact on the windup visit. Position the receiver at
        // the inclusive edge only for the first live punch.
        target.Origin += (100, 0);
        armor.ReadRiderInput(player, Keys.SHOT, Keys.SHOT);
        AdvanceRabbit(armor);
        target.Origin -= (100, 0);
        armor.ReadRiderInput(player, Keys.NONE, Keys.NONE);
        AdvanceRabbit(armor);
        Assert.True(armor.PunchActive);
        Assert.Equal(remaining, target.Health.Floor());
        Assert.Equal(armorHealth, armor.Health.Floor());
        Assert.Equal(armorHealth == 32 ? 0 : 121, armor.Control.DamageCooldown);
        Assert.Equal(16, player.Health.Floor());
    }

    [Fact]
    public void X2RabbitFallingNeedsAnActualFloorCorrectionBeforeTheLandingRequest()
    {
        engine.World.ForegroundLayout.AddMap((160, 320), CollisionData.SOLID);
        var (_, armor) = RabbitArena(marker: false, placement: new Vector(160, 287));
        for (int t = 1; t <= 8; t++)
            AdvanceRabbit(armor);
        Assert.Equal(new Vector(160, 292.25), armor.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(0x180), armor.Velocity.Y);
        Assert.False(armor.Landed);
        AdvanceRabbit(armor);
        Assert.Equal(RabbitRideArmorState.Falling, armor.Phase);
        Assert.Equal(new Vector(160, 292), armor.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(0x1C0), armor.Velocity.Y);
        Assert.True(armor.Landed);
        AdvanceRabbit(armor);
        Assert.Equal(RabbitRideArmorState.Dismounting, armor.Phase);
        Assert.Equal(FixedSingle.FromSubpixels(0x1C0), armor.Velocity.Y);
    }

    [Fact]
    public void X2RabbitFistPublishesCurrentFacingOnEveryLiveChargeVisit()
    {
        var (player, armor) = BoardRabbit();
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.X2PlayerWeapons(engine).Pool;
        for (int t = 0; t <= 68; t++)
        {
            bool left = t is 63 or 64 or 67;
            Keys input = Keys.SHOT | (left ? Keys.LEFT : t >= 65 ? Keys.RIGHT : Keys.NONE);
            armor.ReadRiderInput(player, input, t == 0 ? Keys.SHOT : Keys.NONE);
            AdvanceRabbit(armor);
            if (t < 61)
                continue;
            Assert.True(armor.PunchActive);
            Assert.Equal(1, pool.ReadRetainedByte(armor.Index, 0x0E));
            Assert.Equal(left ? 0 : 0x40, pool.ReadRetainedByte(armor.Index, 0x11) & 0x40);
            Assert.Equal(0xBA49, pool.ReadRetainedWord(armor.Index, 0x20));
        }
    }

    [Fact]
    public void X2RabbitDashConsumesAResolvedSideContactOnlyOnTheFollowingVisit()
    {
        var (player, armor) = RabbitOnStage(8);
        for (int t = 0; t <= 16; t++)
        {
            Keys input = t < 13 ? Keys.RIGHT : t >= 15 ? Keys.DASH : Keys.NONE;
            armor.ReadRiderInput(player, input, t is 0 or 15 ? input : Keys.NONE);
            AdvanceRabbit(armor);
            if (t >= 11)
            {
                Assert.Equal(new Vector(848 + FixedSingle.FromSubpixels(t == 11 ? 40 : 160), 1684.5), armor.Origin);
                Assert.Equal(t is 12 or 15, armor.BlockedRight);
            }
            if (t == 15)
            {
                Assert.Equal(RabbitRideArmorState.Dashing, armor.Phase);
                Assert.Equal(63, armor.Control.DashRemaining);
            }
        }
        Assert.Equal(RabbitRideArmorState.DashEnd, armor.Phase);
        Assert.Equal(63, armor.Control.DashRemaining);
    }

    [Fact]
    public void X2RabbitStageSixHoverResolvesOnlyTheVisitsThatEnterTheCeiling()
    {
        var (player, armor) = RabbitOnStage(6);
        for (int t = 0; t <= 92; t++)
        {
            armor.ReadRiderInput(player, Keys.JUMP, t == 0 ? Keys.JUMP : Keys.NONE);
            AdvanceRabbit(armor);
            if (t is >= 53 and <= 63)
            {
                Assert.Equal(new Vector(1057, 791 + FixedSingle.FromSubpixels((158 + 64 * (t - 53)) & 255)),
                    armor.Origin);
                Assert.Equal(t != 53 && t % 4 != 3, armor.BlockedUp);
                Assert.Equal(63 - t, armor.Control.HoverRemaining);
            }
        }
        Assert.Equal(RabbitRideArmorState.Landing, armor.Phase);
        Assert.Equal(new Vector(1057, 868 + FixedSingle.FromSubpixels(222)), armor.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(0x5C0), armor.Velocity.Y);
    }

    [Fact]
    public void X2RabbitCountsHeldFireEvenBeforeThePilotBoards()
    {
        var (player, armor) = RabbitArena();
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX2;
        player.Origin = armor.Origin;
        var observer = Assert.IsAssignableFrom<IPlayerUpdateObserver>(armor);
        for (int tick = 1; tick <= 64; tick++)
        {
            // Keep the player stationary as in the singleton probe. The
            // player weapon controller is deliberately outside this check.
            player.PushKeys(Keys.SHOT);
            armor.PreThink();
            observer.BeforePlayerUpdate(player);
            armor.DoFrame();
            armor.PostThink();
            Assert.Equal(System.Math.Max(0, 61 - tick), armor.Control.ChargeRemaining);
            Assert.Equal(tick >= 32, player.MountedVehicle == armor);
            Assert.Equal(tick >= 63 ? RabbitRideArmorAttack.Charging : RabbitRideArmorAttack.None,
                armor.Control.Attack);
            Assert.Equal(tick == 64, armor.PunchActive);
        }
    }

    [Fact]
    public void X2RabbitForcedExitMirrorsTheLastWalkingStepBeforeLaunching()
    {
        var (player, armor) = BoardRabbit();
        var source = engine.Entities.Create<RabbitTarget>().Target;
        source.Alive = true;
        source.Origin = (460, 160);
        source.Hurt(armor, 32);
        for (int tick = 1; tick <= 491; tick++)
            AdvanceRabbit(armor);
        PrepareRabbitFrame(player, armor);
        RabbitFrame(player, armor, Keys.RIGHT);
        RabbitFrame(player, armor, Keys.RIGHT);
        Assert.Same(armor, player.MountedVehicle);
        var step = FixedSingle.FromSubpixels(0x178);
        var destination = armor.Origin + (step, 0);
        // Isolate the dispatch boundary before the separate debris pass.
        player.PushKeys(Keys.RIGHT);
        player.PreThink();
        armor.PreThink();
        engine.AdvanceEntityControllers(false);
        Assert.Equal(RabbitRideArmorState.Exploding, armor.Phase);
        Assert.Equal(destination, armor.Origin);
        Assert.Null(player.MountedVehicle);
        Assert.Equal(destination.RoundToFloor() + new Vector(0.5, 0.25) + new Vector(step, 0.25), player.Origin);
        Assert.True(player.Falling);
    }

    [Fact]
    public void X2RabbitDashFistCopiesResolvedIntegersUntilItsLastLiveVisit()
    {
        var (player, armor) = BoardRabbit();
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.X2PlayerWeapons(engine).Pool;
        Assert.True(pool.TryAllocate(4200, out _));
        pool.Release(4200, (FixedSingle.FromSubpixels(0x86), FixedSingle.FromSubpixels(0x53)));
        int start = armor.Origin.X.Floor();
        for (int t = 0; t <= 14; t++)
        {
            Keys held = t == 2 ? Keys.SHOT | Keys.DASH : Keys.DASH;
            armor.ReadRiderInput(player, held, t == 0 ? Keys.DASH : t == 2 ? Keys.SHOT : Keys.NONE);
            AdvanceRabbit(armor);
            Assert.Equal(t is >= 3 and <= 13, armor.PunchActive);
            if (!armor.PunchActive)
                continue;
            Assert.Equal(start + 4 * t, armor.Origin.X.Floor());
            Assert.Equal(armor.Origin.X.Floor(), pool.ReadRetainedWord(armor.Index, 5));
            Assert.Equal(armor.Origin.Y.Floor(), pool.ReadRetainedWord(armor.Index, 8));
        }
        Assert.Equal(start + 56, armor.Origin.X.Floor());
        Assert.True(pool.TryAllocate(4201, out var recycled));
        Assert.Equal(0x86, recycled.FractionX);
        Assert.Equal(0x53, recycled.FractionY);
        Assert.Equal(start + 52, pool.ReadRetainedWord(4201, 5));
        Assert.Equal(armor.Origin.Y.Floor(), pool.ReadRetainedWord(4201, 8));
        Assert.Equal(0, pool.ReadRetainedWord(4201, 0x0E));
    }
}
