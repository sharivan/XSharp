using System;
using System.Buffers.Binary;
using XSharp.Engine.Content;
using XSharp.Engine.Parity;

namespace XSharp.Engine.Demos;

internal readonly record struct X3SchedulerWait(int Clocks, ushort A, ushort X, ushort Y);

/// <summary>BizHawk 2.11 BSNESv115+ NTSC CX4, US X2 and X3. Only the
/// timing, scheduler wait and pending port handshake are decoded here. All are optional
/// for input playback. The receiver memory and transferred data stay opaque.</summary>
internal static class BsnesCx4Waterbox
{
    private const int PageSize = 4096;
    private const int PageCount = 0xC568;
    private const int Status = 0x10C;
    private const int Dirty = Status + PageCount;
    private const int Data = Dirty + PageCount;
    private const int Footer = 149;
    private const int Invisible = 0x210;
    private const int CounterPage = 0x5CE;
    private const int CounterInPage = 0x498;
    private static readonly byte[] Core = Convert.FromHexString(
        "36CD8A051EE1E5160A43EB1340D3AD41B26D029E264C85FC91DF92A8D5A54863");
    private static readonly byte[] X2Block = Convert.FromHexString(
        "BE48BFEF3DBB29E4CE0DA7B64FFBBB5C39E8B8CA21134BC01626B96E15BFC7C6");
    private static readonly byte[] X3Block = Convert.FromHexString(
        "C53BAD6B95D9A25603AD187A82D2877C33A3F65E5DE3F20819E4FFB43143F968");

    internal static long? MasterCycles(ReadOnlySpan<byte> state, OriginalGame game)
    {
        int bytes = state.Length - Data - Footer;
        if (game is not (OriginalGame.X2 or OriginalGame.X3) || bytes < PageSize || bytes % PageSize != 0 ||
            !state.StartsWith("ActivatedWaterboxHost_v1"u8) ||
            !state[0x9F..].StartsWith("ElfLoader"u8) || !state[0xA8..].StartsWith(Core) ||
            !state[0xC8..].StartsWith("ActivatedMemoryBlock"u8) ||
            !state[0xDC..].StartsWith(game == OriginalGame.X2 ? X2Block : X3Block) ||
            BinaryPrimitives.ReadInt64LittleEndian(state[0xFC..]) != 0x36F00000000 ||
            BinaryPrimitives.ReadInt64LittleEndian(state[0x104..]) != PageCount * PageSize ||
            !state[^Footer..].StartsWith("GuestThreadSet"u8) || !state[^71..].StartsWith("GuestThreadSet"u8))
            return null;

        var page = Page(state, CounterPage);
        if (page.IsEmpty) return null;
        var counter = page[CounterInPage..];
        long master = BinaryPrimitives.ReadInt64LittleEndian(counter);
        if (master < 0 || (master & 0xFFFFFFFFL) != BinaryPrimitives.ReadUInt32LittleEndian(counter[12..]))
            return null;
        // The independent timing record immediately before WRAM was
        // validated by BizHawkStart. Do not reinterpret another scanline.
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(master);
        return clock.Scanline == 225 && clock.HorizontalMasterCycles == 0 ? master : null;
    }

    private static ReadOnlySpan<byte> Page(ReadOnlySpan<byte> state, int index)
    {
        if (state.Length < Data + Footer || state[Status + index] != 2 || state[Dirty + index] != 1)
            return default;
        // The same page has different file offsets as earlier pages get
        // dirtied. Waterbox omits the ELF .invis page from this sequence.
        int preceding = 0;
        for (int page = 0; page < index; ++page)
        {
            byte dirty = state[Dirty + page];
            if (dirty > 1) return default;
            if (page != Invisible) preceding += dirty;
        }
        if (preceding >= (state.Length - Data - Footer) / PageSize) return default;
        return state.Slice(Data + preceding * PageSize, PageSize);
    }

    /// <summary>Remaining clocks for X3's taken $00:8106 BEQ. The CPU
    /// exposes PC after the opcode fetch and MAR on that fetch. Verify
    /// which half of the bus access is suspended before using either.</summary>
    internal static X3SchedulerWait? PendingX3Branch(ReadOnlySpan<byte> state, long master)
    {
        var cpu = Page(state, 0x5AE);
        var receiver = Page(state, 0x22D);
        if (master < 0 || cpu.IsEmpty || receiver.IsEmpty ||
            !cpu[0x3F8..].StartsWith<byte>([7, 0x81, 0]) ||
            !cpu[0x418..].StartsWith<byte>([6, 0x81, 0]) ||
            BinaryPrimitives.ReadUInt16LittleEndian(cpu[0x404..]) != 0x2FF ||
            BinaryPrimitives.ReadUInt16LittleEndian(cpu[0x406..]) != 0 ||
            !cpu[0x408..].StartsWith<byte>([6, 0, 1, 1, 0, 1, 1, 0, 0, 0]) ||
            BinaryPrimitives.ReadInt64LittleEndian(cpu[0x438..]) != X2PortState.CpuRate ||
            BinaryPrimitives.ReadInt64LittleEndian(receiver[0x100..]) != X2PortState.ReceiverRate ||
            !TrailingRead(state))
            return null;

        long secondary = BinaryPrimitives.ReadInt64LittleEndian(receiver[0x108..]);
        // The S-CPU settles groups of two clocks with the secondary
        // thread at the end of each step. The trailing half is four long.
        for (int debt = 2; debt <= 4; debt += 2)
            if (((master % X2PortState.CpuRate - debt) * X2PortState.ReceiverRate +
                secondary % X2PortState.CpuRate) % X2PortState.CpuRate == 0)
                return new(22 - 4 - debt, BinaryPrimitives.ReadUInt16LittleEndian(cpu[0x3FC..]),
                    BinaryPrimitives.ReadUInt16LittleEndian(cpu[0x3FE..]),
                    BinaryPrimitives.ReadUInt16LittleEndian(cpu[0x400..]));
        return null;
    }

    private static bool TrailingRead(ReadOnlySpan<byte> state)
    {
        // In this Waterbox build the live thread stacks are the final
        // four written pages before GuestThreadSet. Reject other layouts.
        ReadOnlySpan<int> expected = [0xA674, 0xA680, 0xA68C, 0xA698];
        int active = 0;
        for (int index = 0xA468; index < PageCount; index++)
        {
            if (state[Dirty + index] == 0) continue;
            if (state[Dirty + index] != 1) return false;
            if (active == expected.Length || expected[active] != index || state[Status + index] != 5)
                return false;
            active++;
        }
        int start = state.Length - Footer - active * PageSize;
        if (active != expected.Length || start < Data || (start - Data) % PageSize != 0) return false;
        var thread = state.Slice(start, PageSize);
        const long address = 0x36F00000000;
        return BinaryPrimitives.ReadInt64LittleEndian(thread[0xEC8..]) == address + 0x10EBB8 &&
            BinaryPrimitives.ReadInt64LittleEndian(thread[0xF28..]) == address + 0x11EB17;
    }

    // The loop after an active block can use a short timer path only
    // when the two receiver returns, direction and gate bits agree.
    // No receiver memory or request payload leaves the reader.
    internal static int? FirstReceiverPulse(ReadOnlySpan<byte> state)
    {
        var page = Page(state, 0x22D);
        var memory = Page(state, 0x5CE);
        var shadow = Page(state, 0x5BE);
        if (page.IsEmpty || memory.IsEmpty || shadow.IsEmpty) return null;
        var receiver = page[0xE0..];
        var ram = memory[0x628..];
        int stack = receiver[13];
        if (stack > 250 || !ram[(257 + stack)..].StartsWith<byte>([0x7B, 4, 0xF9, 0xFC, 2]) ||
            ram[0xC3] != 0 || receiver[0x85] != 0xBB || receiver[0x86] != 1 || shadow[0x46A] != 1 ||
            !receiver[0x7C..].StartsWith<byte>([0, 1, 0, 1])) return null;
        var timer = receiver[0x8C..];
        if (timer[0] >= 128 || timer[1] > 1 || timer[4] != timer[1] || timer[5] != 1 ||
            timer[6] != 64 || timer[2] >= timer[6]) return null;
        return (timer[6] - timer[2]) * 256 - timer[1] * 128 - timer[0];
    }

    internal static X2PortState? PendingPort(ReadOnlySpan<byte> state, long master)
    {
        // BSNES can stop part way through a group of two-clock CPU
        // increments. The receiver is debited only at the end of that group.
        var cpu = Page(state, 0x5AE);
        var receiver = Page(state, 0x22D);
        if (cpu.IsEmpty || receiver.IsEmpty ||
            !cpu[0x3F8..].StartsWith<byte>([0xFA, 0x83, 0]) ||
            !cpu[0x418..].StartsWith<byte>([0xF9, 0x83, 0]) ||
            BinaryPrimitives.ReadUInt16LittleEndian(cpu[0x404..]) != 0x135 ||
            BinaryPrimitives.ReadUInt16LittleEndian(receiver[0xE8..]) != 0x0720 ||
            receiver.Slice(0x160, 3).ContainsAnyExcept((byte)0) ||
            BinaryPrimitives.ReadInt64LittleEndian(cpu[0x438..]) != X2PortState.CpuRate ||
            BinaryPrimitives.ReadInt64LittleEndian(receiver[0x100..]) != X2PortState.ReceiverRate)
            return null;
        byte echo = receiver[0xEB];
        if (receiver[0x164] != echo || receiver[0x158] != unchecked((byte)(echo + 1))) return null;
        var registers = new X2PortState(
            BinaryPrimitives.ReadUInt16LittleEndian(cpu[0x3FE..]),
            BinaryPrimitives.ReadUInt16LittleEndian(cpu[0x400..]), echo,
            BinaryPrimitives.ReadInt64LittleEndian(receiver[0x108..]));
        return registers.CpuDebt(master) == 2 ? registers : null;
    }
}

/// <summary>Registers needed at the suspended X2 $83F9 branch. The signed
/// receiver clock uses the product of the two clock rates as its unit.</summary>
public readonly record struct X2PortState(ushort Remaining, ushort Cursor, byte Echo, long ReceiverClock)
{
    public const long CpuRate = 21477272;
    public const long ReceiverRate = 2050560;

    public int CpuDebt(long master)
    {
        if (master < 0 || Remaining == 0 || Cursor >= 0x8000 || ReceiverClock < 0) return -1;
        for (int pending = 0; pending <= 12; pending += 2)
            if (((master % CpuRate - pending) * ReceiverRate + ReceiverClock % CpuRate) % CpuRate == 0)
                return pending;
        return -1;
    }
}
