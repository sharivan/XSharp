using System;
using System.Buffers.Binary;
using XSharp.Engine.Content;
using XSharp.Engine.Parity;

namespace XSharp.Engine.Demos;

/// <summary>BizHawk 2.11 BSNESv115+ NTSC CX4, US X2 and X3. Only the
/// timing page is decoded here. The clock is optional for input playback.</summary>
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
            !state[^Footer..].StartsWith("GuestThreadSet"u8) || !state[^71..].StartsWith("GuestThreadSet"u8) ||
            state[Status + CounterPage] != 2 || state[Dirty + CounterPage] != 1)
            return null;

        // The same page has different file offsets as earlier pages get
        // dirtied. Waterbox omits the ELF .invis page from this sequence.
        int preceding = 0;
        for (int page = 0; page < CounterPage; ++page)
        {
            byte dirty = state[Dirty + page];
            if (dirty > 1) return null;
            if (page != Invisible) preceding += dirty;
        }
        if (preceding >= bytes / PageSize) return null;
        var counter = state[(Data + preceding * PageSize + CounterInPage)..];
        long master = BinaryPrimitives.ReadInt64LittleEndian(counter);
        if (master < 0 || (master & 0xFFFFFFFFL) != BinaryPrimitives.ReadUInt32LittleEndian(counter[12..]))
            return null;
        // The independent timing record immediately before WRAM was
        // validated by BizHawkStart. Do not reinterpret another scanline.
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(master);
        return clock.Scanline == 225 && clock.HorizontalMasterCycles == 0 ? master : null;
    }
}
