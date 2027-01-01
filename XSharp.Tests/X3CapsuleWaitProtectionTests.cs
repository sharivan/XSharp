using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(7, 3, true, 4)]
    [InlineData(1, 1, false, 0)]
    [InlineData(1, 3, false, 0)]
    [InlineData(0, 3, true, 0)]
    [InlineData(7, 0, true, 7)]
    public void CapsuleWaitKeepsTheSceneLockSeparateFromARecoilCountdown(int initial, int ticks, bool active, int remaining)
    {
        var player = PrepareEquippedX3Arms();
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
        player.MakeInvincible(initial);
        var source = CapsuleWaitSource(player);
        for (int i = 0; i < ticks; i++)
        {
            player.Tick(Keys.NONE, animate: true);
            Assert.True(player.Invincible);
        }
        CapsuleMethod(source.Capsule, "ReleaseScene");
        Assert.Equal(active, player.Invincible);
        Assert.Equal(remaining, player.RemainingInvincibilityFrames);
    }

    [Fact]
    public void ARepeatedLockAndAPauseLeaveTheRemainingWaitTimerAlone()
    {
        var player = PrepareEquippedX3Arms();
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
        player.MakeInvincible(7);
        var source = CapsuleWaitSource(player);
        Assert.Equal(7, source.Capsule.WaitProtection);
        player.Tick(Keys.NONE);
        CapsuleMethod(source.Capsule, "LockPlayer", player, true);
        Set("paused", true);
        player.Tick(Keys.NONE);
        Set("paused", false);
        Assert.Equal(6, source.Capsule.WaitProtection);
        CapsuleMethod(source.Capsule, "ReleaseScene");
        Assert.Null(source.Capsule.WaitProtection);
        Assert.Equal(6, player.RemainingInvincibilityFrames);
    }
}
