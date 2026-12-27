using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareRepeatedKick(PlayerProfile profile, PlayerPhysicsProfile physics)
    {
        engine.PlayerProfile = profile;
        for (int y = 176; y <= 320; y += 16)
            engine.World.ForegroundLayout.AddMap((192, y), CollisionData.SOLID);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(physics);
        player.ClearFloorContact();
        player.Fall();
        player.Direction = Direction.LEFT;
        player.Origin = new Vector(FixedSingle.FromPixelsAndSubPixels(214, 0x6E),
            FixedSingle.FromPixelsAndSubPixels(250, 0x33));
        player.Velocity = (-1, 0);
        player.PushKeys(Keys.LEFT);
        return player;
    }

    [Fact]
    public void X3RepeatedWallKickRetainsTheOutgoingImageAndTimerForOnlyTheNewRequest()
    {
        // Catfish Stage (neons to heart tank) 49..64. The translated
        // wall is within probe range after three free displacements.
        var player = PrepareRepeatedKick(PlayerProfile.X3, PlayerPhysicsProfile.MegaManX3);
        for (int tick = 49; tick <= 57; tick++)
            player.Tick(Keys.LEFT | (tick <= 52 ? Keys.JUMP : Keys.NONE));
        Assert.Equal(9, player.WallJumpAge);
        Assert.Equal(Direction.LEFT, player.GetWallJumpDir());
        Assert.True(player.AirPresentation is { Image: 0x2B, Ticks: 0xFC });
        var outgoing = player.AirPresentation;
        var position = player.Origin;
        var speed = player.Velocity;
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(376), FixedSingle.FromSubpixels(-0x493)), speed);
        player.Tick(Keys.LEFT | Keys.JUMP);
        Assert.Equal(1, player.WallJumpAge);
        Assert.Equal(outgoing, player.AirPresentation);
        Assert.Equal(position, player.Origin);
        Assert.Equal(speed, player.Velocity);

        for (int tick = 59; tick <= 64; tick++)
        {
            player.Tick(Keys.LEFT | Keys.JUMP | (tick >= 61 ? Keys.DASH : Keys.NONE));
            Assert.Equal(tick - 57, player.WallJumpAge);
            Assert.Equal(Player.WallKickPose(tick - 57, false), player.AirPresentation);
            if (tick <= 63)
                Assert.Equal(position, player.Origin);
            if (tick <= 62)
                Assert.Equal(speed, player.Velocity);
            if (tick == 63)
                Assert.Equal(-player.Physics.JumpSpeed, player.Velocity.Y);
        }
        Assert.True(player.Origin.X > position.X && player.Origin.Y < position.Y);
    }

    [Theory]
    [InlineData(false, 6)]
    [InlineData(true, 6)]
    [InlineData(false, 9)]
    [InlineData(true, 9)]
    public void X2RepeatedKickRetainsTheOutgoingCellAndAirborneFlag(bool fromSlide, int age)
    {
        // $08:9B40/$9B59 jump to $BA47 before the script or +$2F can
        // change. A second kick carries the first kick's contact history.
        var player = PrepareRepeatedKick(PlayerProfile.X2, PlayerPhysicsProfile.MegaManX2);
        if (fromSlide)
            player.Slide(Direction.LEFT);
        for (int i = 1; i <= age; i++)
            player.Tick(Keys.LEFT | (i == 1 ? Keys.JUMP : Keys.NONE));
        Assert.Equal(age, player.WallJumpAge);
        var outgoing = Player.WallKickPose(age, false);
        Assert.Equal(outgoing, player.AirPresentation);
        Assert.Equal(!fromSlide, player.AirborneForEnemyReaction);
        var motion = (player.Origin, player.Velocity);

        player.Tick(Keys.LEFT | Keys.JUMP);
        Assert.Equal(PlayerState.WALL_JUMP, player.State);
        Assert.Equal(1, player.WallJumpAge);
        Assert.Equal(motion, (player.Origin, player.Velocity));
        Assert.Equal(!fromSlide, player.AirborneForEnemyReaction);
        Assert.Null(player.WallSlidePresentation);
        Assert.Equal(outgoing, player.AirPresentation);

        player.Tick(Keys.LEFT | Keys.JUMP);
        Assert.Equal(2, player.WallJumpAge);
        Assert.Equal(!fromSlide, player.AirborneForEnemyReaction);
        Assert.Equal(Player.WallKickPose(2, false), player.AirPresentation);
    }

    [Theory]
    [InlineData("x3", 6, true)]
    [InlineData("x3", 7, true)]
    [InlineData("x2", 6, true)]
    [InlineData("custom", 6, false)]
    public void RepeatedKickPreservesTheOutgoingCellForNativeX2AndX3(string profile, int age, bool preserve)
    {
        var player = PrepareRepeatedKick(PlayerProfile.FromName(profile), profile == "x2" ?
            PlayerPhysicsProfile.MegaManX2 : PlayerPhysicsProfile.MegaManX3);
        for (int i = 1; i <= age; i++)
            player.Tick(Keys.LEFT | (i == 1 ? Keys.JUMP : Keys.NONE));
        Assert.Equal(age, player.WallJumpAge);
        var outgoing = player.AirPresentation;
        Assert.NotNull(outgoing);
        player.Tick(Keys.LEFT | Keys.JUMP);
        Assert.Equal(1, player.WallJumpAge);
        Assert.Equal(preserve ? outgoing : null, player.AirPresentation);
        player.Tick(Keys.LEFT | Keys.JUMP);
        Assert.True(player.AirPresentation is { Image: 0x2A, Ticks: 3 });
    }
}
