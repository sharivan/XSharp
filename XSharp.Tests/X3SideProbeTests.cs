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
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X3SideProbeIncludesTheLastLedgePixelThenClearsItDuringAscent(bool left)
    {
        // Catfish Stage (neons to heart tank) 79..81, translated by whole
        // tiles. The right-hand variant reflects the fixed-point coordinates.
        engine.PlayerProfile = PlayerProfile.X3;
        engine.World.ForegroundLayout.AddMap((left ? 192 : 256, 256), CollisionData.SOLID);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX3);
        player.ClearFloorContact();
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.AscendingJump(15);
        var side = left ? Direction.LEFT : Direction.RIGHT;
        var keys = (left ? Keys.LEFT : Keys.RIGHT) | Keys.JUMP | Keys.DASH;
        player.Direction = side;
        player.Origin = new Vector(FixedSingle.FromPixelsAndSubPixels(left ? 215 : 248, left ? 0x61 : 0x9E),
            FixedSingle.FromPixelsAndSubPixels(249, 0xDD));
        var vx = FixedSingle.FromSubpixels(left ? -885 : 885);
        player.Velocity = (vx, FixedSingle.FromSubpixels(-403));
        player.PushKeys(keys);

        player.Tick(keys);
        Assert.Equal(new Vector(FixedSingle.FromPixelsAndSubPixels(left ? 214 : 249, left ? 0xEC : 0x13),
            FixedSingle.FromPixelsAndSubPixels(248, 0x8A)), player.Origin);
        Assert.Equal(new Vector(vx, FixedSingle.FromSubpixels(-339)), player.Velocity);
        Assert.Equal(side, player.ResolvedWallContact);
        Assert.Equal(side, player.GetWallJumpDir());
        Assert.False(player.Landed);

        player.Tick(keys);
        Assert.Equal(new Vector(FixedSingle.FromPixelsAndSubPixels(left ? 211 : 252, left ? 0x77 : 0x88),
            FixedSingle.FromPixelsAndSubPixels(247, 0x77)), player.Origin);
        Assert.Equal(new Vector(vx, FixedSingle.FromSubpixels(-275)), player.Velocity);
        Assert.Equal(Direction.NONE, player.ResolvedWallContact);
        Assert.Equal(Direction.NONE, player.GetWallJumpDir());
    }

    [Theory]
    [InlineData("x3", 256, 247, false)]
    [InlineData("x3", 256, 248, true)]
    [InlineData("x3", 224, 249, true)]
    [InlineData("x3", 224, 250, false)]
    [InlineData("x2", 256, 248, true)]
    [InlineData("x2", 224, 249, false)]
    [InlineData("legacy", 256, 248, false)]
    public void X3SideProbeUsesItsOwnUpperAndLowerEndpoints(string profile, int tileY, int y, bool contact)
    {
        var physics = profile switch
        {
            "x3" => PlayerPhysicsProfile.MegaManX3,
            "x2" => PlayerPhysicsProfile.MegaManX2,
            _ => PlayerPhysicsProfile.Legacy
        };
        engine.World.ForegroundLayout.AddMap((192, tileY), CollisionData.SOLID);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(physics);
        player.Origin = (214, y);
        Assert.Equal(contact, player.WorldCollider.BlockedLeft);
    }
}
