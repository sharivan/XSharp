using System;
using System.Buffers.Binary;
using XSharp.Engine.Content;
using XSharp.Engine.Parity;

namespace XSharp.Engine.Demos;

internal readonly record struct X3SchedulerWait(int Clocks, ushort A, ushort X, ushort Y);

/// <summary>BizHawk 2.11 BSNESv115+ NTSC CX4, US X2 and X3. Only the
/// timing, scheduler wait, pending port handshake, initial X2 video
/// memories, X3 pause records and event links are decoded here.
/// All are optional for input playback.</summary>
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

    internal readonly record struct X2VideoStart(ReadOnlyMemory<byte> Oam, ReadOnlyMemory<byte> PendingOam,
        ReadOnlyMemory<byte> Vram, ReadOnlyMemory<byte> Cgram);

    // The CX4 command table can already contain the next frame. Repack
    // the PPU objects separately to recover the currently visible table.
    internal static long? MasterCycles(ReadOnlySpan<byte> state, OriginalGame game,
        out X2VideoStart video, bool includeTilesAndColors = false)
    {
        video = default;
        var master = MasterCycles(state, game);
        if (!master.HasValue || game != OriginalGame.X2) return master;
        var cx4 = Page(state, 0x52C);
        var ppu = includeTilesAndColors ? Page(state, 0x51A, 17) : Page(state, 0x52A);
        if (cx4.IsEmpty || ppu.IsEmpty) return master;
        var objects = ppu[^PageSize..].Slice(0x52C, 1280);
        var oam = new byte[544];
        for (int i = 0; i < 128; i++)
        {
            var slot = objects.Slice(i * 10, 10);
            if (slot[1] > 1 || slot[4] > 1 || slot[5] > 1 || slot[6] > 1 ||
                slot[7] > 3 || slot[8] > 7 || slot[9] > 1)
                return master;
            oam[i * 4] = slot[0];
            oam[i * 4 + 1] = unchecked((byte)(slot[2] - 1));
            oam[i * 4 + 2] = slot[3];
            oam[i * 4 + 3] = (byte)(slot[4] | slot[8] << 1 | slot[7] << 4 | slot[6] << 6 | slot[5] << 7);
            oam[512 + (i >> 2)] |= (byte)((slot[1] | slot[9] << 1) << (2 * (i & 3)));
        }
        // VRAM starts at $51A + $32C. CGRAM immediately follows it.
        video = new(oam, cx4.Slice(0xC80, 544).ToArray(),
            includeTilesAndColors ? ppu.Slice(0x32C, 65536).ToArray() : default,
            includeTilesAndColors ? ppu.Slice(0x1032C, 512).ToArray() : default);
        return master;
    }

    private static ReadOnlySpan<byte> Page(ReadOnlySpan<byte> state, int index, int count = 1)
    {
        if (state.Length < Data + Footer || count < 1 || index < 0 || count > PageCount - index)
            return default;
        for (int p = index; p < index + count; p++)
            if (p == Invisible || state[Status + p] != 2 || state[Dirty + p] != 1)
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
        if (preceding + count > (state.Length - Data - Footer) / PageSize) return default;
        return state.Slice(Data + preceding * PageSize, count * PageSize);
    }

    // $00:DD90 builds 257 column offsets followed by five-byte records.
    // The clear at $00:DD69 covers 1024 bytes starting at $7E:FA02. Read
    // only complete in-range directories. Saved WRAM can omit either page.
    internal static ReadOnlyMemory<byte> X3EventLinks(ReadOnlySpan<byte> state)
    {
        const int directory = 0x5AE46C + 0xF800;
        const int columns = 257 * 2, start = 0xFA02, stride = 5;
        var first = Page(state, directory / PageSize);
        if (first.IsEmpty) return default;
        var table = first.Slice(directory % PageSize, columns);
        if (BinaryPrimitives.ReadUInt16LittleEndian(table) != start) return default;
        int end = start;
        for (int column = 2; column < columns; column += 2)
        {
            int next = BinaryPrimitives.ReadUInt16LittleEndian(table[column..]);
            if (next < end || next > start + 1024 || (next - start) % stride != 0)
                return default;
            end = next;
        }

        var records = first[(directory % PageSize + columns)..];
        var rest = end - start > records.Length ? Page(state, directory / PageSize + 1) : default;
        if (end - start > records.Length && rest.IsEmpty) return default;
        var links = new byte[(end - start) / stride];
        for (int i = 0; i < links.Length; i++)
        {
            int at = stride * i;
            links[i] = at < records.Length ? records[at] : rest[at - records.Length];
        }
        return links;
    }

    // X3 US $00:C679 saves seven small effects at $7F:C840. The menu
    // temporarily owns their low WRAM slots. Only ask after verifying the
    // CX4 layout, and account for the omitted pages preceding WRAM.
    internal static ReadOnlyMemory<byte> X3PauseEffects(ReadOnlySpan<byte> state)
    {
        const int saved = 0x5AE46C + 0x1C840;
        var page = Page(state, saved / PageSize);
        return page.IsEmpty ? default : page.Slice(saved % PageSize, 7 * 32).ToArray();
    }

    /// <summary>Remaining clocks in X2's $00:8100 LDA $09CE. The opcode,
    /// first operand and data read have different saved callers. The last
    /// one has already passed its interrupt sample.</summary>
    internal static int? PendingX2Load(ReadOnlySpan<byte> state, long master, byte post)
    {
        if (master < 0 || post != 0) return null;
        var cpu = Page(state, 0x5AE);
        var receiver = Page(state, 0x22D);
        if (cpu.IsEmpty || receiver.IsEmpty) return null;
        int address = BinaryPrimitives.ReadUInt16LittleEndian(cpu[0x418..]) | cpu[0x41A] << 16;
        if (address is not (0x8100 or 0x8101 or 0x0609CE)) return null;
        int pc = address == 0x0609CE ? 0x8103 : address + 1;
        if (BinaryPrimitives.ReadUInt16LittleEndian(cpu[0x3F8..]) != pc || cpu[0x3FA] != 0 ||
            !cpu[0x3FC..].StartsWith<byte>([0, 1, 255, 0, 0, 0]) || // A, X, Y
            !cpu[0x404..].StartsWith<byte>([255, 2, 0, 0, 6, 0, 1, 1, 0, 1, 1, 0, 0, 0]) || // S, D, DB, P, E
            BinaryPrimitives.ReadInt64LittleEndian(cpu[0x438..]) != X2PortState.CpuRate ||
            BinaryPrimitives.ReadInt64LittleEndian(receiver[0x100..]) != X2PortState.ReceiverRate ||
            !SavedSchedulerAccess(state, address))
            return null;

        long secondary = BinaryPrimitives.ReadInt64LittleEndian(receiver[0x108..]);
        int debt = SchedulerDebt(master, secondary);
        if (debt == 0 || address != 0x8100 && debt != 4 || !DividerAligned(state, master, debt))
            return null;
        // The trailing half of the opcode has already spent four clocks.
        // Both other cases are on the first half of the indicated read.
        int done = address switch { 0x8100 => 4, 0x8101 => 8, _ => 24 };
        return 32 - done - debt;
    }

    /// <summary>Remaining clocks for X3's taken $00:8106 BEQ. The CPU
    /// exposes PC after the opcode fetch and MAR on that fetch. Verify
    /// which half of the bus access is suspended before using either.</summary>
    internal static X3SchedulerWait? PendingX3Branch(ReadOnlySpan<byte> state, long master) =>
        PendingX3Access(state, master, X3Access.Branch);

    /// <summary>An in-flight LDA $09CE still needs its final data read.
    /// Accept a clear scheduler post only. The interrupt then resumes the
    /// branch at $8106, instead of the load at $8103.</summary>
    internal static X3SchedulerWait? PendingX3Load(ReadOnlySpan<byte> state, long master, byte post) =>
        post == 0 ? PendingX3Access(state, master, X3Access.Load) : null;

    /// <summary>The staging task can straddle VBlank in $00:B806 JMP $B779
    /// with the old bank still on the stack. Require a live worker and
    /// the saved $06, independently of the resource being copied.</summary>
    internal static X3SchedulerWait? PendingX3Jump(ReadOnlySpan<byte> state, long master, ReadOnlySpan<byte> ram) =>
        ram.Length > 0x9CE && ram[0x9CE] == 0 && ram[0xA0] == 0x60 && ram[0x99] == 0 &&
        ram[0xF5] == 1 && ram[0x2BF] == 6 ? PendingX3Access(state, master, X3Access.Jump) : null;

    private enum X3Access { Branch, Load, Jump }

    private static X3SchedulerWait? PendingX3Access(ReadOnlySpan<byte> state, long master, X3Access access)
    {
        var cpu = Page(state, 0x5AE);
        var receiver = Page(state, 0x22D);
        if (master < 0 || cpu.IsEmpty || receiver.IsEmpty) return null;
        int address = BinaryPrimitives.ReadUInt16LittleEndian(cpu[0x418..]);
        bool jump = access == X3Access.Jump;
        bool valid = access switch
        {
            X3Access.Branch => address == 0x8106,
            X3Access.Load => address is >= 0x8103 and <= 0x8105,
            _ => address == 0xB806
        };
        ReadOnlySpan<byte> status = jump
            ? [0x7F, 0, 0, 1, 0, 0, 1, 0, 0, 0]
            : [6, 0, 1, 1, 0, 1, 1, 0, 0, 0];
        if (!valid || cpu[0x41A] != 0 || cpu[0x3FA] != 0 ||
            BinaryPrimitives.ReadUInt16LittleEndian(cpu[0x3F8..]) != address + 1 ||
            BinaryPrimitives.ReadUInt16LittleEndian(cpu[0x404..]) != (jump ? 0x2BE : 0x2FF) ||
            BinaryPrimitives.ReadUInt16LittleEndian(cpu[0x406..]) != 0 ||
            !cpu[0x408..].StartsWith(status) ||
            BinaryPrimitives.ReadInt64LittleEndian(cpu[0x438..]) != X2PortState.CpuRate ||
            BinaryPrimitives.ReadInt64LittleEndian(receiver[0x100..]) != X2PortState.ReceiverRate ||
            !SavedSchedulerAccess(state, address))
            return null;

        long secondary = BinaryPrimitives.ReadInt64LittleEndian(receiver[0x108..]);
        // The S-CPU settles groups of two clocks with the secondary
        // thread at the end of each step. The branch is on the trailing
        // half of its opcode read. LDA and JMP are on the first half.
        int debt = SchedulerDebt(master, secondary);
        if (debt == 0) return null;
        int clocks = (access switch
        {
            X3Access.Branch => 22 - 4,
            X3Access.Load => 32 - 8 * (address - 0x8103),
            _ => 24
        }) - debt;
        // lastCycle sees the pending NMI from H=6. A later fetch
        // can reach that test too early even with a valid divider.
        if (access != X3Access.Branch && (clocks - 8 < 6 || !DividerAligned(state, master, debt))) return null;
        return new(clocks, BinaryPrimitives.ReadUInt16LittleEndian(cpu[0x3FC..]),
            BinaryPrimitives.ReadUInt16LittleEndian(cpu[0x3FE..]),
            BinaryPrimitives.ReadUInt16LittleEndian(cpu[0x400..]));
    }

    private static int SchedulerDebt(long master, long secondary)
    {
        for (int debt = 2; debt <= 4; debt += 2)
            if (((master % X2PortState.CpuRate - debt) * X2PortState.ReceiverRate +
                secondary % X2PortState.CpuRate) % X2PortState.CpuRate == 0)
                return debt;
        return 0;
    }

    private static bool DividerAligned(ReadOnlySpan<byte> state, long master, int debt)
    {
        // Validate the read substep against the independently saved CX4
        // clock. The S-CPU debits four clocks before the first half.
        const long cpuRate = X2PortState.CpuRate, deviceRate = 20_000_000;
        var page = Page(state, 0x5AD);
        if (page.IsEmpty || BinaryPrimitives.ReadInt64LittleEndian(page[0x970..]) != deviceRate)
            return false;
        long carry = BinaryPrimitives.ReadInt64LittleEndian(page[0x978..]);
        return ((master % cpuRate + 4 - debt) * deviceRate + carry % cpuRate) % cpuRate == 0;
    }

    private static bool SavedSchedulerAccess(ReadOnlySpan<byte> state, int address)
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
        const long host = 0x36F00000000;
        if (BinaryPrimitives.ReadInt64LittleEndian(thread[0xF28..]) != host + 0x11EB17) return false;
        if (address is 0x8100 or 0x8106)
            return BinaryPrimitives.ReadInt64LittleEndian(thread[0xEC8..]) == host + 0x10EBB8 &&
                (address == 0x8106 || BinaryPrimitives.ReadInt64LittleEndian(thread[0xEF8..]) == host + 0x35681);
        // The opcode, operands and final data read have distinct callers.
        var (slot, caller, target) = address switch
        {
            0x8103 or 0xB806 => (0xEC8, 0xEF8, 0x35681),
            0x8101 or 0x8104 => (0xED8, 0xF08, 0x313B4),
            0x0609CE => (0xED8, 0xF08, 0x313F6),
            _ => (0xED8, 0xF08, 0x313D4)
        };
        return BinaryPrimitives.ReadInt64LittleEndian(thread[slot..]) == host + 0x10E977 &&
            BinaryPrimitives.ReadInt64LittleEndian(thread[caller..]) == host + target;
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
