using System.Reflection;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using Enemy = XSharp.Engine.Entities.Enemies.Enemy;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static readonly FieldInfo SparkControlField = typeof(X1ElectricSparkWeapon)
        .GetField("control", BindingFlags.Instance | BindingFlags.NonPublic)!;

    private static X1ElectricSparkControl SparkState(X1ElectricSparkWeapon shot) =>
        (X1ElectricSparkControl) SparkControlField.GetValue(shot)!;

    private static X1ElectricSparkProgram ReadSparkProgram()
    {
        using var stream = typeof(X1ElectricSparkTests).Assembly.GetManifestResourceStream("Weapons/X1/ElectricSpark.bin");
        Assert.NotNull(stream);
        return new(stream);
    }

    private static void StepSpark(X1ElectricSparkWeapon shot, X1ElectricSparkProgram program, byte material = 0)
    {
        var control = SparkState(shot);
        control.Step(program, new X1ShotgunIceControl.View(0, 0), _ => material);
        SparkControlField.SetValue(shot, control);
        shot.Origin = control.Origin;
        shot.Damage = control.CanDamage ? shot.BaseDamage : 0;
        shot.Visible = control.Visible;
    }

    private (MoleBorer First, MoleBorer Second) PrepareBorerReceivers()
    {
        Prepare(typeof(MoleBorer));
        Floor();
        Target();
        PrepareEnemyExplosion();
        var sounds = Get<Dictionary<string, int>>("precachedSoundsByName");
        sounds["Small Hit"] = sounds["Enemy Helmet Hit"] = 0;
        var first = (MoleBorer) Spawn(typeof(MoleBorer));
        var second = (MoleBorer) Spawn(typeof(MoleBorer));
        first.Origin = second.Origin = (128, 172);
        first.UseOriginalTerrainPatches = second.UseOriginalTerrainPatches = false;
        return (first, second);
    }

    private X1ElectricSparkWeapon StartSpark(X1ElectricSparkProgram program, Vector origin, bool charged,
        bool child = false, bool register = false)
    {
        var shot = register ? engine.Entities.Create<X1ElectricSparkWeapon>().Target : new X1ElectricSparkWeapon();
        shot.Alive = true;
        shot.PlayerOwner = engine.Player;
        shot.Charged = charged;
        shot.Origin = origin;
        shot.Direction = Direction.RIGHT;
        shot.DefaultDirection = Direction.LEFT;
        shot.ReflectionSoundGame = OriginalGame.X1;
        shot.Subtype = child ? (byte)1 : (byte)0;
        var control = new X1ElectricSparkControl();
        control.Begin(origin, true, charged, child, (0, 3));
        SparkControlField.SetValue(shot, control);
        StepSpark(shot, program);
        return shot;
    }

    private static void ScanBorerWeapons(MoleBorer actor, params Weapon[] shots) =>
        typeof(Enemy).GetMethod("ResolveOriginalWeapons", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(actor, [shots, false]);

    [Fact]
    public void ReflectedSparkKeepsItsSplitDelayEvenWhileOverlappingTheDrill()
    {
        var (first, _) = PrepareBorerReceivers();
        var program = ReadSparkProgram();
        var origin = first.Origin + (48, 12);
        var shot = StartSpark(program, origin, false);
        ScanBorerWeapons(first, shot);
        Assert.Equal(4, SparkState(shot).Routine);
        for (int age = 2; age <= 8; age++)
        {
            StepSpark(shot, program);
            Assert.False(shot.CanHit(first));
            ScanBorerWeapons(first, shot);
            Assert.Equal(age == 8 ? 2 : 0, SparkState(shot).Children);
            Assert.Equal(origin, shot.Origin);
        }

        var child = StartSpark(program, origin, false, child: true);
        Assert.True(child.CanHit(first));
        ScanBorerWeapons(first, child);
        StepSpark(child, program);
        Assert.False(child.CanHit(first));
        Assert.Equal(4, SparkState(child).Phase);
        Assert.Equal(origin + (0, 3), child.Origin);
        Assert.Equal(60, first.Health.Floor());
    }

    [Fact]
    public void SparkReachingTerrainWithoutAReflectionCanStillHitDuringTheDelay()
    {
        var (first, _) = PrepareBorerReceivers();
        var program = ReadSparkProgram();
        var shot = StartSpark(program, first.Origin, false);
        StepSpark(shot, program, 0x34);
        StepSpark(shot, program);
        Assert.Equal(2, SparkState(shot).Phase);
        Assert.True(shot.CanHit(first));
        ScanBorerWeapons(first, shot);
        Assert.Equal(59, first.Health.Floor());
    }

    [Theory]
    [InlineData(48, 48, 4, 2, 60)]
    [InlineData(0, 48, 8, 4, 58)]
    [InlineData(48, 0, 4, 8, 58)]
    [InlineData(0, 0, 8, 2, 58)]
    [InlineData(0, 35, 8, 4, 58)]
    [InlineData(-39, -40, 8, 2, 58)]
    public void ChargedSparkUsesOneSlotForEachReceiver(int dx0, int dx1, int state0, int state1, int health)
    {
        var (first, _) = PrepareBorerReceivers();
        var program = ReadSparkProgram();
        var main = StartSpark(program, first.Origin + (dx0, 5), true);
        var opposite = StartSpark(program, first.Origin + (dx1, 5), true, child: true);
        ScanBorerWeapons(first, main, opposite);
        Assert.Equal(state0, SparkState(main).Routine);
        Assert.Equal(state1, SparkState(opposite).Routine);
        Assert.Equal(health, first.Health.Floor());
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 2)]
    public void SparkOnlyContinuesToTheSecondBodyWhenTheFirstHitIsLethal(bool charged, int damage)
    {
        var (first, second) = PrepareBorerReceivers();
        var program = ReadSparkProgram();
        var shot = StartSpark(program, first.Origin, charged);
        first.Health = damage;
        ScanBorerWeapons(first, shot);
        Assert.Equal(6, SparkState(shot).Routine);
        Assert.True(shot.CanHit(second));
        ScanBorerWeapons(second, shot);
        Assert.Equal(60 - damage, second.Health.Floor());
        Assert.Equal(8, SparkState(shot).Routine);
        Assert.False(shot.CanHit(second));
        StepSpark(shot, program);
        Assert.Equal(charged, shot.CanHit(second));
    }

    [Fact]
    public void ChargedSparkReopensOnTheNextSweepAndStillStopsAtTheRecoveringBody()
    {
        var (first, second) = PrepareBorerReceivers();
        var program = ReadSparkProgram();
        var shot = StartSpark(program, first.Origin, true);
        for (int age = 1; age <= 7; age++)
        {
            if (age > 1)
            {
                StepSpark(shot, program);
                StepMoleBorer(first);
            }
            Assert.True(shot.CanHit(first));
            ScanBorerWeapons(first, shot);
            ScanBorerWeapons(second, shot);
            Assert.Equal(8, SparkState(shot).Routine);
            Assert.Equal(age == 7 ? 56 : 58, first.Health.Floor());
            Assert.Equal(60, second.Health.Floor());
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TwoSparksAtTheDrillUseRosterOrderOnlyWithoutNumberedShots(bool limited)
    {
        engine.UseOriginalObjectSlots = limited;
        var (first, _) = PrepareBorerReceivers();
        var program = ReadSparkProgram();
        var prepared = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var t in new[] { typeof(Weapon), typeof(X1SpecialWeapon) })
            prepared[t.AssemblyQualifiedName!] = new(t) { Called = true };
        PrepareFacingSprite<X1ElectricSparkWeapon>(BaseEngine.ElectricSparkSheet, "Original", 32);
        var origin = first.Origin + (48, 12);
        var firstCreated = StartSpark(program, origin, true, register: true);
        var secondCreated = StartSpark(program, origin, true, register: true);
        if (limited)
        {
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1228, 64, 8).Pool;
            Assert.True(pool.TryAllocate(secondCreated.Index, out var earlier));
            Assert.True(pool.TryAllocate(firstCreated.Index, out var later));
            Assert.Equal(0x1228, earlier.Address);
            Assert.Equal(0x1268, later.Address);
        }
        ScanBorerWeapons(first, firstCreated, secondCreated);
        Assert.Equal(limited ? 2 : 4, SparkState(firstCreated).Routine);
        Assert.Equal(limited ? 4 : 2, SparkState(secondCreated).Routine);
    }
}
