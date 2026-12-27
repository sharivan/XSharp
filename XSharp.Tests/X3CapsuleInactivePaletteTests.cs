using XSharp.Engine;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(6)]
    [InlineData(12)]
    public void X3CapsuleDialogueKeepsAnInactivePaletteSelectorThroughTheWaitAndRelease(byte selector)
    {
        // Climb 920..921. The capsule posts $1E on the outgoing dash.
        // The player enters a stationary wait with the dash velocity stored.
        var player = PrepareEquippedX3Arms();
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
        player.Dash(Direction.RIGHT);
        player.Velocity = (player.Physics.DashSpeed, 0);
        var position = player.Origin;
        var charge = new SnesBusterChargeControl.State(0, 0, 0, 0, selector);
        player.RestoreNativeBusterCharge(charge);
        var source = CapsuleWaitSource(player);
        Assert.Equal(charge, player.NativeBusterChargeState);
        Assert.True(player.Dashing);
        Assert.Equal(X3PlayerWaitControl.Phase.Pending, source.Capsule.WaitState!.Value.Phase);
        player.Tick(Keys.DASH | Keys.RIGHT);
        Assert.Equal(position, player.Origin);
        Assert.Equal(new Vector(player.Physics.DashSpeed, 0), player.Velocity);
        Assert.Equal(charge, player.NativeBusterChargeState);
        Assert.True(source.Capsule.WaitState is
            { Phase: X3PlayerWaitControl.Phase.Grounded, Animation: 0, Entry: 0, Remaining: 80 });
        CapsuleMethod(source.Capsule, "ReleaseScene");
        player.Tick(Keys.NONE);
        Assert.False(source.ControlsPlayer(player));
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(charge, player.NativeBusterChargeState);
    }

    [Theory]
    [InlineData("x3", false, false)]
    [InlineData("x3", true, true)]
    [InlineData("x2", true, false)]
    public void X3CapsuleDialogueDoesNotKeepActiveStockOrASelectorOutsideTheX3Wait(
        string profile, bool dialogue, bool charged)
    {
        var player = PrepareEquippedX3Arms(profile);
        player.ApplyConsolePhysics(PlayerPhysicsProfile.FromName(profile));
        player.RestoreNativeBusterCharge(charged ? new(0, 0, 1, 2, 6, 0, 2) : new(0, 0, 0, 0, 6));
        CapsuleMethod(new ArmorCapsule(), "LockPlayer", player, dialogue);
        Assert.Equal(default, player.NativeBusterChargeState);
    }
}
