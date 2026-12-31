using XSharp.Enemies.Common.Native;

namespace XSharp.Gameplay.X2;

/// <summary>$05:8FFB measures the disk after its own motion controller advances.
/// The projectile occupies a $1318 slot and keeps its own blink and contact state.</summary>
internal readonly record struct X2DiskBoyProjectileWork(
    int HandlerMasterCycles, X2PlayerAnimationState Animation, bool Receiver, X2Cx4SpriteRecord? Sprite)
{
    private ushort X { get; init; }
    private ushort Y { get; init; }

    internal static X2DiskBoyProjectileWork Measure(ushort x, ushort y, bool right, ushort cameraX, ushort cameraY,
        byte? previousState, byte state, byte life, short velocityX, short velocityY, byte logicCounter,
        X2DiskBoyProjectileWork prior, X2PlayerDispatchState player, ReadOnlySpan<byte> bank2F)
    {
        int clocks;
        X2PlayerAnimationState pose;
        if (!previousState.HasValue)
        {
            if (state != 0 || life != 100)
                throw new NotSupportedException("Expected a newly admitted disk.");
            clocks = 1200 - (right ? 42 : 0);
            pose = X2ActorAnimationWork.Set(bank2F, 0x7D, 10, ref clocks);
        }
        else
        {
            if (X2DiskBoyHopWork.BeginRetirement(prior.X, prior.Y, cameraX, cameraY).HasValue)
                throw new NotSupportedException("The disk left the active window before advancing.");
            // $906B checks the player before the lifetime decrement.
            // PlayerMiss includes the JSL to $08:D752.
            clocks = 942 - 62;
            pose = X2ActorAnimationWork.Advance(prior.Animation, bank2F, ref clocks);
            clocks += (previousState.Value, state) switch
            {
                (0, 0) => right ? 1036 : 1054,
                (0, 2) => right ? 1190 : 1198,
                (2, 2) => right ? 1382 : 1362,
                (2, 4) => right ? 1566 : 1552,
                (4, 4) => 1132,
                (4, 6) => 1564 + Aim(x, y, (ushort)(player.Motion.XRaw >> 8), (ushort)(player.Motion.YRaw >> 8)),
                (6, 6) => 832 + (velocityX < 0 ? 8 : 0) + (velocityY < 0 ? 40 : 0),
                _ => throw new NotSupportedException("Unexpected X2 disk flight transition.")
            };
            var box = new X2ContactBox(x, y, 0, 0, 8, 4, right);
            clocks += box.PlayerMiss(prior.Receiver, player);
            // $9084 still sees ID $49 at +$0A after the owner header is cleared.
            if (life == 0)
                return new(X2MainActorWorkPlanner.LongHandler(clocks + 368), pose, false, null);
            if (life < 30)
            {
                // A skipped submission retains the previous receiver bit.
                if ((logicCounter & 1) == 0)
                    return new(X2MainActorWorkPlanner.LongHandler(clocks + 74), pose, prior.Receiver, null) { X = x, Y = y };
                clocks += 56;
            }
        }

        bool outsideX = unchecked((ushort)(x - cameraX + 32)) >= 320;
        bool outsideY = unchecked((ushort)(y - cameraY + 16)) >= 256;
        clocks += outsideX ? 294 : outsideY ? 458 : 842;
        bool shown = !outsideX && !outsideY;
        return new(X2MainActorWorkPlanner.LongHandler(clocks), pose, shown, shown ?
            new(0x7D, (byte)(pose.FrameFlags & 127), (byte)(right ? 64 : 0), y) { X = x } : null) { X = x, Y = y };
    }

    // $08:DD6A runs at most four additions. NativeAim32 already
    // computes the index into $06:B04F before reading the angle.
    internal static int Aim(ushort x, ushort y, ushort targetX, ushort targetY)
    {
        int index = NativeAim32.Select(x, y, targetX, targetY, i => (byte)i);
        int iterations = index & 7;
        return 1286 + ((index & 32) != 0 ? 130 : 0) + ((index & 16) != 0 ? 130 : 0) +
            ((index & 8) != 0 ? 222 : 0) + 240 * iterations - (iterations == 4 ? 92 : 0);
    }
}
