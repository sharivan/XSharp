using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class PlayerWeaponSchedulingTests
{
    [Theory]
    [InlineData(26, 2)]
    [InlineData(31, 1)]
    [InlineData(32, 0)]
    public void NativeX2HeartReleasesEffectsBeforePlayerAndWeaponWithoutExtraRandomDraw(int capacity, int ticks)
    {
        engine.PlayerProfile = PlayerProfile.X2;
        player.Health = 11;
        engine.HealthCapacity = capacity;
        Shot shot = engine.Entities.Create<Shot>();
        shot.SetShooter(player);
        PrepareScreenClock();
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        engine.StartHeartTankAcquiring();
        Assert.Equal(ticks > 0, engine.Freezing);
        Assert.False(engine.DispatchingX2HeartTank);
        if (ticks == 0) return;

        int release = 80 + 4 * ticks + 1;
        for (int update = 1; update <= release; update++)
        {
            engine.BeginEntityUpdateFrame();
            AdvanceScreenClock();
            int granted = update < 84 ? 0 : update < 88 ? 1 : 2;
            Assert.Equal(11 + granted, (int)player.Health);
            Assert.Equal(capacity + granted, engine.HealthCapacity);
            Assert.Equal(update < release, engine.Freezing);
            Assert.True(engine.DispatchingX2HeartTank);
        }
        Assert.Equal(0, draws);
        Assert.True(engine.IsPlayerUpdateHeld(player));
        Assert.True(engine.IsPlayerUpdateHeld(shot));
        Assert.False(engine.IsPlayerUpdateHeld(enemy));
        engine.BeginEntityUpdateFrame();
        Assert.False(engine.IsPlayerUpdateHeld(player));
        Assert.False(engine.IsPlayerUpdateHeld(shot));
        Assert.False(engine.DispatchingX2HeartTank);
    }
}
