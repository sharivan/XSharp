using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2MountedReceiverTests
{
    private sealed class Attack : Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame { get; set; } = OriginalGame.X2;
        public byte NativeWeaponIndex { get; set; }
        public bool UsesOriginalWeaponDamage { get; set; } = true;
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    [Theory]
    [InlineData(false, false, 5)]
    [InlineData(false, true, 1)]
    [InlineData(true, false, 5)]
    [InlineData(true, true, 1)]
    public void ChargedAndOrdinaryHookUseSeparateReceiverColumns(bool wall, bool charged, int damage)
    {
        Enemy target = wall ? new BariteLaser() : new Refleczer();
        var chain = new X2StrikeChainWeapon { Charged = charged };
        Assert.Equal((FixedSingle)damage, target.ResolvePersistentWeaponDamage(chain, chain.BaseDamage));
        Assert.Equal((FixedSingle)0, target.ResolvePersistentWeaponDamage(chain, 0));
    }

    [Theory]
    [InlineData(true, false, 16)]
    [InlineData(true, true, 19)]
    [InlineData(false, false, 14)]
    [InlineData(false, true, 17)]
    public void TheTipIncludesTheLastPixelOfEachMount(bool wall, bool charged, int edge)
    {
        Enemy target = wall ? new BariteLaser() : new Refleczer();
        target.DefaultDirection = Direction.LEFT; // ContentEnemy.OnCreate
        target.Origin = (100, 100);
        var chain = new X2StrikeChainWeapon { Charged = charged, Origin = target.Origin };
        chain.Control.Begin(chain.Origin, true, charged);
        foreach (int sign in new[] { -1, 1 })
        {
            target.Direction = sign > 0 ? Direction.RIGHT : Direction.LEFT;
            for (int offset = -1; offset <= 1; offset++)
            {
                chain.Origin = target.Origin + new Vector(sign * (edge + offset), 0);
                Assert.Equal(offset <= 0, chain.CanHit(target));
                int rear = wall ? edge - 6 : edge;
                chain.Origin = target.Origin - new Vector(sign * (rear + offset), 0);
                Assert.Equal(offset <= 0, chain.CanHit(target));
            }
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ClassThreeAppliesOnlyToNativeX2Attacks(bool wall)
    {
        Enemy target = wall ? new BariteLaser() : new Refleczer();
        var shot = new Attack();
        // This independent, previously retained packet contains the whole row.
        var reference = CannonDriver.Data.Art.OriginalAnimation;
        for (byte index = 0; index < 38; index++)
        {
            shot.NativeWeaponIndex = index;
            int response = reference.Read(0x06F4C8 + index, true);
            Assert.Equal((FixedSingle)(response == 128 ? 0 : response), target.ResolvePersistentWeaponDamage(shot, 99));
        }
        Assert.True(target.ReflectCrystalHunter);
        shot.NativeWeaponIndex = 38;
        Assert.Equal((FixedSingle)99, target.ResolvePersistentWeaponDamage(shot, 99));
        shot.NativeWeaponIndex = 12;
        shot.UsesOriginalWeaponDamage = false;
        Assert.Equal((FixedSingle)99, target.ResolvePersistentWeaponDamage(shot, 99));
        shot.UsesOriginalWeaponDamage = true;
        shot.WeaponGame = OriginalGame.X3;
        Assert.Equal((FixedSingle)99, target.ResolvePersistentWeaponDamage(shot, 99));
    }
}
