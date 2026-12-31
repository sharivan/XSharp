using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2AirborneSearchTests
{
    // Free fall with the native $08:9428 fixture in native_x2_burner_recovery.controls.
    private static X2PlayerDispatchState AfterAura(byte weapon, byte marker = 0x40) =>
        new(new(136 << 8, 192 << 8, 1141, -576, 1141, -1408, 64),
            new(2, 4, 0, 0, 255, 0, 7), new(3, 0x82, 0x9B, 0xA530), 27,
            8, 2, 0xA153, 0x62, 0, 0, 16, AirDashEquipped: true,
            Shot: new(255, 150, 0, 0))
        {
            Arm = new(marker, 0, 0, 64, weapon, 0) { PaletteSelector82 = 4 }
        };

    [Theory]
    [InlineData(0, 13676, 13744)]
    [InlineData(2, 13534, 13744)]
    [InlineData(4, 13596, 13806)]
    [InlineData(6, 13580, 13790)]
    [InlineData(8, 13534, 13744)]
    [InlineData(10, 13534, 13744)]
    [InlineData(12, 13580, 13790)]
    [InlineData(14, 13534, 13744)]
    [InlineData(16, 13534, 13744)]
    [InlineData(18, 13534, 13744)]
    [InlineData(20, 13534, 13744)]
    public void InactiveAirborneWeaponsUseTheirOwnFireAndChargeGates(byte weapon, int plain, int upgraded)
    {
        foreach (bool arms in new[] { false, true })
        foreach (byte marker in new byte[] { 0, 64 })
        {
            var player = AfterAura(weapon, marker);
            var result = X2PlayerDispatchWorkPlanner.MeasureIdleWeapon(player,
                new(0x100, 0, 0, 0, WeaponSlots: 0), (_, _) => 0, new(), [], 0, arms);
            Assert.Equal(arms ? upgraded : plain, result.IntrinsicMasterCycles);
            Assert.Equal(player.Shot, result.Player.Shot);
            Assert.Equal(player.Arm, result.Player.Arm);
            Assert.Equal((140, 194), (result.Player.Motion.XRaw >> 8, result.Player.Motion.YRaw >> 8));
            Assert.Null(result.SelectionSound);
        }
    }

    [CartridgeFact]
    public void ShoulderEdgesSelectOwnedWeaponsAndOnlyNonzeroSelectionsIssueTheCue()
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(6 * 32768, 32768);
        const ushort inventory = 1 << 1 | 1 << 4 | 1 << 6 | 1 << 8 | 1 << 10;
        (byte Old, int Held, ushort Edge, byte Selected, int Cycles, int Tiles, int Palettes)[] cases =
        [
            (16, 32, 32, 12, 34144, 2, 2),
            (12, 32, 0, 12, 13790, 0, 0),
            (12, 48, 16, 0, 24408, 0, 1),
            (0, 48, 0, 0, 13744, 0, 0),
            (0, 16, 16, 2, 36104, 4, 2)
        ];
        foreach (var c in cases)
        {
            var queue = new X2GraphicsTransferQueue();
            var player = AfterAura(c.Old);
            var step = X2PlayerDispatchWorkPlanner.MeasureIdleWeapon(player,
                new((ushort)(0x100 | c.Held), c.Edge, 0, 0, WeaponSlots: 0), (_, _) => 0,
                queue, bank, inventory, true);
            Assert.Equal(c.Cycles, step.IntrinsicMasterCycles);
            Assert.Equal(c.Selected, step.Player.Arm.Weapon33);
            Assert.Equal(player.Shot, step.Player.Shot);
            Assert.Equal(c.Tiles, queue.Transfers.Length);
            Assert.Equal(c.Tiles == 0 ? 0 : 32, queue.UsedUnits);
            Assert.Equal(c.Palettes, queue.PlayerPaletteRequests);
            Assert.Equal(c.Tiles == 0 ? null : (byte?)3, step.SelectionSound);
        }
    }

    // The first jump visit reads +$11 for the surface and +$69 for
    // command direction. Also vary the two independently.
    [Theory]
    [InlineData(true, 64, 18914, 19384, 19262)]
    [InlineData(false, 0, 18934, 19318, 19368)]
    [InlineData(true, 0, 18924, 19308, 19358)]
    [InlineData(false, 64, 18924, 19394, 19272)]
    public void HeldFireStartsTheChargeOnJumpEntry(bool right, byte arm, int neutral, int positive, int negative)
    {
        var player = AfterAura(16);
        player = player with
        {
            Mode = 6, Substate = 0, Flags11 = (byte)(right ? 98 : 34),
            Motion = player.Motion with { VelocityX = 0, VelocityY = 1363, AirSpeed = 885 },
            Timers = new(0, 0, 2, 11, 5, 0, 7, 64, 2),
            Arm = player.Arm with { Direction69 = arm },
            Shot = new(255, 187, 0, 0)
        };
        foreach (var (direction, clocks) in new[] { (0, neutral), (0x100, positive), (0x200, negative) })
        {
            var step = X2PlayerDispatchWorkPlanner.MeasureHeldWeapon(player,
                new((ushort)(0xC080 | direction), 0, 0, 0, WeaponSlots: 0), (_, _) => 0, new(), [], 0, true);
            var next = step.Player;
            int pose = direction == 0 ? arm : direction == 0x100 ? 64 : 0;
            Assert.Equal(pose, next.Arm.Direction69);
            Assert.Equal(pose, next.Flags11 & 64);
            Assert.Equal(direction == 0 ? 0 : pose == 64 ? 885 : -885, next.Motion.VelocityX);
            Assert.Equal(1299, next.Motion.VelocityY);
            Assert.Equal(new X2JumpShotState(255, 0, 2, 0), next.Shot);
            Assert.False(step.ChargeParticleRequested);
            Assert.Equal(clocks, step.IntrinsicMasterCycles);
        }
    }

    [CartridgeFact]
    public void HeldShouldersKeepTheCounterAndOnlyStoredShotsProtectTheBlink()
    {
        CheckHeldShoulders(startup: true);
        CheckHeldShoulders(startup: false);
    }

    private static void CheckHeldShoulders(bool startup)
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(6 * 32768, 32768);
        const ushort inventory = 1 << 1 | 1 << 4 | 1 << 6 | 1 << 8 | 1 << 10;
        // Charge bytes after $08:BBD1. Include the visits immediately
        // before the faster blink and both stock transitions.
        (byte Counter, byte Phase, byte Level, byte Timer, byte Selector, byte Stock)[] cases = startup ?
        [
            (187, 0, 0, 0, 0, 0), (0, 2, 0, 0, 0, 0), (1, 2, 0, 0, 0, 0),
            (18, 2, 0, 0, 0, 0), (19, 2, 0, 0, 0, 0)
        ] :
        [
            (20, 4, 4, 4, 0, 0), (49, 4, 4, 1, 2, 0), (79, 4, 4, 1, 0, 0),
            (80, 6, 2, 2, 2, 0), (99, 6, 2, 1, 0, 0), (139, 6, 2, 1, 0, 0),
            (140, 8, 1, 1, 4, 1), (199, 8, 1, 2, 4, 1), (200, 10, 1, 1, 4, 2)
        ];
        (byte Source, ushort Held, ushort Pressed)[] shoulders =
            [(20, 32, 32), (2, 32, 32), (0, 16, 16), (16, 48, 32), (16, 32, 0)];
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        foreach (var c in cases)
        foreach (var (source, held, pressed) in shoulders)
        foreach (byte marker in new byte[] { 0, 64 })
        {
            var player = AfterAura(source, marker);
            player = player with
            {
                Shot = new(255, c.Counter, c.Phase, 0),
                Arm = player.Arm with
                {
                    PaletteTimer5B = c.Level, PaletteCountdown5A = c.Timer, PaletteSelector82 = c.Selector,
                    Stock8E = c.Stock, Stock8F = c.Stock
                }
            };
            var queue = new X2GraphicsTransferQueue();
            var step = X2PlayerDispatchWorkPlanner.MeasureHeldWeapon(player,
                new((ushort)(0x4100 | held), pressed, 0, 0, WeaponSlots: 0), (_, _) => 0,
                queue, bank, inventory, true);
            queue.ApplyArmDisplay(step.ArmDisplay, false);
            var charge = step.Player.ArmCharge;
            Assert.Equal(c.Phase == 0 ? 0 : System.Math.Min(200, c.Counter + 1), charge.Counter);
            if (startup) Assert.Equal(c.Counter == 19, step.ChargeParticleRequested);
            Assert.Equal(pressed != 0 && step.Player.Arm.Weapon33 != 0 && c.Stock == 0 ? (byte?)3 : null,
                step.SelectionSound);
            Assert.Equal((140, 194), (step.Player.Motion.XRaw >> 8, step.Player.Motion.YRaw >> 8));
            writer.Write(step.IntrinsicMasterCycles);
            writer.Write(step.Player.Arm.Weapon33);
            writer.Write(charge.Counter);
            writer.Write(charge.Phase);
            writer.Write(charge.PaletteLevel);
            writer.Write(charge.PaletteTimer);
            writer.Write(charge.PaletteIndex);
            writer.Write(charge.FirstStored);
            writer.Write(charge.SecondStored);
            writer.Write((byte)queue.Transfers.Length);
            writer.Write(queue.UsedUnits);
            writer.Write(queue.PlayerPaletteRequests);
            writer.Write(step.SelectionSound.HasValue);
            writer.Write(step.ArmDisplay.CopiedSelector.HasValue);
        }
        Assert.Equal(startup ? "1A557A509BC6F8417C2B04A99106DA17B0662F9A9D50027DF7604EF26E9C0E91" :
            "A508E6B704F8ED935F6908A322A4F2317F5825E7ADD5482035167C64EE8D4DEB",
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stream.ToArray())));
    }

    [Theory]
    [InlineData(-716)]
    [InlineData(0)]
    [InlineData(256)]
    [InlineData(-512)]
    public void ImmediateKickRetainsTheSlideSpeedUntilLaunch(short entrySpeed)
    {
        var player = AfterAura(16) with
        {
            Mode = 0x12, Substate = 0, Contacts2B = 1, SideTile2D = 0x3B, DashBoost55 = 0,
            Motion = AfterAura(16).Motion with { VelocityY = entrySpeed }, Shot = default, Arm = default
        };
        foreach (bool jump in new[] { false, true })
        {
            ushort edge = jump ? (ushort)0x8000 : (ushort)0;
            var step = X2PlayerDispatchWorkPlanner.MeasureNormal(player,
                new((ushort)(0x100 | edge), edge, 0, 0), (x, _) => x >= 144 ? (byte)0x3B : (byte)0);
            Assert.Equal(-512, step.Player.Wall.SlideVelocity61);
            Assert.Equal(jump ? -512 : 0, step.Player.Motion.VelocityY);
            Assert.Equal(jump ? 0x10 : 0x12, step.Player.Mode);
        }
    }

    [CartridgeFact]
    public void LeavingTheRetentionWindowClearsTheLinkedSupportBeforeItsOwnVisit()
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        (ushort X, ushort Y, int Clocks, bool Retire)[] limits =
        [
            (765, 561, 6012, false), (765, 560, 5992, true),
            (609, 560, 5844, true), (610, 560, 5992, true), (610, 561, 5848, false),
            (993, 561, 5848, false), (994, 560, 5844, true)
        ];
        var player = AfterAura(20);
        player = player with { Motion = player.Motion with { XRaw = 897 << 8, YRaw = 655 << 8 } };
        foreach (var (x, y, clocks, retire) in limits)
        {
            bool alerted = true;
            ulong occupied = 0xFD;
            var support = new X2ReploidSupport(7, 928, 828, 929, 816, 5, default);
            var work = X2ReploidWork.Hanging(929, 848, x, y, false, new(4, 0, 0x83, 0xADAC), bank,
                player, ref support, ref alerted);
            Assert.Equal(clocks, work.HandlerMasterCycles);
            Assert.Equal(retire, work.Retiring);
            Assert.Null(work.Sprite);
            Assert.Equal(!retire, work.KeepSupport(ref occupied, support).HasValue);
            Assert.Equal(retire ? 0x7DUL : 0xFDUL, occupied);
        }
    }

    [CartridgeFact]
    public void RetirementDuringAllocationReturnsTheSlotAndPreservesOtherOwners()
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        var initial = X2ReploidWork.Initialize(bank);
        foreach (int n in new[] { 0, 1, 3, 40 })
        foreach (bool outsideX in new[] { false, true })
        {
            ulong occupied = (1UL << n) - 1;
            var work = X2ReploidWork.RequestSupport(373, 872, outsideX ? (ushort)53 : (ushort)196, 584,
                initial.Animation, bank, ref occupied, out var support);
            Assert.Equal((n == 40 ? 9038 : 4284 + n * 174) - (outsideX ? 148 : 0), work.HandlerMasterCycles);
            Assert.True(work.Retiring);
            Assert.Null(work.Sprite);
            Assert.Null(support);
            Assert.Equal((1UL << n) - 1, occupied);
        }
    }

    [Fact]
    public void IdleSelectionRejectsAnUnknownOrOccupiedPoolAndAnyActiveShot()
    {
        var queue = new X2GraphicsTransferQueue();
        var player = AfterAura(2);
        var pad = new X2PlayerDispatchInput(0x100, 0, 0, 0, WeaponSlots: 0);
        void Reject(X2PlayerDispatchState state, X2PlayerDispatchInput input) =>
            Assert.Throws<NotSupportedException>(() => X2PlayerDispatchWorkPlanner.MeasureIdleWeapon(
                state, input, (_, _) => 0, queue, [], 0, true));
        Reject(player, pad with { WeaponSlots = null });
        Reject(player, pad with { WeaponSlots = 0x100 });
        Reject(player, pad with { Held = 0x4100 });
        Reject(player, pad with { Pressed = 0x20 });
        Reject(player with { Arm = player.Arm with { Weapon33 = 3 } }, pad);
        Reject(player with { Arm = player.Arm with { Charged7D = 1 } }, pad);
        Reject(player with { Shot = player.Shot with { Active35 = 1 } }, pad);
        Reject(player with { Shot = player.Shot with { ChargeMode58 = 2 } }, pad);
        Assert.True(queue.Transfers.IsEmpty);
        Assert.Equal(0, queue.PlayerPaletteRequests);
    }
}
