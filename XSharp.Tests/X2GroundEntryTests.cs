using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2GroundEntryTests
{
    private static byte Air(ushort x, ushort y) => 0;

    // $08:BBD1 on a held, upgraded buster. Keep the same ground call
    // and vary the slot counter, blink edge and palette pair separately.
    [Theory]
    [InlineData(79, 4, 1256, 6)]
    [InlineData(138, 6, 1140, 6)]
    [InlineData(139, 6, 1442, 8)]
    [InlineData(198, 8, 1186, 8)]
    [InlineData(199, 8, 1302, 10)]
    [InlineData(200, 10, 1074, 10)]
    public void HeldArmUpgradeAccumulatesBothStoredShots(byte counter, byte phase, int cost, byte nextPhase)
    {
        var player = AfterLanding(true);
        var input = new X2PlayerDispatchInput(0x4100, 0, 213, 1);
        int baseline = X2PlayerDispatchWorkPlanner.MeasureNormal(player, input with { Held = 0x100 }, Air)
            .IntrinsicMasterCycles - 900;
        byte level = phase < 6 ? (byte)4 : phase < 8 ? (byte)2 : (byte)1;
        byte stock = phase < 8 ? (byte)0 : phase == 8 ? (byte)1 : (byte)2;
        foreach (byte timer in new byte[] { 1, 2 })
            foreach (byte blink in new byte[] { 0, 2 })
            {
                var charge = new X2BusterChargeControl();
                charge.Restore(new(counter, phase, level, timer, (byte)(blink | (phase >= 8 ? 4 : 0)), stock, stock));
                var queue = new X2GraphicsTransferQueue();
                var result = X2PlayerDispatchWorkPlanner.MeasureCharging(player, input, Air, charge, queue, armUpgrade: true);
                Assert.Equal(baseline + cost + (timer == 1 ? 5502 - blink : 0), result.IntrinsicMasterCycles);
                Assert.Equal(nextPhase, charge.Snapshot.Phase);
                Assert.Equal(System.Math.Min(200, counter + 1), charge.Snapshot.Counter);
                Assert.Equal(nextPhase < 8 ? 0 : nextPhase == 8 ? 1 : 2, charge.Snapshot.FirstStored);
                Assert.Equal(charge.Snapshot.FirstStored, charge.Snapshot.SecondStored);
                Assert.Equal(timer == 1 ? 1 : 0, queue.PlayerPaletteRequests);
            }
    }

    [Theory]
    [InlineData(138, 1072)]
    [InlineData(139, 1136)]
    [InlineData(140, 1136)]
    [InlineData(200, 1136)]
    [InlineData(254, 1136)]
    [InlineData(255, 1072)]
    public void UnarmoredCounterPassesTheThresholdAndWraps(byte counter, int clocks)
    {
        var player = AfterLanding(false);
        var charge = new X2BusterChargeControl();
        charge.Restore(new(counter, 6, 2, 2, 0));
        var input = new X2PlayerDispatchInput(0x4100, 0, 213, 1);
        int baseline = X2PlayerDispatchWorkPlanner.MeasureNormal(player, input with { Held = 0x100 }, Air)
            .IntrinsicMasterCycles - 900;
        var result = X2PlayerDispatchWorkPlanner.MeasureCharging(player, input, Air, charge,
            new X2GraphicsTransferQueue(), armUpgrade: false);
        Assert.Equal(baseline + clocks, result.IntrinsicMasterCycles);
        Assert.Equal(unchecked((byte)(counter + 1)), charge.Snapshot.Counter);
        Assert.Equal(6, charge.Snapshot.Phase);
        Assert.Equal(0, charge.Snapshot.FirstStored);
        Assert.Equal(0, charge.Snapshot.SecondStored);
    }

    [Theory]
    [InlineData(true, 1, 25954, 22368)]
    [InlineData(true, 2, 25954, 22344)]
    [InlineData(true, 12, 25954, 22344)]
    [InlineData(false, 1, 26052, 22404)]
    [InlineData(false, 2, 26052, 22380)]
    [InlineData(false, 12, 26052, 22380)]
    public void AirDashConsumesTheSecondDirectionEdgeBeforeExpiringTheTap(
        bool right, byte time, int entryWork, int followingWork)
    {
        ushort direction = right ? (ushort)0x100 : (ushort)0x200;
        short speed = right ? (short)0x375 : (short)-0x375;
        var player = new X2PlayerDispatchState(
            new(580 << 8, 927 << 8, 0, 19, 376, -1408, 64),
            new(0, 0, 2, time, 0, 0, 3, 0, (byte)(direction >> 8)),
            new(3, 2, 5, 0xA4FD), 5, 6, 2, 0xA153,
            right ? (byte)0x62 : (byte)0x22, 0, 0, AirDashEquipped: true) { HelmetEquipped = true };
        var input = new X2PlayerDispatchInput((ushort)(direction | 0xC000), direction, 99, 0);
        var charge = new X2BusterChargeControl();
        charge.Restore(new(200, 10, 1, 2, 4, 2, 2));
        var queue = new X2GraphicsTransferQueue();
        var first = X2PlayerDispatchWorkPlanner.MeasureCharging(player, input, Air, charge, queue, true);
        Assert.Equal(entryWork, first.IntrinsicMasterCycles);
        var dash = first.Player;
        Assert.Equal(0x54, dash.Mode);
        Assert.Equal(1, dash.Substate);
        Assert.Equal(0xB045, dash.Descriptor20);
        Assert.Equal(16, dash.DashBoost55);
        Assert.Equal(15, dash.Timers.DashTime);
        Assert.Equal(time, dash.Timers.TapTime);
        Assert.Equal(0x375, dash.Motion.AirSpeed);
        Assert.Equal(speed, dash.Motion.VelocityX);
        Assert.Equal(-237, dash.Motion.VelocityY);
        Assert.Equal((580 << 8) + speed, dash.Motion.XRaw);
        Assert.Equal(927 << 8, dash.Motion.YRaw);

        var next = X2PlayerDispatchWorkPlanner.MeasureCharging(dash,
            input with { Pressed = 0 }, Air, charge, queue, true);
        Assert.Equal(followingWork, next.IntrinsicMasterCycles);
        Assert.Equal(14, next.Player.Timers.DashTime);
        Assert.Equal(time - 1, next.Player.Timers.TapTime);
        Assert.Equal((580 << 8) + 2 * speed, next.Player.Motion.XRaw);
        Assert.Equal(927 << 8, next.Player.Motion.YRaw);
        Assert.Equal(dash.Motion.VelocityY, next.Player.Motion.VelocityY);

        // Release with and without a fresh jump edge. The direction
        // timer, facing and palette clocks vary independently.
        int baseWork = (right, time) switch
        {
            (true, 1) => 22634,
            (true, 2) => 22738,
            (true, 12) => 22714,
            (false, 1) => 22644,
            (false, 2) => 22748,
            (false, 12) => 22724,
            _ => throw new InvalidOperationException()
        };
        foreach (bool edge in new[] { true, false })
        foreach (var (countdown, selector, work) in new (byte, byte, int)[] { (2, 4, 0), (1, 4, 5502), (1, 6, 5500) })
        {
            var stored = new X2BusterChargeControl();
            stored.Restore(new(200, 10, 1, countdown, selector, 2, 2));
            var release = input with { Held = (ushort)(direction | 0x8000), Pressed = (ushort)(edge ? 0x8000 : 0) };
            var result = X2PlayerDispatchWorkPlanner.MeasureCharging(next.Player, release, Air, stored,
                new X2GraphicsTransferQueue(), true);
            Assert.Equal(baseWork + work + (edge ? 0 : 128), result.IntrinsicMasterCycles);
            Assert.Equal(next.Player.Motion.XRaw, result.Player.Motion.XRaw);
            Assert.Equal(next.Player.Motion.YRaw, result.Player.Motion.YRaw);
            Assert.Equal(speed, result.Player.Motion.VelocityX);
            Assert.Equal(edge ? 0x553 : 0, result.Player.Motion.VelocityY);
            Assert.Equal(376, result.Player.Motion.AirSpeed);
            Assert.Equal(0x4E, result.Player.Mode);
            Assert.Equal(0, result.Player.Substate);
            Assert.Equal(0xA3F3, result.Player.Animation.ScriptAddress);
            Assert.Equal(0x52, result.Player.CachedFrame);
            Assert.Equal(2, result.Player.Arm.Stock8E);
            Assert.Equal(2, result.Player.Arm.Stock8F);
            Assert.Equal(3 - countdown, result.Player.Arm.PaletteCountdown5A);
            Assert.Equal(countdown == 1 ? selector ^ 2 : selector, result.Player.Arm.PaletteSelector82);
            Assert.Equal(0, stored.Snapshot.Phase);
            Assert.Null(result.ArmRequest);
            if (edge && time == 1 && countdown == 2)
                CheckPrimaryArmFlight(result.Player, direction);
        }
    }

    // CPU forks from the same release. The marker belongs to the
    // incoming animation cell. Its launch cannot restore the second
    // stock's uncharged palette. +7D is reported by the later actor pass.
    private static void CheckPrimaryArmFlight(X2PlayerDispatchState player, ushort direction)
    {
        int[] expected = direction == 0x100
            ? [23790, 17204, 19094, 13592, 19092, 13592, 22706, 15694, 22400, 13288, 18790,
               13288, 18788, 13288, 18790, 13096, 18602, 13126, 19192, 13152, 19226, 11904]
            : [23786, 17200, 19090, 13588, 19088, 13588, 22702, 15690, 22396, 13284, 18786,
               13284, 18784, 13284, 18786, 13106, 18612, 13136, 19212, 13172, 19246, 11902];
        int sign = direction == 0x100 ? 1 : -1;
        var task = new X2AirborneBusterTask(new byte[8192]);
        player = player with { Arm = player.Arm with { PaletteSelector82 = 6 } };
        for (int tick = 1; tick <= expected.Length; tick++)
        {
            int horizontal = tick is >= 16 and < 22 ? 0 : direction;
            var input = new X2PlayerDispatchInput((ushort)(0x8000 | horizontal),
                tick == 22 ? direction : (ushort)0, (byte)(109 + tick), 0, WeaponSlots: task.WeaponMask);
            player = player with { Arm = player.Arm with { TriggerA5 = (byte)(player.Arm.TriggerA5 & ~1) } };
            var work = X2PlayerDispatchWorkPlanner.MeasureNormal(player, input, Air);
            Assert.Equal(expected[tick - 1], work.IntrinsicMasterCycles);
            var next = work.Player;
            Assert.Equal(tick < 22 ? 0x4E : 8, next.Mode);
            Assert.Equal(tick < 22 ? 2 : 0, next.Substate);
            Assert.Equal(tick < 22 ? 1 : 0, next.Arm.Active7E);
            Assert.Equal(tick < 22 ? 0 : 4, next.FallFlags87);
            Assert.Equal(tick < 8 ? 2 : 0, next.Arm.Stock8E);
            Assert.Equal(tick < 8 ? 0 : 1, next.Shot.Active35);
            Assert.Equal(2, next.Arm.Stock8F);
            Assert.Equal(1, next.Arm.PaletteTimer5B);
            Assert.Equal(2 - (tick + 1) % 2, next.Arm.PaletteCountdown5A);
            Assert.Equal(horizontal == 0 ? 0 : sign * 376, next.Motion.VelocityX);
            Assert.Equal(0x553 - 64 * System.Math.Min(21, tick), next.Motion.VelocityY);
            Assert.Equal(player.Motion.XRaw + (tick == 22 ? 0 : next.Motion.VelocityX), next.Motion.XRaw);
            Assert.Equal(player.Motion.YRaw - (tick == 22 ? 0 : next.Motion.VelocityY), next.Motion.YRaw);
            if (tick == 8)
            {
                var request = Assert.IsType<X2ArmDispatchRequest>(work.ArmRequest);
                Assert.Equal((0x10D8, 3, 0, 0, 0x78, 4, 6), ((int)request.Address, (int)request.Actor,
                    (int)request.Attribute12, (int)request.Pose18, (int)request.Command3C,
                    (int)request.Posted1F1E, (int)request.Sound));
                Assert.Equal(2, next.Arm.TriggerA5);
                foreach (int used in new[] { 1, 2, 8, 9 })
                {
                    var occupied = input with { WeaponSlots = (ushort)((1 << used) - 1) };
                    var fork = X2PlayerDispatchWorkPlanner.MeasureNormal(player, occupied, Air);
                    Assert.Equal(work.IntrinsicMasterCycles + (used < 9 ? 174 * used : 238),
                        fork.IntrinsicMasterCycles);
                    Assert.Equal(used < 9 ? used : (int?)null, fork.ArmRequest?.Slot);
                    Assert.Equal(used < 9 ? 0 : 2, fork.Player.Arm.Stock8E);
                    Assert.Equal(used < 9 ? 1 : 0, fork.Player.Shot.Active35);
                    Assert.Equal(next.Animation, fork.Player.Animation);
                }
                Assert.Throws<NotSupportedException>(() =>
                    X2PlayerDispatchWorkPlanner.MeasureNormal(player, input with { WeaponSlots = null }, Air));
            }
            else Assert.Null(work.ArmRequest);

            // $00:F968 updates the actual projectile after the player,
            // even on the dispatch that leaves the arm action.
            var flight = task.Visit(work, unchecked((ushort)((next.Motion.XRaw >> 8) - 120)),
                unchecked((ushort)((next.Motion.YRaw >> 8) - 100)), new(), X2PlayerGraphicsData.Bank05);
            player = flight.Player;
            Assert.Equal(tick < 8 ? 0 : 1, player.Arm.Charged7D);
            Assert.Equal(player.Arm.Charged7D, flight.Weapons.Length);
            if (tick > 8) Assert.True(flight.Weapons[0].Submitted);
        }
    }

    [Theory]
    [InlineData(376, 0x513, 34408, 34456)]
    [InlineData(408, 0x589, 34040, 34056)]
    [InlineData(456, 0x5E1, 34022, 34038)]
    public void WalkingJumpUsesTheAbsoluteIncomingSpeedAndMovesImmediately(
        int speed, int upward, int forwardWork, int reverseWork)
    {
        foreach (int sign in new[] { 1, -1 })
            foreach (bool dash in new[] { false, true })
            {
                bool right = sign > 0;
                var player = new X2PlayerDispatchState(
                    new(580 << 8, 927 << 8, (short)(sign * speed), 0, 376, -1408, 64),
                    new(0, 0, 0, 0, 0, 0, 3), new(3, 2, 5, 0xA4FD), 5, 4, 2,
                    0xA153, right ? (byte)0x62 : (byte)0x22, 4, 0x3B) { HelmetEquipped = true };
                ushort edge = dash ? (ushort)0x8080 : (ushort)0x8000;
                var input = new X2PlayerDispatchInput((ushort)(edge | (right ? 0x4100 : 0x4200)), edge, 99, 0);
                var charge = new X2BusterChargeControl();
                charge.Restore(new(200, 10, 1, 1, 4, 2, 2));
                var path = X2PlayerDispatchWorkPlanner.MeasureCharging(player, input, Air, charge,
                    new X2GraphicsTransferQueue(), armUpgrade: true);
                Assert.Equal(dash ? right ? 39502 : 39674 : right ? forwardWork : reverseWork,
                    path.IntrinsicMasterCycles);
                Assert.Equal(6, path.Player.Mode);
                Assert.Equal(dash ? 0 : 2, path.Player.Substate);
                Assert.Equal(dash ? 0x375 : speed, path.Player.Motion.AirSpeed);
                Assert.Equal(dash ? 0x553 : upward, path.Player.Motion.VelocityY);
                Assert.Equal((580 << 8) + (dash ? 0 : sign * speed), path.Player.Motion.XRaw);
                Assert.Equal((927 << 8) - (dash ? 0 : upward), path.Player.Motion.YRaw);
                Assert.Equal(dash ? 16 : 0, path.Player.DashBoost55);
            }
    }

    [Theory]
    [InlineData(false, 26110)]
    [InlineData(true, 26120)]
    public void DashEntrySelectsTheHelmetSheetOnce(bool helmet, int cycles)
    {
        var player = X2PlayerDispatchWorkPlannerTests.WalkStart with { HelmetEquipped = helmet };
        var first = X2PlayerDispatchWorkPlanner.MeasureNormal(player, new(0x180, 0x80, 3, 0x8F), Air);
        Assert.Equal(cycles, first.IntrinsicMasterCycles);
        var next = X2PlayerDispatchWorkPlanner.MeasureNormal(first.Player, new(0x180, 0, 4, first.SmallSlots), Air);
        Assert.Equal(23960, next.IntrinsicMasterCycles);
    }

    [Fact]
    public void WalkingCanStartDashAndJumpOnOnePress()
    {
        var player = AfterLanding(false) with
        {
            Mode = 4, Substate = 2,
            Motion = AfterLanding(false).Motion with { VelocityX = 0x178, VelocityY = 0 }
        };
        var jump = X2PlayerDispatchWorkPlanner.MeasureNormal(player, new(0x8180, 0x8080, 213, 1), Air);
        Assert.Equal(6, jump.Player.Mode);
        Assert.Equal(0, jump.Player.Substate);
        Assert.Equal(0x375, jump.Player.Motion.AirSpeed);
        Assert.Equal(0x553, jump.Player.Motion.VelocityY);
        Assert.Equal(0xA153, jump.Player.Descriptor20);
        Assert.Equal(16, jump.Player.DashBoost55);
        Assert.Equal(player.Motion.XRaw, jump.Player.Motion.XRaw);
    }

    // $08:A628 has released $22. The outgoing descent velocity is
    // still stored, the final pose is cached and the floor bit is set.
    [Theory]
    [InlineData(0x00)]
    [InlineData(0x40)]
    public void ACommandAirDashClearsTheEarlierButtonDashMarker(byte marker)
    {
        var before = new X2PlayerDispatchState(
            new(0x02517B, 0x036921, 0, 19, 376, -1408, 64),
            new(0, 0, 2, 2, 30, 1, 3, 0, 1),
            new(3, 0x82, 0x99, 0xA51D), 25, 6, 2, 0xA153, 0x62, 0, 0,
            AirDashEquipped: true) { Arm = new(marker, 0, 1, 0) };
        var charge = new X2BusterChargeControl();
        charge.Restore(new(200, 10, 1, 2, 6, 2, 2));
        var work = X2PlayerDispatchWorkPlanner.MeasureCharging(before,
            new(0xC100, 0x100, 0, 0), Air, charge, new(), true);
        Assert.Equal(0x54, work.Player.Mode);
        Assert.Equal(0, work.Player.Arm.Active7E);
        Assert.Equal(1, work.Player.Arm.TriggerA5);
        Assert.Equal(0x0254F0, work.Player.Motion.XRaw);
        Assert.Equal(0x036921, work.Player.Motion.YRaw);
        Assert.Equal(-237, work.Player.Motion.VelocityY);
        Assert.Equal(200, charge.Snapshot.Counter);
    }

    private static X2PlayerDispatchState AfterLanding(bool recentTap) => new(
        new(128 << 8, 943 << 8, 0, -2048, 0, -1408, 64),
        new(2, (byte)(recentTap ? 15 : 16), (byte)(recentTap ? 2 : 0), (byte)(recentTap ? 7 : 0), 0, 0),
        new(255, 128, 0xBE, 0xA4B5), 62, 0, 0, 0xA153, 0x62, 4, 0x3B) { HelmetEquipped = true };

    [Theory]
    [InlineData(true, 30328, 17490, 48472, 23758, 18936, 18564, 18384,
        20036, 18282, 13462, 18280, 20210, 18398, 13462, 18304, 20520, 18282,
        13462, 18280, 20558, 18282, 13462, 18280, 20732, 18218, 13398, 18216)]
    [InlineData(false, 30248, 42898, 22952, 19580, 23986, 12780, 18962,
        19354, 18964, 12780, 18962, 19528, 19080, 12780, 18962, 19726, 19100,
        12780, 18962, 19876, 18964, 12780, 18962, 20050, 18900, 12716, 18898)]
    public void FirstStrideAndImmediateDashKeepTheIncomingCharge(bool recentTap, params int[] work)
    {
        var player = AfterLanding(recentTap);
        var charge = new X2BusterChargeControl();
        charge.Restore(new(67, 4, 4, 1, 0));
        int start = recentTap ? 2 : 1;
        ulong slots = 1;
        for (int i = 0; i < work.Length; i++)
        {
            ushort buttons = (ushort)(i < start ? 0x4100 : 0x4180);
            var input = new X2PlayerDispatchInput(buttons, (ushort)(i == start ? 0x80 : 0), (byte)(213 + i), slots);
            var queue = new X2GraphicsTransferQueue();
            var result = X2PlayerDispatchWorkPlanner.MeasureCharging(player, input, Air, charge, queue, armUpgrade: true);
            Assert.Equal(work[i], result.IntrinsicMasterCycles);
            player = result.Player;
            slots = result.SmallSlots;
            Assert.Equal(68 + i, charge.Snapshot.Counter);
            Assert.Equal(i < 12 ? 4 : 6, charge.Snapshot.Phase);
            Assert.Equal((i & 1) == 0 ? 1 : 0, queue.PlayerPaletteRequests);
            Assert.Equal(i < start ? 2 : 0x14, player.Mode);
            Assert.Equal(i < start ? 0 : 0x40, player.Arm.Active7E);
            Assert.Equal(i == 0 ? 0 : i < start ? 2 : 1, player.Substate);
            Assert.Equal((128 << 8) + (i > 0 && recentTap ? 256 : 0) +
                System.Math.Max(0, i - start + 1) * 0x375, player.Motion.XRaw);
            if (i == 0)
            {
                Assert.Equal(new X2PlayerAnimationState(80, 0, 0, 0xA4D1), player.Animation);
                Assert.Equal(0, player.Motion.VelocityY);
            }
            if (i == start) Assert.Equal(2, player.Wall.Probe81);
        }
        Assert.Equal(0xFFUL, slots);
    }
}
