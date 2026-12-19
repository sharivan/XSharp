using System.Reflection;
using XSharp.Bosses.X3;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Engine.Content;
using Xunit;

namespace XSharp.Tests;

public class X3BuffaloEncounterTests
{
    private sealed class ProbeShot(byte column) : Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X3;
        public byte NativeWeaponIndex => column;
        public int Impacts { get; private set; }
        public int Reflections { get; private set; }
        public override void Reflect() => Reflections++;
        protected override void OnHit(Enemy enemy, FixedSingle damage)
        {
            Assert.Equal(FixedSingle.ZERO, damage);
            Impacts++;
        }
    }

    [Theory]
    [InlineData(0x0D, 8, 1, 0)]
    [InlineData(0x0D, 0x11, 0, 1)]
    [InlineData(1, 0, 1, 0)]
    [InlineData(1, 4, 0, 1)]
    public void ProtectedRowsDistinguishHarmlessImpactFromReflection(int row, int column, int impacts, int reflections)
    {
        var boss = new BlizzardBuffalo();
        var weapon = new ProbeShot((byte)column);
        typeof(BlizzardBuffaloControl).GetProperty(nameof(boss.Control.Receiver))!.SetValue(boss.Control, row);
        var receive = typeof(BlizzardBuffalo).GetMethod("OnTakeDamage", BindingFlags.Instance | BindingFlags.NonPublic)!;
        object[] args = [weapon, (FixedSingle)3];
        Assert.False((bool)receive.Invoke(boss, args)!);
        Assert.Equal(FixedSingle.ZERO, (FixedSingle)args[1]);
        Assert.Equal(impacts, weapon.Impacts);
        Assert.Equal(reflections, weapon.Reflections);
        Assert.Equal(0, boss.Control.FlashTicks);
        Assert.Equal(row, boss.Control.Receiver);
    }

    [Fact]
    public void StageBossIsRegisteredOnlyByTheOptionalBossModule()
    {
        var content = new EnemyContentRegistry();
        content.RegisterModule(new Enemies.X3.X3EnemiesModule());
        Assert.Null(content.GetDefaultActorType(OriginalGame.X3, 0x52));
        content.RegisterModule(new X3BossesModule());
        Assert.Equal("XSharp.Bosses.X3.BlizzardBuffalo", content.GetDefaultActorType(OriginalGame.X3, 0x52)?.FullName);
    }
}
