namespace XSharp.Gameplay.X2;

public static partial class X2PlayerDispatchWorkPlanner
{
    // $08:BECC consumes the shoulders before $08:BBD1 checks an idle
    // arm. An old charge counter is still present after the aura leaves.
    internal static X2PlayerDispatchWork MeasureIdleWeapon(X2PlayerDispatchState player,
        X2PlayerDispatchInput input, Func<ushort, ushort, byte> readTile, X2GraphicsTransferQueue queue,
        ReadOnlySpan<byte> bank06, ushort inventory, bool armUpgrade)
    {
        var arm = player.Arm;
        if (player.Mode is not (8 or 0x54) || player.Contacts2B != 0 || (input.Pressed & ~input.Held) != 0 ||
            ((input.Held | input.Pressed) & FireButton) != 0 || input.WeaponSlots != 0 ||
            arm.Active7E is not (0 or 0x40) || arm.Weapon33 > 0x14 || (arm.Weapon33 & 1) != 0 ||
            player.Shot is not { Timer50: 255, ChargeMode58: 0, Active35: 0 } ||
            arm is not { Stock8E: 0, Stock8F: 0, PaletteTimer5B: 0, Charged7D: 0, TriggerA5: 0 })
            throw new NotSupportedException("Expected an idle weapon in a free fall or an air dash.");

        // $9D51 tests the fire edge only during an active dash.
        // Keep the held bit and all directional edges for movement.
        int excluded = 0x30;
        if (player is { Mode: 0x54, Substate: 1 } && (arm.Active7E & 0x40) != 0)
            excluded |= JumpButton;
        var movement = Move(player with { Shot = default }, input with
        {
            Held = (ushort)(input.Held & ~0x30),
            Pressed = (ushort)(input.Pressed & ~excluded)
        }, readTile, inactiveShot: false);
        var (weapon, selector) = X2SpawnDispatch.Select(new(input.Held, input.Pressed,
            input.Seed.GetValueOrDefault(), 0), inventory, bank06, 0, 0, queue, arm.Weapon33);
        int selection = selector + X2SpawnDispatch.FireWork(weapon, input.Held);
        // $BBD1. Without the arm upgrade, a special weapon cancels
        // charge instead of taking the standard buster's idle branch.
        int idle = armUpgrade ? 968 : weapon == 0 ? 900 : 758;
        return movement with
        {
            IntrinsicMasterCycles = movement.IntrinsicMasterCycles - 740 + selection - 900 + idle,
            // The zero selection branches to $BF7D, skipping $BD44.
            SelectionSound = (input.Pressed & 0x30) != 0 && weapon != 0 ? (byte)3 : null,
            Player = movement.Player with
            {
                Arm = movement.Player.Arm with { Weapon33 = weapon },
                Shot = player.Shot
            }
        };
    }
}
