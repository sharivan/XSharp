using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class InclusiveWeaponContactTests
{
    private class Receiver : Enemy
    {
        public override int HitboxPartCount => 2;
        public override Box GetHitboxPart(int index) =>
            new(new Vector(index == 0 ? 32 : 96, 40), (-6, -14), (6, 14));
    }

    private sealed class ClosedReceiver : Receiver
    {
        public override bool UsesInclusiveWeaponContact => true;
    }

    private sealed class Shot(int x, int y, int fraction) : Weapon
    {
        public override int HitboxPartCount => 2;
        public override Box GetHitboxPart(int index) =>
            new(new Vector(FixedSingle.FromPixelsAndSubPixels(index == 0 ? 160 : x, (byte)fraction), y),
                (-4, -12), (4, 12));
    }

    [Theory]
    [InlineData(85, 40, false, false)]
    [InlineData(86, 40, false, true)]
    [InlineData(87, 40, true, true)]
    [InlineData(105, 40, true, true)]
    [InlineData(106, 40, false, true)]
    [InlineData(107, 40, false, false)]
    [InlineData(96, 13, false, false)]
    [InlineData(96, 14, false, true)]
    [InlineData(96, 15, true, true)]
    [InlineData(96, 65, true, true)]
    [InlineData(96, 66, false, true)]
    [InlineData(96, 67, false, false)]
    [InlineData(106, 66, false, true)]
    [InlineData(32, 40, true, true)]
    [InlineData(64, 40, false, false)]
    public void ReceiverChoosesEndpointsPerPartAfterIntegerRounding(int x, int y, bool ordinary, bool closed)
    {
        var standard = new Receiver();
        var inclusive = new ClosedReceiver();
        foreach (int fraction in new[] { 0, 127, 255 })
        {
            var shot = new Shot(x, y, fraction) { Damage = 1 };
            Assert.Equal(ordinary, shot.CanHit(standard));
            Assert.Equal(closed, shot.CanHit(inclusive));
            shot.Damage = 0;
            Assert.False(shot.CanHit(standard));
            Assert.False(shot.CanHit(inclusive));
        }
    }
}
