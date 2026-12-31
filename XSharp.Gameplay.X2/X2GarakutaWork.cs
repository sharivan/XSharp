namespace XSharp.Gameplay.X2;

/// <summary>Intact Garakuta Robot, $07:A3D5..A47A. The motion controller
/// supplies the facing chosen by $A599. This pass checks the displacement,
/// terrain, animation, contact misses and the post to queue $EB.</summary>
internal readonly record struct X2GarakutaWork(int HandlerMasterCycles, X2PlayerAnimationState Animation,
    X2Cx4SpriteRecord? Sprite)
{
    // $A3E0 retains the position fractions. $DA22 finds the sheet
    // resident and the initial comparison sets only the pursuit sign.
    internal static X2GarakutaWork Initialize(ushort x, ushort playerX, ReadOnlySpan<byte> bank2F)
    {
        int clocks = 1138 + 644 - (playerX >= x ? 40 : 0);
        var pose = X2ActorAnimationWork.Set(bank2F, 0x1F, 2, ref clocks);
        return new(X2MainActorWorkPlanner.LongHandler(clocks), pose, null);
    }

    // $D813 rejects X before probing Y. $A48E posts mode four.
    // $A57F clears the placement only on the following invocation.
    internal static int? BeginRetirement(ushort x, ushort y, ushort cameraX, ushort cameraY)
    {
        bool outsideX = unchecked((ushort)(x - cameraX + 64)) >= 384;
        if (!outsideX && unchecked((ushort)(y - cameraY + 64)) < 352) return null;
        return X2MainActorWorkPlanner.LongHandler(250 + (outsideX ? 264 : 412));
    }

    internal static int Retire(bool linked) =>
        X2MainActorWorkPlanner.LongHandler(310 + (linked ? 454 : 306));

    internal static X2GarakutaWork Approach(int priorX, int priorY, short initialVy, byte gravity,
        bool right, ushort cameraX, ushort cameraY, bool visible, byte count, X2PlayerAnimationState prior,
        ReadOnlySpan<byte> bank2F, X2PlayerDispatchState player, ReadOnlySpan<X2ArmFlightActor> weapons,
        Func<ushort, ushort, byte> readTile, out X2LatePlayerWork result)
    {
        ushort px = (ushort)(priorX >> 8), py = (ushort)(priorY >> 8);
        if (BeginRetirement(px, py, cameraX, cameraY).HasValue ||
            gravity is not (0 or 64) || initialVy > 0)
            throw new NotSupportedException("Expected an active intact Garakuta Robot falling or walking.");

        // $A42D includes $D813, the layer-zero return at $A493
        // and both contact JSLs. $A599 rechecks X every 64 ticks.
        int clocks = 924 + 412 + 170;
        clocks += right ? 432 : 660;
        if ((count & 63) == 0)
            clocks += right ? 184 : 224;
        // $D919 integrates both 16.8 coordinates before $CD5E.
        short vy = (short)(initialVy - gravity);
        clocks += 1152 + (right ? 0 : 8) + (vy < 0 ? 40 : 0);
        ushort x = (ushort)((priorX + (right ? 128 : -128)) >> 8);
        ushort y = (ushort)((priorY - vy) >> 8);
        result = X2LatePlayerWorkPlanner.Garakuta(px, py, x, y, vy, right, readTile);
        x = result.X;
        y = result.Y;
        clocks += result.IntrinsicMasterCycles + ((result.Contacts2B & 4) == 0 ? 0 : 60);
        var pose = X2ActorAnimationWork.Advance(prior, bank2F, ref clocks);
        var box = new X2ContactBox(x, y, 3, -12, 11, 22, right);
        clocks += box.FlightMisses(visible, player, weapons) - 2 * 62;
        bool outsideX = unchecked((ushort)(x - cameraX + 32)) >= 320;
        bool outsideY = unchecked((ushort)(y - cameraY + 16)) >= 256;
        clocks += outsideX ? 294 : outsideY ? 458 : 842;
        return new(X2MainActorWorkPlanner.LongHandler(clocks), pose, outsideX || outsideY ? null :
            new(0x1F, (byte)(pose.FrameFlags & 127), (byte)(right ? 64 : 0), y) { X = x });
    }
}
