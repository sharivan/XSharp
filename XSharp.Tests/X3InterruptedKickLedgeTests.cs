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
    [Fact]
    public void X3InterruptedArmKicksIntoTheLeftLedgeAndClearsItAfterTwoContacts()
    {
        // Heart tank 262..278, translated by 89 horizontal and 72 vertical tiles.
        static Vector Point(int x, int sx, int y, int sy) =>
            new(FixedSingle.FromPixelsAndSubPixels(x, sx), FixedSingle.FromPixelsAndSubPixels(y, sy));

        var player = PrepareEquippedX3Arms();
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
        engine.World.ForegroundLayout.AddMap((192, 240), CollisionData.SOLID);
        engine.World.ForegroundLayout.AddMap((192, 256), CollisionData.SOLID);
        player.ClearFloorContact();
        player.Fall();
        player.Direction = Direction.LEFT;
        player.Origin = Point(219, 181, 250, 89);
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.Velocity = (FixedSingle.FromSubpixels(-885), FixedSingle.FromSubpixels(320));
        player.RestoreNativeBusterCharge(new(0, 0, 1, 2, 6, 0, 2));
        const Keys travel = Keys.LEFT | Keys.DASH;
        const Keys held = travel | Keys.SHOT | Keys.JUMP;
        player.PushKeys(travel);
        player.Tick(travel | Keys.SHOT);
        Assert.Equal(Direction.LEFT, player.GetWallJumpDir());
        for (int visit = 1; visit <= 6; visit++)
        {
            player.Tick(held);
            Assert.Equal(visit, player.WallJumpAge);
            Assert.Equal(visit == 1 ? Direction.LEFT : Direction.RIGHT, player.Direction);
            Assert.Equal(Point(219, 181, 250, 89), player.Origin);
        }

        Assert.Equal(FixedSingle.FromSubpixels(-885), player.Velocity.X);
        player.Tick(held);
        Assert.Equal(Point(216, 64, 245, 70), player.Origin);
        player.Tick(held);
        Assert.Equal(Direction.LEFT, player.ResolvedWallContact);
        Assert.Equal(Point(214, 203, 240, 115), player.Origin);
        player.Tick(held);
        Assert.Equal(Direction.LEFT, player.ResolvedWallContact);
        Assert.Equal(Point(214, 86, 235, 224), player.Origin);
        player.Tick(held);
        Assert.Equal(Direction.NONE, player.ResolvedWallContact);
        Assert.Equal(Point(210, 225, 231, 141), player.Origin);
        for (int visit = 11; visit <= 14; visit++)
            player.Tick(held);
        Assert.Equal(Direction.RIGHT, player.Direction);
        Assert.Equal(Point(200, 130, 220, 20), player.Origin);
        player.Tick(held);
        Assert.Equal(Direction.LEFT, player.Direction);
        Assert.Equal(Point(197, 13, 216, 193), player.Origin);
    }
}
