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
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HorizontalAirSparkUsesTheFourthMovementAndRetiresWithTheDash(bool left)
    {
        var player = PrepareGroundSpark(left);
        engine.Camera.SetOrigin((128, 112), false);
        player.Origin = (100, 100);
        player.Fall();
        player.RestoreArmorAirDash(new(ArmorAirDashPhase.Dash, !left, true, 16, 0,
            new(left ? -ArmorAirDashControl.Speed : ArmorAirDashControl.Speed, 1), default, OriginalGame.X3));
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var memory = new byte[8192];
        memory[0x181C] = 0xA0;
        memory[0x181F] = 0x90;
        pool.RestoreVacantRecords(memory);
        for (int visit = 1; visit <= 3; visit++)
        {
            player.Tick(Keys.DASH);
            Assert.Equal(16 - visit, player.ArmorAirDashState.Timer);
            Assert.Empty(engine.Entities.OfType<X3GroundDashSpark>());
        }
        var before = player.PixelOrigin;
        player.Tick(Keys.DASH);
        Assert.NotEqual(before, player.PixelOrigin);
        var spark = Assert.Single(engine.Entities.OfType<X3GroundDashSpark>());
        Assert.True(pool.TryGetOwnedSlot(spark.Index, out var slot));
        Assert.Equal(0x1818, slot.Address);
        spark.NotifySpawn();
        var anchor = player.PixelOrigin + new Vector(FixedSingle.FromSubpixels(0xA0), FixedSingle.FromSubpixels(0x90));
        Assert.Equal(anchor, spark.Origin);
        Assert.False(spark.Visible);
        Assert.Equal(0xDA26, spark.Cursor);
        Assert.Equal(4, spark.Remaining);
        Assert.Equal((byte)2, spark.ReleasedQueue);
        for (int i = 1; i <= 12; ++i)
        {
            player.Tick(Keys.DASH);
            spark.AdvanceSpark();
            Assert.True(player.AirDashing);
            Assert.True(spark.Visible);
            Assert.Equal(anchor, spark.Origin);
            Assert.Equal(left ? Direction.LEFT : Direction.RIGHT, spark.Direction);
            Assert.False(spark.MarkedToRemove);
        }
        Assert.Equal(10, spark.Image);
        player.Tick(Keys.DASH);
        Assert.True(player.RecoveringAirDash);
        spark.AdvanceSpark();
        Assert.True(spark.MarkedToRemove);
        Assert.True(pool.IsVacant(0));
    }

    [Theory]
    [InlineData(OriginalGame.X2, false, false)]
    [InlineData(OriginalGame.X3, true, false)]
    [InlineData(OriginalGame.X3, false, true)]
    public void HorizontalAirSparkHonorsStageInterruptedMotionAndPoolCapacity(OriginalGame stage, bool stop, bool full)
    {
        var player = PrepareGroundSpark(false, stage);
        player.Origin = (100, 100);
        player.Fall();
        player.RestoreArmorAirDash(new(ArmorAirDashPhase.Dash, true, true, 13, 0,
            new(ArmorAirDashControl.Speed, 1), default, OriginalGame.X3));
        if (full)
        {
            var memory = new byte[8192];
            for (int d = 0x1818; d < 0x1D18; d += 32) memory[d] = 1;
            SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool.ImportInitialState(memory);
        }
        player.Tick(stop ? Keys.NONE : Keys.DASH);
        Assert.Equal(stop, player.RecoveringAirDash);
        Assert.Empty(engine.Entities.OfType<X3GroundDashSpark>());
    }
}
