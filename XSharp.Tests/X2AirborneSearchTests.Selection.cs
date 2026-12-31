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
