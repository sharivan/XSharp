using System.Reflection;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, 12, 0)]
    [InlineData(false, 14, 0)]
    [InlineData(false, 15, 0)]
    [InlineData(false, 16, 1)]
    [InlineData(true, 8, 0)]
    [InlineData(true, 9, 0)]
    [InlineData(true, 10, 1)]
    [InlineData(true, 12, 3)]
    [InlineData(true, 15, 6)]
    [InlineData(true, 16, 7)]
    public void FrostShieldUsesSeparateColumnsForHeldAndDetachedIce(bool detached, int hp, int remainder)
    {
        var player = PrepareX3ContactPlayer(false);
        RegisterFrostShield();
        Assert.True(engine.SpawnFrostShield(player, true, detached, Direction.LEFT, (108, 100)));
        var ice = Assert.Single(FrostShots());
        ice.CreateResources();
        ice.NotifySpawn();
        ice.PostSpawn();
        if (!detached)
        {
            for (int age = 1; age < 44; age++) AdvanceDepartureParts(ice);
            Assert.Equal(0, ice.Damage.Floor());
            AdvanceDepartureParts(ice);
        }

        var first = SpawnCrablaster(ice.PixelOrigin);
        var next = SpawnCrablaster(ice.PixelOrigin);
        first.Health = hp;
        next.Health = 16;
        Assert.Same(ice, CheckWeaponContact(first));
        Assert.Equal(remainder, first.Health.Floor());
        Assert.Equal(detached ? 0x21 : 0x16, ice.NativeWeaponIndex);
        Assert.Equal(detached ? 10 : 5, ice.BaseDamage.Floor());

        // $04:CF60 keeps the shot available even at exact zero. Only a
        // positive remainder goes through $04:CF4E and blocks a second hit.
        var response = ice.TraceController!.Value;
        bool lethal = remainder == 0;
        Assert.Equal(lethal ? 6 : 8, response.Routine);
        Assert.Equal(!lethal ? 0 : detached ? 12 : 4, response.Phase);
        Assert.Equal(lethal, ice.Damage > 0);
        Assert.Same(lethal ? ice : null, CheckWeaponContact(next));
        Assert.Equal(!lethal ? 16 : detached ? 7 : 1, next.Health.Floor());
        Assert.Equal(8, ice.TraceController!.Value.Routine);
        Assert.Equal(0, ice.TraceController!.Value.Phase);
        Assert.Equal(0, ice.Damage.Floor());
        AdvanceDepartureParts(ice);
        Assert.Equal(10, ice.TraceController!.Value.Routine);
        Assert.Empty(engine.Entities.OfType<X3FrostFragment>());
        Assert.Single(engine.Entities.OfType<X3WeaponImpact>());
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void DetachedFrostShieldBreaksOnlyIfTheLastReceiverDies(bool firstDestroyed, bool nextDestroyed)
    {
        var ice = new X3ChargedFrostShieldControl();
        ice.Begin((100, 100), true, true);
        ice.Contact(firstDestroyed, (98, 97));
        Assert.Equal(firstDestroyed, ice.CanDamage);
        ice.Contact(nextDestroyed, (106, 102));
        bool broken = firstDestroyed && nextDestroyed;
        Assert.Equal(broken ? 6 : 8, ice.Routine);
        Assert.Equal(broken ? 12 : 0, ice.Phase);
        ice.Step(default, (_, _) => throw new InvalidOperationException());
        Assert.Equal(10, ice.Routine);
        Assert.False(ice.CanDamage);
        Assert.Equal(!broken, ice.ReflectionRequested);
        Assert.Equal(firstDestroyed ? new Vector(106, 102) : new Vector(98, 97), ice.ReflectionOrigin);
        Assert.Equal(broken ? (byte?)14 : null, ice.FragmentImage);
        Assert.Equal(broken ? (byte?)0x2C : null, ice.SoundRequested);
    }

    [Theory]
    [InlineData(-4, 0, false, false)]
    [InlineData(7, -3, false, false)]
    [InlineData(7, -3, true, false)]
    [InlineData(7, -3, false, true)]
    public void DetachedFrostShieldUsesTheCurrentPoseAndRetainsItsSlotFractions(
        int dx, int dy, bool turn, bool noGun)
    {
        var player = PrepareX3ContactPlayer(false);
        RegisterFrostShield();
        ImportX3WeaponSlots([[0, 0, 0, 0, 0, 0, 32, 128], [0, 1, 0, 0, 0, 0, 164, 64]]);
        player.Walk(Direction.LEFT, preparing: true);
        var parent = Assert.Single(StartDepartureParts<X3FrostShieldWeapon>(player, 1));
        for (int age = 0; age < 402; age++) AdvanceDepartureParts(parent);
        Assert.Equal(1, parent.TraceController!.Value.Timer);
        var old = parent.PixelOrigin;
        player.Origin += (dx, dy);
        if (turn) player.Walk(Direction.RIGHT, preparing: true);
        if (noGun) player.StartLadderMount();
        AdvanceDepartureParts(parent);
        Assert.Equal(10, parent.TraceController!.Value.Routine);
        Assert.Equal(old, parent.PixelOrigin);

        var child = Assert.Single(FrostShots(), f => f.Detached);
        child.CreateResources();
        child.NotifySpawn();
        child.PostSpawn();
        // Image 13 has a socket at (+/-26,-6). Image 67 has none, so
        // $01:8B99 must leave the two words copied by $01:BD43 intact.
        var anchor = noGun ? old : player.Origin.RoundToFloor() + (turn ? 26 : -26, -6);
        Assert.Equal(anchor + (0.640625, 0.25), child.Origin);
        Assert.Equal(turn ? 1 : -1, child.Velocity.X.Floor());
        Assert.Equal(180, child.TraceController!.Value.Timer);
        Assert.Equal(12, child.TraceController!.Value.Phase);
    }

    [Theory]
    [InlineData(47, 8, 1050, 10)]
    [InlineData(47, 8, 1050, 32)]
    [InlineData(47, 8, 1050, 33)]
    [InlineData(126, 10, 975, 10)]
    [InlineData(126, 10, 975, 32)]
    [InlineData(126, 10, 975, 33)]
    public void WetFrostShieldRemainsInhibitedWhileRisingAndFloating(int steps, int phase, int y, int dy)
    {
        var player = PrepareDrillReceiver(typeof(EarthCommander), EarthCommander.Data, typeof(EarthCommanderRotor));
        RegisterFrostShield();
        Assert.True(engine.SpawnFrostShield(player, true, false, Direction.LEFT, (128, 112)));
        var ice = Assert.Single(FrostShots());
        ice.CreateResources();
        ice.NotifySpawn();
        ice.PostSpawn();
        // X3 stage 04. Keep the last attached image and an unobstructed
        // path up to the water line. The receiver runs before the next step.
        var control = new X3ChargedFrostShieldControl();
        control.Begin((2667, 962), false);
        for (int t = 0; t < steps; t++)
            control.Step(new((2681, 1058), 164, false, t, 2560, 896, 960), (p, _) => new(p, 0));
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(X3FrostShieldWeapon).GetField("charge", flags)!.SetValue(ice, control);
        typeof(X3FrostShieldWeapon).GetMethod("Sync", flags)!.Invoke(ice, null);
        Assert.Equal(phase, control.Phase);
        Assert.Equal(new Vector(2658, y), ice.PixelOrigin);

        var body = engine.Entities.Create<EarthCommander>(new { Origin = ice.PixelOrigin + (0, dy) }).Target;
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        Assert.Equal(dy <= 32, X3BusterControl.Intersects(ice.Hitbox, body.Hitbox));
        typeof(X3FrostShieldWeapon).GetMethod("OnTouching", flags)!.Invoke(ice, [body]);
        Assert.Equal(5, body.Health.Floor());
        Assert.False(ice.CanHit(body));
        Assert.False(control.CanDamage);
        Assert.Equal(0, ice.Damage.Floor());
        Assert.Equal(2, control.Routine);
    }
}
