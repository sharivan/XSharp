namespace XSharp.Gameplay.X2;

internal readonly partial record struct X2DiskBoyGuardWork
{
    // A surviving target flashes on the same queue submission as
    // the hit. Its resident page is left intact for the frozen pose.
    private bool Flash { get; init; }

    internal X2Cx4SpriteRecord? InSlot(X2ActorGraphics page, int slot)
    {
        if (Sprite is not { } sprite) return null;
        var record = page.Pose(sprite).InEnemySlot(slot);
        return Flash ? record with { Flags = (byte)(record.Flags & ~0x0E) } : record;
    }

    // $05:8EE3 handles a lethal shield hit after the owner has
    // already decremented its guard timer on the same visit.
    internal static X2DiskBoyGuardWork ShieldContact(ushort x, ushort y, bool right, bool visible,
        ushort cameraX, ushort cameraY, X2PlayerAnimationState pose, X2PlayerDispatchState player,
        X2ArmFlightActor? weapon, out bool lost)
    {
        var shield = new X2ContactBox(x, y, -15, 1, 5, 13, right);
        ushort playerX = (ushort)(player.Motion.XRaw >> 8);
        int clocks = 1254 + shield.PlayerMiss(visible, player) + 22 + 42;
        clocks += shield.CrystalScan(visible, weapon, playerX, 1, out lost);
        if (lost) clocks += 206 + X2MainActorWorkPlanner.PositionedCue(x, playerX);
        return Submit(clocks, pose, x, y, right, cameraX, cameraY);
    }

    // $05:8D65. Hold +35 while the shield is away. The last entry
    // of animation 4 selects animation 5 on that same visit.
    internal static X2DiskBoyGuardWork Unshielded(ushort x, ushort y, bool right, bool visible,
        ushort cameraX, ushort cameraY, byte step, X2PlayerAnimationState pose,
        ReadOnlySpan<byte> bank2F, X2PlayerDispatchState player, X2ArmFlightActor? weapon, out bool hit)
    {
        int clocks;
        switch (step)
        {
            case 2:
                clocks = 1094;
                pose = X2ActorAnimationWork.Set(bank2F, 0x7D, 4, ref clocks);
                break;
            case 4:
                clocks = 1084;
                pose = X2ActorAnimationWork.Advance(pose, bank2F, ref clocks);
                if ((pose.Flags & 128) != 0)
                {
                    clocks += 118;
                    pose = X2ActorAnimationWork.Set(bank2F, 0x7D, 5, ref clocks);
                }
                break;
            case 6:
                clocks = 970;
                break;
            default:
                throw new NotSupportedException("Expected a Disk Boy waiting for its shield.");
        }
        var body = new X2ContactBox(x, y, -1, 2, 9, 16, right);
        clocks += body.PlayerMiss(visible, player);
        clocks += body.CrystalScan(visible, weapon, (ushort)(player.Motion.XRaw >> 8), 16, out hit);
        if (hit) clocks += 70; // $8C94..$8CA0 clears the flashed palette bits.
        return Submit(clocks, pose, x, y, right, cameraX, cameraY) with { Flash = hit };
    }

    // $05:8E57 restores the palette and reselects pose four on every
    // visit. The captured body no longer runs either contact helper.
    internal static X2DiskBoyGuardWork Frozen(ushort x, ushort y, bool right,
        ushort cameraX, ushort cameraY, ReadOnlySpan<byte> bank2F)
    {
        int clocks = 166 + 62; // Prefix and JSL to the pose assignment.
        var pose = X2ActorAnimationWork.Set(bank2F, 0x7D, 4, ref clocks);
        return Submit(clocks, pose, x, y, right, cameraX, cameraY);
    }

    // $05:8FD8 marks a shield whose owner is frozen for removal.
    // The separate $8FB6 release visit still occupies the slot.
    internal static int FrozenOwnerShield(bool releasing) => releasing ? 414 : 702;

    // $05:8F3D advances the animation before the upward movement.
    internal static X2DiskBoyGuardWork LiftShield(ushort x, ushort y, bool right,
        ushort cameraX, ushort cameraY, byte step, X2PlayerAnimationState pose, ReadOnlySpan<byte> bank2F)
    {
        int clocks = step == 0 ? 1894 : 1992;
        pose = step switch
        {
            0 => X2ActorAnimationWork.Set(bank2F, 0x7D, 6, ref clocks),
            2 => X2ActorAnimationWork.Advance(pose, bank2F, ref clocks),
            _ => throw new NotSupportedException("Expected the ascent of a Disk Boy shield.")
        };
        return Submit(clocks, pose, x, y, right, cameraX, cameraY);
    }
}
