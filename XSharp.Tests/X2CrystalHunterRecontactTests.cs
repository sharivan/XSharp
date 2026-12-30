using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private sealed class CrystalReceiver : Enemy, IX2WeaponImpactEmitter
    {
        public List<Vector> Impacts { get; } = [];
        public override bool CanBeCrystallized => true;
        protected override void OnCreate() { }
        protected override Box GetHitbox() => new(-8, -8, 16, 16);
        public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;
        public void SpawnImpact(ushort weaponSlotAddress, Vector contact) => Impacts.Add(contact);
    }

    private (X2CrystalHunterWeapon Shot, CrystalReceiver First, CrystalReceiver Second) FireCrystalAtTwoTargets(int secondHP)
    {
        Set("soundChannels", Enumerable.Range(0, 8).Select(_ => SilentDrillChannel()).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("Enemy Helmet Hit", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Enemy Helmet Hit"] = 0 });
        var player = PrepareX2Departure(BaseEngine.CrystalHunterWeaponId);
        var shot = FireX2DepartureAttack<X2CrystalHunterWeapon>(player, false);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        var type = typeof(CrystalReceiver);
        actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        CrystalReceiver Target(int hp, int dx)
        {
            var body = engine.Entities.Create<CrystalReceiver>().Target;
            body.Alive = true;
            body.Health = hp;
            body.Origin = shot.Origin + (dx, 0);
            Assert.True(shot.CanHit(body));
            return body;
        }
        return (shot, Target(1, -16), Target(secondHP, 16));
    }

    [Fact]
    public void CrystalHunterRetainsTheLastLethalContactUntilTheWeaponPass()
    {
        var (shot, first, second) = FireCrystalAtTwoTargets(1);
        var expected = shot.Origin.RoundToFloor() + (8, 0);
        shot.NotifyHit(first, 1);
        Assert.True(shot.CanHit(second));
        Assert.Equal(16, shot.Hitbox.Width.Floor());
        shot.NotifyHit(second, 1);
        Assert.Empty(first.Impacts.Concat(second.Impacts));
        second.Origin += (20, 0);
        AdvanceSpecialSlot(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(expected, Assert.Single(first.Impacts.Concat(second.Impacts)));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CrystalHunterCapturesTheFirstSurvivorAndCancelsAnyPendingImpact(bool lethalFirst)
    {
        var (shot, first, second) = FireCrystalAtTwoTargets(3);
        if (lethalFirst) shot.NotifyHit(first, 1);
        Assert.True(shot.CanHit(second));
        shot.NotifyHit(second, 1);
        Assert.Same(second, shot.CapturedEnemy);
        Assert.False(shot.CanHit(first));
        Assert.False(first.IsCrystallized);
        Assert.True(second.IsCrystallized);
        AdvanceSpecialSlot(shot);
        Assert.False(shot.MarkedToRemove);
        Assert.Equal(CrystalHunterPhase.Capture, shot.OriginalState.Phase);
        Assert.Empty(first.Impacts.Concat(second.Impacts));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CrystalHunterReflectionCancelsAnyPendingImpact(bool lethalFirst)
    {
        var (shot, first, second) = FireCrystalAtTwoTargets(3);
        var speed = shot.OriginalState.Vx;
        if (lethalFirst) shot.NotifyHit(first, 1);
        Assert.True(shot.CanHit(second));
        shot.Reflect();
        Assert.False(shot.CanHit(first));
        AdvanceSpecialSlot(shot);
        Assert.False(shot.MarkedToRemove);
        Assert.Null(shot.CapturedEnemy);
        Assert.Equal(-speed, shot.OriginalState.Vx);
        Assert.Equal(29, shot.OriginalState.ReflectionCooldown);
        Assert.Empty(first.Impacts.Concat(second.Impacts));
    }
}
