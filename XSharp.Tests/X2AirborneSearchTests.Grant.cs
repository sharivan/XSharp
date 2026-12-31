using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2AirborneSearchTests
{
    private static HeartSlot BeginGrant()
    {
        var item = new HeartSlot();
        item.Settle();
        var grant = item.Visit(996, 591);
        Assert.False(grant.HeldOnEntry);
        Assert.True(grant.PausesActors);
        Assert.Equal(31978, X2MainActorWorkPlanner.HeartPass(grant, [], [2570]));
        return item;
    }

    [Fact]
    public void HeartPausePreservesTheLastOriginAndReleasesTheMenuOneCallLater()
    {
        var item = BeginGrant();
        item.Data[34] = 42;
        for (int n = 1; n <= 80; n++)
        {
            var held = item.Visit(owned: 1);
            Assert.True(held.HeldOnEntry && held.PausesActors);
            Assert.Null(held.Sprite);
            Assert.Null(held.SoundRequest);
            Assert.Null(held.Award);
            Assert.Null(held.Acquisition);
            Assert.Equal(X2HeartHudChange.None, held.HudChange);
            Assert.Equal(42, item.Data[34]);
            Assert.Equal(n == 80 ? 2 : 80 - n, item.Data[39]);
            Assert.Equal(n == 80 ? 1270 : 1184, held.HandlerMasterCycles);
            Assert.Equal(n == 80 ? 19734 : 19648, X2MainActorWorkPlanner.HeartPass(held, [], [2570]));
        }
        byte[] flags = [0, 1, 2, 3, 4, 5, 6];
        byte health = 26;
        for (int n = 1; n <= 8; n++)
        {
            var held = item.Visit(health: health, cap: health, owned: 1);
            Assert.True(held.HeldOnEntry && held.PausesActors);
            Assert.Null(held.Sprite);
            Assert.Equal(X2HeartHudChange.Toggle, held.HudChange);
            held.UpdateHudFlags(flags);
            for (int i = 0; i < flags.Length; i++) Assert.Equal(i ^ ((n & 1) << 2), flags[i]);
            Assert.Equal(n switch { 4 => 3302, 8 => 3342, _ => 2428 }, held.HandlerMasterCycles);
            if (n % 4 == 0)
            {
                health++;
                Assert.Equal((byte)0x15, held.SoundRequest);
                Assert.Equal(new X2HeartInventory((byte)(health | 128), health, 1), held.Award);
            }
            else
            {
                Assert.Null(held.SoundRequest);
                Assert.Null(held.Award);
            }
        }
        var release = item.Visit(health: 28, cap: 28, owned: 1);
        Assert.True(release.HeldOnEntry);
        Assert.False(release.PausesActors);
        Assert.Null(release.Acquisition);
        Assert.Equal(2756, release.HandlerMasterCycles);
        Assert.Equal(21166, X2MainActorWorkPlanner.HeartPass(release, [], [2570]));
        Assert.Equal(X2HeartHudChange.Restore, release.HudChange);
        release.UpdateHudFlags(flags);
        Assert.All(flags, flag => Assert.Equal(0x34, flag));
        Assert.Equal(new byte[] { 1, 4, 6, 6 }, item.Data[..4]);
        var retired = item.Visit(health: 28, cap: 28, owned: 1);
        Assert.Equal(446, retired.HandlerMasterCycles);
        Assert.Equal((byte)0, retired.Acquisition);
        Assert.False(retired.HeldOnEntry);
        Assert.Equal(0, item.Data[0]);
    }

    [Theory]
    [InlineData(0, 26, 2, 2414, 6)]
    [InlineData(128, 26, 1, 2414, 6)]
    [InlineData(26, 26, 2, 3302, 4)]
    [InlineData(26, 26, 1, 3342, 6)]
    [InlineData(26, 31, 2, 3358, 6)]
    [InlineData(26, 31, 1, 3398, 6)]
    public void HeartPointsUseMaskedHealthAndTestTheCapBeforeCountingDown(byte hp, byte cap,
        byte remaining, int cost, int action)
    {
        var item = BeginGrant();
        item.Data[3] = 4;
        item.Data[38] = 1;
        item.Data[39] = remaining;
        var work = item.Visit(health: hp, cap: cap, owned: 1);
        Assert.Equal(cost, work.HandlerMasterCycles);
        Assert.Equal(action, item.Data[3]);
        Assert.Equal(X2HeartHudChange.Toggle, work.HudChange);
        if ((hp & 127) == 0)
        {
            Assert.Null(work.Award);
            Assert.Null(work.SoundRequest);
            Assert.Equal(remaining, item.Data[39]);
        }
        else
        {
            Assert.Equal((byte)0x15, work.SoundRequest);
            Assert.Equal(new X2HeartInventory((byte)((hp + 1) | 128), (byte)(cap + 1), 1), work.Award);
            Assert.Equal(remaining - 1, item.Data[39]);
        }
    }

    [Fact]
    public void HeldScanRunsOnlyNegativeHeadersAndPreservesAnUninitializedTrigger()
    {
        Assert.Equal(12776, X2MainActorWorkPlanner.HeartPauseSmallPools([1088], 1));
        Assert.Equal(14606, X2MainActorWorkPlanner.HeartPauseSmallPools([2918], 1));
        Assert.Equal(68, X2MainActorWorkPlanner.HeartPauseSmallPools([], 1) -
            X2MainActorWorkPlanner.HeartPauseSmallPools([], 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2MainActorWorkPlanner.HeartPauseSmallPools([1088], 40));
        var actor = new X2GraphicsTrigger(0, 2, 0, 2, 812, 600, true);
        var skipped = new X2GraphicsTriggerVisit(0, false) { Held = true };
        Assert.Equal(actor, skipped.Retain(actor));
    }

    private static X2PlayerDispatchState PausedPlayer(bool entering, short vx, byte flags, byte timer)
    {
        var player = X2AirborneBusterWorkTests.Load(Initial()).Player;
        return player with
        {
            Mode = entering ? (byte)8 : (byte)0x18, Substate = entering ? (byte)2 : (byte)0,
            Descriptor20 = 0xA153, Flags11 = flags, Contacts2B = 0, Contact2C = 0, Slope2E = 0,
            Timers = new(2, 9, 0, 0, 9, 6), Wall = default,
            Motion = new(254992, 151372, vx, -576, 885, -1408, 64),
            Shot = new(255, 133, 6, 0),
            Arm = new(64, 0, 11, (byte)(flags & 64), 0, 2) { PaletteCountdown5A = timer, PaletteSelector82 = 2 }
        };
    }

    [Theory]
    [InlineData(true, 885, 98, 1, 0x4100, 15038)]
    [InlineData(true, 0, 98, 1, 0x4000, 15044)]
    [InlineData(true, 0, 34, 1, 0x4000, 15054)]
    [InlineData(true, -885, 34, 1, 0x4000, 15048)]
    [InlineData(true, 885, 98, 2, 0x4000, 9538)]
    [InlineData(false, 885, 98, 2, 0x4100, 9064)]
    [InlineData(false, 885, 98, 2, 0x4200, 9180)]
    [InlineData(false, 885, 98, 2, 0x4400, 9150)]
    [InlineData(false, 885, 98, 1, 0x4000, 14564)]
    [InlineData(false, 885, 98, 2, 0, 9064)]
    public void HeldPlayerStillParsesDirectionsAndAdvancesThePalette(bool entering, short vx,
        byte flags, byte timer, ushort held, int cost)
    {
        var player = PausedPlayer(entering, vx, flags, timer);
        var state = new X2LockedFallState(1, 0, entering ? (byte)0x98 : (byte)0, 32, 0, 8);
        var input = new X2PlayerDispatchInput(held, (ushort)(held & ~0x4100), 0, 3);
        var work = X2PlayerDispatchWorkPlanner.MeasureHeartPause(player, input, ref state, false);
        Assert.Equal(cost, work.IntrinsicMasterCycles);
        Assert.Equal(player.Motion, work.Player.Motion);
        Assert.Equal(player.Shot, work.Player.Shot);
        Assert.Equal(0x18, work.Player.Mode);
        Assert.Equal(0, work.Player.Substate);
        Assert.Equal(0, state.ActionA3);
        Assert.Equal(timer == 1 ? 2 : 1, work.Player.Arm.PaletteCountdown5A);
        Assert.Equal(held == 0x4400 ? 4 : 2, work.Player.Timers.Sequence);
        Assert.Equal(held == 0x4200 ? 12 : 0, work.Player.Timers.TapTime);
    }

    [Theory]
    [InlineData(0x4000, 0x62, 1, 19580, 0)]
    [InlineData(0x4000, 0x62, 2, 14078, 0)]
    [InlineData(0x4000, 0x22, 1, 19590, 0)]
    [InlineData(0x4000, 0x22, 2, 14088, 0)]
    [InlineData(0x4100, 0x62, 1, 19974, 885)]
    [InlineData(0x4100, 0x62, 2, 14472, 885)]
    [InlineData(0x4100, 0x22, 1, 19898, 885)]
    [InlineData(0x4100, 0x22, 2, 14396, 885)]
    [InlineData(0x4200, 0x62, 1, 19874, -885)]
    [InlineData(0x4200, 0x62, 2, 14372, -885)]
    [InlineData(0x4200, 0x22, 1, 19970, -885)]
    [InlineData(0x4200, 0x22, 2, 14468, -885)]
    public void RestoredFallUsesTheCurrentDirectionAndRetainedCharge(ushort held, byte flags, byte timer,
        int cost, short velocity)
    {
        var player = PausedPlayer(false, 885, flags, timer);
        player = player with
        {
            Timers = new(0, 0, 0, 0, 9, 6, 0, 64, 1),
            Animation = new(3, 0x82, 0x1B, 0xA530), CachedFrame = 0x1B,
            AirDashEquipped = true, HelmetEquipped = true, DashBoost55 = 16,
            Arm = player.Arm with { TriggerA5 = 0x8B, PaletteSelector82 = 0 }
        };
        var state = new X2LockedFallState(0, 0, 0x88, 32, 0, 8);
        var input = new X2PlayerDispatchInput(held, (ushort)(held & ~0x4000), 0, 3);
        var restored = X2PlayerDispatchWorkPlanner.RestoreHeartFall(player, input, Tile, state, 2);
        Assert.Equal(cost, restored.IntrinsicMasterCycles);
        Assert.Equal(velocity, restored.Player.Motion.VelocityX);
        Assert.Equal(254992 + velocity, restored.Player.Motion.XRaw);
        Assert.Equal(152012, restored.Player.Motion.YRaw);
        Assert.Equal(134, restored.Player.Shot.Charge57);
        Assert.Equal(0x0B, restored.Player.Arm.TriggerA5);
        Assert.Equal(8, restored.Player.Mode);
        Assert.Equal(2, restored.Player.Substate);
    }
}
