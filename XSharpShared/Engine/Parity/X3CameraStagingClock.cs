using System;
using System.Collections.Generic;

namespace XSharp.Engine.Parity;

internal sealed record X3CameraStagingGrant(X3EventWork Events, X3MeterWork Meters, IReadOnlyList<X3SpriteCall> Records,
    X3Cx4Command Command, long YieldAt, int CpuToYield, X3StagingGrant Grant);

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
        ArgumentNullException.ThrowIfNull(clock);
        if (!clock.HasAbsoluteOrigin || clock.Scanline >= 225)
            throw new ArgumentException("Expected an absolute pre-VBlank event scan.", nameof(clock));

        byte[] state = memory.ToArray();
        var phase = SnesNtscCpuClock.FromNonInterlacedPowerOn(clock.MasterCycles);
        var path = new X3TaskReturnClock(phase, state, 0, 0, Entry.CameraEvents, 0x13B);
        var work = path.SubmitFromCameraEvents(state, directory, default, program);
        if (path.interrupt.HasValue || path.stack != 0x13D || phase.Scanline >= 225 ||
            work.Sprites.Command is not { } command)
            throw new NotSupportedException("Expected command zero to return before VBlank.");

        long yieldAt = phase.MasterCycles;
        var grant = GrantStaging(phase, state, program.Image.Span);
        clock.AdvanceCpuWork(path.cpu + grant.CpuMasterCycles);
        return new(work.Events, work.Meters, work.Sprites.Records, command, yieldAt, path.cpu, grant);
    }
}
