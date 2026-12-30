using System.Reflection;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (PararoidS38 Body, PararoidS38Components Pieces, X2StrikeChainWeapon Tip) ArmPararoidReceiver(
        bool right, bool charged, bool limited)
    {
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        engine.UseOriginalObjectSlots = limited;
        var (chassis, components) = PreparePararoidPieces();
        var body = chassis.Body.Target;
        var prepared = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(PararoidS38Armor), typeof(PararoidS38Free), typeof(Weapon) })
            prepared[type.AssemblyQualifiedName!] = new(type) { Called = true };
        PrepareEnemyExplosion();
        var sounds = Get<Dictionary<string, int>>("precachedSoundsByName");
        sounds["Small Hit"] = sounds["Enemy Helmet Hit"] = 0;
        body.Entrance = PararoidS38Entrance.Underground;
        body.Alive = true;
        body.Health = 36;
        body.Direction = right ? Direction.RIGHT : Direction.LEFT;
        body.Origin = (4034, 1966);
        // Match the second room before priming the component history.
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(3968, 1920, false);
        Assert.Equal(new Vector(3840, 1792), engine.Camera.EventScroll);
        typeof(PararoidS38).GetMethod("EnableCombat", flags)!.Invoke(body, null);
        CompleteSpawns();
        typeof(ContentEnemy).GetMethod("RefreshProfile", flags)!.Invoke(body, null);
        components.Advance(body.Origin, body.Direction, 2);
        components.Advance(body.Origin, body.Direction, 2);
        PrepareFacingSprite<X2StrikeChainWeapon>(BaseEngine.StrikeChainSheet, "Original", 24);
        var hook = engine.Entities.Create<X2StrikeChainWeapon>().Target;
        typeof(Weapon).GetProperty(nameof(Weapon.Shooter))!.SetValue(hook, Target());
        hook.Charged = charged;
        hook.Direction = right ? Direction.LEFT : Direction.RIGHT;
        hook.Alive = true;
        hook.Damage = hook.BaseDamage;
        hook.Control.Begin(body.Origin, !right, charged);
        return (body, components, hook);
    }

    [Theory]
    [InlineData(false, false, 5)]
    [InlineData(true, false, 5)]
    [InlineData(false, true, 8)]
    [InlineData(true, true, 8)]
    public void PararoidArmorIncludesTheOuterTipPixelOnEitherSide(bool right, bool charged, int radius)
    {
        var (body, _, hook) = ArmPararoidReceiver(right, charged, false);
        var armor = body.Armor!;
        int sign = right ? -1 : 1;
        foreach (int side in new[] { -1, 1 })
        {
            foreach (int edge in new[] { -1, 0, 1 })
            {
                hook.Origin = armor.Origin + (sign * (-1 + side * (14 + radius + edge)), -3);
                Assert.Equal(edge <= 0, hook.CanHit(armor));
                hook.Origin = armor.Origin + (sign * (9 + side * (8 + radius + edge)), -3);
                Assert.Equal(edge <= 0, hook.CanHit(body));
            }
        }
        Assert.True(body.CheckTouchingEntities);
        Assert.True(body.ReflectShots);
        Assert.True(armor.AcceptShots);
    }

    [Theory]
    [InlineData(-23, -17, 4)]
    [InlineData(-18, -3, 8)]
    [InlineData(-4, 24, 4)]
    public void PararoidWaitsForThePreviousDisplayByteBeforeScanning(int dx, int dy, int reaction)
    {
        var (body, pieces, tip) = ArmPararoidReceiver(false, false, true);
        var origin = body.Origin;
        tip.Origin = origin + (dx, dy);
        // Move outside the draw window for one visit with no active tip.
        tip.Alive = false;
        engine.Camera.SetOrigin(3520, 1920, false);
        pieces.Advance(origin, body.Direction, 2);
        tip.Alive = true;
        engine.Camera.SetOrigin(3968, 1920, false);
        pieces.Advance(origin, body.Direction, 2);
        Assert.Equal(2, tip.Control.Snapshot.Routine);
        Assert.Equal(30, body.Armor!.Health.Floor());
        pieces.Advance(origin, body.Direction, 2);
        Assert.Equal(reaction, tip.Control.Snapshot.Routine);
        Assert.Equal(reaction == 8 ? 25 : 30, body.Armor.Health.Floor());
    }

    [Theory]
    // The body samples the previous position before the upper guard, armor and feet.
    [InlineData(false, false, -21, -3, 0, 2, 30)]
    [InlineData(false, false, -20, -3, 0, 8, 25)]
    [InlineData(true, false, -20, -3, 0, 8, 25)]
    [InlineData(false, true, -8, -3, 0, 8, 29)]
    [InlineData(false, true, -7, -3, 0, 4, 30)]
    [InlineData(false, true, -6, -3, 2, 8, 29)]
    [InlineData(true, true, -7, -3, 0, 4, 30)]
    [InlineData(false, true, -12, -28, 0, 4, 30)]
    [InlineData(false, true, -8, 17, 0, 8, 29)]
    [InlineData(false, true, -8, 18, 0, 4, 30)]
    [InlineData(false, true, -8, 48, 0, 2, 30)]
    public void PararoidResolvesTheFirstMatchingWeaponSlot(bool right, bool charged, int dx, int dy,
        int lead, int routine, int hp)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var (body, pieces, tip) = ArmPararoidReceiver(right, charged, right);
        int sign = right ? -1 : 1;
        var origin = body.Origin;
        tip.Origin = origin + (sign * dx, dy);
        body.Origin = origin + (sign * lead, 0);
        typeof(PararoidS38).GetMethod("UpdateController", flags)!.Invoke(body, null);
        pieces.Advance(origin, body.Direction, 2);
        Assert.Equal(routine, tip.Control.Snapshot.Routine);
        Assert.Equal(hp, body.Armor!.Health.Floor());
        Assert.Equal(36, body.Health.Floor());
    }
}
