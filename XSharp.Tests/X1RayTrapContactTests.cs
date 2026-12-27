using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(1, false, false, true)]  // Original projectile-slot fractions.
    [InlineData(1, true, false, true)]   // The current host inherits the emitter's fractions.
    [InlineData(-1, false, false, true)]
    [InlineData(1, false, true, true)]
    [InlineData(1, false, false, false)]
    public void X1RayTrapLaserTestsTheFirstOverlapBeforeFlight(
        int sign, bool emitterFractions, bool immune, bool strict)
    {
        Prepare(typeof(RayTrap));
        Floor();
        PrepareEnemyExplosion();
        Get<Dictionary<string, int>>("precachedSoundsByName")["X Hurt"] = 0;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(RayTrapLaser).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(RayTrapLaser)) { Called = true };
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var player = Target();
        player.CapturePhysics(strict ? PlayerPhysicsProfile.MegaManXStrict : PlayerPhysicsProfile.MegaManX2);
        player.CheckTouchingEntities = true;
        player.Health = 16;
        player.Velocity = (sign, 2);
        // USA Rev 1, translated by (-800,-5120). X is stationary during
        // wall-kick preparation and retains both velocity words on damage.
        player.Origin = (sign == 1 ? 184.8203125 : 71.1796875, 122.5703125);
        player.UpdatePartition(true);
        if (immune)
            player.MakeInvincible(120);

        var launch = emitterFractions ? new Vector(80, 44.5) : new Vector(80.40625, 44.0625);
        if (sign < 0)
            launch = (256 - launch.X, launch.Y);
        var speed = new Vector(sign * 11.28125, 11.28125);
        RayTrapLaser shot = engine.Entities.Create<RayTrapLaser>();
        shot.Origin = launch;
        shot.LaunchVelocity = speed;
        shot.Kind = 4; // Contact record $86:C33B, center (+/-17,5), radii (5,5).
        shot.Facing = sign == 1 ? Direction.RIGHT : Direction.LEFT;
        shot.Spawn();
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();

        UpdateRayTrapActor(shot, 7);
        Assert.Equal(launch + 7 * speed, shot.Origin);
        Assert.Equal(shot.Origin + (17 * sign, 5), shot.Hitbox.Center);
        Assert.Equal(16, player.Health.Floor());
        Assert.False(player.TakingDamage);

        UpdateRayTrapActor(shot, 1);
        bool accepted = strict && !immune;
        Assert.Equal(accepted ? 14 : 16, player.Health.Floor());
        Assert.Equal(accepted, player.TakingDamage);
        Assert.Equal(new Vector(sign, 2), player.Velocity);
        Assert.Equal(launch + 8 * speed, shot.Origin);
        Assert.Equal(speed, shot.Velocity);
        Assert.False(shot.MarkedToRemove);

        if (strict)
        {
            UpdateRayTrapActor(shot, 1);
            Assert.Equal(accepted ? 14 : 16, player.Health.Floor());
            Assert.Equal(launch + 9 * speed, shot.Origin);
        }
    }
}
