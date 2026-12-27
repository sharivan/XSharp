using XSharp.Enemies.X1;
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
        Assert.Equal(outside, Sprite.OutsideX1Viewport(dx, dy, width, height));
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
    [InlineData(true, 0)]
    [InlineData(false, 0)]
    [InlineData(true, 2.5)]
    [InlineData(false, 2.5)]
    public void X1FullChargeRetainsTheLastLemonSpeedUntilItLaunches(bool right, double previousY)
    {
        engine.PlayerBuster = BusterProfile.X1Strict;
        engine.UseOriginalObjectSlots = true;
        Prepare(typeof(RoadAttacker));
        PrepareEnemyExplosion();
        PrepareBusterSheet();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        var owner = Target();
        owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        var lemon = (BusterLemon)engine.ShootLemon(owner, owner.Origin, false, originalX1GunPose: 0).Target;
        lemon.CreateResources();
        lemon.NotifySpawn();
        lemon.PostSpawn();
        lemon.KillOnOffscreen = false;
        lemon.CheckTouchingEntities = false;
        var speed = new Vector(right ? 5.75 : -5.75, previousY);
        lemon.Velocity = speed;
        var car = (RoadAttacker)Spawn(typeof(RoadAttacker));
        car.Origin = lemon.Origin;
        lemon.Hit(car);
        Assert.Equal(speed, lemon.Velocity);
        lemon.Kill();

        // $83:8C4E leaves +$1A untouched until the launch update.
        owner.Direction = owner.Direction.Oposite();
        var shot = (X1FullCharge)engine.ShootCharged(owner, owner.Origin, 12).Target;
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.KillOnOffscreen = false;
        shot.CheckTouchingEntities = false;
        for (int i = 0; i < 6; i++)
        {
            TickRecoveryActor(shot);
            Assert.Equal(speed, shot.Velocity);
        }
        TickRecoveryActor(shot);
        var launch = shot.Origin;
        var speedX = right ? -8 : 8;
        Assert.Equal(new Vector(speedX, previousY), shot.Velocity);
        TickRecoveryActor(shot);
        Assert.Equal(launch + (speedX, 0), shot.Origin);
        Assert.Equal(new Vector(speedX, previousY), shot.Velocity);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SemiChargeKeepsTheCurrentMuzzleBoxUntilTheNextWeaponUpdate(bool right)
    {
        engine.PlayerBuster = BusterProfile.FromName("x1-strict");
        engine.UseOriginalObjectSlots = true;
        Prepare(typeof(Crusher));
        PrepareBusterSheet();
        var owner = Target();
        owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        var body = (Crusher)Spawn(typeof(Crusher));
        var shot = (BusterSemiCharged)engine.ShootSemiCharged(owner, owner.Origin).Target;
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.CheckTouchingEntities = false;
        shot.KillOnOffscreen = false;

        int sign = right ? 1 : -1;
        for (int tick = 1; tick <= 11; tick++)
        {
            TickRecoveryActor(shot);
            // $81:A368 selects BE21, BE25, BE29, BE2D, then BE31.
            // The target tests the box after the weapon has completed its tick.
            int reach = tick switch { <= 2 => 9, <= 4 => 13, <= 6 => 17, <= 10 => 25, _ => 27 };
            body.Origin = shot.Origin + (sign * (reach + 15), 0);
            Assert.True(shot.CanHit(body), $"Missed shared edge at tick {tick}");
            body.Origin += (sign, 0);
            Assert.False(shot.CanHit(body), $"Used next box at tick {tick}");
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1SemiChargeAppliesTheSavedContactOnTheNextTickAndKeepsSlotFractions(bool right)
    {
        engine.PlayerBuster = BusterProfile.FromName("x1-strict");
        engine.UseOriginalObjectSlots = true;
        Prepare(typeof(RoadAttacker));
        PrepareEnemyExplosion();
        PrepareBusterSheet();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        var owner = Target();
        owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        var car = (RoadAttacker)Spawn(typeof(RoadAttacker));
        var shot = (BusterSemiCharged)engine.ShootSemiCharged(owner, owner.Origin).Target;
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.CheckTouchingEntities = false;
        shot.KillOnOffscreen = false;
        var speed = new Vector(right ? 6 : -6, 0);
        for (int i = 0; i < 12; i++)
        {
            TickRecoveryActor(shot);
            Assert.Equal(speed, shot.Velocity);
        }

        // TAScar 93..104, mirrored around the shot's integer X for left.
        int sign = right ? 1 : -1;
        car.Origin = (5828 + sign * 47 + 0.875, 387.1875);
        Vector start = (5828.75, 378);
        shot.Origin = start;
        Assert.True(shot.CanHit(car));
        shot.Hit(car);
        Assert.Equal(FixedSingle.ZERO, shot.Damage);
        Assert.Equal(start, shot.Origin);
        car.Origin += (30, 10);
        for (int i = 94; i <= 103; i++)
        {
            TickRecoveryActor(shot);
            Assert.True(shot.Hitting);
            Assert.Equal(speed, shot.Velocity);
            Assert.False(shot.MarkedToRemove);
            Assert.Equal(start + (sign * 25, 0), shot.Origin);
        }
        TickRecoveryActor(shot);
        Assert.True(shot.MarkedToRemove);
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
            Assert.Equal(age != 0, shot.Visible);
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
