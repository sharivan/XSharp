namespace XSharp.Gameplay.X2;

internal readonly record struct X2ReploidJump(int XRaw, int YRaw, short VelocityX, short VelocityY, bool Landed);

public readonly partial record struct X2ReploidWork
{
    // $01:C00C integrates before both terrain probes. The caller supplies
    // velocity in 1/256 pixel per visit, positive upward as in +$1C.
    internal static X2ReploidWork Jump(int xRaw, int yRaw, short velocityX, short velocityY,
        bool right, bool visible, ushort cameraX, ushort cameraY, X2PlayerAnimationState pose,
        ReadOnlySpan<byte> bank2F, X2PlayerDispatchState player, Func<ushort, ushort, byte> readTile,
        out X2ReploidJump next, ReadOnlySpan<X2ArmFlightActor> weapons = default, X2ReploidField field = default)
    {
        ushort priorX = (ushort)(xRaw >> 8), priorY = (ushort)(yRaw >> 8);
        int clocks = 666 + field.Sample(priorX, out byte gravity);
        if (velocityY - gravity < -0x600)
            throw new NotSupportedException("Expected an ordinary Reploid jump velocity.");
        velocityY -= gravity;
        xRaw = (xRaw + velocityX) & 0xFFFFFF;
        yRaw = (yRaw - velocityY) & 0xFFFFFF;
        ushort x = (ushort)(xRaw >> 8), y = (ushort)(yRaw >> 8);
        clocks += 1024 + (velocityX < 0 ? 8 : 0) + (velocityY < 0 ? 40 : 0) + 92 + 62;
        byte contacts = 0;
        clocks += X2LatePlayerWorkPlanner.Horizontal(priorX, ref x, y, right ? 30 : 6,
            readTile, ref contacts, 5, 0, 12, player: false);
        bool landed = false;
        if (velocityY > 0)
            clocks += ProbeCeiling(x, ref y, right, y == priorY, readTile, ref contacts);
        else
        {
            var floor = X2ActorFloorWork.Measure(x, y, 5, 16, right, y == priorY, velocityY == 0, 0, readTile);
            // Replace the same-X interval already included by the floor planner.
            clocks += floor.IntrinsicMasterCycles - 252;
            y = floor.Y;
            landed = floor.Landed;
        }
        if (landed)
        {
            // $C02B posts command 09 before the landing pose and wait.
            clocks += 68 + 16 + X2MainActorWorkPlanner.PositionedCue(x, (ushort)(player.Motion.XRaw >> 8)) + 16 + 62;
            pose = X2ActorAnimationWork.Set(bank2F, 0x0D, 5, ref clocks);
            clocks += 180;
        }
        else
        {
            clocks += contacts == 0 ? 142 : 196;
            if (contacts != 0) velocityX = 0;
        }
        next = new((x << 8) | (xRaw & 255), (y << 8) | (yRaw & 255), velocityX, velocityY, landed);
        return Released(clocks, x, y, right, visible, cameraX, cameraY, pose, bank2F, player, weapons);
    }

    // $08:CD95 samples y - 16 without the floor's extra reach.
    private static int ProbeCeiling(ushort x, ref ushort y, bool right, bool sameY,
        Func<ushort, ushort, byte> readTile, ref byte contacts)
    {
        int clocks = 526 + (sameY ? 174 : 108) + 264 + 64;
        ushort top = unchecked((ushort)(y - 16));
        for (int probe = 0; probe < 3; probe++)
        {
            int dx = probe == 0 ? 0 : probe == 1 ? -5 : 5;
            int tile = readTile(unchecked((ushort)(x + dx)), top) & 63;
            // $D0C4 skips the player's wet-status write. $CB6F sign
            // extends both offsets for the left probe.
            clocks += (right ? 30 : 6) + (probe == 0 ? 76 : 250) + 3056 + (dx < 0 ? 32 : 0);
            if (tile is >= 0x33 and <= 0x3D)
            {
                y = unchecked((ushort)(y + 16 - (top & 15)));
                contacts |= 8;
                return clocks + 268 + (probe == 2 ? 0 : 22);
            }
            if (tile is not (0 or 0x0F or 0x10))
                throw new NotSupportedException("Unreviewed X2 Reploid ceiling handler.");
            if (probe != 2) clocks += 16;
        }
        return clocks;
    }
}
