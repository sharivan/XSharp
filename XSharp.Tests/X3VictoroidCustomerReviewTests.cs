using System.Reflection;
using XSharp.Enemies.X3;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private VictoroidCustomer SpawnVictoroidCustomer(int dx)
    {
        Floor();
        Prepare(typeof(VictoroidCustomer));
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(VictoroidBullet), typeof(VictoroidGrenade) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Target().Origin = new Vector(100 + dx, 100);
        var body = (VictoroidCustomer) Spawn(typeof(VictoroidCustomer));
        body.KillOnOffscreen = false;
        return body;
    }

    private static void TickVictoroidCustomer(Sprite sprite, int ticks = 1)
    {
        for (int tick = 0; tick < ticks; tick++)
        {
            sprite.PreThink();
            sprite.DoFrame();
            sprite.PostThink();
        }
    }

    [Theory]
    [InlineData(-50, -2, -14)]
    [InlineData(50, 2, 14)]
    public void VictoroidCustomerAlternatesGrenadePortsAndRecoversAfterFourShots(int dx, int inner, int outer)
    {
        var body = SpawnVictoroidCustomer(dx);
        TickVictoroidCustomer(body, 250);
        Assert.Equal(0x0F, body.Script);
        Assert.Equal(3, engine.Entities.OfType<VictoroidBullet>().Count());
        Assert.Empty(engine.Entities.OfType<VictoroidGrenade>());

        // The first shot follows 48 idle updates, then the $18 release marker.
        // Recovery starts the 16-count wait on the second tick after each release.
        for (int i = 0; i < 4; i++)
        {
            if (i != 0)
            {
                TickVictoroidCustomer(body, 16);
                Assert.Equal(0x0F, body.Script);
            }
            TickVictoroidCustomer(body, 2);
            Assert.Equal(0x18, body.Script);
            Assert.Equal(17, body.CurrentAnimation.CurrentFrame);
            Assert.Equal(i, engine.Entities.OfType<VictoroidGrenade>().Count());
            TickVictoroidCustomer(body);
            var shots = engine.Entities.OfType<VictoroidGrenade>().ToArray();
            Assert.Equal(i + 1, shots.Length);
            var shot = shots[i];
            Assert.Equal(body.Origin + (i % 2 == 0 ? inner : outer, -26), shot.Origin);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(dx * 8), -4), shot.LaunchVelocity);
        }

        Assert.Equal(0x0F, body.Script);
        TickVictoroidCustomer(body, 47);
        Assert.Equal(0x0F, body.Script);
        Assert.Equal(4, engine.Entities.OfType<VictoroidGrenade>().Count());
        TickVictoroidCustomer(body, 2);
        Assert.InRange(body.Script, 0x10, 0x17);
    }

    [Fact]
    public void VictoroidCustomerGrenadeUsesBodyDistanceAndIntegratesGravityBeforeMoving()
    {
        var body = SpawnVictoroidCustomer(50);
        TickVictoroidCustomer(body, 253);
        var grenade = Assert.Single(engine.Entities.OfType<VictoroidGrenade>());
        grenade.CreateResources();
        grenade.NotifySpawn();
        grenade.PostSpawn();
        grenade.KillOnOffscreen = false;
        Assert.Equal(29, grenade.CurrentAnimation.CurrentFrame);
        Assert.Equal((FixedSingle) 9, grenade.Health);
        Assert.Equal((FixedSingle) 6, grenade.ContactDamage);
        Assert.Equal(new Vector(102, 74), grenade.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(400), -4), grenade.Velocity);
        TickVictoroidCustomer(grenade);
        var first = new Vector(FixedSingle.FromSubpixels(400), FixedSingle.FromSubpixels(-960));
        Assert.Equal(first, grenade.Velocity);
        Assert.Equal(new Vector(102, 74) + first, grenade.Origin);
        TickVictoroidCustomer(grenade, 15);
        Assert.Equal((FixedSingle) 0, grenade.Velocity.Y);
        Assert.Equal(new Vector(127, 44), grenade.Origin);
        TickVictoroidCustomer(grenade);
        Assert.Equal(FixedSingle.FromSubpixels(64), grenade.Velocity.Y);
    }

    [Fact]
    public void VictoroidCustomerAddsOneUpperShotPerGrenadeIntervalOnlyWhileAirborne()
    {
        var body = SpawnVictoroidCustomer(50);
        TickVictoroidCustomer(body, 255);
        Assert.Equal(3, engine.Entities.OfType<VictoroidBullet>().Count());
        typeof(Player).GetField("state", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(engine.Player, PlayerState.JUMP);
        TickVictoroidCustomer(body);
        var bullets = engine.Entities.OfType<VictoroidBullet>().ToArray();
        Assert.Equal(4, bullets.Length);
        Assert.Equal(body.Origin + (4, -17), bullets[3].Origin);
        TickVictoroidCustomer(body, 17);
        Assert.Equal(4, engine.Entities.OfType<VictoroidBullet>().Count());
        TickVictoroidCustomer(body);
        Assert.Equal(5, engine.Entities.OfType<VictoroidBullet>().Count());
    }

    [Fact]
    public void VictoroidCustomerGrenadeExplodesOnTerrainDuringDescent()
    {
        PrepareEnemyExplosion();
        var body = SpawnVictoroidCustomer(50);
        TickVictoroidCustomer(body, 253);
        var grenade = Assert.Single(engine.Entities.OfType<VictoroidGrenade>());
        for (int x = 96; x <= 192; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 96), CollisionData.SOLID);
        grenade.CreateResources();
        grenade.NotifySpawn();
        grenade.PostSpawn();
        grenade.KillOnOffscreen = false;
        TickVictoroidCustomer(grenade, 34);
        Assert.False(grenade.MarkedToRemove);
        TickVictoroidCustomer(grenade);
        if (!grenade.MarkedToRemove) TickVictoroidCustomer(grenade);
        Assert.True(grenade.MarkedToRemove);
        Assert.False(body.MarkedToRemove);
    }
}
