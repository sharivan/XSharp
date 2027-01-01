using System.Reflection;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private (Probe Player, CrablasterShot Spark) PrepareCrablasterSpark(
        ushort address, int ownerX, byte xFraction, byte yFraction, int health)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var player = PrepareCrablasterHost();
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX3);
        player.Origin = (32, 48);
        player.Health = health;
        player.CheckTouchingEntities = true;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.UseOriginalObjectSlots = true;
        engine.Camera.Size = (256, 224);
        engine.Camera.SetOrigin((128, 112), false);
        Set("precachedSoundsByName", new Dictionary<string, int> { ["X Hurt"] = 0 });
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!;
        var type = typeof(SnesObjectPoolController);
        actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
        var memory = new byte[8192];
        memory[address + 4] = xFraction;
        memory[address + 7] = yFraction;
        pool.RestoreVacantRecords(memory);
        for (int slot = 0x1318; slot < address; slot += 64)
            Assert.True(pool.TryAllocate(2000 + slot, out _));

        var body = SpawnCrablaster((ownerX, 144));
        for (int tick = 0; tick < 48; tick++)
            AdvanceSparkActor(body);
        var spark = Assert.Single(engine.Entities.OfType<CrablasterShot>(), shot => shot.Side == -1);
        Assert.Equal(address, spark.SlotAddress);
        spark.CreateResources();
        spark.NotifySpawn();
        spark.PostSpawn();
        AdvanceSparkActor(spark); // Routine 00 initializes without moving or submitting.
        return (player, spark);
    }

    private static void AdvanceSparkActor(Entity actor)
    {
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }

    [Theory]
    [InlineData(false, false, 19)]
    [InlineData(true, false, 22)]
    [InlineData(false, true, 22)]
    public void CrablasterSparkChecksTheJumpPoseOnTheFirstContactUpdate(bool stayDashing, bool immune, int expectedHealth)
    {
        // Tornado Fang, X3 USA, $1498 at 1414..1423. Offset (1920, 1024).
        var (player, spark) = PrepareCrablasterSpark(0x1498, 208, 0xF4, 0x50, 22);
        Assert.Equal(new Vector(192.953125, 134.3125), spark.Origin);
        player.Dash(Direction.RIGHT);
        player.Origin = (151.44921875, 143.234375);
        for (int step = 1; step <= 7; step++)
        {
            player.Origin += (FixedSingle.FromSubpixels(885), 0);
            AdvanceSparkActor(spark);
            Assert.Equal(22, player.Health.Floor());
        }
        Assert.Equal(new Vector(175.6484375, 143.234375), player.Origin);
        Assert.Equal(new Vector(183.08203125, 124.44140625), spark.Origin);
        if (!stayDashing)
            player.SetFiringPose(PlayerState.JUMP, Direction.RIGHT, 0);
        if (immune)
            player.MakeInvincible(60);
        AdvanceSparkActor(spark);
        Assert.Equal(expectedHealth, player.Health.Floor());
        Assert.Equal(new Vector(181.671875, 123.03125), spark.Origin);
        Assert.Equal(12, spark.CurrentAnimation.CurrentFrame);
        Assert.Equal(2, spark.AnimationTicks);
        Assert.False(spark.MarkedToRemove);
        AdvanceSparkActor(spark);
        Assert.Equal(new Vector(180.26171875, 121.62109375), spark.Origin);
        Assert.Equal(expectedHealth, player.Health.Floor());
        Assert.Equal(1, spark.AnimationTicks);
    }

    [Fact]
    public void CrablasterSparkChecksTheMovedCenterAgainstTheFallingPlayer()
    {
        // Frost Shield, X3 USA, $13D8, 3543..3560. Offset (1792, 1024).
        var (player, spark) = PrepareCrablasterSpark(0x13D8, 160, 8, 0xF8, 20);
        Assert.Equal(new Vector(144.03125, 134.96875), spark.Origin);
        for (int step = 0; step < 15; step++)
            AdvanceSparkActor(spark);
        player.Fall();
        player.Origin = (117.92578125, 90.4765625);
        AdvanceSparkActor(spark);
        Assert.Equal(20, player.Health.Floor());
        Assert.Equal(new Vector(121.46875, 112.40625), spark.Origin);
        player.Origin += (0, 0.75);
        AdvanceSparkActor(spark);
        Assert.Equal(new Vector(120.05859375, 110.99609375), spark.Origin);
        Assert.Equal(17, player.Health.Floor());
        Assert.Equal(33, spark.CurrentAnimation.CurrentFrame);
        Assert.Equal(1, spark.AnimationTicks);
        Assert.False(spark.MarkedToRemove);
    }

    [Theory]
    [InlineData(0, 22)]  // No previous submission.
    [InlineData(1, 19)]  // First eligible movement.
    [InlineData(95, 19)] // Last normal movement.
    [InlineData(96, 22)] // First blinking movement.
    public void CrablasterSparkChecksOnlySubmittedFlightTicks(int completedMoves, int expectedHealth)
    {
        // Synthetic timing controls. Keep the entire trajectory inside the fixture.
        var (player, spark) = PrepareCrablasterSpark(0x1498, 208, 0xF4, 0x50, 22);
        spark.Origin += (0, 32);
        for (int tick = 0; tick < completedMoves; tick++)
            AdvanceSparkActor(spark);
        player.Fall();
        player.Origin = spark.Origin;
        var before = spark.Origin;
        AdvanceSparkActor(spark);
        Assert.Equal(before + new Vector(-1.41015625, -1.41015625), spark.Origin);
        Assert.Equal(expectedHealth, player.Health.Floor());
        Assert.False(spark.MarkedToRemove);
    }

    [Theory]
    [InlineData(0, true, false, false)]  // No submission at initialization.
    [InlineData(1, true, false, true)]   // Late shield scan.
    [InlineData(1, true, true, false)]   // Next tick, before the spark moves.
    [InlineData(1, false, false, false)] // Ordinary retirement.
    [InlineData(97, true, false, false)] // Hidden blink.
    public void OnlyAnInterceptAfterSubmissionPreservesTheCurrentSpark(int moves, bool intercept,
        bool nextTick, bool retained)
    {
        var (_, spark) = PrepareCrablasterSpark(0x1498, 208, 0xF4, 0x50, 22);
        var frame = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        spark.Origin += (0, 32);
        for (int i = 1; i <= moves; i++)
        {
            frame.SetValue(engine, engine.FrameCounter + 1);
            AdvanceSparkActor(spark);
        }
        if (nextTick) frame.SetValue(engine, engine.FrameCounter + 1);
        if (intercept) ((IEnemyProjectile)spark).OnShieldIntercepted();
        spark.Kill();
        Assert.True(spark.MarkedToRemove);
        Assert.False(SnesObjectPoolController.X3EnemyProjectiles(engine).Pool.TryGetOwnedSlot(spark.Index, out _));
        Assert.Equal(retained, ((Sprite)spark).RetainSubmittedImage);
        frame.SetValue(engine, engine.FrameCounter + 1);
        Assert.False(((Sprite)spark).RetainSubmittedImage);
    }

    [Fact]
    public void CrablasterSparkExposesItsReservedSlotUntilRelease()
    {
        var (_, spark) = PrepareCrablasterSpark(0x1498, 208, 0xF4, 0x50, 22);
        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
        Assert.True(pool.TryGetOwnedSlot(spark.Index, out var slot));
        Assert.Equal(slot.Address, spark.CameraEventSlotAddress);
        Assert.Equal(slot.Address, spark.SlotAddress);
        Assert.Equal(new Vector(192.953125, 134.3125), spark.Origin);
        var right = Assert.Single(engine.Entities.OfType<CrablasterShot>(), s => s.Side == 1);
        Assert.Equal(0x14D8, right.CameraEventSlotAddress);
        Assert.False(pool.HasFree);
        spark.Kill();
        Assert.False(pool.TryGetOwnedSlot(spark.Index, out _));
        Assert.Equal(0, spark.CameraEventSlotAddress);
        Assert.True(pool.TryGetOwnedSlot(right.Index, out _));
        Assert.Equal(1, pool.FreeCount);
    }
}
