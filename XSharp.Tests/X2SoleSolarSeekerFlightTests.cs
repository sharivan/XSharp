using System.Security.Cryptography;

using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // test_x2_solar_flight.py. Each sample contains X, Y and both
    // speeds in 1/256 pixels, frame, player HP and active submission.
    [Theory]
    [InlineData(false, 0, true, "510937B299A69CA2E1FBE02B48F79D36A7F4F16CA454212AD308B43860B927F1")]
    [InlineData(false, 0, false, "0F6965621C65AB60B5A2F7E227955AEAF0475E1AEE2C46A86EE6E548D56B20E0")]
    [InlineData(true, 0, true, "422837531EA8A87B86D56AD951F511A2B84C534822C5F7505AB6FBE0666725DF")]
    [InlineData(true, 0, false, "3159CDB0FFFF3321C35E02C86A6719F280F6FDFE274AE15293F17E17498BFEB6")]
    [InlineData(false, 1, false, "42FE6A9434E0BA6A83B9245B5BE48726F482066E7E078FEBB2E59BE57E00E761")]
    [InlineData(false, 2, false, "54D9B6E16B2DD54C1B3FF18BD91D1AE6AF2325F82CA36FF17F6F26CD60464AE5")]
    public void SoleSolarSeekerFollowsTheOriginalFlightUntilRelease(bool left, int light, bool contact, string expected)
    {
        if (left) Floor();
        var (body, player, dispatcher) = PrepareSolarFlight(true, left, light, contact);
        if (left) engine.World.ForegroundLayout.AddMap((784, 896), (CollisionData)0x3B);
        var shot = Assert.Single(engine.Entities.OfType<SoleSolarSeeker>());
        int last = contact ? 29 : left ? 72 : 201;
        using var counts = new MemoryStream();
        using var output = new BinaryWriter(counts);
        for (int age = 1; age <= last; age++)
        {
            RunSolarShot(shot);
            Assert.False(shot.MarkedToRemove);
            Assert.Equal(1, dispatcher.SolarCount(body));
            Assert.Equal(contact && age == last ? 2 : 0, player.Accepted);
            if (age == 1)
            {
                Assert.Equal(new Vector(left ? 892 : 916, 883), shot.Origin);
                Assert.Equal(new Vector(left ? -4 : 4, 0), shot.Velocity);
                Assert.False(shot.Visible);
            }
            output.Write((int)(shot.Origin.X.RawValue >> 8));
            output.Write((int)(shot.Origin.Y.RawValue >> 8));
            output.Write((int)(shot.Velocity.X.RawValue >> 8));
            output.Write((int)(shot.Velocity.Y.RawValue >> 8));
            output.Write((int)shot.CurrentAnimation.CurrentFrame);
            output.Write(player.Health.Floor());
            output.Write(shot.Visible ? 1 : 0);
        }
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(counts.ToArray())));
        Assert.Equal(shot.PixelOrigin, Assert.Single(engine.Entities.OfType<X2EnemyExplosion>()).Origin);
        RunSolarShot(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(0, dispatcher.SolarCount(body));
    }

    [Theory]
    [InlineData(-65, 0, false)]
    [InlineData(-64, 0, true)]
    [InlineData(319, 0, true)]
    [InlineData(320, 0, false)]
    [InlineData(0, -65, false)]
    [InlineData(0, -64, true)]
    [InlineData(0, 287, true)]
    [InlineData(0, 288, false)]
    public void SoleSolarSeekerChecksRangeAfterMotionAndLeavesSilently(int dx, int dy, bool inside)
    {
        var (body, _, dispatcher) = PrepareSolarFlight(true, false, 0, false);
        var shot = Assert.Single(engine.Entities.OfType<SoleSolarSeeker>());
        RunSolarShot(shot);
        engine.Camera.SetOrigin(917 - dx + 128, 883 - dy + 128, false);
        Assert.Equal(new Vector(917 - dx, 883 - dy), engine.Camera.EventScroll);
        RunSolarShot(shot);
        Assert.Equal(new Vector(917, 883), shot.PixelOrigin);
        Assert.False(shot.MarkedToRemove);
        Assert.Equal(1, dispatcher.SolarCount(body));
        RunSolarShot(shot);
        Assert.Equal(inside, !shot.MarkedToRemove);
        Assert.Equal(inside ? 1 : 0, dispatcher.SolarCount(body));
        Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
    }

    [Theory]
    [InlineData(-13, 0, false)]
    [InlineData(-12, 0, true)]
    [InlineData(12, 0, true)]
    [InlineData(13, 0, false)]
    [InlineData(0, -20, false)]
    [InlineData(0, -19, true)]
    [InlineData(0, 21, true)]
    [InlineData(0, 22, false)]
    public void SoleSolarSeekerUsesClosedPlayerEdgesAfterMotion(int dx, int dy, bool hit)
    {
        var (_, player, _) = PrepareSolarFlight(true, false, 0, true);
        var shot = Assert.Single(engine.Entities.OfType<SoleSolarSeeker>());
        RunSolarShot(shot);
        RunSolarShot(shot);
        player.Origin = (919 + dx, 883 + dy);
        RunSolarShot(shot);
        Assert.Equal(new Vector(919, 883), shot.PixelOrigin);
        Assert.Equal(hit ? 2 : 0, player.Accepted);
        Assert.Equal(hit, engine.Entities.OfType<X2EnemyExplosion>().Any());
    }

    // $1F35 selects weapons last here. Keep the standing gun stationary
    // and let the actual charged control extend and return without terrain.
    private sealed class SolarChainWorld(Player player) : IX2StrikeChainWorld
    {
        public X2StrikeChainPlayer Player => new(player.Origin, player.Origin.X.Floor(), (0, 6), false, true);
        public X2StrikeChainContact Probe(Vector origin, Vector velocity) =>
            new(origin, 0, 0, origin.X.Floor(), origin.Y.Floor());
        public int Drops { get; private set; }
        public void DropItem(Vector origin) => Drops++;
        public bool TryGrab(Vector origin) => false;
        public void Carry(Vector origin) => throw new InvalidOperationException();
        public void Release() { }
        public void PullPlayer(Vector origin) => throw new InvalidOperationException();
        public void StopPlayerFall() => throw new InvalidOperationException();
    }

    [Fact]
    public void SoleSolarChargedChainHitsTwoSeekersThenKeepsDamagingTheirSource()
    {
        var (body, player, dispatcher) = PrepareSolarFlight(true, false, 0, false);
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        PrepareFacingSprite<X2StrikeChainWeapon>(BaseEngine.StrikeChainSheet, "Original", 24);
        var hook = engine.Entities.Create<X2StrikeChainWeapon>().Target;
        typeof(Weapon).GetProperty(nameof(Weapon.Shooter))!.SetValue(hook, player);
        hook.Charged = true;
        hook.Direction = Direction.LEFT;
        var world = new SolarChainWorld(player);
        var hits = new List<(int age, int health)>();
        var bodyHits = new List<int>();
        int debit = 0;
        for (int age = 1; age <= 37; age++)
        {
            if (age == 3)
            {
                hook.Alive = true;
                hook.Control.Begin(player.Origin + world.Player.GunOffset, false, true);
            }
            hook.Origin = hook.Control.Origin;
            hook.Damage = hook.Control.CanDamage ? hook.BaseDamage : 0;
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            var shot = engine.Entities.OfType<SoleSolarSeeker>().SingleOrDefault(s => !s.MarkedToRemove);
            if (shot != null)
            {
                Assert.Equal(0x1318, shot.SlotAddress);
                if (shot.Spawning)
                {
                    engine.spawnedEntities.Remove(shot);
                    FinishSpawn(shot);
                }
                if (age == 21)
                    Assert.Equal(new Vector(916, 883) + (FixedSingle.FromSubpixels(160), FixedSingle.FromSubpixels(24)), shot.Origin);
                int health = shot.Health.Floor();
                StepSoleSolar(shot, 1);
                if (shot.Health < health) hits.Add((age, shot.Health.Floor()));
            }
            if (age == 24)
            {
                Assert.Equal(new Vector(914, 878), hook.Origin);
                Assert.Equal(6, hook.Control.Snapshot.Routine);
            }
            int previous = body.Health.Floor();
            StepSoleSolar(body, 1);
            // The body uses the generic weapon callback, after the shot pass.
            if (hook.CanHit(body)) hook.Hit(body);
            if (body.Health < previous) bodyHits.Add(age);
            if (age == 24) Assert.Equal(8, hook.Control.Snapshot.Routine);
            engine.AdvanceAfterCameraControllers(false);
            Assert.Equal(age < 25 ? 1 : 0, dispatcher.SolarCount(body));
            if (age >= 3)
            {
                hook.Control.Step(world);
                Assert.Equal(age is 18 or 19 or >= 23 and <= 29 or 36 or 37 ? 16 : 0, hook.Control.EnergyDebit);
                Assert.Equal(age < 19 ? 0 : age < 37 ? 1 : 2, world.Drops);
                debit += hook.Control.EnergyDebit;
            }
        }
        Assert.Equal([(18, 1), (19, 0), (23, 1), (24, 0)], hits);
        Assert.Equal([24, 25, 26, 27, 28, 29, 36, 37], bodyHits);
        // Two receivers share hit 24. The hook pays once for that update.
        Assert.Equal(11 * 16, debit);
        Assert.Equal(0, dispatcher.SolarCount(body));
        Assert.True(body.Broke);
    }
}
