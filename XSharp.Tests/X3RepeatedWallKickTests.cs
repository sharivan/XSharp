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
    [InlineData("x3", 6, true)]
    [InlineData("x3", 7, true)]
    [InlineData("x2", 6, false)]
    [InlineData("custom", 6, false)]
    public void X3RepeatedWallKickIsRestrictedToAnActiveX3Kick(string profile, int age, bool preserve)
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
