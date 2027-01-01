using XSharp.Engine;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class PlayerWeaponSchedulingTests
{
    [Theory]
    [InlineData(false, 5)]
    [InlineData(true, 89)]
    public void X3PickupCommandRecordsTheReleaseEdgeOnlyOnce(bool heart, int release)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.HealthCapacity = 16;
        player.Health = 8;
        if (heart) engine.StartHeartTankAcquiring();
        else player.Heal(1);

        for (int visit = 1; visit <= release + 1; visit++)
        {
            engine.BeginEntityUpdateFrame();
            AdvanceScreenClock();
            player.PushKeys(visit < release ? Keys.NONE : Keys.LEFT);
            player.AdvanceX3PickupCommand();
            Assert.Equal(visit == release, engine.IsPlayerUpdateHeld(player));
            var state = player.CommandDashSnapshot;
            Assert.Equal(visit < release ? default : new CommandDashControl.State(Keys.LEFT, 12), state.Parser);
            Assert.False(state.Started);
            Assert.False(state.Active);
        }
    }

    [Fact]
    public void X3PickupCommandRejectsTheMatchAndRespectsPauseAndVictory()
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.HealthCapacity = 16;
        player.Health = 8;
        player.Heal(2);
        player.RestoreCommandDash(new(default, false, false, false, false, 6));

        void Sample(Keys input, byte expected, bool paused = false)
        {
            engine.BeginEntityUpdateFrame();
            AdvanceScreenClock();
            Set("paused", paused);
            player.PushKeys(input);
            player.AdvanceX3PickupCommand();
            Set("paused", false);
            var state = player.CommandDashSnapshot;
            Assert.Equal(new CommandDashControl.State(Keys.RIGHT, expected), state.Parser);
            Assert.Equal((byte)6, state.WallRemaining);
            Assert.False(state.Active);
            Assert.False(state.Started);
        }

        Sample(Keys.RIGHT, 12);
        Sample(Keys.NONE, 11);
        Sample(Keys.RIGHT, 10);
        Sample(Keys.NONE, 10, paused: true);
        player.InputLocked = true;
        Sample(Keys.UP, 10);
        player.InputLocked = false;
        Sample(Keys.NONE, 9);
        player.BeginX3Victory();
        Sample(Keys.NONE, 9);
    }

    [Fact]
    public void X3PickupCommandLeavesOtherProfilesAndHoldsAlone()
    {
        engine.HealthCapacity = 16;
        foreach (var profile in new[] { PlayerProfile.X1Strict, PlayerProfile.X2, PlayerProfile.X3 })
        {
            engine.PlayerProfile = profile;
            player.Health = 8;
            if (profile == PlayerProfile.X3) engine.FreezeForUpdates(4, () => { });
            else player.Heal(1);
            for (int visit = 1; visit <= 6; visit++)
            {
                engine.BeginEntityUpdateFrame();
                AdvanceScreenClock();
                player.PushKeys(visit == 1 ? Keys.LEFT : Keys.NONE);
                player.AdvanceX3PickupCommand();
                Assert.Equal(default, player.CommandDashSnapshot.Parser);
            }
        }
    }
}
