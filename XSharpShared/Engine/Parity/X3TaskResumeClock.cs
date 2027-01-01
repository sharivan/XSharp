using System;
using System.Collections.Generic;

namespace XSharp.Engine.Parity;

internal readonly record struct X3PadSample(ushort First, ushort Second = 0);

internal readonly record struct X3NormalNmi(int CpuMasterCycles, int DmaMasterCycles, int DmaTransfers,
    int PayloadBytes, byte VideoCounter, X3Pad First, X3Pad Second);

internal readonly record struct X3TaskResume(X3TaskReturn Acknowledgement, X3TaskInterrupt NormalInterrupt,
    X3NormalNmi NormalHandler, int CpuMasterCycles, int EmptyPolls, int StackPointer, byte TaskCounter)
{
    public X3BlockedNmi? DiscardedPost => Acknowledgement.Interrupt?.BlockedHandler;
}

/// <summary>
/// Extend the bounded return to the next fetch of $00:9987. The intervening
/// descriptors must not run another task. The caller supplies JOY words for
/// the admitted post and separately for any earlier discarded post. Tile
/// payload lengths come from the high WRAM queue, never from the cursor alone.
/// No state is imported into playback. The supplied clock advances in place.
/// </summary>
internal ref partial struct X3TaskReturnClock
{
    public static X3TaskResume ResumeFromFinalCommandPoll(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        ReadOnlySpan<byte> tilePayloads, X3PadSample admitted, X3PadSample discarded = default, bool? portReady = null)
    {
        var path = new X3TaskReturnClock(clock, memory, discarded.First, discarded.Second, Entry.CommandPoll, stackPointer: 0x131);
        var transfers = path.PlanNormal(tilePayloads, admitted, portReady);
        path.CommandTail();
        return path.Resume(transfers, admitted);
    }

    public static X3TaskResume ResumeFromYield(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory, int stackPointer,
        ReadOnlySpan<byte> tilePayloads, X3PadSample admitted, X3PadSample discarded = default, bool? portReady = null)
    {
        var path = new X3TaskReturnClock(clock, memory, discarded.First, discarded.Second, Entry.Yield, stackPointer);
        // Five bytes saved at yield and up to 22 more through $244E's PHA.
        if (stackPointer < 0x11A)
            throw new ArgumentOutOfRangeException(nameof(stackPointer));
        return path.Resume(path.PlanNormal(tilePayloads, admitted, portReady), admitted);
    }

    private X3TaskResume Resume(NormalWork work, X3PadSample admitted)
    {
        X3TaskReturn acknowledgement = Yield();
        return AfterAcknowledgement(acknowledgement, work, admitted, stack + 5);
    }

    private X3TaskResume AfterAcknowledgement(X3TaskReturn acknowledgement, NormalWork work,
        X3PadSample admitted, int restoredStack)
    {
        X3BlockedNmi? discarded = acknowledgement.Interrupt?.BlockedHandler;
        if (discarded.HasValue)
        {
            // $812E has erased the post. Wait for the following field's
            // event even if RTI left us well inside this one's VBlank.
            waitForNextField = true;
            interrupt = null;
        }
        else if (interrupt.HasValue)
            work.Apply(clock); // Taken on $812E. $09CE was already clear.

        WaitStep(work, 0x8133, 30); // LDA $30,X at the final descriptor
        WaitStep(work, 0x8135, 16);
        WaitStep(work, 0x8137, 16);
        WaitStep(work, 0x8139, 16);
        WaitStep(work, 0x80FB, 24);
        var (empty, arrival) = WaitForPlayer(work);
        var normal = NormalHandler(work, admitted, discarded);
        return new(acknowledgement, arrival, normal, cpu, empty, restoredStack, unchecked((byte)(memory[0x9CB] + 1)));
    }

    // $80FB is common to the ordinary empty descriptor and the exit of
    // the last live worker. The active task stack changes only at TXS.
    private const int ResumePostedPlayer = 16 + 46 + 16 + 160 + 292;

    private (int Empty, X3TaskInterrupt Arrival) WaitForPlayer(NormalWork work)
    {
        WaitStep(work, 0x80FD, 22, 6); // REP
        WaitStep(work, 0x8100, 24);
        stack = 0x2FF;
        WaitStep(work, 0x8101, 14, 6, implied: true); // TXS
        WaitStep(work, 0x8103, 22, 6); // SEP
        int empty = 0;
        while (true)
        {
            bool posted = interrupt.HasValue;
            WaitStep(work, 0x8106, 32);
            // When NMI interrupts the load, RTI restores the old zero and
            // BEQ loops once more even though the handler has posted $FF.
            if (posted)
                break;
            empty++;
            WaitStep(work, 0x8103, 22, 6);
        }

        // $8106 untaken, INC $09CB, select $30. Its $0102 from the yield
        // resumes at $814B. The stacked RTS returns to BRA $9987.
        cpu += ResumePostedPlayer;
        clock.AdvanceCpuWork(ResumePostedPlayer);
        return (empty, interrupt.Value);
    }

    private X3NormalNmi NormalHandler(NormalWork work, X3PadSample admitted, X3BlockedNmi? discarded = null)
    {
        X3Pad priorFirst = discarded?.First ?? FirstPad();
        X3Pad first = memory[0x1F63] != 0 ? priorFirst : Poll(priorFirst.Current, admitted.First);
        X3Pad second = Poll(discarded?.Second.Current ?? Word(0xAE), admitted.Second);
        byte video = unchecked((byte)((discarded?.VideoCounter ?? memory[0x9CF]) + 1));
        return new(work.CpuCycles, work.DmaCycles, work.Transfers, work.Bytes, video, first, second);
    }

    private void WaitStep(NormalWork work, int pc, int cycles, int last = 8, bool implied = false)
    {
        bool pending = !interrupt.HasValue;
        Step(pc, cycles, last, implied: implied, clearsPost: true);
        if (pending && interrupt.HasValue)
            work.Apply(clock);
    }

    // Keep the transfer list separate from the game-visible queue. Intrinsic
    // instruction stretches include the next opcode fetch after STA $420B.
    // Alignment and refresh depend on the live clock at that precise point.
    private sealed class NormalWork
    {
        private readonly List<(int Cpu, ushort Bytes, int HaltedCycle)> uploads = [];

        internal int CpuCycles { get; private set; }
        internal int DmaCycles { get; private set; }
        internal int Transfers => uploads.Count;
        internal int Bytes { get; private set; }

        internal void Cpu(int cycles) => CpuCycles += cycles;

        internal void Upload(ushort bytes, int haltedCycle = 8)
        {
            if (bytes == 0)
                throw new NotSupportedException("A zero DMA length requests a 64 KiB transfer.");
            uploads.Add((CpuCycles, bytes, haltedCycle));
            Bytes += bytes;
        }

        internal void ValidateDuration(int extra)
        {
            // Even a late masked return vectors before line 227. Reserve
            // refresh for a whole field and the full $8131..9987 exit.
            // Each transfer has at most 8 sync + 16 startup + 8 resume.
            const int available = (262 - 2) * 1364 - 4 - 262 * 40 - (184 + 562);
            if (CpuCycles + 8 * Bytes + 32 * Transfers + (long)extra > available)
                throw new NotSupportedException("Cannot exclude another VBlank during transfer work.");
        }

        internal void Apply(SnesNtscCpuClock clock)
        {
            int previous = 0;
            foreach (var (cpu, bytes, haltedCycle) in uploads)
            {
                clock.AdvanceCpuWork(cpu - previous);
                previous = cpu;
                var dma = SnesDmaTiming.GetWork((int)(clock.MasterCycles & 7), haltedCycle, [bytes]);
                DmaCycles += dma.TotalMasterCycles;
                clock.AdvanceCpuWork(dma.TotalMasterCycles);
            }
            clock.AdvanceCpuWork(CpuCycles - previous);
        }
    }

    private NormalWork PlanNormal(ReadOnlySpan<byte> tilePayloads, X3PadSample admitted, bool? portReady,
        X3DialogueWindow? prepared = null)
    {
        for (int i = 0x40; i < 0x90; i += 16)
            if (memory[i] == 1 || memory[i] == 2 && memory[i + 1] == 1)
                throw new NotSupportedException("An intervening descriptor can run before the acknowledgement.");
        if (memory[0x90] != 0)
            throw new NotSupportedException("The final descriptor starts or resumes after the acknowledgement.");
        return PlanTransfers(tilePayloads, admitted, portReady, prepared: prepared);
    }

    private NormalWork PlanTransfers(ReadOnlySpan<byte> tilePayloads, X3PadSample admitted, bool? portReady,
        int extra = 0, X3DialogueWindow? prepared = null)
    {
        for (int i = prepared == null ? 0 : 2; i < 7; i++)
            if (memory[0x8D1 + 7 * i] != 0)
                throw new NotSupportedException("The display setup would enable HDMA.");
        if (memory[0xA3] > 0x3F || (memory[0xA4] & 7) != 0)
            throw new NotSupportedException("Unsupported fill mask or general queue cursor.");

        var work = new NormalWork();
        // Native entry and JML. $2000..2076 transfers OAM on every ordinary
        // path. The alternative source uses the whole $1F6A word.
        work.Cpu(62 + 32 + 1436 - (memory[0x9D1] == 2 ? 86 : 0) + (Word(0x1F6A) != 0 ? 34 : 0));
        work.Upload(0x220);
        if (memory[0xA1] != 0)
        {
            work.Cpu(312);
            work.Upload(512);
            work.Cpu(86); // Clears both palette requests.
        }
        else if (memory[0xA2] != 0)
        {
            work.Cpu(374);
            work.Upload(96);
            work.Cpu(16);
        }
        else
            work.Cpu(114);
        work.Cpu(3468 + (memory[0x1F75] != 0 ? 256 : 0)); // $20BB..219D

        if (prepared != null) work.Cpu(X3DialogueWindow.Setup);

        int fills = memory[0xA3];
        if (fills == 0)
            work.Cpu(64);
        else
        {
            work.Cpu(304 + 8);
            for (int bit = 0; bit < 6; bit++)
            {
                if ((fills & (1 << bit)) == 0)
                    work.Cpu(60);
                else
                {
                    work.Cpu(bit < 3 ? 196 : 220);
                    work.Upload((ushort)(bit < 3 ? 0x1000 : bit == 3 ? 0x400 : 0x300));
                }
            }
            work.Cpu(22 - 8);
        }

        work.Cpu(memory[0x1F66] == 0 ? 142 : 136); // $25D9 BEQ has zero displacement.
        if (memory[0xA4] == 0)
            work.Cpu(46);
        else
        {
            for (int i = 0; i < memory[0xA4]; i += 8)
            {
                work.Cpu(i == 0 ? 598 : 548);
                work.Upload(Word(0x503 + i), 6); // TXA internal cycle
            }
            work.Cpu(148);
        }

        if (memory[0xA5] == 0)
            work.Cpu(46);
        else
        {
            for (int i = 0; i < memory[0xA5]; )
            {
                byte bytes = memory[0x603 + i];
                if (i + 4 + bytes > memory[0xA5])
                    throw new NotSupportedException("An inline upload crosses the end of its queue.");
                work.Cpu(i == 0 ? 656 : 608);
                work.Upload(bytes, 6); // TXA at $22BF
                work.Cpu(6); // $22C0 reads $05FF,X after four INX. Every row crosses the page.
                i += 4 + bytes;
            }
            work.Cpu(132);
        }

        work.Cpu(24); // JMP $244E
        int cursor = 0;
        foreach (byte bytes in tilePayloads)
        {
            work.Cpu(cursor == 0 ? 846 : 812);
            work.Upload(bytes);
            cursor += 4 + bytes;
            if (cursor >= 0x800)
                throw new NotSupportedException("The high WRAM upload queue reaches the guard at $24A3.");
        }
        if (cursor != Word(0xA6))
            throw new ArgumentException("Tile payloads do not match the high WRAM queue cursor.", nameof(tilePayloads));
        work.Cpu(cursor == 0 ? 236 : 352);
        if (memory[0x1F67] == 0)
            work.Cpu(96);
        else
        {
            work.Cpu(536);
            work.Upload(0x900);
            work.Cpu(56);
        }

        // $2314..2027, second gate, and the $2409 command queue. Use only
        // the queue's timing branch. A pending handshake needs port evidence.
        if (prepared != null) work.Cpu(X3DialogueWindow.Copy);
        work.Cpu(302 + 126 + 276);
        byte read = memory[0x9D4];
        if (read != memory[0x9D3])
        {
            if (!portReady.HasValue || ((read | memory[0x9D3]) & ~0x1E) != 0)
                throw new NotSupportedException("Expected aligned queue positions and a known port acknowledgement.");
            byte command = memory[0x9A2 + read];
            work.Cpu(!portReady.Value ? 86 : command < 0xF0 ? 386 : command < 0xFE ? 478 : 510);
        }

        // Even the mandatory OAM transfer finishes after the JOY read.
        work.Cpu(60 + PortCycles(memory[0x1F63] != 0, admitted.First, admitted.Second) + 172 + 52);
        work.ValidateDuration(extra);
        return work;
    }
}
