using XSharp.Engine.Parity;
using static XSharp.Gameplay.X2.X2SpriteCommandBoundary;

namespace XSharp.Gameplay.X2;

public readonly record struct X2SpriteCommandResult(long Masked, long PageSelected, int PageReads,
    long CommandStarted, int CommandReads, long Restored, int NmiCount, long LastNmiEntry);

/// <summary>
/// Normal X2 USA $7E:2680 call on the delayed-sync BSNESv115+ path.
/// Assumes an idle, unlocked device, command zero, NTSC noninterlace,
/// pending $09CE and shadow $B1. Only $7F5E bit six gates the CPU.
/// </summary>
public static class X2SpriteCommandClock
{
    /// <summary>
    /// Start just after JSL and return at $D2AA. The $7F48 cache check uses
    /// the preceding program bank. The later $7F4F write starts page zero.
    /// The caller supplies the residency at each operation and owns the
    /// surrounding PrepareNormal and ReturnToSlotOneMasterCycles work.
    /// </summary>
    public static X2SpriteCommandResult Run(SnesNtscCpuClock clock, X2Cx4SpriteWork work,
        bool previousResident, bool commandResident)
    {
        if (work.DeviceCycles <= 0)
            throw new ArgumentException("Supply measured command-zero work.", nameof(work));
        var timing = new X2GraphicsInterruptTiming(clock);
        long mask = 0, page = 0, command = 0, restore = 0, ready = 0;
        int pageReads = 0, commandReads = 0;
        X2SpriteCommandBoundary state = Entry;
        byte? gate = null;

        void Interrupt()
        {
            timing.Enter();
            timing.Return(X2BlockedNmiWorkPlanner.Run(clock));
        }

        void Charge(int cycles, int last = 8, bool implied = false)
        {
            if (timing.Instruction(cycles, last, implied))
                Interrupt();
        }

        long Write(int cycles, bool? enable = null, int? deviceCycles = null)
        {
            bool take = timing.Instruction(cycles, last: enable.HasValue ? 6 : 8, writeEnable: enable);
            long stamp = clock.MasterCycles;
            if (deviceCycles is int ticks)
                ready = Completion(clock, ticks);
            if (take)
                Interrupt();
            return stamp;
        }

        while (state != Complete)
        {
            var step = X2SpriteCommandWorkPlanner.Advance(state, gate);
            long before = timing.Intrinsic;
            gate = null;
            switch (step.Next)
            {
                case IdleRead:
                case PageRead:
                case CommandRead:
                    if (state == Entry)
                    {
                        Charge(30, 6); // BRL
                        Charge(22); // PHA
                    }
                    else if (state == step.Next)
                    {
                        Charge(16);
                        Charge(22, 6); // AND and taken BNE
                    }
                    if (timing.ReadStatus(out long sample))
                        Interrupt();
                    if (step.Next == PageRead)
                        pageReads++;
                    if (step.Next == CommandRead)
                        commandReads++;
                    gate = sample < ready ? (byte) 0x40 : (byte) 0;
                    break;
                case InterruptsMasked:
                    Charge(16);
                    Charge(16);
                    Charge(40);
                    Charge(16);
                    mask = Write(38, enable: false);
                    break;
                case PageSelected:
                    Charge(28);
                    Charge(40);
                    Charge(16);
                    Charge(40);
                    Charge(14, 6, implied: true);
                    page = Write(40, deviceCycles: previousResident ? 0 : CacheFill);
                    break;
                case CommandStarted:
                    Charge(16);
                    Charge(16);
                    Charge(14, 6, implied: true);
                    command = Write(40, deviceCycles: work.DeviceCycles + (commandResident ? 0 : CacheFill));
                    break;
                case InterruptsRestored:
                    Charge(16);
                    Charge(16);
                    Charge(40);
                    restore = Write(30, enable: true);
                    break;
                case Complete:
                    Charge(44); // RTL, with a final bank pull
                    break;
                default:
                    throw new InvalidOperationException("Unexpected sprite command boundary.");
            }
            if (timing.Intrinsic - before != step.IntrinsicMasterCycles)
                throw new InvalidOperationException("Instruction work disagrees with the command boundary.");
            state = step.Next;
        }
        return new(mask, page, pageReads, command, commandReads, restore, timing.Count, timing.LastEntry);
    }

    private const int CacheFill = 256 * (1 + 4); // One wait per program word.

    private static long Completion(SnesNtscCpuClock clock, int deviceCycles)
    {
        // The core defers coprocessor synchronization to scanline boundaries.
        // An idle device first observes a host write on the next synchronization
        // and may consume the clocks accumulated since the preceding one.
        const long cpuHz = 21_477_272;
        const long deviceHz = 20_000_000;
        long origin = clock.MasterCycles - clock.HorizontalMasterCycles;
        int line = clock.Scanline;
        bool odd = clock.OddField;
        long elapsed = 0;
        while (true)
        {
            elapsed += odd && line == 240 ? 1360 : 1364;
            if (++line == 262)
            {
                odd = !odd;
                line = 0;
            }

            // The core debits a whole bus step before ticking the counters.
            // On this path an eight-clock step can extend at most six clocks
            // beyond the line. Bound both that uncertainty and divider phase.
            long maximum = ((elapsed + 6) * deviceHz + cpuHz - 1) / cpuHz;
            if (maximum <= deviceCycles)
                continue;
            long minimum = (elapsed - 6) * deviceHz / cpuHz;
            if (minimum <= deviceCycles)
                throw new NotSupportedException("Device retirement needs the exact coprocessor phase at this edge.");
            return origin + elapsed;
        }
    }
}
