using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class PlayerWeaponSchedulingTests
{
    [Theory]
    [InlineData("heart-partial", 8, 16)]
    [InlineData("heart-full", 16, 16)]
    [InlineData("heart-last", 30, 30)]
    [InlineData("heart-odd", 8, 31)]
    [InlineData("heart-capped", 8, 32)]
    public void X3HeartTankMatchesEveryNativeRewardAndReleaseVisit(string key, int hp, int capacity)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.HealthCapacity = capacity;
        player.Health = hp;
        PrepareScreenClock();
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        engine.StartHeartTankAcquiring();

        int visit = 0;
        bool wasHeld = false;
        foreach (string line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures/X3/heart-timing.csv")))
        {
            string[] row = line.Split(',');
            if (row[0] != key) continue;
            Assert.Equal(visit, int.Parse(row[1]));
            if (visit++ > 0)
            {
                engine.BeginEntityUpdateFrame();
                AdvanceScreenClock();
            }
            Assert.Equal(int.Parse(row[2]), (int)player.Health);
            Assert.Equal(int.Parse(row[3]), engine.HealthCapacity);
            bool held = row[4] == "1";
            Assert.Equal(held, engine.Freezing);
            Assert.Equal(wasHeld && !held, engine.IsPlayerUpdateHeld(player));
            // Contact requests the hold after the player pass. The release visit still belongs to it.
            Assert.Equal(wasHeld, engine.DispatchingX3HeartTank);
            wasHeld = held;
        }
        Assert.Equal(92, visit);
        Assert.Equal(0, draws);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 82)]
    [InlineData(80, 82)]
    [InlineData(81, 82)]
    [InlineData(82, 83)]
    [InlineData(85, 86)]
    public void X3HeartTankZeroHpStopsAtAdmissionOrTheFirstRewardCheck(int lostAt, int freeAt)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.HealthCapacity = 16;
        // Isolate the item handler's zero-HP check from the engine death sequence.
        void SupplyHp(int hp) => typeof(Sprite).GetMethod("InitializeHealth",
            BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(player, [(FixedSingle)hp]);
        SupplyHp(lostAt == 0 ? 0 : 8);
        PrepareScreenClock();
        engine.StartHeartTankAcquiring();
        Assert.Equal(lostAt != 0, engine.Freezing);
        for (int visit = 1; visit <= freeAt; visit++)
        {
            engine.BeginEntityUpdateFrame();
            if (visit == lostAt) SupplyHp(0);
            AdvanceScreenClock();
            Assert.Equal(visit < freeAt, engine.Freezing);
        }
        Assert.Equal(0, (int)player.Health);
        Assert.Equal(lostAt > 84 ? 17 : 16, engine.HealthCapacity);
    }

    [Fact]
    public void X3HeartTankKeepsTheChargedPaletteRunningWithoutAdvancingStoredShots()
    {
        // Catfish heart route. At contact, +57/+58 = C9/0A and
        // +5A/+5B/+82 = 02/01/06. Fire is released during the hold.
        engine.PlayerProfile = PlayerProfile.X3;
        engine.HealthCapacity = 20;
        player.Health = 20;
        PrepareScreenClock();
        Set("precachedPalettesByName", new Dictionary<string, int>());
        var entry = new SnesBusterChargeControl.State(201, 10, 1, 2, 6, 2, 2);
        player.RestoreNativeBusterCharge(entry, 4);
        engine.StartHeartTankAcquiring();
        for (int visit = 1; visit <= 89; visit++)
        {
            engine.BeginEntityUpdateFrame();
            AdvanceScreenClock();
            int next = (visit & 2) == 0 ? 6 : 4;
            Assert.Equal(entry with { PaletteTimer = (byte)(2 - (visit & 1)), PaletteIndex = (byte)next },
                player.NativeBusterChargeState);
            Assert.Equal(next ^ 2, player.AppliedChargePalette);
            Assert.Equal(visit < 84 ? 20 : visit < 88 ? 21 : 22, (int)player.Health);
            Assert.Equal(visit < 89, engine.Freezing);
            Assert.Equal(visit == 89, engine.IsPlayerUpdateHeld(player));
        }
    }

    [Fact]
    public void X3HeartTankClockLeavesOrdinaryProfilesAndOtherFreezesAlone()
    {
        engine.PlayerProfile = PlayerProfile.Custom;
        engine.HealthCapacity = 16;
        player.Health = 8;
        PrepareScreenClock();
        engine.StartHeartTankAcquiring();
        for (int visit = 1; visit <= 90; visit++)
        {
            engine.BeginEntityUpdateFrame();
            AdvanceScreenClock();
            Assert.Equal(visit < 85 ? 8 : visit < 90 ? 9 : 10, (int)player.Health);
            Assert.Equal(visit < 90, engine.Freezing);
            Assert.False(engine.IsPlayerUpdateHeld(player));
        }

        engine.PlayerProfile = PlayerProfile.X3;
        var charge = new SnesBusterChargeControl.State(201, 10, 1, 1, 6, 2, 2);
        player.RestoreNativeBusterCharge(charge, 4);
        engine.FreezeForUpdates(2);
        for (int visit = 1; visit <= 2; visit++)
        {
            engine.BeginEntityUpdateFrame();
            AdvanceScreenClock();
            Assert.False(engine.DispatchingX3HeartTank);
            Assert.Equal(charge, player.NativeBusterChargeState);
            Assert.Equal(visit < 2, engine.Freezing);
        }
    }
}
