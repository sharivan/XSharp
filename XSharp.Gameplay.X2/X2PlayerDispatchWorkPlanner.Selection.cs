using XSharp.Engine.Players;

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
        bool standing = player is { Mode: 0, Substate: 2, Contacts2B: 4, Contact2C: 0 } &&
            player.Motion is { VelocityX: 0, VelocityY: 0 } && (input.Held & ~(0x30 | Dash)) == 0;
        bool dash = player is { Mode: 0x14, Substate: 1, Contacts2B: 4, Contact2C: 0 };
        bool rising = player is { Mode: 6, Substate: 0 or 2, Contacts2B: 0, Contact2C: 0 } &&
            player.Motion.VelocityY >= 0 && (input.Held & JumpButton) != 0;
        bool chain = arm.Weapon33 == 12 && arm.TriggerA5 == 10 && player.Mode is 0 or 4 or 8;
        byte timer = player.Shot.Timer50;
        if (!chain && !standing && !dash && !rising && (player.Mode is not (8 or 0x54) || player.Contacts2B != 0) ||
            (input.Pressed & ~input.Held) != 0 ||
            ((input.Held | input.Pressed) & FireButton) != 0 || input.WeaponSlots != 0 ||
            arm.Active7E is not (0 or 0x40) || arm.Weapon33 > 0x14 || (arm.Weapon33 & 1) != 0 ||
            (timer != 255 && (!chain || timer > 15)) ||
            player.Shot is not { ChargeMode58: 0, Active35: 0 } ||
            arm is not { Stock8E: 0, Stock8F: 0, PaletteTimer5B: 0, Charged7D: 0 } ||
            !chain && arm.TriggerA5 != 0 && !((standing || dash || rising) && arm.TriggerA5 == 0x0A))
            throw new NotSupportedException("Expected a weapon selector during standing, a dash, ascent or free fall.");

        // $9D51 tests the fire edge only during an active dash.
        // Keep the held bit and all directional edges for movement.
        int excluded = 0x30;
        if (player is { Mode: 0x54, Substate: 1 } && (arm.Active7E & 0x40) != 0)
            excluded |= JumpButton;
        var movement = Move(player with { Shot = default }, input with
        {
            Held = (ushort)(input.Held & ~0x30),
            Pressed = (ushort)(input.Pressed & ~excluded)
        }, readTile, inactiveShot: chain && timer == 255, firingTimer: timer == 255 ? null : timer,
            useArmDirection: rising);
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
                Arm = movement.Player.Arm with
                {
                    Weapon33 = weapon,
                    Direction69 = rising ? (byte)(movement.Player.Flags11 & 64) : movement.Player.Arm.Direction69
                },
                Shot = timer == 255 ? player.Shot : player.Shot with { Timer50 = movement.Player.Shot.Timer50 }
            }
        };
    }

    // $08:BECC precedes $BBD1. A new special clears both blink bytes
    // only when +$8E is empty. The previous phase and counter survive.
    internal static X2PlayerDispatchWork MeasureHeldWeapon(X2PlayerDispatchState player,
        X2PlayerDispatchInput input, Func<ushort, ushort, byte> readTile, X2GraphicsTransferQueue queue,
        ReadOnlySpan<byte> bank06, ushort inventory, bool armUpgrade)
    {
        var arm = player.Arm;
        // $01:9A32 retires the tip. The selected weapon retains the
        // arm bits in +$A5 and its shooting pose runs to completion.
        bool chain = arm.Weapon33 == 12 && (arm.TriggerA5 & 0xFE) == 0x0A;
        byte timer = player.Shot.Timer50;
        if (!armUpgrade || input.WeaponSlots != 0 || (input.Pressed & ~input.Held) != 0 ||
            (input.Held & FireButton) == 0 || (input.Pressed & FireButton) != 0 ||
            timer != 255 && (!chain || timer > 15 || player.Mode is not (8 or 4 or 0)) ||
            player.Shot is not { ChargeMode58: 0 or 2 or 4 or 6 or 8 or 10, Active35: 0 } ||
            !chain && arm.TriggerA5 > (player.Shot.ChargeMode58 <= 2 ? 0 : 1) ||
            player.Shot.ChargeMode58 <= 2 && arm is not
                { Stock8E: 0, PaletteTimer5B: 0, PaletteCountdown5A: 0 } ||
            player.Shot is { ChargeMode58: 2, Charge57: >= 20 } ||
            arm is not { Active7E: 0 or 0x40, Charged7D: 0, Direction69: 0 or 0x40 } ||
            arm.Weapon33 > 0x14 || (arm.Weapon33 & 1) != 0 || arm.Stock8E != arm.Stock8F)
            throw new NotSupportedException("Expected a held X2 arm charge with vacant projectile slots.");

        var charge = new X2BusterChargeControl();
        charge.Restore(player.ArmCharge);
        var movement = Move(player with { Shot = default }, input with
        {
            Held = (ushort)(input.Held & ~(0x30 | FireButton)),
            Pressed = (ushort)(input.Pressed & ~0x30)
        }, readTile, inactiveShot: timer == 255, firingTimer: timer == 255 ? null : timer, useArmDirection: true);
        var (weapon, selector) = X2SpawnDispatch.Select(new(input.Held, input.Pressed,
            input.Seed.GetValueOrDefault(), 0), inventory, bank06, 0, arm.Stock8E, queue, arm.Weapon33);
        bool switching = (input.Pressed & 0x30) != 0;
        if (switching) charge.SelectWhileCharging(weapon != 0);
        bool copying = charge.Snapshot.PaletteTimer == 1;
        int work = AdvanceCharge(charge, true, out bool request, special: weapon != 0);
        var next = charge.Snapshot;
        return movement with
        {
            IntrinsicMasterCycles = movement.IntrinsicMasterCycles - 740 + selector +
                X2SpawnDispatch.FireWork(weapon, input.Held) - 900 + work,
            SelectionSound = switching && weapon != 0 && arm.Stock8E == 0 ? (byte)3 : null,
            ChargeParticleRequested = request,
            ArmDisplay = copying ? new(charge.AppliedPaletteIndex, false) : default,
            Player = movement.Player with
            {
                Arm = movement.Player.Arm with
                {
                    Direction69 = player.Mode is 6 or 0 ? (byte)(movement.Player.Flags11 & 64) : movement.Player.Arm.Direction69,
                    Weapon33 = weapon, PaletteTimer5B = next.PaletteLevel, PaletteCountdown5A = next.PaletteTimer,
                    PaletteSelector82 = next.PaletteIndex, Stock8E = next.FirstStored, Stock8F = next.SecondStored
                },
                Shot = player.Shot with
                {
                    Timer50 = timer == 255 ? timer : movement.Player.Shot.Timer50,
                    Charge57 = next.Counter, ChargeMode58 = next.Phase
                }
            }
        };
    }
}
