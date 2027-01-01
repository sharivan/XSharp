using System;
using System.Buffers.Binary;
using System.IO;

namespace XSharp.Engine.Parity;

internal readonly record struct X3StagingGrant(int CpuMasterCycles, long PostClearedAt,
    int EntryPc, int StackPointer, int Cursor, int Request);

internal ref partial struct X3TaskReturnClock
{
    /// <summary>
    /// Advance from the player's $998C with S=$013D to the final worker's
    /// first instruction. Only the ordinary loader may run in between.
    /// Reject an intervening VBlank without advancing the caller's clock.
    /// A successful grant supplies the boundary for X3StagingWorker.Advance.
    /// </summary>
    public static X3StagingGrant GrantStaging(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        ReadOnlySpan<byte> image)
    {
        ArgumentNullException.ThrowIfNull(clock);
        if (!clock.HasAbsoluteOrigin || clock.Scanline >= 225)
            throw new ArgumentException("Expected an absolute pre-VBlank player yield.", nameof(clock));
        var phase = SnesNtscCpuClock.FromNonInterlacedPowerOn(clock.MasterCycles);
        var path = new X3TaskReturnClock(phase, memory, 0, 0, Entry.Yield, 0x13D);
        var grant = path.Grant(image);
        clock.AdvanceCpuWork(grant.CpuMasterCycles);
        return grant;
    }

    private X3StagingGrant Grant(ReadOnlySpan<byte> image)
    {
        bool first = memory[0x40] == 1;
        bool waiting = !first && Word(0x17D) == 0xB238;
        if (Word(0x42) != 0xB1FC || Word(0x46) != 0x17F || Word(0x96) != 0x2BF ||
            !first && (Word(0x40) != 0x0102 || Word(0x44) != 0x174 ||
                (memory[0x175] & 0x3C) != 0x24 || Word(0x17A) != 0xB294 || memory[0x17C] != 8 ||
                Word(0x17D) is not (0xB238 or 0xB27D)))
            throw new NotSupportedException("Expected a fresh or suspended object loader.");
        if (waiting)
        {
            // Unlike $40, the final descriptor resumes without DEC $91.
            if (memory[0x90] != 2 || Word(0x92) != 0xB730 || Word(0x94) != 0x2B5 ||
                memory[0xF5] != 1 || (memory[0x2B6] & 0x3C) != 0x24 ||
                Word(0x2BB) is not (0xB764 or 0xB7DF))
                throw new NotSupportedException("Expected a staging worker suspended at BIT.");
        }
        else if (memory[0x90] != 0 || memory[0xF5] != 0)
            throw new NotSupportedException("A new staging record requires a free worker.");

        var (cursor, request) = StagingRequest(image, first, waiting);
        return Grant(cursor, request, first, waiting);
    }

    private X3StagingGrant Grant(int cursor, int request, bool first, bool waiting)
    {
        const int install = 210; // $813C..8148
        const int restore = 244; // $814B..8159, PLP selects two word pulls
        X3TaskReturn loader = Yield(freshLoader: first);
        if (loader.Interrupt.HasValue || loader.DescriptorOffset != 0x10)
            throw new NotSupportedException("The player did not yield directly to the loader.");

        // $B1FC selects a group. A restored loader instead returns through
        // $8159 and $B295, then branches at $B27E or tests $F5 at $B239.
        int work = first ? install + 614 : restore + 42 + 28 + 42 + (waiting ? 46 : 22);
        if (!waiting) work += 140 + 734; // $B22A reads a record, $B711 sets up $90.
        work += 46 + 22 + 16 + 22 + 28; // $B236..B292 saves the data bank.
        cpu += work;
        clock.AdvanceCpuWork(work);
        stack = 0x17B;
        X3TaskReturn acknowledgement = Yield(loader: true);
        if (!acknowledgement.PostCleared || acknowledgement.Interrupt.HasValue)
            throw new NotSupportedException("An interrupt or another task intervenes before the worker.");

        long cleared = clock.MasterCycles;
        int dispatch = 30 + 16 + (waiting ? 16 + 22 + restore : 22 + install);
        cpu += dispatch;
        clock.AdvanceCpuWork(dispatch);
        if (clock.Scanline >= 225)
            throw new NotSupportedException("The grant overlaps VBlank.");
        return new(cpu, cleared, waiting ? 0x8159 : 0xB730, waiting ? 0x2BA : 0x2BF, cursor, request);
    }

    private (int Cursor, int Request) StagingRequest(ReadOnlySpan<byte> image, bool first, bool waiting)
    {
        var (start, end) = StagingGroup(image);
        int cursor = first ? start : Word(0x178);
        if (cursor < start || cursor >= end || (cursor - start) % 6 != 0 ||
            !first && !waiting && cursor == start)
            throw new NotSupportedException("Wrong or exhausted object record.");
        int request = image[ObjectDirectory + cursor];
        if (waiting && request != memory[0x98])
            throw new NotSupportedException("The request differs from the suspended worker.");
        return (cursor, request);
    }

    private const int ObjectDirectory = 0x40623;

    // Both pointer layers are relative to $08:8623. A resumed X register
    // must refer to this group, including its terminator on release only.
    private (int Start, int End) StagingGroup(ReadOnlySpan<byte> image) =>
        StagingGroup(image, memory[0x1FAE], memory[0x1F18]);

    private static (int Start, int End) StagingGroup(ReadOnlySpan<byte> image, byte stageId, byte group)
    {
        if (image.Length < 0x48000)
            throw new InvalidDataException("Missing X3 object program directory.");
        var bank = image[ObjectDirectory..0x48000];
        static int Read(ReadOnlySpan<byte> data, int at) =>
            at <= data.Length - 2 ? BinaryPrimitives.ReadUInt16LittleEndian(data[at..]) :
                throw new InvalidDataException("Object pointer leaves bank $08.");

        int tables = Read(bank, 0);
        int stage = 2 * stageId;
        if (stage >= tables || tables > 512 || (tables & 1) != 0)
            throw new InvalidDataException("Unknown object stage.");
        int table = Read(bank, stage);
        int end = bank.Length;
        for (int at = 0; at < tables; at += 2)
        {
            int other = Read(bank, at);
            if (other < tables || (other & 1) != 0)
                throw new InvalidDataException("Invalid object group pointer.");
            if (other > table) end = System.Math.Min(end, other);
        }
        int lists = bank.Length, slot = tables;
        for (; slot < lists; slot += 2)
            lists = System.Math.Min(lists, Read(bank, slot));
        int selected = table + 2 * group;
        if (slot != lists || selected >= System.Math.Min(lists, end))
            throw new InvalidDataException("Unknown object group.");
        int start = Read(bank, selected);
        for (int at = start; at < bank.Length && at - start < 256 * 6; at += 6)
        {
            if (bank[at] == 0xFF)
                return (start, at);
            if (bank[at] >= X3StagingWorker.DirectoryCount || at > bank.Length - 6)
                throw new InvalidDataException("Invalid object record.");
        }
        throw new InvalidDataException("Unterminated object group.");
    }
}
