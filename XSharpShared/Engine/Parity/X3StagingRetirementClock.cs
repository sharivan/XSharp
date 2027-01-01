using System;

namespace XSharp.Engine.Parity;

internal readonly record struct X3StagingRetirement(X3TaskInterrupt NormalInterrupt, X3NormalNmi NormalHandler,
    int CpuMasterCycles, int EmptyPolls, int StackPointer, byte TaskCounter);

internal ref partial struct X3TaskReturnClock
{
    /// <summary>
    /// Resume an uninterrupted worker at $815A. The saved player, uploads
    /// and released descriptor come from the same task. The next post must
    /// arrive after $8128 has cleared $09CE for the second time.
    /// </summary>
    public static X3StagingRetirement ResumeAfterStaging(SnesNtscCpuClock clock, X3StagingSlice slice,
        ReadOnlySpan<byte> released, X3PadSample admitted, bool? portReady = null)
    {
        ArgumentNullException.ThrowIfNull(clock);
        if (!clock.HasAbsoluteOrigin || clock.Scanline >= 225 || (clock.MasterCycles & 1) != 0 ||
            slice.RetiredAt != clock.MasterCycles || slice.Interrupt.HasValue ||
            slice.ResumeToBit.HasValue || slice.ResumeToRetire.HasValue)
            throw new ArgumentException("Expected the worker's uninterrupted retirement.", nameof(slice));
        var path = new X3TaskReturnClock(clock, released, PostSource.Released);
        if (path.Word(0x92) != 0xB730)
            throw new NotSupportedException("Unexpected final worker entry.");
        return path.WorkerExit(admitted, portReady, path.Word(0x34) + 5);
    }

    private X3StagingRetirement WorkerExit(X3PadSample admitted, bool? portReady, int restoredStack)
    {
        var strips = X3CameraStripClock.FromOrdinaryScan(memory);
        var work = PlanTransfers(strips.Payloads, admitted, portReady);

        // $815A selects the current descriptor, clears it and advances
        // past $60. $8128 then clears the post and jumps to $80FB.
        const int release = 22 + 24 + 30 + 22;
        const int scan = 14 + 14 + 16 + 14 + 16 + 16 + 16 + 16;
        const int exit = release + scan + 32 + 24;
        var check = SnesNtscCpuClock.FromNonInterlacedPowerOn(clock.MasterCycles);
        if (check.AdvanceCpuWork(exit).VBlankEdges != 0)
            throw new NotSupportedException("The scheduler can still clear an intervening post.");

        clock.AdvanceCpuWork(exit);
        cpu = exit;
        stack = 0x2BF;
        var (empty, arrival) = WaitForPlayer(work);
        return new(arrival, NormalHandler(work, admitted), cpu, empty, restoredStack,
            unchecked((byte)(memory[0x9CB] + 1)));
    }
}
