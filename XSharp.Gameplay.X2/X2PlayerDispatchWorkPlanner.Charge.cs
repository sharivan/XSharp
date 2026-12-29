using XSharp.Engine.Players;

namespace XSharp.Gameplay.X2;

public static partial class X2PlayerDispatchWorkPlanner
{
    /// <summary>
    /// Continue an already visible buster charge while the ordinary
    /// controller is free to move. The input mapper has run once.
    /// The caller owns terrain after movement, the late slots and NMI.
    /// </summary>
    internal static X2PlayerDispatchWork MeasureCharging(X2PlayerDispatchState player,
        X2PlayerDispatchInput input, Func<ushort, ushort, byte> readTile,
        X2BusterChargeControl charge, X2GraphicsTransferQueue queue, bool armUpgrade)
    {
        var before = charge.Snapshot;
        if (before.Phase is not (4 or 6 or 8 or 10) || before.PaletteTimer == 0 ||
            (!armUpgrade && (before.Phase >= 8 || before.FirstStored != 0 || before.SecondStored != 0)) ||
            (input.Held & FireButton) == 0 || (input.Pressed & FireButton) != 0 ||
            player.Shot != default || player.Arm != default)
            throw new NotSupportedException("Expected a continuing visible buster charge without firing.");

        // $BBD1 precedes dash selection. Its held bit does not participate
        // in the movement tests. Reject unsupported geometry before changing
        // the charge state or the caller's transfer queue.
        var movement = MeasureNormal(player, input with { Held = (ushort)(input.Held & ~FireButton) }, readTile);
        // $BBD1 updates the previous palette before the counter. The
        // alternate entry in either pair saves two clocks on a reload.
        int work = before.Phase switch { 8 => 1186, 10 => 1074, _ => armUpgrade ? 1140 : 1072 };
        if (before.PaletteTimer == 1)
        {
            queue.RequestChargePalette();
            work += 5502 - (before.PaletteIndex & 2);
        }
        charge.Step(true, false, frozen: false, canFire: false, arms: armUpgrade);
        // The first stock request initializes both slots and resets the
        // blink. $BD08 upgrades both slots without restarting that blink.
        if (before.Phase != charge.Snapshot.Phase)
            work += charge.Snapshot.Phase == 8 ? 302 : 116;
        else if (!armUpgrade && before.Phase == 6 && charge.Snapshot.Counter >= 140)
            work += 64;
        queue.Append(movement.Transfers);
        // Replace the ordinary $BBD1 slot, including the call instruction.
        return movement with { IntrinsicMasterCycles = movement.IntrinsicMasterCycles + work - 900 };
    }
}
