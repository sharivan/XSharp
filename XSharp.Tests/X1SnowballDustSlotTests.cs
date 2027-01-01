using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Snowball;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void AdvanceSnowDustFrame() =>
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);

    private void RollSnowballOnce(Snowball ball)
    {
        ball.KillOnOffscreen = false;
        ball.OriginalControl.Restore(ball.OriginalControl.Snapshot with { Phase = 2, Contact = 4, GroundTick = 0 });
        AdvanceSnowDustFrame();
        ball.PreThink();
        ball.DoFrame();
        ball.PostThink();
    }

    [Fact]
    public void X1SnowballDustReservesTheOldFractionsAndKeepsStationarySpeedsOnRelease()
    {
        PrepareEventSpawning();
        var ball = PrepareSnowballAudioActor();
        engine.UseOriginalObjectSlots = true;
        SelectX1SlotResources(8, 5);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        Assert.True(pool.TryAllocate(1000, out _));
        pool.WriteRetainedWord(1000, 0x1A, 0xCAFE);
        pool.WriteRetainedWord(1000, 0x1C, 0x0180);
        pool.WriteRetainedByte(1000, 0x1E, 0x10);
        pool.Release(1000, new Vector(17.5, 30.25));

        ushort seed = engine.RNG.Value;
        RollSnowballOnce(ball);
        var dust = Assert.Single(engine.Entities.OfType<SnowballDustEffect>());
        Assert.Equal(0, dust.NativeSlot);
        Assert.True(pool.TryGetOwnedSlot(dust.Index, out var assigned));
        Assert.Equal(0x1928, assigned.Address);
        Assert.Equal(new Vector(115.5, 104.25), dust.Origin);
        engine.AdvanceEntityControllers(false);
        engine.AdvanceAfterCameraControllers(false);
        Assert.True(dust.Alive);
        Assert.False(dust.Visible);
        for (int i = 0; i < 8; i++)
        {
            AdvanceSnowDustFrame();
            engine.AdvanceAfterCameraControllers(false);
            Assert.True(dust.Visible);
            Assert.Equal(new Vector(115.5, 104.25), dust.Origin);
            Assert.Equal(1, engine.FindFreeX1SmallEffectSlot(31));
        }
        AdvanceSnowDustFrame();
        engine.AdvanceAfterCameraControllers(false);
        Assert.True(dust.MarkedToRemove);
        Assert.Equal(seed, engine.RNG.Value);
        Assert.Equal(0, engine.FindFreeX1SmallEffectSlot(31));
        Assert.True(pool.TryAllocate(1001, out var reused));
        Assert.Equal(assigned.Address, reused.Address);
        Assert.Equal((0x80, 0x40), ((int)reused.FractionX, (int)reused.FractionY));
        Assert.Equal(0x2710, pool.ReadRetainedWord(1001, 0x0A));
        Assert.Equal(0x2B, pool.ReadRetainedByte(1001, 0x11));
        Assert.Equal(0, pool.ReadRetainedByte(1001, 0x12));
        Assert.Equal(0x7F, pool.ReadRetainedByte(1001, 0x13));
        Assert.Equal(0xDC8E, pool.ReadRetainedWord(1001, 0x14));
        Assert.Equal(0x8D8B, pool.ReadRetainedWord(1001, 0x16));
        Assert.Equal(0x30, pool.ReadRetainedByte(1001, 0x18));
        Assert.Equal(0xCAFE, pool.ReadRetainedWord(1001, 0x1A));
        Assert.Equal(0x0180, pool.ReadRetainedWord(1001, 0x1C));
        Assert.Equal(0x10, pool.ReadRetainedByte(1001, 0x1E));
    }

    [Fact]
    public void X1SnowballDustChecksTheScrolledViewWithoutRetiringAtTheEdge()
    {
        PrepareEventSpawning();
        var ball = PrepareSnowballAudioActor();
        engine.UseOriginalObjectSlots = true;
        RollSnowballOnce(ball);
        var dust = Assert.Single(engine.Entities.OfType<SnowballDustEffect>());
        engine.AdvanceEntityControllers(false);
        engine.AdvanceAfterCameraControllers(false);
        Assert.False(dust.Visible);

        // Like the ending capture, move the left edge from X + 30 to X + 33
        // between the enemy and small-effect passes. X + 32 is still visible.
        void MoveEdge(int delta) =>
            engine.Camera.SetOrigin(dust.Origin.X.Floor() + 128 + delta, 128, false);
        MoveEdge(30);
        AdvanceSnowDustFrame();
        engine.AdvanceEntityControllers(false);
        engine.AdvanceAfterCameraControllers(false);
        Assert.True(dust.Visible);
        AdvanceSnowDustFrame();
        engine.AdvanceEntityControllers(false);
        MoveEdge(33);
        engine.AdvanceAfterCameraControllers(false);
        Assert.False(dust.Visible);
        Assert.False(dust.MarkedToRemove);
        AdvanceSnowDustFrame();
        engine.AdvanceEntityControllers(false);
        MoveEdge(32);
        engine.AdvanceAfterCameraControllers(false);
        Assert.True(dust.Visible);
    }

    [Fact]
    public void X1SnowballDustDoorHoldOnlyResubmitsAlreadyVisibleSlots()
    {
        PrepareEventSpawning();
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        var ball = PrepareSnowballAudioActor();
        engine.UseOriginalObjectSlots = true;
        RollSnowballOnce(ball);
        var dust = Assert.Single(engine.Entities.OfType<SnowballDustEffect>());
        engine.AdvanceEntityControllers(false);
        engine.AdvanceAfterCameraControllers(false);
        AdvanceSnowDustFrame();
        engine.AdvanceEntityControllers(false);
        engine.AdvanceAfterCameraControllers(false);
        Assert.True(dust.Visible);
        var origin = dust.Origin;

        void HoldAt(int delta, bool expected)
        {
            AdvanceSnowDustFrame();
            engine.Camera.SetOrigin(origin.X.Floor() + 128 + delta, 128, false);
            engine.AdvanceEntityControllers(true);
            engine.AdvanceAfterCameraControllers(true);
            Assert.Equal(expected, dust.Visible);
            Assert.Equal(origin, dust.Origin);
            Assert.False(dust.MarkedToRemove);
        }

        // A hold longer than the effect's lifetime must not consume a tick.
        for (int i = 0; i < 10; i++)
            HoldAt(32, true);
        HoldAt(33, false);
        HoldAt(32, false);
        AdvanceSnowDustFrame();
        engine.AdvanceEntityControllers(false);
        engine.AdvanceAfterCameraControllers(false);
        Assert.True(dust.Visible);
    }

    [Theory]
    [InlineData(OriginalGame.X1, false)]
    [InlineData(OriginalGame.X2, true)]
    [InlineData(OriginalGame.X3, true)]
    public void X1SnowballDustLeavesOrdinaryEffectsOutsideTheOriginalPool(OriginalGame game, bool slots)
    {
        PrepareEventSpawning();
        var level = new Moq.Mock<XSharp.Engine.IO.IRomLevelRuntime>();
        level.SetupGet(r => r.Type).Returns((byte)game);
        Set("mmx", level.Object);
        var ball = PrepareSnowballAudioActor();
        engine.UseOriginalObjectSlots = slots;
        RollSnowballOnce(ball);
        var dust = Assert.Single(engine.Entities.OfType<SnowballDustEffect>());
        Assert.False(dust.UpdateAfterCamera);
        Assert.Equal(new Vector(115, 104), dust.Origin);
        Assert.Empty(engine.Entities.OfType<SnesObjectPoolController>());
    }

    [Fact]
    public void X1SnowballDustCanFailWithoutAllocatingAnOrphanPoolOrConsumingRng()
    {
        PrepareEventSpawning();
        var ball = PrepareSnowballAudioActor();
        engine.UseOriginalObjectSlots = true;
        ushort seed = engine.RNG.Value;
        var count = typeof(EntityFactory).GetField("count", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int previous = engine.Entities.Count;
        try
        {
            count.SetValue(engine.Entities, Consts.MAX_ENTITIES - 1);
            RollSnowballOnce(ball);
        }
        finally { count.SetValue(engine.Entities, previous); }
        Assert.Empty(engine.Entities.OfType<SnowballDustEffect>());
        Assert.Empty(engine.Entities.OfType<SnesObjectPoolController>());
        Assert.Equal(1, ball.OriginalControl.Snapshot.GroundTick);
        Assert.Equal(seed, engine.RNG.Value);
    }
}
