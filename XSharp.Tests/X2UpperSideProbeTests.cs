using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 0)]
    [InlineData(false, -19)]
    [InlineData(false, 256)]
    [InlineData(true, 256)]
    public void X2RisingKickTestsTheUpperSidePixelBeforeTheCeiling(bool left, int offset)
    {
        // Gator Capsule 7124..7136, translated by (-1168, -592).
        // Mirror the right approach and check both the captured subpixel
        // phase and a neighboring position one whole pixel lower.
        engine.PlayerProfile = PlayerProfile.X2;
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((left ? 240 : 192, 240), CollisionData.SOLID);
        layout.AddMap((left ? 192 : 240, 208), CollisionData.SOLID);
        Vector Point(int x, int y) => X2CornerPoint(left, x, y);
        var toward = left ? Keys.LEFT : Keys.RIGHT;
        var away = left ? Keys.RIGHT : Keys.LEFT;
        int vx = left ? -885 : 885;
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Fall();
        player.ClearFloorContact();
        player.Direction = left ? Direction.RIGHT : Direction.LEFT;
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.Origin = Point(56243, 65548 + offset);
        player.Velocity = ArmorAirDashTests.Velocity(-vx, -576);
        player.PushKeys(away | Keys.DASH);
        const Keys buttons = Keys.JUMP | Keys.DASH;
        for (int age = 1; age <= 10; age++)
            player.Tick(buttons | (age <= 5 ? away : age == 10 ? toward : Keys.NONE));

        var start = Point(59783, 60736 + offset);
        Assert.Equal(10, player.WallJumpAge);
        Assert.Equal(start, player.Origin);
        Assert.Equal(ArmorAirDashTests.Velocity(vx, 1107), player.Velocity);
        Assert.Equal(Direction.NONE, player.ResolvedWallContact);
        Assert.False(player.BlockedUp);

        // $08:CE7F samples Y - 10. Y = 233 reaches the last solid
        // row at 223. Y = 234 leaves the side clear for $08:CD95.
        var target = Point(60668, 59693 + offset);
        bool ceiling = offset == 256;
        var impact = ceiling ? Point(60668, 61997) : Point(59900, 59693 + offset);
        byte Read(ushort x, ushort y) =>
            (byte)(layout.GetMapAtCell(y >> 4, x >> 4)?.CollisionData ?? CollisionData.NONE);
        var plan = X2LatePlayerWorkPlanner.Measure((ushort)start.X.Floor(), (ushort)start.Y.Floor(),
            (ushort)target.X.Floor(), (ushort)target.Y.Floor(), 1043, (byte)(left ? 0x62 : 0x22),
            8, 0, 0xA153, Read);
        Assert.Equal((byte?)(ceiling ? 8 : left ? 2 : 1), plan.Contacts2B);
        Assert.Equal(impact.X.Floor(), (int)plan.X);
        Assert.Equal(impact.Y.Floor(), (int)plan.Y);

        player.Tick(buttons | toward);
        Assert.Equal(target, player.RequestedPhysicsOrigin);
        Assert.Equal(impact, player.Origin);
        Assert.Equal(ceiling ? Direction.NONE : left ? Direction.LEFT : Direction.RIGHT, player.ResolvedWallContact);
        Assert.Equal(ceiling, player.BlockedUp);
        Assert.Equal(ArmorAirDashTests.Velocity(vx, 1043), player.Velocity);
        Assert.Equal(11, player.WallJumpAge);

        player.Tick(buttons | toward);
        if (ceiling)
        {
            Assert.True(player.Falling);
            Assert.Equal(impact, player.Origin);
        }
        else
        {
            Assert.Equal(12, player.WallJumpAge);
            Assert.Equal(Point(59761, 58714 + offset), player.Origin);
            Assert.Equal(ArmorAirDashTests.Velocity(vx, 979), player.Velocity);
        }
    }

    [Fact]
    public void X2UpperSidePixelLeavesRestingFallingAndSpriteProbesAlone()
    {
        engine.World.ForegroundLayout.AddMap((192, 224), CollisionData.SOLID);
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Origin = (214, 249);
        var spriteTop = player.SpriteCollider.LeftCollider.Top;
        var lower = player.WorldCollider.LeftCollider.Bottom;
        Assert.False(player.WorldCollider.BlockedLeft);
        player.Velocity = (0, -1);
        Assert.True(player.WorldCollider.BlockedLeft);
        Assert.Equal(lower, player.WorldCollider.LeftCollider.Bottom);
        Assert.Equal(spriteTop, player.SpriteCollider.LeftCollider.Top);
        player.Velocity = (0, 1);
        Assert.False(player.WorldCollider.BlockedLeft);
    }
}
