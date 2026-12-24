using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Demos;

/// <summary>BizHawk 2.11 Snes9x, X1 USA. Only the first 8 KiB of WRAM.</summary>
internal static class Snes9xWaterbox
{
    private const int PageSize = 4096;
    private const int PageCount = 0x1AD5;
    private const int PageStatus = 0x10C;
    private const int Dirty = PageStatus + PageCount;
    private const int Data = Dirty + PageCount;
    // The two GuestThreadSet markers bracket the thread records.
    private const int Footer = 165;

    // This build's .invis section occupies a single page before the RAM.
    // The Memory object starts at base + $440868. Its RAM array starts at +$24.
    private const int Invisible = 0x317;
    private const int FirstPage = 0x440;
    private const int RamInPage = 0x88C;
    private const int RamPages = 3;
    private static readonly byte[] CoreHash = Convert.FromHexString(
        "B2DF5E15A1C8C6B84E1C370DF0BCB298F78D3EA87FDABA551488C31A65ECA7FA");
    private static readonly byte[] BlockHash = Convert.FromHexString(
        "9BDDE5672C185B2F1ABBB1531CB54587D4AB00618A181840847F58D70362F955");

    internal static ReadOnlySpan<byte> LowRam(ReadOnlySpan<byte> state)
    {
        int bytes = state.Length - Data - Footer;
        if (bytes < RamPages * PageSize || bytes % PageSize != 0 ||
            !state[0x9F..].StartsWith("ElfLoader"u8) || !state[0xA8..].StartsWith(CoreHash) ||
            !state[0xC8..].StartsWith("ActivatedMemoryBlock"u8) || !state[0xDC..].StartsWith(BlockHash) ||
            BinaryPrimitives.ReadInt64LittleEndian(state[0xFC..]) != 0x36F00000000 ||
            BinaryPrimitives.ReadInt64LittleEndian(state[0x104..]) != PageCount * PageSize ||
            !state[^Footer..].StartsWith("GuestThreadSet"u8) ||
            !state[^87..].StartsWith("GuestThreadSet"u8))
            return default;

        // Waterbox serializes one status byte and one dirty byte per page,
        // then the contents of the dirty, visible pages in address order.
        int preceding = 0;
        for (int page = 0; page < FirstPage; page++)
        {
            byte dirty = state[Dirty + page];
            if (dirty > 1) return default;
            if (page != Invisible) preceding += dirty;
        }
        if (preceding + RamPages > bytes / PageSize) return default;
        for (int page = FirstPage; page < FirstPage + RamPages; page++)
            if (state[PageStatus + page] != 2 || state[Dirty + page] != 1)
                return default;

        return state.Slice(Data + preceding * PageSize + RamInPage, 8192);
    }
}
