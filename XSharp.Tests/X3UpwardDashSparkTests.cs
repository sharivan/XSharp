using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareUpwardSpark(bool left, OriginalGame stage = OriginalGame.X3)
    {
        var player = PrepareGroundSpark(left, stage);
        engine.Camera.SetOrigin((128, 112), false);
        player.Origin = (100, 100);
        player.Fall();
        player.RestoreArmorAirDash(new(ArmorAirDashPhase.Dash, !left, true, 16, 0,
            new(1, -1), default, OriginalGame.X3, Upward: true, AnimationEntry: 3, AnimationRemaining: 1));
        return player;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void UpwardDashSparkSamplesBothMarkerVisitsAndSubmitsImmediately(bool left)
    {
        var player = PrepareUpwardSpark(left);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var memory = new byte[8192];
        memory[0x181C] = 0xA0;
        memory[0x181F] = 0x90;
        pool.RestoreVacantRecords(memory);
        player.Tick(Keys.DASH);
        Assert.Equal(4, player.ArmorAirDashState.AnimationEntry);
        Assert.Empty(engine.Entities.OfType<X3GroundDashSpark>());
        player.Tick(Keys.DASH);
        var first = Assert.Single(engine.Entities.OfType<X3GroundDashSpark>());
        Assert.True(pool.TryGetOwnedSlot(first.Index, out var slot));
        Assert.Equal(0x1818, slot.Address);
        first.NotifySpawn();
        var anchor = player.PixelOrigin + new Vector(FixedSingle.FromSubpixels(0xA0), FixedSingle.FromSubpixels(0x90));
        Assert.Equal(3, first.Subtype);
        Assert.Equal((byte)2, first.ReleasedQueue);
        Assert.True(first.Visible);
        Assert.Equal(0xDDA4, first.Cursor);
        Assert.Equal(1, first.Remaining);
        player.Tick(Keys.DASH);
        Assert.Equal(5, player.ArmorAirDashState.AnimationEntry);
        var second = Assert.Single(engine.Entities.OfType<X3GroundDashSpark>(), spark => spark != first);
        Assert.True(pool.TryGetOwnedSlot(second.Index, out slot));
        Assert.Equal(0x1838, slot.Address);
        second.NotifySpawn();
        var next = player.PixelOrigin;
        Assert.True(second.Visible);
        Assert.Equal(0xDDA4, second.Cursor);
        for (int age = 1; age <= 9; ++age)
        {
            first.AdvanceSpark();
            Assert.True(first.Visible);
            Assert.Equal(anchor, first.Origin);
            Assert.Equal(left ? Direction.LEFT : Direction.RIGHT, first.Direction);
            Assert.Equal((age + 1) / 2, first.Image);
            Assert.Equal(0xDDA4 + 3 * first.Image, first.Cursor);
            Assert.Equal(1 + age % 2, first.Remaining);
            Assert.Equal(next, second.Origin);
            Assert.False(first.MarkedToRemove);
            player.Tick(Keys.DASH);
            second.AdvanceSpark();
        }
        Assert.NotEqual(next, player.PixelOrigin);
        first.AdvanceSpark();
        Assert.True(first.MarkedToRemove);
        Assert.True(pool.IsVacant(0));
        Assert.False(second.MarkedToRemove);
        Assert.Equal(5, second.Image);
        second.AdvanceSpark();
        Assert.True(second.MarkedToRemove);
        Assert.True(pool.IsVacant(1));
    }

    [Theory]
    [InlineData(OriginalGame.X2, false)]
    [InlineData(OriginalGame.X3, true)]
    public void UpwardDashSparkRequiresAnUninterruptedX3Action(OriginalGame stage, bool stop)
    {
        var player = PrepareUpwardSpark(false, stage);
        player.Tick(Keys.DASH);
        player.Tick(stop ? Keys.NONE : Keys.DASH);
        Assert.Equal(stop, player.RecoveringAirDash);
        Assert.Empty(engine.Entities.OfType<X3GroundDashSpark>());
    }

    [Fact]
    public void UpwardDashSparkStopsBeforeDrawingOnAnActionMismatch()
    {
        var player = PrepareUpwardSpark(false);
        player.Tick(Keys.DASH);
        player.Tick(Keys.DASH);
        var spark = Assert.Single(engine.Entities.OfType<X3GroundDashSpark>());
        spark.NotifySpawn();
        Assert.True(spark.Visible);
        player.Tick(Keys.NONE);
        spark.AdvanceSpark();
        Assert.True(player.RecoveringAirDash);
        Assert.True(spark.MarkedToRemove);
    }
}
