using System;

namespace XSharp.Engine.Parity;

internal readonly record struct X3StagingResume(X3NormalNmi NormalHandler, int RtiToPlayer, int StackPointer,
    byte TaskCounter);

internal ref partial struct X3TaskReturnClock
{
    private enum PostSource { Staging, Released, IdleLoad }

    // Task zero has already yielded. $812E cleared $09CE before the final
    // descriptor started. Even a waiting $40 loader cannot run again until
    // the newly posted visit has returned from the player.
    private X3TaskReturnClock(SnesNtscCpuClock phase, ReadOnlySpan<byte> state, PostSource source = PostSource.Staging)
    {
        clock = phase;
        memory = state;
        if (memory.Length != 8192)
            throw new ArgumentException("Expected X3 low WRAM.", nameof(state));
        if (Word(0x30) != 0x0102 || Word(0x34) != 0x138 || Word(0x36) != 0x13F ||
            (memory[0x139] & 0x34) != 0x34 || Word(0x13C) != 0x998E ||
            memory[0x90] != (source == PostSource.Staging ? 3 : 0) || Word(0x96) != 0x2BF ||
            memory[0xA0] != (source == PostSource.IdleLoad ? 0 : 0x60) ||
            memory[0xF5] != (source == PostSource.Staging ? 1 : 0) ||
            memory[0x9CE] != 0 || memory[0x9D0] != 0 || memory[0x9D1] is not (0 or 2) ||
            memory[0x9D5] != 0 || Word(0xC3) != 0xB1)
            throw new NotSupportedException("Expected the matching scheduler descriptor and a saved player task.");
    }

    /// <summary>
    /// From the interrupt accepted by X3StagingWorker.Advance through the
    /// next fetch at $9987. Require a suspension at a later BIT, ordinary
    /// camera queues and the same absolute clock used to run the worker.
    /// The final literal can retire without another BIT and is a separate path.
    /// </summary>
    public static X3StagingResume ResumeFromStaging(SnesNtscCpuClock clock, X3StagingSlice slice,
        ReadOnlySpan<byte> memory, X3PadSample admitted, bool? portReady = null)
    {
        ArgumentNullException.ThrowIfNull(clock);
        if (!clock.HasAbsoluteOrigin || clock.Scanline != 225 || (clock.MasterCycles & 1) != 0 ||
            slice.Interrupt is not { BlockedHandler: null } vector || vector.AcceptedAt != clock.MasterCycles ||
            vector.StackPointer is < 0x2BA or > 0x2BF ||
            vector.ResumePc is not (>= 0xB730 and <= 0xB816 or >= 0x8187 and <= 0x818E))
            throw new ArgumentException("Expected the worker's accepted interrupt.", nameof(slice));
        if (slice.ResumeToBit is not >= 0 || slice.ResumeToDispatch is not int dispatch || slice.ResumeToRetire.HasValue)
            throw new NotSupportedException("The worker does not suspend at a pending post.");

        var path = new X3TaskReturnClock(clock, memory);
        return path.WorkerPost(dispatch, admitted, portReady, path.Word(0x34) + 5);
    }

    private X3StagingResume WorkerPost(int dispatch, X3PadSample admitted, bool? portReady, int restoredStack)
    {
        var strips = X3CameraStripClock.FromOrdinaryScan(memory);
        // BIT through the successful $8106 branch belongs to the worker.
        // $8108 then increments the task counter, selects $30 and restores
        // the byte-width player stack. No empty scheduler poll intervenes.
        int resume = checked(dispatch + 46 + 16 + 160 + 292);
        var work = PlanTransfers(strips.Payloads, admitted, portReady, resume);
        work.Apply(clock);
        clock.AdvanceCpuWork(resume);
        return new(NormalHandler(work, admitted), resume, restoredStack,
            unchecked((byte)(memory[0x9CB] + 1)));
    }
}
