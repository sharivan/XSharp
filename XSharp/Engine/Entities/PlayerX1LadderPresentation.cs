using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // X1 $AF:A329 has two $45 cells and two $46 cells. The cursor
    // identifies the half of the climbing cycle, +$13 the exact atlas tick.
    internal static int X1LadderFrame(ReadOnlySpan<byte> slot)
    {
        if (slot.Length <= 0x6F || slot[1] != 2 || slot[2] != 0x2A || slot[3] != 1 || slot[0x6F] != 0x22)
            return -1;
        int offset = BinaryPrimitives.ReadUInt16LittleEndian(slot[0x14..]) - 0xA329;
        ReadOnlySpan<byte> ends = [8, 11, 14, 22, 25, 28];
        ReadOnlySpan<byte> images = [0x47, 0x46, 0x45, 0x44, 0x45, 0x46];
        int cell = offset / 3;
        if (offset < 0 || offset % 3 != 0 || cell >= ends.Length || slot[0x17] != images[cell])
            return -1;
        int ticks = slot[0x13];
        int start = cell == 0 ? 0 : ends[cell - 1];
        return ticks > 0 && ticks <= ends[cell] - start ? ends[cell] - ticks : -1;
    }

    internal void RestoreX1LadderPresentation(ReadOnlySpan<byte> slot)
    {
        if (Physics is not StrictMegaManXPhysicsProfile || !OnLadderOnly || CurrentAnimationName != "LadderMoving")
            return;
        int frame = X1LadderFrame(slot);
        if (frame < 0 || frame >= CurrentAnimation.SpriteSheet.GetFrameSequence("LadderMoving").Count)
            return;
        // The import pass renders once before the first new input. Only
        // ladder movement may consume a tick from this saved row.
        CurrentAnimation.Start(frame);
        CurrentAnimation.Stop();
    }

    // The final $AF:A319 marker keeps the last image and the stopped
    // atlas index. The controller, not frame seven alone, identifies it.
    internal int? X1LadderClockOverride =>
        Physics is StrictMegaManXPhysicsProfile && TopLadderClimbing &&
        topLadderClimbPhase == TopLadderClimbPhase.FINISH ? 255 : null;
}
