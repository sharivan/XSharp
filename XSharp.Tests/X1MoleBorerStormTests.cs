using System.Reflection;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (MoleBorer First, MoleBorer Second, X1StormTornadoWeapon Storm) PrepareStormReceivers(
        bool charged, bool right)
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
        var shot = new X1StormTornadoWeapon
        {
            Alive = true, Charged = charged, Origin = first.Origin, Damage = 1,
            Direction = right ? Direction.RIGHT : Direction.LEFT
        };
        var control = new X1StormTornadoControl();
        control.Begin(shot.Origin, right, charged, false);
        typeof(X1StormTornadoWeapon).GetField("control", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(shot, control);
        return (first, second, shot);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void MoleBorerConsumesAStormContactEvenWhenRecoveryRestoresItsHealth(bool charged, bool right)
    {
        var (first, second, storm) = PrepareStormReceivers(charged, right);
        int debit = charged ? 2 : 1;
        for (int age = 0; age <= 6; age++)
        {
            if (age > 0) StepMoleBorer(first);
            // Hold an overlap. Each dispatch restores the weapon's response,
            // independently of the receiver's six-visit recovery.
            storm.Origin = first.Origin;
            storm.Damage = 1;
            Assert.True(storm.CanHit(first));
            Assert.True(storm.CanHit(second));
            storm.Hit(first);
            if (storm.CanHit(second)) storm.Hit(second);
            Assert.Equal(60 - (age == 6 ? 2 : 1) * debit, first.Health.Floor());
            Assert.Equal(60, second.Health.Floor());
            Assert.Equal(0, storm.Damage.Floor());
        }

        // Separation permits a new receiver, even while the first recovers.
        second.Origin = first.Origin + (160, 0);
        storm.Origin = second.Origin;
        storm.Damage = 1;
        Assert.False(storm.CanHit(first));
        Assert.True(storm.CanHit(second));
        storm.Hit(second);
        Assert.Equal(60 - debit, second.Health.Floor());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MoleBorerLethalStormLeavesTheNextBodyEligible(bool charged)
    {
        var (first, second, storm) = PrepareStormReceivers(charged, true);
        first.Health = charged ? 2 : 1;
        storm.Hit(first);
        Assert.Equal(0, first.Health.Floor());
        Assert.True(storm.CanHit(second));
        storm.Hit(second);
        Assert.Equal(charged ? 58 : 59, second.Health.Floor());
        Assert.Equal(0, storm.Damage.Floor());
    }

    [Theory]
    [InlineData(-68, false, 60)]
    [InlineData(-67, true, 58)]
    [InlineData(-66, true, 58)]
    [InlineData(66, true, 58)]
    [InlineData(67, true, 58)]
    [InlineData(68, true, 60)]
    [InlineData(106, true, 60)]
    [InlineData(107, true, 60)]
    [InlineData(108, false, 60)]
    public void ChargedStormCountsTheBodyAndDrillEdgesInBothDirections(int offset, bool touches, int health)
    {
        var (first, second, storm) = PrepareStormReceivers(true, true);
        first.Direction = Direction.RIGHT;
        second.Direction = Direction.LEFT;
        foreach (var target in new[] { first, second })
        {
            storm.Damage = 1;
            storm.Origin = target.Origin + (target == first ? offset : -offset, 0);
            Assert.Equal(touches, storm.CanHit(target));
            storm.Hit(target);
            Assert.Equal(health, target.Health.Floor());
            Assert.Equal(touches ? 0 : 1, storm.Damage.Floor());
        }
    }

    [Fact]
    public void ProtectedMoleBorerConsumesTheStormWithoutStartingBreakup()
    {
        var (first, second, storm) = PrepareStormReceivers(true, true);
        first.Health = 1;
        first.Invincible = true;
        storm.Hit(first);
        Assert.Equal(1, first.Health.Floor());
        Assert.Equal(0, first.BreakupTicks);
        Assert.False(storm.CanHit(second));
    }

    [Theory]
    [InlineData(false, 1, true)]
    [InlineData(false, 2, false)]
    [InlineData(true, 2, true)]
    [InlineData(true, 3, false)]
    public void TheStormKeepsItsTentativeResponseWhenRecoveryRestoresAWeakReceiver(
        bool charged, int remaining, bool continues)
    {
        var (first, second, storm) = PrepareStormReceivers(charged, true);
        int debit = charged ? 2 : 1;
        first.Health = remaining + debit;
        storm.Hit(first);
        Assert.Equal(remaining, first.Health.Floor());
        Assert.False(storm.CanHit(second));

        StepMoleBorer(first);
        storm.Origin = first.Origin;
        storm.Damage = 1;
        storm.Hit(first);
        Assert.Equal(remaining, first.Health.Floor());
        Assert.Equal(0, first.BreakupTicks);
        Assert.Equal(continues, storm.CanHit(second));
        if (continues) storm.Hit(second);
        Assert.Equal(continues ? 60 - debit : 60, second.Health.Floor());
    }
}
