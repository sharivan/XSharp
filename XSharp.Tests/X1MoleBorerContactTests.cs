using System.Reflection;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private X1SpecialWeapon BorerShot(Vector origin, bool wave, bool charged, bool child = false)
    {
        X1SpecialWeapon shot = wave ? new X1FireWaveWeapon() : new X1HomingTorpedoWeapon();
        shot.Alive = true;
        shot.PlayerOwner = engine.Player;
        shot.Charged = charged;
        shot.Origin = origin;
        shot.Direction = Direction.RIGHT;
        shot.DefaultDirection = Direction.LEFT;
        shot.ReflectionSoundGame = OriginalGame.X1;
        shot.Subtype = child ? (byte)0x80 : (byte)0;
        if (wave)
        {
            var control = new X1FireWaveControl();
            control.Begin(origin, true, charged, child, false, 1, _ => 0);
            control.Contact();
            typeof(X1FireWaveWeapon).GetField("control", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(shot, control);
        }
        shot.Damage = shot.BaseDamage;
        return shot;
    }

    [Theory]
    [InlineData(false, false, 1)]
    [InlineData(false, true, 2)]
    [InlineData(true, false, 3)]
    [InlineData(true, true, 4)]
    public void FlameAndMissileResponsesPrecedeTheHpRestore(bool wave, bool charged, int strength)
    {
        var (first, second) = PrepareBorerReceivers();
        var timer = typeof(MoleBorer).GetField("recovery", BindingFlags.Instance | BindingFlags.NonPublic)!;
        foreach (int remaining in new[] { strength + 1, strength })
        {
            first.Health = remaining;
            timer.SetValue(first, (byte)5);
            var shot = BorerShot(first.Origin, wave, charged);
            ScanBorerWeapons(first, shot);
            Assert.Equal(remaining, first.Health.Floor());
            Assert.Equal(remaining == strength, shot.CanHit(second));
            ScanBorerWeapons(second, shot);
            Assert.Equal(remaining == strength ? 60 - strength : 60, second.Health.Floor());
            Assert.False(shot.CanHit(first));
        }
    }

    [Theory]
    [InlineData(-39, false)]
    [InlineData(-38, true)]
    [InlineData(-37, true)]
    public void StationaryFlameIncludesItsLastBodyPixel(int offset, bool hit)
    {
        var (first, _) = PrepareBorerReceivers();
        var child = BorerShot(first.Origin + (offset, 0), wave: true, charged: true, child: true);
        ScanBorerWeapons(first, child);
        Assert.Equal(hit ? 56 : 60, first.Health.Floor());
        Assert.Equal(!hit, child.Damage > 0);
    }

    [Fact]
    public void OneOfTwoFlamesAtTheDrillIsReflected()
    {
        var (first, _) = PrepareBorerReceivers();
        var point = first.Origin + (48, 12);
        var a = BorerShot(point, true, true, true);
        var b = BorerShot(point, true, true, true);
        ScanBorerWeapons(first, a, b);
        Assert.Equal(60, first.Health.Floor());
        Assert.Equal(0, a.Damage.Floor());
        Assert.True(b.Damage > 0);
    }
}
