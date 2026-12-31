using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2AirborneSearchTests
{
    // Paired with independent $CE75 calls in test_x2_neons_hop.py.
    private static X2PlayerDispatchState LandingPlayer(bool right) =>
        new(new(254992, 151500, 0, -640, 885, -1408, 64), new(0, 0, 0, 0, 9, 6, 0, 64, 1),
            new(2, 130, 27, 0xA530), 27, 8, 2, 0xA153, (byte)(right ? 98 : 34), 4, 59,
            DashBoost55: 16, AirDashEquipped: true, Shot: new(255, 134, 6, 0))
        {
            HelmetEquipped = true,
            Arm = new(64, 0, 11, (byte)(right ? 64 : 0), 0, 2) { PaletteCountdown5A = 1 }
        };

    private static X2PlayerDispatchWork Hold(X2PlayerDispatchState player, int direction = 0, bool edge = true) =>
        X2PlayerDispatchWorkPlanner.MeasureNormal(player,
            new((ushort)(0x4000 | direction), (ushort)(edge ? direction : 0), 252, 3), (_, _) => 0);

    [Theory]
    [InlineData(true, 23944, 11550, 21722, 11162, 27736, 19440, 24940, 11364)]
    [InlineData(false, 23964, 11570, 21742, 11182, 27782, 19486, 24986, 11384)]
    public void AHorizontalEdgeCanShortenLandingUntilTheLastDecrement(bool right, params int[] expected)
    {
        var player = LandingPlayer(right);
        for (int i = 0; i < 4; i++)
        {
            var move = Hold(player, right ? 256 : 512);
            Assert.Equal(expected[i + 4], move.IntrinsicMasterCycles);
            Assert.Equal(i == 3 ? 0 : 4, move.Player.Mode);
            Assert.Equal(player.Motion.XRaw + (i == 3 ? 0 : right ? 376 : -376), move.Player.Motion.XRaw);
            var wait = Hold(player);
            Assert.Equal(expected[i], wait.IntrinsicMasterCycles);
            player = wait.Player;
            Assert.Equal(i == 3 ? 0 : 10, player.Mode);
            Assert.Equal(3 - i, player.Timers.StepTime);
            Assert.Equal(i == 3 ? 0 : 64, player.Timers.WalkGrace);
            Assert.Equal(0, player.DashBoost55);
            Assert.Equal(376, player.Motion.AirSpeed);
            Assert.Equal(-640, player.Motion.VelocityY);
            Assert.Equal(254992, player.Motion.XRaw);
            Assert.Equal(135 + i, player.Shot.Charge57);
        }
        var idle = Hold(player);
        Assert.Equal(79, idle.Player.Animation.Remaining);
        Assert.Equal(0, idle.Player.Motion.VelocityY);
        Assert.Equal(139, idle.Player.Shot.Charge57);
        var stock = Hold(idle.Player);
        Assert.Equal((140, 8), ((int)stock.Player.Shot.Charge57, (int)stock.Player.Shot.ChargeMode58));
        Assert.Equal(1, stock.Player.Arm.Stock8E);
        Assert.Equal(1, stock.Player.Arm.Stock8F);
        Assert.False(stock.ChargeParticleRequested);
        Assert.Equal(4, stock.Player.Arm.PaletteSelector82);
    }

    [Theory]
    [InlineData(true, 0, 38300)]
    [InlineData(true, 256, 38502)]
    [InlineData(true, 512, 37454)]
    [InlineData(false, 0, 38466)]
    [InlineData(false, 256, 37614)]
    [InlineData(false, 512, 38668)]
    public void TheDashChecksFacingBeforeItsFirstStepAndBeforeTheButton(bool right, int horizontal, int cost)
    {
        var player = LandingPlayer(right);
        for (int i = 0; i < 34; i++)
            player = Hold(player).Player;
        Assert.Equal(168, player.Shot.Charge57);

        bool reversed = horizontal == (right ? 512 : 256);
        foreach (byte mode in new byte[] { 0, 4 })
        {
            var work = Hold(player with { Mode = mode }, 128 | horizontal);
            Assert.Equal(cost + (mode == 0 ? 0 : 64), work.IntrinsicMasterCycles);
            Assert.Equal(2, work.DustSlot);
            Assert.Equal(169, work.Player.Shot.Charge57);
            Assert.Equal(reversed ? 0x20 : 0x14, work.Player.Mode);
            Assert.Equal(reversed ? 32 : 31, work.Player.Timers.DashTime);
            Assert.Equal(16, work.Player.DashBoost55);
            Assert.Equal(right ? 885 : -885, work.Player.Motion.VelocityX);
            Assert.Equal(player.Motion.XRaw + (reversed ? 0 : right ? 885 : -885), work.Player.Motion.XRaw);
            if (!reversed) continue;

            var recovery = Hold(work.Player, 128 | horizontal, edge: false);
            Assert.Equal(4, recovery.Player.Mode);
            Assert.Equal(0, recovery.Player.Substate);
            Assert.Equal(player.Motion.XRaw, recovery.Player.Motion.XRaw);
            var walk = Hold(recovery.Player, 128 | horizontal, edge: false);
            Assert.Equal(right ? -376 : 376, walk.Player.Motion.VelocityX);
            Assert.Equal(right ? 0 : 64, walk.Player.Arm.Direction69);
        }
    }

    [Theory]
    [InlineData(true, 16570, 16940, 22366)]
    [InlineData(false, 16580, 16950, 22370)]
    public void WalkingChecksTheFloorBeforeStartingTheTenTickGrace(bool right, int fall, int stop, int stride)
    {
        var player = LandingPlayer(right);
        player = player with
        {
            Mode = 4, Motion = new(232808, 167884, (short)(right ? 376 : -376), 0, 376, -1408, 0),
            Timers = new(2, 4, 0, 0, 32, 1, 3, 0, 2), Animation = new(1, 1, 4, 0xA4FA), CachedFrame = 4,
            DashBoost55 = 0, Shot = new(255, 200, 10, 0),
            Arm = player.Arm with { Stock8E = 2, Stock8F = 2, PaletteTimer5B = 1, PaletteSelector82 = 6 }
        };
        foreach (int direction in new[] { 0, right ? 256 : 512 })
        {
            var unsupported = Hold(player with { Contacts2B = 0, Slope2E = 0 }, direction, edge: false);
            Assert.Equal(fall, unsupported.IntrinsicMasterCycles);
            Assert.Equal(8, unsupported.Player.Mode);
            Assert.Equal(player.Motion, unsupported.Player.Motion);
            Assert.Equal(player.Animation, unsupported.Player.Animation);
            var next = Hold(player, direction, edge: false);
            Assert.Equal(direction == 0 ? stop : stride, next.IntrinsicMasterCycles);
            Assert.Equal(200, next.Player.Shot.Charge57);
            Assert.Equal(2, next.Player.Arm.Stock8E);
            Assert.Equal(2, next.Player.Arm.Stock8F);
            if (direction != 0) continue;

            Assert.Equal(0, next.Player.Mode);
            Assert.Equal(player.Motion, next.Player.Motion);
            Assert.Equal(10, next.Player.Timers.WalkGrace);
            for (int i = 9; i >= 0; i--)
            {
                next = Hold(next.Player);
                Assert.Equal(i, next.Player.Timers.WalkGrace);
            }
        }
    }
}
