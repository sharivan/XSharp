using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Missile = XSharp.Enemies.X1.Missile;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class MissileColumnAttack : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X1;
        public byte NativeWeaponIndex { get; set; }
    }

    [Theory]
    [InlineData(1, 2)]
    [InlineData(2, 4)]
    [InlineData(4, 32)]
    [InlineData(28, 16)]
    public void X1MissileReviewLethalColumnStartsOnlyOneStripCountdown(int column, int damage)
    {
        Prepare(typeof(Missile));
        Target();
        PrepareMissileDestruction();
        var receiver = (Missile)Spawn(typeof(Missile));
        var center = receiver.Origin;
        var attack = new MissileColumnAttack { NativeWeaponIndex = 17 };
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(attack, true);

        // Row 3 at 86:EFD7. Column 17 is immune even to a lethal input.
        attack.Hurt(receiver, 32);
        Assert.Equal(32, receiver.Health.Floor());
        Assert.Equal(0, receiver.OriginalControl.Phase);
        attack.NativeWeaponIndex = (byte)column;
        for (int remaining = 32; remaining > damage; remaining -= damage)
        {
            attack.Hurt(receiver, 1);
            Assert.Equal(remaining - damage, receiver.Health.Floor());
            Assert.Equal(0, receiver.OriginalControl.Phase);
        }

        attack.Hurt(receiver, 1);
        Assert.Equal(0, receiver.Health.Floor());
        Assert.Equal(2, receiver.OriginalControl.Phase);
        attack.Hurt(receiver, 1);
        StepMissile(receiver);
        Assert.Equal(4, receiver.OriginalControl.Phase);

        for (int tick = 1; tick <= 6; tick++)
        {
            attack.Hurt(receiver, 1);
            StepMissile(receiver);
            Assert.Equal(4, receiver.OriginalControl.Phase);
            Assert.False(receiver.MarkedToRemove);
            Assert.False(receiver.Visible);
            Assert.Equal(Vector.NULL_VECTOR, receiver.Velocity);
            Assert.Equal(tick == 6 ? 1 : 0, receiver.OriginalControl.RemovedStrips);
            if (tick < 6)
                Assert.Equal(center, receiver.Origin);
        }

        Assert.Equal(receiver.OriginalControl.Origin, receiver.Origin);
        Assert.Equal(2, engine.Entities.OfType<ExplosionEffect>().Count());
    }
}
