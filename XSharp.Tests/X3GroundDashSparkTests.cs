using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareGroundSpark(bool left, OriginalGame stage = OriginalGame.X3)
    {
        PrepareX3DustEffects(false, stage);
        engine.Camera.SetOrigin((256, 384), false);
        var sequence = engine.GetSpriteSheetByName("X Effects").GetFrameSequence("DashSparkEffect");
        sequence.AddFrame(new Box(0, 0, 16, 16), Box.EMPTY_BOX, 14 - sequence.Count);
        Keys held = left ? Keys.LEFT : Keys.RIGHT;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, held);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        player.Walk(left ? Direction.LEFT : Direction.RIGHT);
        player.ConfirmFloorContact();
        player.AlignX3LogicClock(0xFD); // no ground dust during these controller visits
        return player;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X3GroundSparkDetachesAfterTheFourthMovementAndRetainsItsFacing(bool left)
    {
        var player = PrepareGroundSpark(left);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var ram = new byte[8192];
        ram[0x181C] = 0xA0;
        ram[0x181F] = 0x90;
        pool.RestoreVacantRecords(ram);
        Keys keys = Keys.DASH | (left ? Keys.LEFT : Keys.RIGHT);
        for (int count = 1; count <= 3; count++)
        {
            player.Tick(keys);
            Assert.True(player.Dashing);
            Assert.Empty(engine.Entities.OfType<DashSparkEffect>());
            Assert.Empty(engine.Entities.OfType<X3GroundDashSpark>());
        }
        var before = player.PixelOrigin;
        player.Tick(keys);
        Assert.NotEqual(before, player.PixelOrigin);
        var spark = Assert.Single(engine.Entities.OfType<X3GroundDashSpark>());
        spark.NotifySpawn();
        var anchor = player.PixelOrigin + new Vector(FixedSingle.FromSubpixels(0xA0), FixedSingle.FromSubpixels(0x90));
        Assert.False(pool.IsVacant(0));
        Assert.Equal(anchor, spark.Origin);
        Assert.False(spark.Visible);
        Assert.Equal(4, spark.Remaining);
        Assert.Equal(0xDA26, spark.Cursor);

        // The owner keeps moving. The spark stays at its original integer
        // position with the old slot fractions and the launch direction.
        player.Origin += (left ? -8 : 8, 0);
        player.Direction = left ? Direction.RIGHT : Direction.LEFT;
        for (int age = 1; age <= 14; age++)
        {
            spark.AdvanceSpark();
            Assert.True(spark.Visible);
            Assert.False(spark.MarkedToRemove);
            Assert.Equal(anchor, spark.Origin);
            Assert.Equal(left ? Direction.LEFT : Direction.RIGHT, spark.Direction);
            Assert.Equal(age - 1, spark.CurrentAnimation.CurrentFrame);
            Assert.Equal(age <= 3 ? 4 - age : 2 - age % 2, spark.Remaining);
            Assert.Equal(0xDA26 + (age <= 3 ? 0 : age / 2 - 1) * 3, spark.Cursor);
        }
        spark.AdvanceSpark();
        Assert.True(spark.MarkedToRemove);
        Assert.True(pool.IsVacant(0));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    public void X3GroundSparkCancelsWhenJumpingOutOfADash(int heldVisits)
    {
        var player = PrepareGroundSpark(false);
        for (int count = 0; count < heldVisits; count++) player.Tick(Keys.RIGHT | Keys.DASH);
        var spark = engine.Entities.OfType<X3GroundDashSpark>().SingleOrDefault();
        Assert.Equal(heldVisits == 4, spark != null);
        spark?.NotifySpawn();
        player.Tick(Keys.RIGHT | Keys.DASH | Keys.JUMP);
        Assert.True(player.Jumping);
        spark?.AdvanceSpark();
        if (spark != null) Assert.True(spark.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<DashSparkEffect>());
    }

    [Theory]
    [InlineData(OriginalGame.X2, true, true)]
    [InlineData(OriginalGame.X3, false, true)]
    [InlineData(OriginalGame.X3, true, false)]
    public void X3GroundSparkRespectsTheEffectPoolAndStage(OriginalGame stage, bool pooled, bool legacy)
    {
        var player = PrepareGroundSpark(false, stage);
        engine.UseOriginalObjectSlots = pooled;
        if (!legacy)
        {
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
            for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        }
        for (int i = 0; i < 4; i++) player.Tick(Keys.RIGHT | Keys.DASH);
        Assert.True(player.Dashing);
        Assert.Empty(engine.Entities.OfType<X3GroundDashSpark>());
        if (legacy) Assert.Single(engine.Entities.OfType<DashSparkEffect>());
        else Assert.Empty(engine.Entities.OfType<DashSparkEffect>());
    }
}
