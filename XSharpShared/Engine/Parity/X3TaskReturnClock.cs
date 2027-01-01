using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Parity;

internal readonly record struct X3Pad(ushort Current, ushort Previous, ushort Pressed);

internal readonly record struct X3BlockedNmi(int CpuMasterCycles, int BusyReads, byte VideoCounter, X3Pad First, X3Pad Second);

internal readonly record struct X3TaskInterrupt(int ResumePc, int StackPointer, long AcceptedAt, bool ReplacedIdle,
    X3BlockedNmi? BlockedHandler);

internal readonly record struct X3TaskReturn(int CpuMasterCycles, int NextPc, int DescriptorOffset,
    X3TaskInterrupt? Interrupt, bool AwaitingSample)
{
    public bool PostCleared => NextPc == 0x8131;
}

/// <summary>
/// X3 USA task zero, native byte-width caller with D=0, DBR=$06 and IRQ masked.
/// The caller supplies the physical BSNES NTSC phase, independently of game state.
/// Advance through the acknowledgement or stop before an intervening task.
/// A blocked NMI includes vectoring, input and RTI. An NMI on the STZ itself
/// needs the normal transfer path, so stop before vectoring in that case.
/// The task cost excludes refresh, interrupt work and any replaced idle.
/// </summary>
internal ref partial struct X3TaskReturnClock
{
    private enum Entry { CameraEvents, Meters, SpriteLists, CommandPoll, Yield }
    private readonly SnesNtscCpuClock clock;
    private readonly ReadOnlySpan<byte> memory;
    private readonly ushort joy1, joy2;
    private readonly X3DialogueWindow.Scan? window;
    private int cpu, stack;
    private X3TaskInterrupt? interrupt;
    private bool waitForNextField;

    private X3TaskReturnClock(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory, ushort joy1, ushort joy2,
        Entry entry, int stackPointer, X3DialogueWindow.Scan? window = null)
    {
        ArgumentNullException.ThrowIfNull(clock);
        long origin = clock.MasterCycles - clock.HorizontalMasterCycles - clock.Scanline * 1364;
        // At H0..6 on line 225 the preceding instruction cannot have sampled
        // this edge yet. Later direct yields need prior bus-cycle evidence.
        // The command wrapper still has NMI disabled at its final poll.
        if (origin < 0 || (origin & 3) != 0 || (clock.MasterCycles & 1) != 0 || clock.Scanline > 225 ||
            entry != Entry.CommandPoll && clock.Scanline == 225 && clock.HorizontalMasterCycles > 6)
            throw new ArgumentException("Expected an absolute NTSC clock before an outstanding NMI.", nameof(clock));
        if (memory.Length != 8192)
            throw new ArgumentException("Expected X3 low WRAM.", nameof(memory));
        if (memory[0x30] != 3 || memory[0xA0] != 0 || BinaryPrimitives.ReadUInt16LittleEndian(memory[0x36..]) != 0x13F ||
            memory[0x9CE] != 0xFF || memory[0x9D0] != 0 || memory[0x9D1] is not (0 or 2) || memory[0x9D5] != 0 ||
            memory[0xC3] != 0xB1 || memory[0xC4] != (window == null ? 0 : 0xC0))
            throw new NotSupportedException("Expected running task zero with a pending ordinary display post and known HDMA state.");
        if (entry != Entry.Yield && (memory[0x9FF] == 0 || memory[0x1F36] != 0 ||
            memory[0x1F69] != 0 || memory[0x1F6A] != 0 || memory[0x1F6C] != 0 ||
            !memory[0x13C..0x13E].SequenceEqual<byte>([0x8B, 0x99]) ||
            entry != Entry.CameraEvents && !memory[0x13A..0x13C].SequenceEqual<byte>([0x5C, 0x9C])))
            throw new NotSupportedException("Expected the ordinary command-zero return without extra consumer, copy or reload work.");
        if (entry is Entry.SpriteLists or Entry.CommandPoll && ((memory[0x136] & 0x34) != 0x34 ||
            !memory[0x137..0x13A].SequenceEqual<byte>([0x5C, 0xDD, 0])))
            throw new NotSupportedException("Expected the sprite builder status save and long return.");
        if (entry == Entry.CommandPoll && (!memory[0x132..0x135].SequenceEqual<byte>([0xEF, 0x8D, 3]) ||
            (memory[0x135] & 0x34) != 0x24))
            throw new NotSupportedException("Expected the active command-zero call and saved widths.");
        this.clock = clock;
        this.window = window;
        this.memory = memory;
        this.joy1 = joy1;
        this.joy2 = joy2;
        // The byte-width yield pushes five bytes and the blocked NMI
        // needs another fifteen through the controller JSR in $0100..013F.
        if (stackPointer is < 0x113 or > 0x13F)
            throw new ArgumentOutOfRangeException(nameof(stackPointer));
        stack = stackPointer;
    }

    /// <summary>
    /// Start at $7E:26E5 with NMI disabled and the final CX4 poll known to succeed.
    /// Earlier device waits, including cache state and the busy interval, belong to the caller.
    /// </summary>
    public static X3TaskReturn FromFinalCommandPoll(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        ushort joy1 = 0, ushort joy2 = 0)
    {
        var path = new X3TaskReturnClock(clock, memory, joy1, joy2, Entry.CommandPoll, stackPointer: 0x131);
        path.CommandTail();
        return path.Yield();
    }

    /// <summary>
    /// Start at $00:998C with the caller's current S. The stack top at $36
    /// and the previous saved value at $34 cannot supply this register.
    /// </summary>
    public static X3TaskReturn FromYield(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory, int stackPointer,
        ushort joy1 = 0, ushort joy2 = 0) =>
        new X3TaskReturnClock(clock, memory, joy1, joy2, Entry.Yield, stackPointer).Yield();

    private void CommandTail(int readClocks = 0)
    {
        // LDA $007F5E, AND, untaken BNE, LDA $0000C3, STA $4200.
        // A pending VBlank is visible only after the final enable write.
        int poll = 40 + 16 + 16 + 40 + 30 - readClocks;
        cpu += poll;
        if (window == null)
            clock.AdvanceCpuWork(poll);
        else
        {
            window.Instruction(16);
            window.Instruction(16);
            window.Instruction(40);
            window.Instruction(30, last: 6);
        }
        Step(0x038DF0, 44, stackDelta: 3); // RTL
        Step(0x04DA7E, 62, stackDelta: -3); // JSL
        Step(0x04DA81, 32); // $1F69
        Step(0x04DA7D, 22, 6);
        Step(0x038DF4, 44, stackDelta: 3);
        Step(0x038DF5, 28, stackDelta: 1); // PLP
        Step(0x038DF8, 32); // $1F6A
        Step(0x038E0C, 22, 6);
        Step(0x038E0F, 32); // $1F6C
        Step(0x038E3C, 22, 6);
        Step(0x038E3E, 22, 6); // REP
        for (int pc = 0x038E40; pc <= 0x038E4C; pc += 2)
            Step(pc, 32); // Copy the reservation and retire the seven count bytes.
        Step(0x038E4E, 22, 6); // SEP
        Step(0x038E4F, 28, stackDelta: 1);
        Step(0x00DD5D, 44, stackDelta: 3);
        Step(0x009C5D, 42, 6, stackDelta: 2); // RTS
        Step(0x009C60, 32);
        Step(0x009C63, 32); // $09FF
        Step(0x009C7B, 22, 6);
        Step(0x009C7E, 32); // $1F36
        Step(0x009C99, 22, 6);
        Step(0x00998C, 42, 6, stackDelta: 2);
    }

    private X3TaskReturn Yield(bool loader = false, bool? freshLoader = null)
    {
        Step(0x8162, 46, stackDelta: -2);
        // The player saves byte indexes. The object loader at $B292
        // saves both words before switching the scheduler to byte width.
        int width = loader ? 2 : 1;
        Step(0x8163, 14 + 8 * width, stackDelta: -width); // PHX
        Step(0x8164, 14 + 8 * width, stackDelta: -width); // PHY
        Step(0x8165, 22, stackDelta: -1); // PHP
        Step(0x8167, 22, 6);
        Step(0x8169, 22, 6);
        Step(0x816C, 24); // LDA #$0102
        Step(0x8178, 22, 6);
        Step(0x817A, 24); // LDX $A0
        Step(0x817C, 38, mode: X3DialogueWindow.Addressing.DirectIndexed); // STA $30,X
        Step(0x817D, 14, 6, implied: true); // TSC
        Step(0x817F, 38, mode: X3DialogueWindow.Addressing.DirectIndexed); // STA $34,X
        Step(0x8181, 22, 6);
        Step(0x811B, 22, 6);

        return Scan(loader ? 0x20 : 0x10, freshLoader);
    }

    private X3TaskReturn Scan(int start, bool? freshLoader = null)
    {
        for (int offset = start; ; offset += 0x10)
        {
            Step(0x811C, 14, 6, implied: true); // TXA
            Step(0x811D, 14, 6, implied: true); // CLC
            Step(0x811F, 16); // ADC #$10
            Step(0x8120, 14, 6, implied: true); // TAX
            Step(0x8122, 16); // CPX #$60
            if (offset == 0x60)
            {
                Step(0x812E, 22, 6);
                Step(0x8131, 32, clearsPost: true); // STZ $09CE precedes the final status read.
                return Finish(0x8131, offset);
            }
            Step(0x8124, 16);
            Step(0x8126, 16);
            Step(0x810D, 22, 6);
            Step(0x810F, 30); // LDA $30,X
            Step(0x8111, 16);
            // A carried group owns $40. Its first dispatch installs the
            // loader. Every subsequent yield saved $0102 for the next post.
            bool carried = offset == 0x10 && freshLoader.HasValue;
            int status = carried ? freshLoader == true ? 1 : 2 : memory[0x30 + offset];
            if (status == 1)
            {
                Step(0x813C, 22, 6);
                return Finish(0x813C, offset);
            }
            Step(0x8113, 16);
            Step(0x8115, 16);
            if (status != 2)
            {
                Step(0x811B, 22, 6);
                continue;
            }
            Step(0x8117, 16);
            Step(0x8119, 44); // DEC $31,X. A zero byte wraps.
            if (carried || memory[0x31 + offset] == 1)
            {
                Step(0x814B, 22, 6);
                return Finish(0x814B, offset);
            }
            Step(0x811B, 16);
        }
    }

    private X3TaskReturn Finish(int pc, int offset) =>
        new(cpu, pc, offset, interrupt, !interrupt.HasValue && clock.Scanline >= 225);

    private void Step(int resumePc, int cycles, int last = 8, int stackDelta = 0,
        bool implied = false, bool clearsPost = false,
        X3DialogueWindow.Addressing mode = X3DialogueWindow.Addressing.Ordinary)
    {
        cpu += cycles;
        stack += stackDelta;
        if (window is { Finished: false })
        {
            // On this route the last window halt occurs before V225.
            window.Instruction(cycles, last, stackDelta, mode);
            return;
        }
        // BSNES exposes the edge at H6, sampled before the final bus
        // cycle or idle. A consumed edge must remain disarmed until wrap.
        clock.AdvanceCpuWork(cycles - last);
        if (clock.Scanline < 225)
            waitForNextField = false;
        bool take = !waitForNextField && !interrupt.HasValue && (clock.Scanline > 225 ||
            clock.Scanline == 225 && clock.HorizontalMasterCycles >= 6);
        clock.AdvanceCpuWork(take && implied ? 8 : last);
        if (!take) return;
        long accepted = clock.MasterCycles;
        interrupt = new(resumePc, stack, accepted, implied, clearsPost ? null : BlockedHandler());
    }

    private ushort Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(memory[address..]);

    private static X3Pad Poll(ushort previous, ushort raw)
    {
        ushort current = (raw & 15) == 0 ? raw : (ushort)0;
        return new(current, previous, (ushort)(current & ~previous));
    }

    private static int PortCycles(bool skipFirst, ushort first, ushort second) =>
        138 + (skipFirst ? 6 : (first & 15) == 0 ? 302 : 320) + ((second & 15) == 0 ? 302 : 320) + 42;

    private X3Pad FirstPad() => new(Word(0xA8), Word(0xAA), Word(0xAC));

    private X3BlockedNmi BlockedHandler()
    {
        long origin = clock.MasterCycles - clock.HorizontalMasterCycles - (clock.Scanline - 225) * 1364;
        // The automatic read starts at the first divider tick at or after H130.
        long ready = ((origin + 130 + 255) & ~255L) + 33 * 128;
        const int vector = 62 + 32; // Native entry then JML $7E2000
        const int entry = 536; // $2000..2024
        int display = memory[0x9D1] == 0 ? 616 : 530; // $22E0..233E, both skip all transfers.
        const int input = 212; // $2027..203A, publish $FF and poll even with $09CE set.
        const int sample = 26; // $25DC LDA $4212 through the read strobe.
        int cost = vector + entry + display + input + sample;
        clock.AdvanceCpuWork(cost);
        int retries = 0;
        while (clock.MasterCycles < ready)
        {
            clock.AdvanceCpuWork(66); // LDA, LSR, taken BCS
            retries++;
        }
        // $25E2..2621. BNE can preserve all three P1 words. P2 always runs.
        bool skipFirst = memory[0x1F63] != 0;
        int ports = PortCycles(skipFirst, joy1, joy2);
        int tail = 60 - sample + ports + 172 + 52; // Final probe, controller words, pulls, RTI.
        clock.AdvanceCpuWork(tail);
        var first = skipFirst ? FirstPad() : Poll(Word(0xA8), joy1);
        return new(cost + retries * 66 + tail, retries, unchecked((byte)(memory[0x9CF] + 1)), first, Poll(Word(0xAE), joy2));
    }
}
