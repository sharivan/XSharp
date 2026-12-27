using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Gameplay.X2;

namespace XSharp.Tests;

/// <summary>Independent effects at the first dispatch, before the decoder starts.</summary>
internal readonly record struct X2PowerOnFirstRequest(long MasterCycles, byte Selector, byte Resource,
    byte SlotState, byte Delay, byte PassCount, byte NmiCount, X2OpeningPad Pad);

/// <summary>
/// A transport observation, including the pre-input origin. The clock
/// reaches the first slot-six request. Later rows are transport only.
/// </summary>
internal readonly record struct X2PowerOnInputDiagnostic(int Frame, Keys? Input, DemoMode Mode,
    X2BootstrapStop Stop, long? ResetMasterCycles, X2PowerOnFirstRequest? FirstRequest = null)
{
    /// <summary>
    /// Read every BK2 row independently of reference data. The session indexes
    /// physical fields, including both reset edges where no pad is polled.
    /// </summary>
    public static IEnumerable<X2PowerOnInputDiagnostic> Read(DemoMovie movie)
    {
        if (movie is not { Source: DemoSource.BizHawk, Start: DemoStart.PowerOn, FrameCount: > 0,
            Core: "BSNESv115+" } || !string.Equals(movie.Headers.GetValueOrDefault("SHA1"),
                "637079014421563283CDED6AEAA0604597B2E33C", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Expected a nonempty X2 USA BSNESv115+ power-on recording.");

        var session = new DemoSession();
        session.BeginPlayback(movie, inputsOnly: true);
        var boot = new X2BootstrapEntry();
        yield return new(session.Position, null, session.Mode, boot.Stop, boot.Clock.MasterCycles);
        while (session.TryResolveInput(Keys.NONE, out var input))
        {
            long? reset = null;
            X2PowerOnFirstRequest? request = null;
            if (boot.Stop == X2BootstrapStop.ResetDisplay)
            {
                boot.AdvanceReset();
                reset = boot.Clock.MasterCycles;
            }
            else if (boot.Stop == X2BootstrapStop.StartupLists)
            {
                boot.BeginLists(input);
                var control = boot.Control!;
                request = new(boot.Clock.MasterCycles, boot.PendingList!.Value, control.GraphicsResource!.Value,
                    control.SlotState, control.Delay, control.PassCount, control.NmiCount, control.Pad);
            }
            else if (boot.Stop != X2BootstrapStop.ListRequest)
                throw new InvalidOperationException("Unexpected X2 startup boundary.");

            yield return new(session.Position, input, session.Mode, boot.Stop, reset, request);
        }
        if (session.Mode != DemoMode.Completed || session.Position != movie.FrameCount)
            throw new InvalidOperationException("The BK2 session stopped before its final input.");
    }

    /// <summary>
    /// Compare the port-one reader separately on the observed NMI schedule.
    /// The caller checks that there is no IRQ polling or scripted override.
    /// This projection neither resumes the bootstrap nor clocks gameplay.
    /// </summary>
    public X2OpeningPad ObservePad(X2OpeningPad prior, byte previousNmi, byte currentNmi)
    {
        if (Input is not { } keys || ResetMasterCycles.HasValue || FirstRequest.HasValue)
            throw new InvalidOperationException("Observed polling begins after the independent first request.");

        return ((currentNmi - previousNmi) & 255) switch
        {
            0 => prior,
            1 => prior.Poll(keys),
            _ => throw new InvalidDataException($"Discontinuous X2 NMI count at observation {Frame}.")
        };
    }
}
