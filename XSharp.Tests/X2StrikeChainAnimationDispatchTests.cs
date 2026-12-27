using XSharp.Gameplay.X2;
using Xunit;
using P = XSharp.Engine.Entities.PlayerState;

namespace XSharp.Tests;

public sealed class X2StrikeChainAnimationDispatchTests
{
    [Theory]
    [InlineData(P.GOING_UP, 8, 6, 3, 130, 34, 0xA5CE)]
    [InlineData(P.DASH, 5, 44, 2, 131, 59, 0xA633)]
    public void HookRequestsUseTheOutgoingActionAndPhaseBeforeTheMotionStep(
        P state, int elapsed, byte pose, byte remaining, byte flags, byte image, ushort cursor)
    {
        var control = new X2PlayerAnimationControl();
        int speed = state == P.DASH ? 0 : -2;
        var motion = new X2PlayerAnimationInput(state, state, speed, speed, true, state == P.DASH, false, 0, false);
        for (int i = 0; i < elapsed; i++)
            control.Step(motion);

        Assert.Equal(pose, control.QueueStrikeChainPose());
        control.Step(motion);
        Assert.Equal(new X2PlayerAnimationState(remaining, flags, image, cursor), control.State);
        Assert.Equal(image, control.CachedFrame);
        Assert.NotEmpty(control.LastTransfers);

        // Reasserting the same image sets bit 7 without resending the tiles.
        Assert.Equal(pose, control.QueueStrikeChainPose());
        control.Step(motion);
        Assert.Equal(new X2PlayerAnimationState((byte)(remaining - 1), flags, (byte)(image | 128), cursor), control.State);
        Assert.Equal(image, control.CachedFrame);
        Assert.Empty(control.LastTransfers);
    }
}
