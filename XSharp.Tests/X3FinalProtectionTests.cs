using XSharp.Engine;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("x1", "x1-strict", true, true)]
    [InlineData("x2", "x2", true, true)]
    [InlineData("x3", "x3", true, true)]
    [InlineData("x1", "x3", true, false)]
    [InlineData("x2", "x3", true, false)]
    [InlineData("x3", "x2", true, false)]
    [InlineData("x3", "x3", false, false)]
    [InlineData("x1", "x1", true, false)]
    public void LastProtectedVisitKeepsItsContactGuard(string loadout, string movement, bool beforeActors, bool guarded)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerProfile = PlayerProfile.FromName(loadout);
        engine.UpdatePlayerPhysicsBeforeActors = beforeActors;
        var physics = movement == "x1-strict" ? PlayerPhysicsProfile.MegaManXStrict :
            movement == "x1" ? PlayerPhysicsProfile.MegaManX : PlayerPhysicsProfile.FromName(movement);
        var player = StandingPlayer(physics, Keys.NONE);
        // Probe.Tick omits the post-think pass which decrements the timer.
        player.MakeInvincible(2);
        AdvanceSparkActor(player);
        Assert.True(player.IsDamageImmune);
        Assert.Equal(1, player.RemainingInvincibilityFrames);
        AdvanceSparkActor(player);
        Assert.False(player.Invincible);
        Assert.Equal(0, player.RemainingInvincibilityFrames);
        Assert.Equal(guarded, player.IsDamageImmune);
        AdvanceSparkActor(player);
        Assert.False(player.IsDamageImmune);
    }
}
