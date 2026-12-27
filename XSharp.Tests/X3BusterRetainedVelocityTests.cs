using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private NativeX3Buster ReserveX3SpeedProbe(Player owner, byte id, bool right)
    {
        owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        NativeX3Buster shot = engine.Entities.Create<NativeX3Buster>(new
        {
            PlayerOwner = owner,
            WeaponId = id,
            OverrideProfile = BusterProfile.X3,
            Origin = new Vector(128, 96)
        });
        shot.Spawn();
        return shot;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X3BusterRetainedVelocityFollowsTheSlotUntilFullChargeLaunch(bool right)
    {
        var pool = PrepareX3ShotSlots(1);
        var owner = Target();
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 112), false);
        int sign = right ? 1 : -1;
        var previous = new Vector(-6 * sign, 0);
        var dash = ReserveX3SpeedProbe(owner, 6, !right);
        StartArmWeapon(dash);
        Assert.Equal(previous, dash.Velocity);
        dash.Kill();
        Assert.Equal(1, pool.FreeCount);

        var full = ReserveX3SpeedProbe(owner, 3, right);
        StartArmWeapon(full);
        void Step()
        {
            full.PreThink();
            full.DoFrame();
            full.PostThink();
        }

        // The last gun-bound visit has already selected state 2, substate 0.
        // The next visit writes speed, and the one after that moves.
        Step();
        for (int i = 0; i < 4; i++)
        {
            if (i > 0) Step();
            Assert.Equal(previous, full.Velocity);
            Assert.Equal(i == 3 ? 2 : 0, (int)full.OriginalState.State);
            Assert.Equal(i is 0 or 3 ? 0 : 1, (int)full.OriginalState.Substate);
            Assert.Equal(new Vector(0.125, 0.75), full.Origin - full.PixelOrigin);
        }
        var muzzle = full.Origin;
        var launched = new Vector(8 * sign, 0);
        Step();
        Assert.Equal(launched, full.Velocity);
        Assert.Equal(muzzle, full.Origin);
        Step();
        Assert.Equal(muzzle + launched, full.Origin);
        full.Kill();
        var successor = ReserveX3SpeedProbe(owner, 3, !right);
        StartArmWeapon(successor);
        Assert.Equal(launched, successor.Velocity);
    }

    [Theory]
    [InlineData(0, 4)]
    [InlineData(1, 6)]
    [InlineData(6, 6)]
    public void X3BusterRetainedVelocityIsPerSlotAndOtherLaunchesOverwriteIt(byte id, int speed)
    {
        var pool = PrepareX3ShotSlots(2);
        var owner = Target();
        Assert.True(pool.TryAllocate(1000, out _));
        Assert.True(pool.TryAllocate(1001, out _));
        pool.WriteRetainedWord(1000, 0x1A, 0xFB00);
        pool.WriteRetainedWord(1000, 0x1C, 0x0140);
        pool.WriteRetainedWord(1001, 0x1A, 0x0280);
        pool.WriteRetainedWord(1001, 0x1C, 0xFF80);
        pool.Release(1000, (80, 96));
        pool.Release(1001, (96, 96));

        // A canceled reservation has never dispatched its controller.
        var canceled = ReserveX3SpeedProbe(owner, id, true);
        canceled.Kill();
        var first = ReserveX3SpeedProbe(owner, 3, true);
        var second = ReserveX3SpeedProbe(owner, 3, true);
        StartArmWeapon(second);
        StartArmWeapon(first);
        Assert.Equal(new Vector(-5, -1.25), first.Velocity);
        Assert.Equal(new Vector(2.5, 0.5), second.Velocity);
        first.Kill();
        var replacement = ReserveX3SpeedProbe(owner, id, true);
        StartArmWeapon(replacement);
        Assert.Equal(new Vector(speed, 0), replacement.Velocity);
        Assert.Equal(new Vector(2.5, 0.5), second.Velocity);
    }
}
