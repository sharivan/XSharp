using XSharp.Engine;
using XSharp.Engine.Players;
using XSharp.Gameplay.X1;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("x1-strict", true, 2)]
    [InlineData("x1-strict", true, 4)]
    [InlineData("x1-strict", false, 0)]
    [InlineData("legacy", true, 0)]
    public void X1EncounterHoldStillCancelsActiveOrRelaxedCharge(string profile, bool strictBuster, byte phase)
    {
        engine.PlayerBuster = strictBuster ? BusterProfile.X1Strict : BusterProfile.X1;
        var (player, owner) = PrepareMovingSupport(profile);
        player.RestoreX1BusterCharge(new X1BusterChargeControl.State(176, phase, 0, 0, 2, false));
        player.BeginEncounterHold(owner);

        Assert.True(player.IsEncounterHeldBy(owner));
        Assert.Equal(default, player.X1BusterChargeState);
        player.EndEncounterHold(owner);
    }

    [Theory]
    [InlineData(180, false)] // Carrier takes control
    [InlineData(180, true)]  // Carrier resumes an existing hold
    [InlineData(176, true)]  // Rescue hands control to the conversation
    public void X1EncounterHoldRetainsIdleChargeRegisters(byte countdown, bool suppliedSpeed)
    {
        engine.PlayerBuster = BusterProfile.X1Strict;
        var (player, owner) = PrepareMovingSupport("x1-strict");
        var idle = new X1BusterChargeControl.State(countdown, 0, 0, 0, 2, false);
        player.RestoreX1BusterCharge(idle);
        if (suppliedSpeed)
            player.BeginEncounterHold(owner, player.ControllerVelocity);
        else
            player.BeginEncounterHold(owner);

        Assert.True(player.IsEncounterHeldBy(owner));
        Assert.Equal(idle, player.X1BusterChargeState);
        player.Tick(Keys.NONE);
        Assert.Equal(idle, player.X1BusterChargeState);
        player.EndEncounterHold(owner);
        Assert.False(player.EncounterHeld);
        Assert.Equal(idle, player.X1BusterChargeState);
    }
}
