using XSharp.Engine;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Ordinary X2 USA diagnostic with direct, stall-free readback of register,
/// triplet and RAM writes. Detailed labels and faulty devices are outside
/// this profile. Command status reads and successful comparisons after
/// $13:F9FD require explicit host input.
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

    // $FA01..FA11 and $FA31..FA44, all comparisons equal.
    private const int CommandTable = 16 + 48 * (32 + 32 + 22 + 14 + 22) - 6;
    private const int CommandSignature = 2 * (32 + 16 + 16) + 32 + 16 + 22;
    // $F89B..F8B6 and $F88C. All eight result bytes are still clear.
    private const int Results = 24 + 22 + 16 + 24 + 16 + 8 * (32 + 22 + 14 + 22) - 6 + 2 * 42;
    // $8183 RTL, positive $D6 at $F817 and $F835..F847 through RTL.
    private const int Cleanup = 44 + 24 + 16 + 22 + 9 * 24 + 44;

    private readonly SnesNtscCpuClock clock;
    private readonly X2BootstrapControl boot;
    private int remaining;

    /// <summary>Current $D1 and $D8. Initialization leaves both bytes clear.</summary>
    public byte SecondaryOffset { get; private set; }
    public byte Check { get; private set; }
    /// <summary>$D6 stays positive for the mandatory final wait before cleanup.</summary>
    public byte Completion { get; private set; }
    public int RemainingRamCycles => remaining;
    internal bool PendingRegisters { get; private set; }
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

    // True on return to $CE63 with the current post and pass still live.
    internal bool AdvanceField(Keys sample)
    {
        if (boot is not { SlotState: 2, Delay: 1, DisplaySignalPending: false })
            throw new InvalidOperationException("The diagnostic must own the suspended task.");
        int afterReturn = X2BootstrapListClock.WaitForDisplay(clock);
        X2OpeningWorkClock.NormalNmi(clock, [], []);
        boot.PostNmi(sample);
        if (!boot.TryRunPass() || boot.Service != X2BootstrapService.Diagnostic)
            throw new InvalidOperationException("Expected a diagnostic admission.");
        int admission = afterReturn + X2OpeningListWorker.AdmitResume;
        if (Completion != 0)
        {
            Charge(admission + Cleanup);
            SecondaryOffset = Check = Completion = 0;
            return true;
        }
        if (SecondaryOffset == 12)
        {
            Charge(admission + Resume + Results + Yield);
            Completion = 1;
            boot.YieldDiagnostic();
            return false;
        }
        Charge(admission + Resume + Prefix);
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
            case 8:
                Check = (byte) (SecondaryOffset == 6 ? 6 : 7);
                Charge(3 * 16); // $F9F7 or $FA27 through LDX, before JSL $7E2680.
                PendingCommand = (byte) (Check == 6 ? 0x5C : 0x89);
                break;
            case 10:
                Check = 0;
                PendingRegisters = true; // $F8BF, after both commands.
                break;
            default:
                throw new InvalidOperationException("Unsupported diagnostic offset.");
        }
        return false;
    }

    internal bool TryAdvanceCheck(byte? command, ReadOnlySpan<byte> statusReads, bool? matched)
    {
        if (command != PendingCommand || matched != true || (!command.HasValue && !PendingRegisters))
            return false;

        int work = Registers;
        if (command.HasValue)
        {
            // $7E:2680 uses the same instructions for different X and Y.
            // The diagnostic has already masked NMI. Its shadow remains
            // masked on return from the inner $4200 restore.
            work = 62 + (Check == 6 ? CommandTable : CommandSignature);
            var boundary = X2SpriteCommandBoundary.Entry;
            while (boundary != X2SpriteCommandBoundary.Complete)
            {
                byte? value = null;
                if (boundary is X2SpriteCommandBoundary.IdleRead or X2SpriteCommandBoundary.PageRead
                    or X2SpriteCommandBoundary.CommandRead)
                {
                    if (statusReads.IsEmpty)
                        return false;
                    value = statusReads[0];
                    statusReads = statusReads[1..];
                }
                var step = X2SpriteCommandWorkPlanner.Advance(boundary, value);
                boundary = step.Next;
                work += step.IntrinsicMasterCycles;
                if (work >= clock.LinesPerField * 1364)
                    return false;
            }
        }
        if (!statusReads.IsEmpty)
            return false;

        // Validate the whole interval through entry to the display poll.
        // A late reply needs its own interrupt path. Leave the host at the
        // original instruction with the same post and clock in that case.
        var preview = new SnesNtscCpuClock(clock.MasterCycles, clock.HorizontalMasterCycles,
            clock.Scanline, clock.OddField);
        if (preview.AdvanceCpuWork(work + Suffix + Yield + X2BootstrapListClock.DisplayPollSetup).VBlankEdges != 0)
            return false;

        Charge(work);
        PendingCommand = null;
        PendingRegisters = false;
        FinishCheck();
        return true;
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
