using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(100, 101)]
    [InlineData(68, 75)]
    [InlineData(84, 84)]
    public void X3LemonImpactMeasuresOverlapWithTheFlippedBoxAndUsesItsRawEdge(int y, int expected)
    {
        // Origin 86, raw Y offset +2, radius 14. Collision uses center 84,
        // reconstruction uses 88, and deep overlaps retain the gun coordinate.
        Box shell = new((128, 86), (-23, -16), (23, 12));
        Box shot = new((119, y), (-4, -4), (4, 4));
        Assert.Equal(new Vector(119, expected), X3BusterControl.ContactPoint(shell, shot, shot.Origin, 86));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void X3LemonImpactKeepsOnlyTheLastAcceptedContactBeforeRetirement(byte id)
    {
        var control = new X3BusterControl();
        control.Initialize(id, true, (120, 96));
        Assert.Null(control.PendingLemonImpact);
        control.Hit(true, (121, 96));
        control.Hit(false, (122, 97));
        control.Hit(false, (123, 98));
        Assert.Equal<Vector?>(new Vector(122, 97), control.PendingLemonImpact);
        control.Step((100, 96), 49, 0, 0);
        Assert.False(control.Alive);
        Assert.Null(control.PendingLemonImpact);

        control.Initialize(id, true, (120, 96));
        Assert.True(control.Reflect());
        Assert.Null(control.PendingLemonImpact);
        control.Step((100, 96), 49, 0, 0);
        control.Step((100, 96), 49, 512, 0);
        Assert.False(control.Alive);
        Assert.Null(control.PendingLemonImpact);
    }

    [Theory]
    [InlineData(6, false, false)]
    [InlineData(6, true, false)]
    [InlineData(0, false, false)]
    [InlineData(0, true, false)]
    [InlineData(6, false, true)]
    public void X3LemonReservesTheSavedImpactOnItsNextWeaponPass(byte id, bool lethal, bool full)
    {
        var weapons = PrepareX3ShotSlots(1);
        Prepare(typeof(Crablaster));
        PrepareEnemyExplosion();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var ram = new byte[8192];
        ram[0x189C] = 0x40;
        ram[0x189F] = 0x80;
        effects.RestoreVacantRecords(ram);
        for (int i = 0; i < (full ? 40 : 4); i++)
            Assert.True(effects.TryAllocate(1000 + i, out _));

        var owner = Target();
        owner.Direction = Direction.RIGHT;
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 112), false);
        NativeX3Buster shot = engine.Entities.Create<NativeX3Buster>(new
        {
            PlayerOwner = owner,
            WeaponId = id,
            OverrideProfile = BusterProfile.X3,
            Origin = new Vector(119, 100)
        });
        shot.Spawn();
        StartArmWeapon(shot);
        void Dispatch()
        {
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
        Dispatch();

        // Catfish opening, translated by (-616, -2600). The dash shot at
        // (735, 2700) latches (735, 2701) against the shell at (744, 2686).
        var receiver = Spawn(typeof(Crablaster));
        receiver.Origin = (128, 86);
        receiver.UpsideDown = true;
        receiver.Health = lethal ? 1 : 7;
        shot.NotifyHit(receiver, shot.Damage);
        Assert.Equal(lethal ? 6 : 8, (int)shot.OriginalState.Routine);
        Assert.Empty(engine.Entities.OfType<X3WeaponImpact>());
        Assert.Equal(0, weapons.FreeCount);
        receiver.Origin += (13, 17);
        Dispatch();
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(1, weapons.FreeCount);
        if (full)
        {
            Assert.Empty(engine.Entities.OfType<X3WeaponImpact>());
            Assert.False(effects.HasFree);
            return;
        }

        var impact = Assert.Single(engine.Entities.OfType<X3WeaponImpact>());
        Assert.Equal(0x1898, impact.NativeSlot.Address);
        Assert.Equal(shot.Layer, impact.Layer);
        Assert.Equal(new Vector(119, 101), impact.Origin);
        Assert.True(effects.TryAllocate(2000, out var next));
        Assert.Equal(0x18B8, next.Address);
        Assert.False(impact.UpdateAfterCamera);
        impact.CreateResources();
        impact.NotifySpawn();
        impact.PostSpawn();
        Assert.Equal(new Vector(119.25, 101.5), impact.Origin);
        // The ordinary pass also initializes a late effect without DoFrame.
        for (int tick = 0; tick <= 7; tick++)
        {
            impact.PreThink();
            if (tick != 0) impact.DoFrame();
            impact.PostThink();
            Assert.Equal(tick == 7, impact.MarkedToRemove);
            if (tick < 7) Assert.Equal(tick, impact.CurrentAnimation.CurrentFrame);
        }
        Assert.True(effects.TryAllocate(2001, out var reused));
        Assert.Equal(0x1898, reused.Address);
    }
}
