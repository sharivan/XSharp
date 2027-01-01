using System;
using System.Collections.Generic;

namespace XSharp.Engine.Parity;

internal sealed record X3CameraStagingGrant(X3EventWork Events, X3MeterWork Meters, IReadOnlyList<X3SpriteCall> Records,
    X3Cx4Command Command, long YieldAt, int CpuToYield, X3StagingGrant Grant);

internal sealed record X3CameraStagingTransfer(X3EventWork Events, X3MeterWork Meters, IReadOnlyList<X3SpriteCall> Records,
    X3Cx4Command Command, long YieldAt, long ClearedAt, X3StagingTransfer Transfer, X3TaskResume Task);

internal ref partial struct X3TaskReturnClock
{
    /// <summary>
    /// Advance from $9C54 after scrolling through command zero and the
    /// pending loader to the first worker instruction. The source image
    /// supplies both the CX4 components and the object directory.
    /// </summary>
    public static X3CameraStagingGrant GrantStagingFromCameraEvents(SnesNtscCpuClock clock,
        ReadOnlySpan<byte> memory, ReadOnlySpan<X3EventMarker> directory, X3Cx4Program program)
    {
        var path = StagingCamera(clock, memory, directory, program, out var state, out var work);
        long yieldAt = path.clock.MasterCycles;
        var grant = GrantStaging(path.clock, state, program.Image.Span);
        clock.AdvanceCpuWork(path.cpu + grant.CpuMasterCycles);
        return new(work.Events, work.Meters, work.Records, work.Command, yieldAt, path.cpu, grant);
    }

    /// <summary>
    /// From $9C54 through a visit to the loader with no worker in $90.
    /// Use the transferred byte lengths and palette flags when pricing
    /// the next post. Stop at the first player instruction after the post.
    /// </summary>
    public static X3CameraStagingTransfer TransferFromCameraEvents(SnesNtscCpuClock clock,
        ReadOnlySpan<byte> memory, ReadOnlySpan<X3EventMarker> directory, X3Cx4Program program,
        X3PadSample admitted, bool? portReady = null)
    {
        var path = StagingCamera(clock, memory, directory, program, out var state, out var work);
        long yieldAt = path.clock.MasterCycles;
        var transfer = path.TransferObject(program.Image.Span, state);
        var task = path.TransferPost(transfer, admitted, portReady, out long cleared);
        clock.AdvanceCpuWork(task.CpuMasterCycles + task.NormalHandler.CpuMasterCycles +
            task.NormalHandler.DmaMasterCycles + (task.NormalInterrupt.ReplacedIdle ? 2 : 0));
        return new(work.Events, work.Meters, work.Records, work.Command, yieldAt, cleared, transfer, task);
    }

    private X3TaskResume TransferPost(X3StagingTransfer transfer, X3PadSample admitted, bool? portReady,
        out long cleared)
    {
        var loader = Yield(freshLoader: false);
        if (loader.Interrupt.HasValue || loader.NextPc != 0x814B || loader.DescriptorOffset != 0x10)
            throw new NotSupportedException("The player did not resume the loader directly.");

        bool release = transfer.Boundary == X3StagingBoundary.Released;
        // $814B..8159 and two returns through $B295. $815A releases
        // the descriptor instead of stacking another pair of word indexes.
        int cost = 244 + 42 + 28 + 42 + transfer.CpuMasterCycles + (release ? 98 : 0);
        cpu += cost;
        if (clock.AdvanceCpuWork(cost).VBlankEdges != 0)
            throw new NotSupportedException("VBlank intervenes during the loader visit.");
        stack = transfer.Boundary switch
        {
            X3StagingBoundary.Released => 0x17F,
            X3StagingBoundary.NextResource => 0x17B,
            _ => 0x173
        };
        var acknowledgement = release ? Scan(0x20) : Yield(loader: true);
        if (!acknowledgement.PostCleared || acknowledgement.Interrupt.HasValue || clock.Scanline >= 225)
            throw new NotSupportedException("Another task or interrupt precedes the acknowledgement.");

        cleared = clock.MasterCycles;
        var strips = X3CameraStripClock.FromOrdinaryScan(memory);
        var transfers = PlanTransfers(strips.Payloads, admitted, portReady);
        return AfterAcknowledgement(acknowledgement, transfers, admitted, 0x13D);
    }

    private static X3TaskReturnClock StagingCamera(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        ReadOnlySpan<X3EventMarker> directory, X3Cx4Program program, out byte[] state,
        out (X3EventWork Events, X3MeterWork Meters, IReadOnlyList<X3SpriteCall> Records, X3Cx4Command Command) result)
    {
        ArgumentNullException.ThrowIfNull(clock);
        if (!clock.HasAbsoluteOrigin || clock.Scanline >= 225)
            throw new ArgumentException("Expected an absolute pre-VBlank event scan.", nameof(clock));

        state = memory.ToArray();
        var phase = SnesNtscCpuClock.FromNonInterlacedPowerOn(clock.MasterCycles);
        var path = new X3TaskReturnClock(phase, state, 0, 0, Entry.CameraEvents, 0x13B);
        var work = path.SubmitFromCameraEvents(state, directory, default, program);
        if (path.interrupt.HasValue || path.stack != 0x13D || phase.Scanline >= 225 ||
            work.Sprites.Command is not { } command)
            throw new NotSupportedException("Expected command zero to return before VBlank.");

        result = (work.Events, work.Meters, work.Sprites.Records, command);
        return path;
    }
}
