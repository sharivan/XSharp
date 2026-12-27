using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(237)]
    [InlineData(238)]
    public void X1RecoilBlinkUsesTheGameplayClockAfterInstallingProtection(byte start)
    {
        // Rev 1 Penguin Fight exits recoil at $0B9C = $ED. Shift the
        // imported phase one tick to distinguish the global bit from age.
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict, Keys.NONE);
        PutCommandPlayerOnFloor(player);
        player.StartRecoil();
        for (int i = 0; i < 30; i++)
            player.Tick(Keys.NONE, true);
        Assert.Equal(30, player.TakingDamageFrameCounter);
        player.AlignX1LogicClock(start);
        var counter = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        var think = typeof(Player).GetMethod("OnThink", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Action>(player);
        for (int i = 0; i <= 61; i++)
        {
            if (i != 0)
                counter.SetValue(engine, engine.FrameCounter + 1);
            player.PushKeys(Keys.NONE);
            think();
            // PostThink advances invincibility before the render latch.
            player.PostThink();
            Assert.Equal(unchecked((byte)(start + i)), player.X1LogicCounter);
            Assert.Equal(System.Math.Max(0, 60 - i), player.RemainingInvincibilityFrames);
            Assert.Equal(i < 60, player.Invincible);
            Assert.Equal(i is > 0 and < 60 && ((start + i) & 1) == 0, player.InvisibleOnNextFrame);
        }
    }

    [Theory]
    [InlineData("x1-strict")]
    [InlineData("x1")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void X1RecoilBlinkDoesNotRetargetOrdinaryBlinking(string profile)
    {
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var player = StandingPlayer(PlayerPhysicsProfile.FromName(profile), Keys.NONE);
        player.AlignX1LogicClock(1);
        player.MakeInvincible(60, true);
        for (int i = 0; i < 4; i++)
        {
            player.Tick(Keys.NONE, true);
            Assert.Equal((i & 1) == 0, player.InvisibleOnNextFrame);
        }
    }
}
