using System;

namespace XSharp.Engine.Parity;

internal readonly record struct X3TaskLoad(X3NormalNmi NormalHandler, int StackPointer, byte TaskCounter);

internal ref partial struct X3TaskReturnClock
{
    /// <summary>
    /// V225 H0 in a saved LDA $09CE with an ordinary suspended player.
    /// The caller must verify the pending bus access and remaining clocks.
    /// Run the first accepted post through the first $9987 fetch.
    /// </summary>
    public static X3TaskLoad ResumeFromPendingLoad(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        int remaining, X3PadSample admitted, bool? portReady = null)
    {
        ArgumentNullException.ThrowIfNull(clock);
        if (!clock.HasAbsoluteOrigin || clock.Scanline != 225 || clock.HorizontalMasterCycles != 0)
            throw new ArgumentException("Expected the initial NTSC VBlank edge.", nameof(clock));
        // First half of a slow fetch at $8103, $8104 or $8105. The
        // last-cycle test must still see the edge before the data read.
        if (remaining is not (30 or 28 or 22 or 20 or 14))
            throw new ArgumentOutOfRangeException(nameof(remaining));

        var path = new X3TaskReturnClock(clock, memory, PostSource.IdleLoad);
        var strips = X3CameraStripClock.FromOrdinaryScan(memory);
        var work = path.PlanNormal(strips.Payloads, admitted, portReady);

        // The interrupted LDA already read zero. $8106 therefore takes
        // the branch and repeats the load once before seeing the post.
        clock.AdvanceCpuWork(remaining);
        work.Apply(clock);
        clock.AdvanceCpuWork(22 + 32 + ResumePostedPlayer);
        return new(path.NormalHandler(work, admitted), path.Word(0x34) + 5, unchecked((byte)(memory[0x9CB] + 1)));
    }
}
