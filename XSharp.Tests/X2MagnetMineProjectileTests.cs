using XSharp.Bosses.X2;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MagnetMineMovesTheProjectileOwnerBeforeItsNextStep(bool onRight)
    {
        PrepareX2CameraPool(false);
        var body = new FlameStagControl(4);
        var live = new FlameStagProjectile(new(FlameStagControl.Child.FirstShot, 100, 80, true));
        var reference = new FlameStagProjectile(new(FlameStagControl.Child.FirstShot, 100, 80, true));
        for (int i = 0; i <= 22; i++)
        {
            live.Advance(body, 0, 0, i);
            reference.Advance(body, 0, 0, i);
        }
        var shot = engine.Entities.Create<FlameStagShot>().Target;
        typeof(FlameStagShot).GetProperty(nameof(FlameStagShot.Control))!.SetValue(shot, live);
        shot.Origin = (FixedSingle.FromSubpixels(live.X256), FixedSingle.FromSubpixels(live.Y256));
        shot.ContactDamage = live.ContactDamage;
        shot.Alive = true;
        var start = shot.Origin;
        var other = engine.Entities.Create<HangedReploidProjectile>().Target;
        other.Initialize((112, 91), Direction.RIGHT, default);
        other.ContactDamage = 2;
        other.Alive = true;
        var second = other.Origin;
        var mine = new X2MagnetMineWeapon { Origin = onRight ? (180, 110) : (70, 60) };
        var delta = onRight ? new Vector(5, 3) : new Vector(-5, -3);
        Assert.False(mine.AttractProjectiles(canAbsorb: false));
        Assert.Equal(start + delta, shot.Origin);
        Assert.Equal(second + delta, other.Origin);
        live.Advance(body, 0, 0, 23);
        reference.Advance(body, 0, 0, 23);
        Assert.Equal(reference.X256 + (delta.X.Floor() << 8), live.X256);
        Assert.Equal(reference.Y256 + (delta.Y.Floor() << 8), live.Y256);
        Assert.Equal((reference.Horizontal, reference.Upward), (live.Horizontal, live.Upward));
        other.Motion.Advance(Direction.NONE);
        Assert.Equal(second + delta + other.Motion.Velocity, other.Motion.Origin);
    }
}
