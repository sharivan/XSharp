using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using ProbeShot = XSharp.Tests.LadderGapPhysicsTests.WeaponPolicyProbeShot;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private ProbeShot TombortPlayerShot(Player player)
    {
        var type = typeof(ProbeShot);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var shot = engine.Entities.Create<ProbeShot>().Target;
        shot.Prepare(player);
        return shot;
    }

    private static void TickTombort(ContentEnemy actor, int ticks = 1)
    {
        while (ticks-- > 0)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Theory]
    [InlineData(0, 64)]
    [InlineData(1, 48)]
    [InlineData(2, 32)]
    [InlineData(0x40, 64)]
    public void TombortPlacementSelectsTheFlightLengthAndComplementsVerticalSpeedAtHalfway(int placement, int duration)
    {
        var definition = Prepare(typeof(Tombort));
        engine.Camera.SetOrigin((128, 112), false);
        Target();
        var body = (Tombort) ContentEnemyRegistration.Create(engine, definition, (ushort) placement, (180, 100));
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        body.KillOnOffscreen = false;
        Assert.Equal((ushort) 0, body.Subtype);
        Assert.Equal(duration, body.FlightTicks);
        Assert.Equal(16, body.CurrentAnimation.CurrentFrame);
        // Camera placements dispatch $07:D83E once before the first wait tick.
        Assert.True(body.SpawnOnCameraColumn);
        TickTombort(body);
        Assert.False(body.Visible);
        Assert.Equal(new Vector(180, 100), body.Origin);
        TickTombort(body, 95);
        Assert.True(body.Visible);
        Assert.Equal(Direction.LEFT, body.Direction);
        Assert.Equal(new Vector(-2, 0), body.Velocity);
        Assert.Equal(new Vector(180, 100), body.Origin);
        Assert.Empty(engine.Entities.OfType<TombortShot>());

        engine.RNG.UpdateSeed(2);
        TickTombort(body);
        Assert.Equal(Direction.RIGHT, body.Direction);
        Assert.Equal(4, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(180, 100), body.Origin);
        Assert.Equal(new Vector(2, 2), body.Velocity);
        TickTombort(body, duration / 2 - 1);
        Assert.Equal(new Vector(2, 2), body.Velocity);
        TickTombort(body);
        Assert.Equal(new Vector(180 + duration, 100 + duration), body.Origin);
        Assert.Equal(new Vector(2, FixedSingle.FromSubpixels(-511)), body.Velocity);
        TickTombort(body, duration / 2);
        Assert.Equal(new Vector(180 + duration * 2, 100 + FixedSingle.FromSubpixels(duration / 2)), body.Origin);
        Assert.Equal(16, body.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<TombortShot>());
    }

    [Theory]
    [InlineData(150, -1)]
    [InlineData(50, 1)]
    public void TombortPausesForAnIncreaseInPlayerShotsAndResumesAfterOneThreeWayVolley(int playerX, int sign)
    {
        Prepare(typeof(Tombort));
        var projectile = typeof(TombortShot);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[projectile.AssemblyQualifiedName!] = new(projectile) { Called = true };
        var player = Target();
        player.Origin = (playerX, 100);
        var body = (Tombort) Spawn(typeof(Tombort));
        engine.RNG.UpdateSeed(1);
        var shot = TombortPlayerShot(player);
        TickTombort(body, 96);
        Assert.Equal(new Vector(100, 100), body.Origin);
        Assert.Equal(new Vector(sign * 2, 0), body.Velocity);
        TickTombort(body);
        Assert.Equal(19, body.CurrentAnimation.CurrentFrame);
        TickTombort(body, 17);
        Assert.Equal(7, body.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<TombortShot>());
        TickTombort(body);
        Assert.Equal(new Vector(100, 100), body.Origin);
        var volley = engine.Entities.OfType<TombortShot>().OrderByDescending(s => s.LaunchVelocity.X.Abs.RawValue).ToArray();
        Assert.Equal(3, volley.Length);
        int[] vx = [818, 614, 248], vy = [614, 818, 992];
        for (int i = 0; i < volley.Length; i++)
        {
            var bullet = volley[i];
            bullet.NotifySpawn();
            bullet.PostSpawn();
            var muzzle = new Vector(100 - sign * 12, 112);
            var velocity = new Vector(FixedSingle.FromSubpixels(sign * vx[i]), FixedSingle.FromSubpixels(vy[i]));
            Assert.Equal(muzzle, bullet.Origin);
            Assert.Equal(velocity, bullet.Velocity);
            Assert.Equal(15, bullet.CurrentAnimation.CurrentFrame);
            Assert.Equal((FixedSingle) 2, bullet.ContactDamage);
            TickTombort(bullet);
            Assert.Equal(muzzle + velocity, bullet.Origin);
        }

        TickTombort(body, 24);
        Assert.Equal(new Vector(100, 100), body.Origin);
        Assert.Equal(4, body.CurrentAnimation.CurrentFrame);
        TickTombort(body);
        Assert.Equal(new Vector(100 + sign * 2, 100), body.Origin);
        shot.Melee = true;
        TickTombort(body);
        Assert.Equal(new Vector(100 + sign * 4, 100), body.Origin);
        shot.Melee = false;
        TickTombort(body);
        Assert.Equal(19, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(100 + sign * 4, 100), body.Origin);
    }
}
