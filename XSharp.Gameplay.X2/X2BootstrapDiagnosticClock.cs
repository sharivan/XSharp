using XSharp.Engine;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Ordinary X2 USA diagnostic with direct, stall-free readback of register,
/// triplet and RAM writes. Detailed labels and faulty devices are outside
/// this profile. The host must handle $13:F9FD and later work.
/// </summary>
public sealed class X2BootstrapDiagnosticClock
{
    // $CE5B..CE5F, $F800..F80E and $F84E..F86D. The nine status
    // stores include one byte beyond the eight checked at completion.
    private const int Dispatch = 24 + 62; // LDX dp and JSR (abs,X)
    private const int Initialize = 62 + 540 + 62 + 6 * 24 + Dispatch
        + 16 + 9 * (38 + 14 + 22) - 6 + 32 + 16 + 22 + 16 + 24 + 42;
    // $F811..F813 via $8180 and $816B, then empty slots and $812B.
    private const int Yield = 16 + 62 + 46 + 304 + 1236 + 134;
    // $8183 RTL and $F817..F819, then primary and secondary dispatch.
    private const int Resume = 44 + 24 + 22 + 2 * Dispatch;
    private const int Gate = 46 + 16 + 38 + (62 + 32 + 16 + 30 + 44) + 42; // $FAD7 or $FACE
    private const int Prefix = 16 + 46 + 24 + 24 + 22 + 42 + Gate; // $FA57, no label
    private const int Suffix = Gate + 2 * 38 + 16 + 24 // enable, advance $D1, JMP $FA6F
        + 24 + 14 + 32 + 16 + 24 + 22 + 42 + 42; // success, no queue, two RTS

    // $F8BF..F8DB. The ten register rows match the writes at $80BE.
    // Wide indexes add the idle cycle even before the table page crossing.
    private const int Registers = 22 + 22 + 24
        + 10 * (46 + 16 + 38 + 38 + 22 + 3 * 14 + 22) + 46 + 22 + 22;
    // $F8F1..F921. Sixteen triplets of sixteen byte patterns.
    private const int Triplet = 3 * 38 + 3 * 32 + 2 * 16 + 22 + 14 + 16 + 14 + 22;
    private const int Triplets = 16 + 16 * (16 + 16 + 16 * Triplet - 6 + 3 * 14 + 16 + 22) - 6;
    // $F937..F960. The last iteration of each loop saves six clocks.
    private const int Pattern = 32 + 38 + 38 + 32 + 22 + 32 + 14 + 16 + 14 + 22;
    private const int Ram = 22 + 24 + 0xC00 * (16 + 24 + 16 * Pattern - 6 + 14 + 22) - 6 + 22;

    private readonly SnesNtscCpuClock clock;
    private readonly X2BootstrapControl boot;
    private int remaining;

    /// <summary>Current $D1 and $D8. Initialization leaves both bytes clear.</summary>
    public byte SecondaryOffset { get; private set; }
    public byte Check { get; private set; }
    public int RemainingRamCycles => remaining;
    public byte? PendingCommand { get; private set; }
    internal bool Masked { get; private set; }

    internal X2BootstrapDiagnosticClock(SnesNtscCpuClock clock, X2BootstrapControl boot)
    {
        if (boot is not { Service: X2BootstrapService.Diagnostic, DisplaySignalPending: true })
            throw new InvalidOperationException("The ordinary diagnostic needs the admitted pass at $CE5B.");
        this.clock = clock;
        this.boot = boot;
        Charge(Initialize + Yield);
        boot.YieldDiagnostic();
    }

    internal void AdvanceField(Keys sample)
    {
        if (boot is not { SlotState: 2, Delay: 1, DisplaySignalPending: false })
            throw new InvalidOperationException("The diagnostic must own the suspended task.");
        int afterReturn = X2BootstrapListClock.WaitForDisplay(clock);
        X2OpeningWorkClock.NormalNmi(clock, [], []);
        boot.PostNmi(sample);
        if (!boot.TryRunPass() || boot.Service != X2BootstrapService.Diagnostic)
            throw new InvalidOperationException("Expected a diagnostic admission.");
        Charge(afterReturn + X2OpeningListWorker.AdmitResume + Resume + Prefix);
        switch (SecondaryOffset)
        {
            case 0:
                Check = 0;
                Charge(Registers);
                FinishCheck();
                break;
            case 2:
                Check = 1;
                Charge(Triplets);
                FinishCheck();
                break;
            case 4:
                Check = 2;
                remaining = Ram;
                AdvanceRam();
                break;
            case 6:
                Check = 6;
                Charge(3 * 16); // $F9F7..F9FB. Stop before JSL $7E2680.
                PendingCommand = 0x5C;
                break;
            default:
                throw new InvalidOperationException("Unsupported diagnostic offset.");
        }
    }

    internal void AdvanceRam()
    {
        if (boot is not { Service: X2BootstrapService.Diagnostic, DisplaySignalPending: true })
            throw new InvalidOperationException("The masked RAM check must retain its admission.");
        Masked = !X2OpeningWorkClock.RunUntilVBlank(clock, ref remaining);
        if (!Masked)
            FinishCheck();
    }

    private void FinishCheck()
    {
        Charge(Suffix + Yield);
        SecondaryOffset += 2;
        boot.YieldDiagnostic();
    }

    private void Charge(int cycles)
    {
        if (clock.AdvanceCpuWork(cycles).VBlankEdges != 0)
            throw new InvalidOperationException("Unexpected diagnostic crossing outside the RAM check.");
    }
}
