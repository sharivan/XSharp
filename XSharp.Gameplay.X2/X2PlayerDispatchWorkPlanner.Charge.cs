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
        X2BusterChargeControl charge, X2GraphicsTransferQueue queue)
    {
        var before = charge.Snapshot;
        if (before.Phase is not (4 or 6) || before.Counter >= 139 || before.PaletteTimer == 0 ||
            (input.Held & FireButton) == 0 || (input.Pressed & FireButton) != 0 ||
            player.Shot != default || player.Arm != default)
            throw new NotSupportedException("Expected a continuing visible charge without a shot or stock transition.");

        // $BBD1 precedes dash selection. Its held bit does not participate
        // in the movement tests. Reject unsupported geometry before changing
        // the charge state or the caller's transfer queue.
        var movement = MeasureNormal(player, input with { Held = (ushort)(input.Held & ~FireButton) }, readTile);
        int work = before.PaletteTimer == 1 ? before.PaletteIndex == 0 ? 6642 : 6640 : 1140;
        charge.Step(true, false, frozen: false, canFire: false);
        if (before.PaletteTimer == 1) queue.RequestChargePalette();
        if (before.Phase == 4 && charge.Snapshot.Phase == 6) work += 116;
        queue.Append(movement.Transfers);
        // Replace the ordinary $BBD1 slot, including the call instruction.
        return movement with { IntrinsicMasterCycles = movement.IntrinsicMasterCycles + work - 900 };
    }
}
