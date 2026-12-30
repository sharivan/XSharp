using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;


public partial class CommonEnemyIntegrationTests
{
    private sealed class SolarFlightReceiver : Player
    {
        internal int Accepted { get; private set; }
        protected override Box GetHitbox() => Consts.HITBOX;

        protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
        {
            if (Health != 16) return false;
            Accepted = damage.Floor();
            return true;
        }
    }

    private (SoleSolar body, SolarFlightReceiver player, X2ActorDispatcher dispatcher) PrepareSolarFlight(
        bool homing, bool left, int light, bool contact)
    {
        PrepareX2CameraPool(true);
        Prepare(typeof(SoleSolar));
        PrepareSlidameDestruction();
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(SolarFlightReceiver), typeof(SoleSolarSeeker) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        int x = homing ? 904 : 1032, y = homing ? 952 : 904;
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(x, y + 16, false);
        var player = engine.Entities.Create<SolarFlightReceiver>().Target;
        player.Alive = true;
        player.Origin = (x + (left ? -64 : 64), y - (homing ? 80 : 64));
        player.Health = 16;
        player.CheckTouchingEntities = contact;
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var body = (SoleSolar)ContentEnemyRegistration.Create(engine, SoleSolar.Data,
            (ushort)(homing ? 2 : 0), new Vector(x, y));
        Assert.True(X2ActorDispatcher.AdmitCameraEnemy(engine, body));
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        body.Light = (SoleSolarLight)light;
        int birth = homing ? new[] { 212, 255, 425 }[light] : light == 0 ? 206 : 249;
        for (int visit = 1; visit <= birth; visit++)
            RunSolarVisit(body);
        return (body, player, Assert.Single(engine.Entities.OfType<X2ActorDispatcher>()));
    }

    private void RunSolarShot(Enemy shot)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        if (shot.Spawning)
        {
            engine.spawnedEntities.Remove(shot);
            FinishSpawn(shot);
        }
        StepSoleSolar(shot, 1);
        engine.AdvanceAfterCameraControllers(false);
    }

    // 0 stationary receiver, 1 blocked, 2 blocked with a tracking camera.
    [Theory]
    [InlineData(false, 0, 0)]
    [InlineData(false, 0, 1)]
    [InlineData(false, 0, 2)]
    [InlineData(false, 1, 0)]
    [InlineData(false, 1, 1)]
    [InlineData(false, 1, 2)]
    [InlineData(true, 0, 0)]
    [InlineData(true, 0, 1)]
    [InlineData(true, 0, 2)]
    [InlineData(true, 1, 0)]
    [InlineData(true, 1, 1)]
    [InlineData(true, 1, 2)]
    public void SoleSolarBeamTestsRangeBeforeMovementAndKeepsFlyingAfterImpact(bool left, int light, int mode)
    {
        var (_, player, _) = PrepareSolarFlight(false, left, light, mode == 0);
        var shot = Assert.Single(engine.Entities.OfType<SoleSolarBeam>());
        int last = mode == 2 ? 97 : left ? 49 : 48;
        int sign = left ? -1 : 1;
        int damage = light == 0 ? 5 : 3;
        int[] bright = [19, 19, 19, 19, 21, 20, 20, 20, 20, 22];
        for (int age = 1; age <= last; age++)
        {
            if (mode == 2)
                engine.Camera.SetOrigin(shot.Origin.X, 920, false);
            RunSolarShot(shot);
            int moves = mode == 2 ? age - 1 : System.Math.Min(age - 1, last - 2);
            Assert.Equal(new Vector(1032 + sign * (8 + 4 * moves), 835), shot.Origin);
            Assert.Equal(new Vector(sign * 4, 0), shot.Velocity);
            Assert.Equal(damage, shot.ContactDamage.Floor());
            bool hit = mode == 0 && age >= (light == 0 ? 9 : 11);
            Assert.Equal(hit ? damage : 0, player.Accepted);
            Assert.Equal(hit ? 16 - damage : 16, player.Health.Floor());
            Assert.Equal(age == last, shot.MarkedToRemove);
            if (age == last) continue;
            Assert.Equal(255, shot.Health.Floor());
            Assert.Equal(light == 0 ? bright[moves % 10] : 18, shot.CurrentAnimation.CurrentFrame);
            int dx = shot.Origin.X.Floor() - engine.Camera.Left.Floor();
            bool blink = 96 - moves < 16 && (engine.FrameCounter & 1) != 0;
            Assert.Equal(age > 1 && dx is >= -32 and < 288 && !blink, shot.Visible);
        }
        Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
    }

    [Theory]
    [InlineData(0, -27, 0, false)]
    [InlineData(0, -26, 0, true)]
    [InlineData(0, 26, 0, true)]
    [InlineData(0, 27, 0, false)]
    [InlineData(0, 0, -19, false)]
    [InlineData(0, 0, -18, true)]
    [InlineData(0, 0, 20, true)]
    [InlineData(0, 0, 21, false)]
    [InlineData(1, -18, 0, false)]
    [InlineData(1, -17, 0, true)]
    [InlineData(1, 17, 0, true)]
    [InlineData(1, 18, 0, false)]
    [InlineData(1, 0, -18, false)]
    [InlineData(1, 0, -17, true)]
    [InlineData(1, 0, 19, true)]
    [InlineData(1, 0, 20, false)]
    public void SoleSolarBeamUsesClosedPlayerEdgesAfterItsStep(int light, int dx, int dy, bool hit)
    {
        var (_, player, _) = PrepareSolarFlight(false, false, light, true);
        var shot = Assert.Single(engine.Entities.OfType<SoleSolarBeam>());
        RunSolarShot(shot);
        RunSolarShot(shot);
        player.Origin = shot.Origin + (4 + dx, dy);
        RunSolarShot(shot);
        Assert.Equal(hit, player.Accepted != 0);
        Assert.False(shot.MarkedToRemove);
    }

    [Theory]
    [InlineData(false, 0, 2)]
    [InlineData(false, 0, 82)]
    [InlineData(false, 0, 83)]
    [InlineData(false, 0, 84)]
    [InlineData(false, 0, 85)]
    [InlineData(false, 0, 96)]
    [InlineData(false, 0, 97)]
    [InlineData(false, 1, 2)]
    [InlineData(false, 1, 82)]
    [InlineData(false, 1, 83)]
    [InlineData(false, 1, 84)]
    [InlineData(false, 1, 85)]
    [InlineData(false, 1, 96)]
    [InlineData(false, 1, 97)]
    [InlineData(true, 0, 2)]
    [InlineData(true, 0, 82)]
    [InlineData(true, 0, 83)]
    [InlineData(true, 0, 84)]
    [InlineData(true, 0, 85)]
    [InlineData(true, 0, 96)]
    [InlineData(true, 0, 97)]
    [InlineData(true, 1, 2)]
    [InlineData(true, 1, 82)]
    [InlineData(true, 1, 83)]
    [InlineData(true, 1, 84)]
    [InlineData(true, 1, 85)]
    [InlineData(true, 1, 96)]
    [InlineData(true, 1, 97)]
    public void SoleSolarBeamContactIgnoresThePreviousDrawAndThePendingExpiry(bool left, int light, int age)
    {
        var (_, player, _) = PrepareSolarFlight(false, left, light, false);
        var shot = Assert.Single(engine.Entities.OfType<SoleSolarBeam>());
        for (int visit = 1; visit < age; visit++)
        {
            engine.Camera.SetOrigin(shot.Origin.X, 920, false);
            RunSolarShot(shot);
        }

        Assert.Equal(0, player.Accepted);
        int sign = left ? -1 : 1;
        engine.Camera.SetOrigin(shot.Origin.X, 920, false);
        player.Origin = shot.Origin + (4 * sign, 0);
        player.CheckTouchingEntities = true;
        RunSolarShot(shot);

        Assert.Equal(player.Origin, shot.Origin);
        Assert.Equal(light == 0 ? 5 : 3, player.Accepted);
        Assert.Equal(age == 97, shot.MarkedToRemove);
        if (age is >= 82 and < 97)
            Assert.Equal((engine.FrameCounter & 1) == 0, shot.Visible);
    }
}
