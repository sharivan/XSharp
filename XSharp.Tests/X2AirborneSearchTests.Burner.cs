using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2AirborneSearchTests
{
    private static X2PlayerDispatchState BurnerOwner(bool right, byte contacts) => new(
        new(0x3F898, 0x24FCB, (short)(right ? 1141 : -1141), -237, 1141, -1408, 64),
        new(0, 0, 0, 0, 5, 0, 7, 64, 1),
        new(1, 0x83, 0xB8, 0xA61D), 56, 0x5E, 1, 0xB045, (byte)(right ? 98 : 34), contacts, 0x3B,
        16, AirDashEquipped: true, Shot: new(255, 187, 0, 1))
    {
        Arm = new(64, 0, 0, (byte)(right ? 64 : 0), 0x10) { Charged7D = 1, PaletteSelector82 = 4 },
        DamageGate8A = 128, HelmetEquipped = true
    };

    [Theory]
    [InlineData(0x10, 4, 0)]
    [InlineData(0x5E, 1, 128)]
    [InlineData(0x18, 0, 128)]
    [InlineData(0x20, 0, 128)]
    public void InitialStateRetainsBothCountsForACarriedBurner(byte action, byte step, byte gate)
    {
        var memory = new byte[8192];
        var player = memory.AsSpan(0x9D8);
        player[2] = action;
        player[3] = step;
        player[0x33] = 0x10;
        player[0x35] = player[0x7D] = 1;
        player[0x50] = 255;
        player[0x57] = 187;
        player[0x7E] = 64;
        player[0x82] = 4;
        player[0x8A] = gate;
        memory[0x1FC9] = 88;
        var clock = X2NormalGameplayClock.FromInitialState(new(), new(), new(), memory, [64, 128, 32, 8, 4, 1]);
        Array.Clear(memory);
        Assert.Equal(new X2JumpShotState(255, 187, 0, 1), clock.Player.Shot);
        Assert.Equal(0x10, clock.Player.Arm.Weapon33);
        Assert.Equal(1, clock.Player.Arm.Charged7D);
        Assert.Equal(4, clock.Player.Arm.PaletteSelector82);
        Assert.Equal(gate, clock.Player.DamageGate8A);
        Assert.Equal((byte)88, clock.SelectedEnergy);
    }

    [Theory]
    [InlineData(true, 0, 17826)]
    [InlineData(true, 4, 17854)]
    [InlineData(true, 1, 17742)]
    [InlineData(true, 2, 17826)]
    [InlineData(false, 0, 17884)]
    [InlineData(false, 4, 17912)]
    [InlineData(false, 1, 17908)]
    [InlineData(false, 2, 17766)]
    public void BurnerCanCancelOnItsVeryFirstDashCall(bool right, byte contact, int cost)
    {
        foreach (bool actor in new[] { false, true })
        {
            var dash = new X2SpeedBurnerDashControl();
            var player = BurnerOwner(right, actor ? (byte)0 : contact) with
            {
                Contact2C = actor ? contact : (byte)0,
                Motion = new(0x3D7E9, 0x257CB, (short)(right ? 376 : -376), 0x513, 376, -1408, 64),
                Timers = new(0, 0, 0, 0, 20, 3, 7, 64, 1),
                Animation = new(254, 0x81, 0x2B, 0xA5F1), CachedFrame = 0x2B,
                Mode = 0x10, Substate = 4, Slope2E = 0, Descriptor20 = 0xA153,
                DamageGate8A = 0, DashBoost55 = 0
            };
            ushort opposite = (ushort)(right ? 512 : 256);
            var step = X2PlayerDispatchWorkPlanner.MeasureAirborneBurner(player,
                new(opposite, opposite, 0, 0), (_, _) => 0, dash);
            Assert.Equal(cost, step.IntrinsicMasterCycles);
            Assert.Equal(contact == 4 ? 0x20 : 0x56, step.Player.Mode);
            Assert.Equal(24, step.Player.Timers.DashTime);
            Assert.Equal(0, step.Player.Timers.DustCount);
            Assert.Equal(player.Motion.XRaw, step.Player.Motion.XRaw);
            Assert.Equal(right ? 1141 : -1141, step.Player.Motion.VelocityX);
            Assert.Equal(-237, step.Player.Motion.VelocityY);
            Assert.Equal(0xA614, step.Player.Animation.ScriptAddress);
            Assert.Equal(2, step.Player.Animation.Remaining);
            Assert.Equal(0x36, step.Player.CachedFrame);
            Assert.Equal(128, step.Player.DamageGate8A);
            Assert.True(step.RefreshArmor);
            Assert.NotEmpty(step.Transfers);
            Assert.True(dash.SoundRequested);
        }
    }

    // test_x2_burner_selection.check_burner varies the same contact bits and
    // pad edges on the original CPU. $AD39 precedes the opposite-key test.
    [Theory]
    [InlineData(true, 0, 10446)]
    [InlineData(true, 1, 10338)]
    [InlineData(true, 2, 10446)]
    [InlineData(true, 4, 10474)]
    [InlineData(true, 5, 10366)]
    [InlineData(true, 6, 10474)]
    [InlineData(false, 0, 10486)]
    [InlineData(false, 1, 10486)]
    [InlineData(false, 2, 10368)]
    [InlineData(false, 4, 10514)]
    [InlineData(false, 5, 10514)]
    [InlineData(false, 6, 10396)]
    public void BurnerReversalChecksForwardContactsBeforeMoving(bool right, byte contacts, int cost)
    {
        foreach (int edge in new[] { 0, 128, 0x4000, 0x4080 })
        {
            var dash = new X2SpeedBurnerDashControl();
            dash.Begin(false, right, -237);
            for (int n = 0; n < 19; n++) dash.Step(default);
            var player = BurnerOwner(right, contacts);
            ushort pressed = (ushort)((right ? 512 : 256) | edge);
            var step = X2PlayerDispatchWorkPlanner.MeasureAirborneBurner(player,
                new((ushort)(pressed | 0x4000), pressed, 0, 0), (_, _) => 0, dash);
            Assert.Equal(cost + ((edge & 128) != 0 ? 710 : 0) + ((edge & 0x4000) != 0 ? 46 : 0),
                step.IntrinsicMasterCycles);
            bool landed = (contacts & 4) != 0;
            Assert.Equal(landed ? SpeedBurnerExit.GroundRecovery : SpeedBurnerExit.AirRecovery, dash.Exit);
            Assert.Equal(landed ? 0x20 : 0x56, step.Player.Mode);
            Assert.Equal(0, step.Player.Substate);
            Assert.Equal(5, step.Player.Timers.DashTime);
            Assert.Equal(player.Motion, step.Player.Motion);
            Assert.Equal(player.Animation, step.Player.Animation);
            Assert.Equal(128, step.Player.DamageGate8A);
            Assert.Empty(step.Transfers);
            Assert.Null(step.SparkSlot);
        }
    }

    [Theory]
    [InlineData(true, 0xC280, 16932)]
    [InlineData(true, 0xC180, 17018)]
    [InlineData(true, 0xC000, 16932)]
    [InlineData(true, 0x4000, 16458)]
    [InlineData(true, 0x4200, 16218)]
    [InlineData(true, 0x4100, 16304)]
    [InlineData(false, 0xC280, 17070)]
    [InlineData(false, 0xC180, 16984)]
    [InlineData(false, 0xC000, 16984)]
    [InlineData(false, 0x4000, 16478)]
    [InlineData(false, 0x4200, 16324)]
    [InlineData(false, 0x4100, 16238)]
    public void BurnerGroundRecoveryCanJumpBeforeReversing(bool right, ushort keys, int cost)
    {
        var player = BurnerOwner(right, 4) with
        {
            Mode = 0x20, Substate = 0, Timers = new(0, 0, 2, 12, 5, 0, 7, 64, 2)
        };
        var step = X2PlayerDispatchWorkPlanner.MeasureAirborneBurner(player,
            new(keys, (ushort)(keys & ~0x4280), 0, 0), (_, _) => 0, new());
        Assert.Equal(cost, step.IntrinsicMasterCycles);
        bool jump = (keys & 0x8000) != 0;
        bool walk = !jump && (keys & 0x300) != 0;
        Assert.Equal(jump ? 6 : walk ? 4 : 0x20, step.Player.Mode);
        Assert.Equal(jump || walk ? 0 : 1, step.Player.Substate);
        Assert.Equal(jump ? 0 : player.Motion.VelocityX, step.Player.Motion.VelocityX);
        Assert.Equal(jump ? 0x553 : -237, step.Player.Motion.VelocityY);
        Assert.Equal(jump ? 0x375 : 0x178, step.Player.Motion.AirSpeed);
        Assert.Equal(0xA153, step.Player.Descriptor20);
        Assert.Equal(0xA622, step.Player.Animation.ScriptAddress);
        Assert.Equal(7, step.Player.Timers.StepTime);
        Assert.Equal(walk ? 0 : 16, step.Player.DashBoost55);
        Assert.Equal(0, step.Player.DamageGate8A);
    }

    [Fact]
    public void HeldHeartWeaponSkipsItsHandlerAndKeepsTheVisibilityBranch()
    {
        var item = BeginGrant();
        var held = item.Visit(owned: 1);
        int empty = X2MainActorWorkPlanner.HeartPass(held, [], [2570]);
        Assert.Equal(empty + 68, X2MainActorWorkPlanner.HeartPass(held, [], [2570], false));
        Assert.Equal(empty + 966, X2MainActorWorkPlanner.HeartPass(held, [], [2570], true));
        Assert.Throws<NotSupportedException>(() => X2MainActorWorkPlanner.HeartPass(held, [144], [], true));
        Assert.Throws<ArgumentException>(() =>
            X2MainActorWorkPlanner.HeartPass(held with { HeldOnEntry = false, Acquisition = 6 }, [], [], true));
        var task = new X2AirborneBurnerTask(new(0x10D8, 0, 0));
        Assert.Throws<InvalidOperationException>(() => task.Hold());
    }

    [Theory]
    [InlineData(7, 8)]
    [InlineData(8, 8)]
    [InlineData(9, 9)]
    [InlineData(247, 247)]
    [InlineData(248, 248)]
    [InlineData(249, 248)]
    public void CameraBoundaryCorrectsOnlyThePlayerIntegerWord(int before, int after)
    {
        var player = X2PlayerDispatchWorkPlannerTests.AirStart;
        ushort x = (ushort)(((player.Motion.XRaw + player.Motion.VelocityX) >> 8) - before);
        var clock = new X2NormalGameplayClock(new(), new(), new(), [64, 128, 32, 8, 4, 1],
            0x100, 0xBF49, 255, player, x, 280, (ushort)(x >> 1), 140);
        var bounds = new X2CameraBoundsControl();
        bounds.Initialize(new(x, x, 280, 280), new(x, x, 280, 280));
        Assert.NotNull(clock.BeginDisplay(0x100));
        clock.DispatchPlayer(0, static (_, _) => 0);
        clock.ResolvePlayer(8, 0, static (_, _) => 0);
        var motion = clock.Player.Motion;
        Assert.Equal(x + before, motion.XRaw >> 8);
        var camera = clock.TrackCamera(bounds);
        Assert.Equal(x + after, camera.PlayerX);
        Assert.Equal(motion with { XRaw = motion.XRaw + ((after - before) << 8) }, clock.Player.Motion);
    }
}
