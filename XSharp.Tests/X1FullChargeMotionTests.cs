using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.AxeMax;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(-32, -16, 256, 224, false)]
    [InlineData(-33, 0, 256, 224, true)]
    [InlineData(0, -17, 256, 224, true)]
    [InlineData(287, 239, 256, 224, false)]
    [InlineData(288, 0, 256, 224, true)]
    [InlineData(0, 240, 256, 224, true)]
    [InlineData(288, 240, 320, 240, false)]
    [InlineData(352, 0, 320, 240, true)]
    public void X1ProjectileBoundsUseTheCameraSizeAndHalfOpenMargins(int dx, int dy, int width, int height, bool outside)
    {
        Assert.Equal(outside, BusterWeapon.OutsideX1ShotBounds(dx, dy, width, height));
    }

    [Theory]
    [InlineData(15, 2)]
    [InlineData(-15, -2)]
    [InlineData(17, 0)]
    public void RisingLogResolvesShallowSideContactWithoutLanding(int dx, int correction)
    {
        Vector log = (469, 1138);
        Vector player = (469 + dx + 0.5, 1115.50390625);
        Box hurtbox = new(player + new Vector(0, -1), (-6, -14), (6, 14));
        Assert.Equal(new Vector(correction, 0), AxeMaxTrunk.RisingDisplacement(log, player, hurtbox));
        Assert.Equal(Vector.NULL_VECTOR, AxeMaxTrunk.RisingDisplacement(log, player - (0, 2), hurtbox - (0, 2)));
    }

    [Theory]
    [InlineData("x1", true)]
    [InlineData("x1", false)]
    [InlineData("x1-strict", true)]
    [InlineData("x1-strict", false)]
    public void X1FullChargeTracksOnlyHorizontalMovementThenLaunchesFromTheLastMuzzle(string profile, bool right)
    {
        engine.PlayerBuster = BusterProfile.FromName(profile);
        PrepareBusterSheet();
        Player owner = Target();
        owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        int Mirror(int x) => right ? x : 800 - x;
        owner.Origin = (Mirror(371) + 0.40625, 1137.6171875);
        BusterCharged shot = (BusterCharged)engine.ShootCharged(owner, (Mirror(394), 1128), 12).Target;
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.CheckTouchingEntities = false;
        shot.KillOnOffscreen = false;

        // Penguin Stage (begin), frames 327..342, and a mirrored case.
        int[] playerX = [371, 372, 374, 375, 377, 378, 380];
        int[] shotX = [396, 397, 399, 400, 402, 403, 403, 411, 419, 427, 435, 443, 451, 459, 467, 475];
        for (int age = 0; age < shotX.Length; age++)
        {
            owner.Origin = (Mirror(playerX[System.Math.Min(age, 6)]) + 0.40625, 1137.6171875 + age);
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
            Assert.Equal(new Vector(Mirror(shotX[age]), 1131), shot.Origin);
            if (age >= 6)
                Assert.Equal(new Vector(right ? 8 : -8, 0), shot.Velocity);
            if (age == 0)
                continue;

            (int offset, int rx, int ry) = age switch
            {
                1 => (0, 9, 11),
                < 6 => (4, 13, 11),
                9 or 10 or 15 => (-1, 21, 17),
                _ => (-4, 18, 17)
            };
            int center = Mirror(shotX[age] + offset);
            Assert.Equal((FixedSingle)(center - rx), shot.Hitbox.Left);
            Assert.Equal((FixedSingle)(center + rx), shot.Hitbox.Right);
            Assert.Equal((FixedSingle)(1131 - ry), shot.Hitbox.Top);
            Assert.Equal((FixedSingle)(1131 + ry), shot.Hitbox.Bottom);
        }
    }
}
