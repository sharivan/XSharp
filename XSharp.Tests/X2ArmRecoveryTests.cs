using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ArmRecoveryTests
{
    [Theory]
    [InlineData(1, true)]
    [InlineData(-1, true)]
    [InlineData(1, false)]
    [InlineData(-1, false)]
    public void TheLastAirDashStepMovesBeforeTheRecoveryBoxAndImmediateSteering(int sign, bool steer)
    {
        byte facing = (byte)(sign > 0 ? 64 : 0);
        byte direction = (byte)(sign > 0 ? 1 : 2);
        var p = new X2PlayerDispatchState
        {
            Motion = new(136 * 256 + 16 * sign * 885, 192 * 256, (short)(sign * 885), -45, 885, -1408, 64),
            Animation = new(2, 131, 184, 0xA61D), CachedFrame = 56, Mode = 0x54, Substate = 1,
            Descriptor20 = 0xB045, Flags11 = (byte)(facing | 2), DashBoost55 = 16,
            AirDashEquipped = true, Timers = new(2, 2, 0, 0, 0, 0, TapDirection: direction),
            Shot = new(255, 9, 2, 2),
            Arm = new(64, 0, 2, facing) { Charged7D = 2 }
        };
        int[] costs = steer
            ? sign > 0 ? [10964, 15980, 18716, 12936] : [11000, 15990, 18722, 12932]
            : sign > 0 ? [10964, 17380, 12158, 11584, 11584, 11584, 11584, 11584, 10110, 18438, 12800]
                       : [11000, 17390, 12178, 11604, 11604, 11604, 11604, 11604, 10130, 18458, 12820];
        int exit = steer ? 1 : 8;
        for (int i = 0; i < costs.Length; ++i)
        {
            ushort held = (ushort)(0x4080 | (steer || i == 0 ? direction << 8 : 0));
            var work = X2PlayerDispatchWorkPlanner.MeasureNormal(p, new(held, 0, (byte)(168 + i), 0), (_, _) => 0);
            p = work.Player;
            int steps = System.Math.Max(0, i - exit);
            int gravity = steer ? steps : i >= exit ? i - 1 : i;
            Assert.Equal(costs[i], work.IntrinsicMasterCycles);
            Assert.Equal(i < exit ? 0x56 : 8, p.Mode);
            Assert.Equal(i == 0 || i == exit ? 0 : i < exit ? 1 : 2, p.Substate);
            Assert.Equal(i == 0 ? 0xB045 : 0xA153, p.Descriptor20);
            Assert.Equal(i == exit ? 4 : 0, p.FallFlags87);
            Assert.Equal(255, p.Timers.DashTime);
            Assert.Equal(i == 0 ? 0 : 8 - System.Math.Min(i, exit), p.Timers.StepTime);
            Assert.Equal(885, p.Motion.AirSpeed);
            Assert.Equal(i == 0 || (steer && steps > 0) ? sign * 885 : 0, p.Motion.VelocityX);
            Assert.Equal(i == 0 ? -45 : -64 * gravity, p.Motion.VelocityY);
            Assert.Equal(136 * 256 + sign * (17 + (steer ? steps : 0)) * 885, p.Motion.XRaw);
            Assert.Equal(192 * 256 + 32 * gravity * (gravity + 1), p.Motion.YRaw);
            Assert.Equal(i == 0 ? 0xA61D : steps > 0 ? 0xA530 : i == 1 ? 0xA622 : 0xA625, p.Animation.ScriptAddress);
            Assert.Equal(2, p.Shot.Active35);
            Assert.Equal(2, p.Arm.Charged7D);
            Assert.Null(work.SparkSlot);
        }
    }

    private static X2PlayerDispatchWork Visit(int sign, bool active, bool dash, bool held,
        bool carry = true, byte countdown = 1, bool compact = false, byte contact = 0)
    {
        byte facing = (byte)(sign == 1 ? 64 : 0);
        byte direction = (byte)(sign == 1 ? 1 : 2);
        var player = new X2PlayerDispatchState
        {
            Motion = new(580 * 256, 927 * 256, (short)(dash ? 0 : sign * 376), (short)(dash ? -621 : 19),
                376, -1408, 64),
            Animation = dash ? new(2, 130, 27, 0xA530) : new(255, 149, 222, 0xA3AF),
            CachedFrame = (byte)(dash ? 27 : 94), Mode = 8, Substate = (byte)(dash ? 2 : 0),
            Descriptor20 = (ushort)(compact ? 0xB045 : 0xA153), Contact2C = contact,
            Flags11 = (byte)(facing | 0x22), DashBoost55 = 16, AirDashEquipped = true,
            FallFlags87 = (byte)(carry && !dash ? 12 : 8),
            Timers = new(2, 9, (byte)(dash ? 2 : 0), (byte)(dash ? 2 : 0), 8, 0, TapDirection: direction),
            Shot = new(255, 200, 0, (byte)(active ? 1 : 0)),
            Arm = new(0, 2, 2, facing, PaletteTimer5B: 1)
            {
                Charged7D = (byte)(active ? 1 : 0), PaletteCountdown5A = countdown, PaletteSelector82 = 4
            }
        };
        return X2PlayerDispatchWorkPlanner.MeasureNormal(player, new(
            (ushort)((direction << 8) | (held ? 0x8000 : 0)), (ushort)(dash ? direction << 8 : 0),
            (byte)(dash ? 160 : 150), 0), (_, _) => 0);
    }

    [Theory]
    [InlineData(1, 24292, 24816)]
    [InlineData(-1, 24288, 24844)]
    public void ArmFallKeepsTheVelocityAndSelectsThePendingPose(int sign, int carry, int ordinary)
    {
        foreach (bool held in new[] { true, false })
        foreach (bool active in new[] { true, false })
        foreach (bool pending in new[] { true, false })
        {
            var work = Visit(sign, active, false, held, pending);
            var p = work.Player;
            Assert.Equal((pending ? carry : ordinary) + (active ? 0 : 808), work.IntrinsicMasterCycles);
            Assert.Equal(8, p.Mode);
            Assert.Equal(2, p.Substate);
            Assert.Equal(8, p.FallFlags87);
            Assert.Equal(pending ? 0xA530 : 0xA52A, p.Animation.ScriptAddress);
            Assert.Equal(3, p.Animation.Remaining);
            Assert.Equal(pending ? -45 : -64, p.Motion.VelocityY);
            Assert.Equal(927 * 256 - p.Motion.VelocityY, p.Motion.YRaw);
            Assert.Equal(580 * 256 + sign * 376, p.Motion.XRaw);
            Assert.Equal(2, p.Arm.Stock8F);
            Assert.Equal(new X2ArmDisplayWork(4, false), work.ArmDisplay);
        }
    }

    [Theory]
    [InlineData(1, 47836)]
    [InlineData(-1, 47924)]
    public void ASecondTapDuringFallCanLaunchDespiteThePreviousShot(int sign, int clocks)
    {
        foreach (bool held in new[] { true, false })
        foreach (bool active in new[] { true, false })
        foreach (byte timer in new byte[] { 1, 2 })
        {
            var work = Visit(sign, active, true, held, countdown: timer);
            var p = work.Player;
            Assert.Equal(clocks + (active ? 0 : 808) - (timer == 2 ? 5502 : 0), work.IntrinsicMasterCycles);
            Assert.Equal(0x54, p.Mode);
            Assert.Equal(1, p.Substate);
            Assert.Equal(0xB045, p.Descriptor20);
            Assert.Equal(15, p.Timers.DashTime);
            Assert.Equal(2, p.Timers.TapTime);
            Assert.Equal(-109, p.Motion.VelocityY);
            Assert.Equal(sign * 885, p.Motion.VelocityX);
            Assert.Equal(927 * 256, p.Motion.YRaw);
            Assert.Equal(580 * 256 + sign * 885, p.Motion.XRaw);
            Assert.Equal(0xA614, p.Animation.ScriptAddress);
            Assert.Equal(1, p.Animation.Remaining);
            Assert.Equal(timer == 1 ? (byte?)4 : null, work.ArmDisplay.CopiedSelector);
            Assert.True(work.ArmDisplay.NotifyStoredShot);
        }
    }

    [Theory]
    [InlineData(1, 41406, 15916, 11818, 16600)]
    [InlineData(-1, 41548, 15952, 11854, 16636)]
    public void DashButtonKeepsTheTapTimerAndTheArmPartsInFlight(int sign, params int[] costs)
    {
        byte facing = (byte)(sign == 1 ? 64 : 0);
        byte direction = (byte)(sign == 1 ? 1 : 2);
        foreach (bool stored in new[] { true, false })
        foreach (byte tap in new byte[] { 0, 2 })
        foreach (byte contact in new byte[] { 0, 128 })
        {
            byte parts = (byte)(stored ? 1 : 3);
            var p = new X2PlayerDispatchState
            {
                Motion = new(580 * 256, 927 * 256, 0, -621, 376, -1408, 64),
                Animation = new(2, 130, 27, 0xA530), CachedFrame = 27, Mode = 8, Substate = 2,
                Descriptor20 = 0xB045, Contact2C = contact,
                Flags11 = (byte)(facing | 0x22), DashBoost55 = 16, AirDashEquipped = true,
                Timers = new(2, 9, tap, 8, 8, 0, TapDirection: direction),
                Shot = new(255, 200, (byte)(stored ? 0 : 2), parts),
                Arm = new(0, (byte)(stored ? 2 : 0), 2, facing, PaletteTimer5B: (byte)(stored ? 1 : 0))
                {
                    Charged7D = parts, PaletteCountdown5A = 2, PaletteSelector82 = 4
                }
            };
            int[] poses = [0xA614, 0xA617, 0xA61A, 0xA61D];
            int[] stockCosts = [754, 5718, 216, 5716];
            for (int i = 0; i < poses.Length; i++)
            {
                int buttons = (direction << 8) | 0x80 | (stored ? 0 : 0x4000) | (i == 0 ? 0x8000 : 0);
                var work = X2PlayerDispatchWorkPlanner.MeasureNormal(p,
                    new((ushort)buttons, (ushort)(i == 0 ? 0x80 : 0), (byte)(160 + i), 0), (_, _) => 0);
                p = work.Player;
                int clocks = costs[i] + (tap == 0 ? 0 : 80) + (stored ? stockCosts[i] : 0);
                if (contact != 0) clocks += i == 0 ? -16562 : 38;
                Assert.Equal(clocks, work.IntrinsicMasterCycles);
                Assert.Equal(0x54, p.Mode);
                Assert.Equal(1, p.Substate);
                Assert.Equal(0x40, p.Arm.Active7E);
                Assert.Equal(parts, p.Arm.Charged7D);
                Assert.Equal(parts, p.Shot.Active35);
                Assert.Equal(0xB045, p.Descriptor20);
                Assert.Equal(poses[i], p.Animation.ScriptAddress);
                Assert.Equal(15 - i, p.Timers.DashTime);
                Assert.Equal(tap == 0 ? 8 : 7 - i, p.Timers.TapTime);
                Assert.Equal(contact == 0 ? 0 : 10 - i, p.Wall.DashWindow56);
                Assert.Equal(sign * 885, p.Motion.VelocityX);
                Assert.Equal(-109, p.Motion.VelocityY);
                Assert.Equal(580 * 256 + sign * 885 * (i + 1), p.Motion.XRaw);
                Assert.Equal(927 * 256, p.Motion.YRaw);
                Assert.Equal(i == 0, work.RefreshArmor);
                Assert.Equal(i == 3 ? 0 : (int?)null, work.SparkSlot);
            }
        }
    }

    [Theory]
    [InlineData(1, 47836, 31274)]
    [InlineData(-1, 47924, 31362)]
    public void FallKeepsTheCompactDescriptorAndTheSecondTapChecksForAWall(int sign, int full, int latched)
    {
        var fall = Visit(sign, true, false, true, compact: true);
        Assert.Equal(sign > 0 ? 24292 : 24288, fall.IntrinsicMasterCycles);
        Assert.Equal(0xB045, fall.Player.Descriptor20);
        foreach (byte contact in new byte[] { 0, 128 })
        {
            var dash = Visit(sign, true, true, true, compact: true, contact: contact);
            Assert.Equal(contact == 0 ? full : latched, dash.IntrinsicMasterCycles);
            Assert.Equal(0, dash.Player.Contact2C);
            Assert.Equal(contact == 0 ? 2 : 0, dash.Player.Wall.Probe81);
            Assert.Equal(contact == 0 ? 0 : 10, dash.Player.Wall.DashWindow56);
        }
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(-1, false)]
    [InlineData(1, true)]
    [InlineData(-1, true)]
    public void StoredStockContinuesWhenTheFirstProjectileHasLeftTheScreen(int sign, bool dash)
    {
        var task = new X2AirborneBusterTask(new byte[8192]);
        var work = Visit(sign, false, dash, true, compact: true);
        var result = task.Visit(work, 432, 760, new(), []);
        Assert.True(result.Weapons.IsEmpty);
        Assert.True(result.EffectHandlers.IsEmpty);
        Assert.Equal(0, task.WeaponMask);
        Assert.Equal(work.Player, result.Player);
        Assert.Equal(work.ArmDisplay, result.Display);
        Assert.Equal(2, result.Player.Arm.Stock8F);
        Assert.Throws<NotSupportedException>(() => task.Visit(
            Visit(sign, true, dash, true, compact: true), 432, 760, new(), []));
    }

    [Theory]
    [InlineData(1, 1, false, false, 13772)]
    [InlineData(-1, 1, false, false, 13768)]
    [InlineData(1, 4, true, false, 13718)]
    [InlineData(-1, 4, true, false, 13714)]
    [InlineData(1, 4, true, true, 13678)]
    [InlineData(-1, 4, true, true, 13674)]
    public void AFireEdgeInTheDashBeginsTheSecondShotBeforeMoving(int sign, byte remaining,
        bool jumpHeld, bool jumpPressed, int movementClocks)
    {
        byte direction = (byte)(sign > 0 ? 1 : 2);
        byte facing = (byte)(sign > 0 ? 64 : 0);
        var p = new X2PlayerDispatchState
        {
            Motion = new(580 * 256, 927 * 256, (short)(sign * 885), -109, 885, -1408, 64),
            Animation = new(1, 131, 184, 0xA61D), CachedFrame = 56, Mode = 0x54, Substate = 1,
            Descriptor20 = 0xB045, Flags11 = (byte)(facing | 0x22), DashBoost55 = 16,
            AirDashEquipped = true, Timers = new(2, 9, 0, 0, remaining, 0, TapDirection: direction),
            Shot = new(255, jumpPressed ? (byte)200 : (byte)85, 0, 0),
            Arm = new(0, 2, 2, facing, PaletteTimer5B: 1) { PaletteCountdown5A = 2, PaletteSelector82 = 4 }
        };
        var task = new X2AirborneBusterTask(new byte[8192]);
        ushort held = (ushort)((jumpHeld ? 0xC000 : 0x4000) | (direction << 8));
        ushort edge = (ushort)(jumpPressed ? 0xC000 : 0x4000);
        short speed = (short)(jumpPressed ? 1363 : 0);
        for (int i = 0; i < 2; i++)
        {
            var w = X2PlayerDispatchWorkPlanner.MeasureNormal(p,
                new(held, i == 0 ? edge : (ushort)0,
                    (byte)(161 + i), 0, WeaponSlots: 0), (_, _) => 0);
            var result = task.Visit(w, 432, 760, new(), []);
            Assert.True(result.Actors.IsEmpty);
            Assert.Null(result.Launch);
            Assert.Equal((i == 0 ? jumpPressed ? 16684 : 16812 : 20582) + (sign < 0 ? 10 : 0), w.IntrinsicMasterCycles);
            Assert.Equal(2, w.Transfers.Count);
            Assert.Equal(p.Motion with { AirSpeed = 376, VelocityY = speed }, w.Player.Motion);
            p = result.Player;
            Assert.Equal(0x50, p.Mode);
            Assert.Equal(2 * i, p.Substate);
            Assert.Equal(0xB045, p.Descriptor20);
            Assert.Equal(2, p.Animation.Remaining);
            Assert.Equal(i == 0 ? 0xA407 : 0xA3C8, p.Animation.ScriptAddress);
            Assert.Equal(i == 0 ? 86 : 95, p.Animation.FrameFlags);
            Assert.Equal(facing | 0x22, p.Flags11);
            Assert.Equal(remaining, p.Timers.DashTime);
            Assert.Equal(1, p.Arm.Active7E);
            Assert.Equal(2, p.Arm.Stock8F);
            Assert.Equal(2, p.Arm.TriggerA5);
            Assert.Equal(new X2JumpShotState(255, (byte)i, 2, 0), p.Shot);
        }
        var move = X2PlayerDispatchWorkPlanner.MeasureNormal(p, new(held, 0, 163, 0, WeaponSlots: 0), (_, _) => 0);
        Assert.Equal(movementClocks, move.IntrinsicMasterCycles);
        Assert.Equal(p.Flags11, move.Player.Flags11);
        Assert.Equal(p.Motion.XRaw + sign * 376, move.Player.Motion.XRaw);
        Assert.Equal(p.Motion.YRaw - speed + 64, move.Player.Motion.YRaw);
        Assert.Equal(speed - 64, move.Player.Motion.VelocityY);
        Assert.Equal(2, move.Player.Shot.Charge57);
    }
}
