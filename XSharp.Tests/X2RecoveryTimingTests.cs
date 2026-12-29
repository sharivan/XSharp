using XSharp.Engine;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class PlayerWeaponSchedulingTests
{
    [Theory]
    [InlineData(15, 2, 6)]
    [InlineData(14, 2, 10)]
    [InlineData(11, 8, 22)]
    [InlineData(8, 8, 34)]
    [InlineData(4, 2, 10)]
    public void OrdinaryX2HealthKeepsThePlayerThroughTheSeparateRelease(int initial, int nominal, int resume)
    {
        engine.PlayerProfile = PlayerProfile.X2;
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        engine.HealthCapacity = 16;
        player.Health = initial;
        player.Heal(nominal);
        for (int visit = 1; visit <= resume + 1; ++visit)
        {
            engine.BeginEntityUpdateFrame();
            AdvanceScreenClock();
            Assert.Equal(System.Math.Min(16, initial + System.Math.Min(nominal, visit / 4)), (int) player.Health);
            Assert.Equal(visit < resume - 1, engine.Freezing);
            Assert.Equal(visit == resume - 1, engine.IsPlayerUpdateHeld(player));
        }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(8)]
    public void OrdinaryX2HealthRecognizesTheHeldActionAfterRestoringTheClock(int restoredAt)
    {
        engine.PlayerProfile = PlayerProfile.X2;
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        engine.HealthCapacity = 16;
        player.Health = 4;
        player.Heal(2);
        for (int visit = 1; visit <= 10; visit++)
        {
            engine.BeginEntityUpdateFrame();
            AdvanceScreenClock();
            if (visit == restoredAt) RestoreRecoveryClock();
            Assert.Equal(visit <= 8, engine.AcquiringX2Health);
            Assert.Equal(4 + visit / 4, player.Health.Floor());
            Assert.Equal(visit == 9, engine.IsPlayerUpdateHeld(player));
        }
    }

    [Theory]
    [InlineData(16, 3, true)]
    [InlineData(16, 4, true)]
    [InlineData(16, 5, false)]
    [InlineData(18, 4, true)]
    [InlineData(18, 5, false)]
    [InlineData(24, 6, true)]
    [InlineData(24, 7, false)]
    [InlineData(32, 8, true)]
    [InlineData(32, 9, false)]
    public void X2RestPoseIncludesTheLastWholeQuarter(int capacity, int hp, bool tired)
    {
        engine.PlayerProfile = PlayerProfile.X2;
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        engine.HealthCapacity = capacity;
        player.Health = hp;
        Assert.Equal(tired, player.Tired);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(8)]
    public void OrdinaryX2HealthAbortsBeforeTheCountdownWhenLifeIsLost(int lostAt)
    {
        engine.PlayerProfile = PlayerProfile.X2;
        engine.HealthCapacity = 16;
        player.Health = 8;
        var cues = new RecoveryCueProbe();
        engine.CommonAudio = cues;
        int awards = 0;
        cues.Award = () => ++awards;
        player.Heal(8);
        for (int visit = 1; visit <= lostAt + 2; visit++)
        {
            engine.BeginEntityUpdateFrame();
            if (visit == lostAt) SupplyRecoveryHealth(0);
            AdvanceScreenClock();
            Assert.Equal(visit < lostAt ? 8 + visit / 4 : 0, (int) player.Health);
            Assert.Equal(System.Math.Min(visit, lostAt - 1) / 4, awards);
            Assert.Equal(visit <= lostAt, engine.Freezing);
            Assert.Equal(visit == lostAt + 1, engine.IsPlayerUpdateHeld(player));
        }
    }

    [Theory]
    [InlineData(15)]
    [InlineData(16)]
    [InlineData(17)]
    public void OrdinaryX2HealthClampsOnTheAwardEvenIfTheCapacityWasReachedDuringTheWait(int hp)
    {
        engine.PlayerProfile = PlayerProfile.X2;
        engine.HealthCapacity = 16;
        player.Health = 8;
        var cues = new RecoveryCueProbe();
        engine.CommonAudio = cues;
        int awards = 0;
        cues.Award = () => ++awards;
        player.Heal(8);
        SupplyRecoveryHealth(hp);
        for (int visit = 1; visit <= 6; ++visit)
        {
            engine.BeginEntityUpdateFrame();
            AdvanceScreenClock();
            Assert.Equal(visit >= 4 ? 16 : hp, (int) player.Health);
            Assert.Equal(visit >= 4 ? 1 : 0, awards);
            Assert.Equal(visit < 5, engine.Freezing);
            Assert.Equal(visit == 5, engine.IsPlayerUpdateHeld(player));
        }
    }

    [Theory]
    [InlineData(15, 5)]
    [InlineData(8, 9)]
    public void OrdinaryX2HealthKeepsTheChargePaletteRunningThroughReleaseAndRestore(int initial, int release)
    {
        engine.PlayerProfile = PlayerProfile.X2;
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        engine.HealthCapacity = 16;
        player.Health = initial;
        Set("precachedPalettesByName", new Dictionary<string, int>());
        var charge = new SnesBusterChargeControl.State(201, 6, 2, 2, 6);
        player.RestoreNativeBusterCharge(charge, 4);
        Shot shot = engine.Entities.Create<Shot>();
        shot.SetShooter(player);
        player.Heal(2);
        for (int visit = 1; visit <= release; visit++)
        {
            RestoreRecoveryClock();
            Assert.True(engine.AcquiringX2Health);
            AdvanceScreenClock();
            int next = (visit & 2) == 0 ? 6 : 4;
            Assert.Equal(charge with { PaletteTimer = (byte)(2 - (visit & 1)), PaletteIndex = (byte)next },
                player.NativeBusterChargeState);
            Assert.Equal(next ^ 2, player.AppliedChargePalette);
            Assert.Equal(initial + visit / 4, (int)player.Health);
            Assert.Equal(visit < release, engine.Freezing);
            Assert.Equal(visit == release, engine.IsPlayerUpdateHeld(player));
            Assert.Equal(visit == release, engine.IsPlayerUpdateHeld(shot));
            Assert.False(engine.IsPlayerUpdateHeld(enemy));
            Assert.False(engine.DispatchingX3HealthRecovery);
        }
        engine.BeginEntityUpdateFrame();
        AdvanceScreenClock();
        Assert.False(engine.AcquiringX2Health);
        Assert.False(engine.IsPlayerUpdateHeld(player));
        Assert.False(engine.IsPlayerUpdateHeld(shot));
    }
}
