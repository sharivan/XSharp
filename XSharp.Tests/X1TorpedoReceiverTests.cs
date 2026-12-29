using System.Reflection;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Enemy = XSharp.Engine.Entities.Enemies.Enemy;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private const BindingFlags TorpedoFields = BindingFlags.Instance | BindingFlags.NonPublic;
    private static readonly Type TorpedoType = typeof(X1HomingTorpedoWeapon);

    private sealed class TorpedoReceiver : Enemy
    {
        public byte? Row { get; set; }
        public override byte? X1WeaponResponseRow => Row;
    }

    private (MoleBorer Actor, X1HomingTorpedoWeapon Torpedo, X1HomingTorpedoProgram Program) PrepareTorpedo(bool charged)
    {
        Prepare(typeof(MoleBorer));
        Floor();
        Target();
        PrepareEnemyExplosion();
        var sounds = Get<Dictionary<string, int>>("precachedSoundsByName");
        sounds["Small Hit"] = sounds["Enemy Helmet Hit"] = 0;
        var actor = (MoleBorer) Spawn(typeof(MoleBorer));
        actor.Origin = (128, 172);
        actor.UseOriginalTerrainPatches = false;
        actor.CameraEventSlotAddress = 0x0E68;
        engine.Player.Origin = (40, 148);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 284), false);
        StepMoleBorer(actor);
        Assert.True(actor.Alive && actor.Visible && !actor.Spawning && !actor.IgnoreShots);
        using var bank = typeof(X1HomingTorpedoTests).Assembly.GetManifestResourceStream("Weapons/X1/HomingTorpedo.bin");
        Assert.NotNull(bank);
        var program = new X1HomingTorpedoProgram(bank);
        var muzzle = X1ShotgunIceControl.Muzzle(engine.Player.Origin, 0, true);
        var torpedo = new X1HomingTorpedoWeapon
        {
            Alive = true, Charged = charged, PlayerOwner = engine.Player, Direction = Direction.RIGHT,
            DefaultDirection = Direction.LEFT, Origin = muzzle, ReflectionSoundGame = OriginalGame.X1
        };
        var control = new X1HomingTorpedoControl();
        control.Begin(program, muzzle, true, charged, 0);
        TorpedoType.GetField("control", TorpedoFields)!.SetValue(torpedo, control);
        return (actor, torpedo, program);
    }

    private static Enemy? FindTorpedoTarget(X1HomingTorpedoWeapon torpedo)
    {
        TorpedoType.GetMethod("Acquire", TorpedoFields)!.Invoke(torpedo, null);
        return (TorpedoType.GetField("target", TorpedoFields)!.GetValue(torpedo) as EntityReference<Enemy>)?.Target;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TorpedoChecksTheLastResponseRowOnlyWhenAcquiring(bool charged)
    {
        var (actor, torpedo, _) = PrepareTorpedo(charged);
        Assert.Null(FindTorpedoTarget(torpedo));
        var tracked = TorpedoType.GetMethod("Tracked", BindingFlags.Static | BindingFlags.NonPublic)!;
        Assert.True((bool)tracked.Invoke(null, [actor])!);
        var roster = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        var t = typeof(TorpedoReceiver);
        roster[t.AssemblyQualifiedName!] = new(t) { Called = true };
        var other = engine.Entities.Create<TorpedoReceiver>().Target;
        other.Alive = other.Visible = true;
        other.Health = 12;
        other.Origin = (160, 172);
        other.CameraEventSlotAddress = 0x0EA8;
        other.Row = 9;
        Assert.Same(other, FindTorpedoTarget(torpedo));
        other.Row = 0;
        Assert.True((bool)tracked.Invoke(null, [other])!);
        Assert.Null(FindTorpedoTarget(torpedo));
        other.Row = 1;
        Assert.Same(other, FindTorpedoTarget(torpedo));
        other.Row = null;
        Assert.Same(other, FindTorpedoTarget(torpedo));
        other.Visible = false;
        Assert.Null(FindTorpedoTarget(torpedo));
        other.Health = 0;
        Assert.False((bool)tracked.Invoke(null, [other])!);
    }

    [Fact]
    public void UnlockedTorpedoCrossesAboveTheBodyBeforeHittingTheDrill()
    {
        var (actor, torpedo, program) = PrepareTorpedo(false);
        var state = TorpedoType.GetField("control", TorpedoFields)!;
        var control = (X1HomingTorpedoControl)state.GetValue(torpedo)!;
        var current = FindTorpedoTarget(torpedo);
        for (int age = 0; age <= 39; age++)
        {
            bool locked = current != null;
            if (control.Steering && !locked) current = FindTorpedoTarget(torpedo);
            control.Step(program, engine.X1WeaponView, locked, current?.Origin);
            state.SetValue(torpedo, control);
            torpedo.Origin = control.Origin;
            torpedo.Damage = torpedo.BaseDamage;
            torpedo.Visible = true;
            StepMoleBorer(actor);
            if (age == 7) Assert.Equal(new Vector(68.5, 145), control.Origin);
            if (age == 27) Assert.Equal(new Vector(134.75, 145), control.Origin);
            if (age == 39) Assert.Equal(new Vector(198.5, 145), control.Origin);
            Assert.Equal(age == 39, torpedo.CanHit(actor));
            if (torpedo.CanHit(actor)) torpedo.Hit(actor);
            Assert.Equal(60, actor.Health.Floor());
        }
        Assert.Equal(FixedSingle.ZERO, torpedo.Damage);
    }
}
