using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true, 0, 0, false)]
    [InlineData(false, 0, 0, false)]
    [InlineData(true, 0xB7FB, 24, true)]
    [InlineData(false, 0xB7FB, 25, false)]
    [InlineData(true, 0xB80F, 51, true)]
    [InlineData(false, 0xB80F, 52, false)]
    [InlineData(true, 0xB80F, -22, false)]
    [InlineData(false, 0xB80F, -21, true)]
    [InlineData(true, 0xB867, 35, true)]
    [InlineData(false, 0xB867, 36, false)]
    [InlineData(true, 0xB867, -46, false)]
    [InlineData(false, 0xB867, -45, true)]
    [InlineData(true, 0xBBEA, 29, true)]
    [InlineData(false, 0xBBF2, 30, false)]
    [InlineData(true, 0xBB0E, 73, true)]
    [InlineData(false, 0xBB12, 81, true)]
    [InlineData(false, 0xB9BC, 33, true)]
    [InlineData(true, 0xBA82, 34, false)]
    [InlineData(true, 0xBAC6, 36, true)]
    [InlineData(false, 0xB9C4, 28, true)]
    [InlineData(true, 0xBA5A, 28, true)]
    [InlineData(false, 0xBA5E, 27, true)]
    [InlineData(true, 0xB925, 33, true)]
    [InlineData(false, 0xB92F, 36, true)]
    [InlineData(true, 0xB98C, 21, true)]
    public void X3GreenShotUsesTheRetainedBoxOnlyBeforeItsFirstWrite(bool right, ushort previous, int x, bool hit)
    {
        var pool = PrepareX3ShotSlots(1);
        var owner = Target();
        owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 112), false);
        var tiger = (NeonTiger)PelletTarget(typeof(NeonTiger));
        var shot = Assert.IsType<NativeX3Buster>(engine.ShootSemiCharged(owner, (120, 100)).Target);
        pool.WriteRetainedWord(shot.Index, 0x20, previous);
        StartArmWeapon(shot);
        int sign = right ? 1 : -1;
        void Visit()
        {
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
        Visit();
        Assert.Equal(previous, pool.ReadRetainedWord(shot.Index, 0x20));
        tiger.Origin = shot.PixelOrigin + new Vector(sign * x, 0);
        Assert.Equal(hit, shot.CanHit(tiger));
        Visit();
        Assert.Equal(0xB7FF, pool.ReadRetainedWord(shot.Index, 0x20));
        tiger.Origin = shot.PixelOrigin + new Vector(sign * 29, 0);
        Assert.True(shot.CanHit(tiger));
        tiger.Origin += new Vector(sign, 0);
        Assert.False(shot.CanHit(tiger));
    }
}
