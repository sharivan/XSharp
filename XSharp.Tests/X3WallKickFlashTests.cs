using XSharp.Engine;
using XSharp.Engine.Collision;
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
    // X3 $04:89B2 uses the facing of the outgoing slide pose, even
    // when the same update requests a kick. $04:8858 restores the wall.
    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 0)]
    [InlineData(false, 4)]
    [InlineData(true, 4)]
    [InlineData(false, 5)]
    [InlineData(true, 5)]
    [InlineData(false, 6)]
    [InlineData(true, 6)]
    [InlineData(false, 8)]
    [InlineData(true, 8)]
    public void X3WallKickPublishesSlideFacingBeforeRestoringTheWall(bool left, int elapsed)
    {
        var player = PrepareX3DustSlide(left, false);
        var wall = left ? Direction.LEFT : Direction.RIGHT;
        Keys horizontal = left ? Keys.LEFT : Keys.RIGHT;
        for (int visit = 0; visit < elapsed; visit++)
            player.Tick(horizontal);
        Assert.True(player.WallSliding);
        player.Tick(horizontal | Keys.JUMP);
        Assert.Equal(PlayerState.WALL_JUMP, player.State);
        Assert.Equal(1, player.WallJumpAge);
        Assert.Equal(elapsed < 5 ? wall : wall.Oposite(), player.Direction);
        Assert.Equal(left ? 0 : 0x40, player.WalkingResumeUpdatesRemaining);
        player.Tick(horizontal | Keys.JUMP);
        Assert.Equal(2, player.WallJumpAge);
        Assert.Equal(wall, player.Direction);
    }

    [Theory]
    [InlineData(true, 256, 18)]
    [InlineData(false, 256, 18)]
    [InlineData(true, 240, 0)]
    [InlineData(false, 240, 0)]
    [InlineData(true, 224, -16)]
    [InlineData(false, 224, -16)]
    public void X3WallKickFlashUsesTheSavedProbeAndDisplaysForTwoVisits(bool left, int row, int dy)
    {
        // At Y=250 the three probes hit different rows. The Catfish and
        // Tornado captures cover all three heights, including an upper edge.
        PrepareX3DustEffects(false, OriginalGame.X3);
        int wall = left ? 192 : 256;
        engine.World.ForegroundLayout.AddMap((wall, row), CollisionData.SOLID);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var ram = new byte[8192];
        ram[0x181C] = 0xA0;
        ram[0x181F] = 0x90;
        pool.RestoreVacantRecords(ram);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX3);
        player.ClearFloorContact();
        player.Fall();
        player.Direction = left ? Direction.LEFT : Direction.RIGHT;
        player.Origin = (left ? 214 : 249, 250);
        Keys toward = left ? Keys.LEFT : Keys.RIGHT;
        player.PushKeys(toward);
        player.Tick(toward | Keys.JUMP);
        Assert.Equal(1, player.WallJumpAge);
        Assert.Empty(engine.Entities.OfType<X3WallKickFlash>());

        // Adding support below the edge cannot move the already selected spark.
        if (dy != 18) engine.World.ForegroundLayout.AddMap((wall, 256), CollisionData.SOLID);
        player.Tick(toward | Keys.JUMP);
        Assert.Equal(2, player.WallJumpAge);
        var flash = Assert.Single(engine.Entities.OfType<X3WallKickFlash>());
        var origin = new Vector(FixedSingle.FromPixelsAndSubPixels(left ? 200 : 263, 0xA0),
            FixedSingle.FromPixelsAndSubPixels(250 + dy, 0x90));
        Assert.Equal(origin, flash.Origin);
        Assert.False(pool.IsVacant(0));
        flash.NotifySpawn();
        Assert.False(flash.Visible);
        Assert.Equal(left ? Direction.LEFT : Direction.RIGHT, flash.Direction);
        for (int age = 1; age <= 2; age++)
        {
            player.Tick(toward | Keys.JUMP);
            flash.AdvanceFlash();
            Assert.Equal(origin, flash.Origin);
            Assert.True(flash.Visible);
            Assert.Equal(0, flash.CurrentAnimation.CurrentFrame);
            Assert.Equal(age == 1 ? 0xAA1B : 0xAA1E, flash.Cursor);
            Assert.Equal(age, flash.Remaining);
        }
        Assert.Equal(4, player.WallJumpAge);
        Assert.Empty(engine.Entities.OfType<WallKickEffect>());
        flash.AdvanceFlash();
        Assert.True(flash.MarkedToRemove);
        Assert.True(pool.IsVacant(0));
        Assert.Equal(0x2A3E, engine.RNG.Value);
    }

    [Theory]
    [InlineData(OriginalGame.X3, true)]
    [InlineData(OriginalGame.X2, false)]
    public void X3WallKickFlashSkipsFullPoolsAndPreservesForeignEffects(OriginalGame game, bool full)
    {
        var player = PrepareX3DustSlide(true, false, game);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        if (full)
            for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        for (int age = 1; age <= 4; age++)
        {
            player.Tick(Keys.LEFT | Keys.JUMP);
            Assert.Equal(age, player.WallJumpAge);
            Assert.Empty(engine.Entities.OfType<X3WallKickFlash>());
            var fallback = engine.Entities.OfType<WallKickEffect>();
            if (age == 4 && game == OriginalGame.X2) Assert.Single(fallback);
            else Assert.Empty(fallback);
        }
        Assert.Equal(0x2A3E, engine.RNG.Value);
    }
}
