using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class IglooNativeContact : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X1;
        public byte NativeWeaponIndex { get; set; }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void IglooKeepsItsNativePlacementOffscreenUntilTheDoorClearsEnemies(bool nativeSlots)
    {
        PrepareArmorContent();
        engine.UseOriginalObjectSlots = nativeSlots;
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        actions[typeof(Igloo).AssemblyQualifiedName!] = new PrecacheAction(typeof(Igloo)) { Called = true };
        Igloo igloo = engine.Entities.Create<Igloo>(new { Origin = new Vector(100, 100) });
        igloo.SpawnOnCameraColumn = true;
        igloo.Spawn(); igloo.NotifySpawn(); igloo.PostSpawn();
        engine.Camera.SetOrigin((2048, 128), false);
        for (int i = 0; i <= igloo.MinimumIntervalToKillOnOffScreen + 1; i++)
            TickPlatformSprite(igloo);
        Assert.Equal(nativeSlots, igloo.Alive && !igloo.MarkedToRemove);
        if (nativeSlots)
        {
            engine.KillAllAliveEnemiesAndWeapons();
            Assert.True(igloo.MarkedToRemove);
        }
    }

    [Theory]
    [InlineData(0x04, 0)]
    [InlineData(0x00, 16)]
    [InlineData(0x01, 16)]
    [InlineData(0x02, 16)]
    [InlineData(0x0A, 13)]
    [InlineData(0x14, 12)]
    [InlineData(0x19, 11)]
    [InlineData(0x1A, 6)]
    public void IglooUsesItsOwnFireWaveAndRideArmorResistance(int column, int expectedHealth)
    {
        PrepareArmorContent();
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(Igloo), typeof(IglooNativeContact) })
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        Igloo igloo = engine.Entities.Create<Igloo>(new { Origin = new Vector(100, 100) });
        igloo.Spawn(); igloo.NotifySpawn(); igloo.PostSpawn();
        igloo.Place();
        IglooNativeContact contact = engine.Entities.Create<IglooNativeContact>(new { NativeWeaponIndex = (byte)column });
        contact.Spawn(); contact.NotifySpawn(); contact.PostSpawn();
        contact.Hurt(igloo, 1);
        Assert.Equal((FixedSingle)expectedHealth, igloo.Health);
        Assert.Equal(HitResponse.REFLECT, igloo.HitResponse);
        Assert.Equal(expectedHealth > 0, igloo.Respawnable);
        Assert.Equal(expectedHealth > 0, igloo.SpawnOnNear);
    }
}
