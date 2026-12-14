using System;
using System.Buffers.Binary;
using System.IO;
using System.IO.Compression;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using ZstdSharp;

namespace XSharp.Engine.Demos;

/// <summary>Low WRAM of the initial BSNES machine. Never pass this to the XSharp serializer.</summary>
public sealed class BizHawkStart
{
    public OriginalGame Game { get; }
    public ReadOnlyMemory<byte> LowRam { get; }
    public int Stage { get; }
    public int PlayerX256 { get; }
    public int PlayerY256 { get; }
    public int CameraX { get; }
    public int CameraY { get; }
    internal int PlayerSlot => Game == OriginalGame.X1 ? 0xBA8 : 0x9D8;
    public bool PlayerInitialized => LowRam.Span[PlayerSlot + 1] == 2;
    public int ReadyFrames => Game == OriginalGame.X1 && !PlayerInitialized ? RemainingReadyFrames(LowRam.Span) : 0;

    // X1 USA Rev 1. The READY script cursor points at a duration/flags/image
    // triple. The final marker takes one extra tick to release stage dispatch.
    internal static int RemainingReadyFrames(ReadOnlySpan<byte> ram)
    {
        if (ram[0xD3] != 2 || ram[0x1CFE] != 0x19)
            return 0;
        int cursor = BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1CFC..]) - 0xAF79;
        if (cursor == 24 * 3 && ram[0x1CFB] == 8)
            return 1; // Terminal marker before stage dispatch.
        if (cursor < 0 || cursor > 23 * 3 || cursor % 3 != 0)
            return 0;
        int index = cursor / 3;
        int ticks = ram[0x1CFB];
        static int Duration(int frame) => frame < 11 ? 2 : frame == 11 ? 10 : 8;
        if (ticks == 0 || ticks > Duration(index))
            return 0;
        for (int i = index + 1; i <= 23; i++)
            ticks += Duration(i);
        return ticks + 1;
    }

    public int PlayerState { get; }
    public int HP { get; }
    public int HealthCapacity { get; }
    public ArmorLoadout Armor { get; }

    // Native reward order differs from ArmorParts. Only X3 stores chips in
    // the upper nibble. Ignore chip bits without the corresponding base part.
    internal static ArmorLoadout DecodeArmor(OriginalGame game, byte mask)
    {
        ArmorPartEquipment Part(int bit) => (mask & bit) == 0 ? null :
            new(game, game == OriginalGame.X3 && (mask & (bit << 4)) != 0);
        return new() { Helmet = Part(1), Arms = Part(2), Body = Part(4), Legs = Part(8) };
    }

    private BizHawkStart(OriginalGame game, ReadOnlySpan<byte> ram)
    {
        Game = game;
        LowRam = ram.ToArray();
        bool first = game == OriginalGame.X1;
        Stage = ram[first ? 0x1F7A : game == OriginalGame.X2 ? 0x1FAD : 0x1FAE];
        int player = first ? 0xBA8 : 0x9D8;
        PlayerState = ram[player + 2];
        PlayerX256 = BinaryPrimitives.ReadInt32LittleEndian(ram[(player + 4)..]) & 0xFFFFFF;
        PlayerY256 = BinaryPrimitives.ReadInt32LittleEndian(ram[(player + 7)..]) & 0xFFFFFF;
        HP = ram[player + 0x27] & 127;
        int equipment = first ? 0x1F99 : game == OriginalGame.X2 ? 0x1FD0 : 0x1FD1;
        Armor = DecodeArmor(game, ram[equipment]);
        HealthCapacity = ram[equipment + 1];
        int camera = first ? 0x1E4D : 0x1E5D;
        CameraX = BinaryPrimitives.ReadUInt16LittleEndian(ram[camera..]);
        CameraY = BinaryPrimitives.ReadUInt16LittleEndian(ram[(camera + 3)..]);
    }

    internal static BizHawkStart TryRead(string core, string sha, ZipArchiveEntry entry)
    {
        if (core != "BSNESv115+" || entry?.FullName != "Core.bin.zst" || entry.Length > 2 * 1024 * 1024)
            return null;
        OriginalGame? game = sha?.ToUpperInvariant() switch
        {
            "C65216760BA99178100A10D98457CF11496C2097" => OriginalGame.X1,
            "637079014421563283CDED6AEAA0604597B2E33C" => OriginalGame.X2,
            "B226F7EC59283B05C1E276E2F433893F45027CAC" => OriginalGame.X3,
            _ => null
        };
        if (!game.HasValue)
            return null;
        using var input = entry.Open();
        var compressed = new byte[(int)entry.Length];
        input.ReadExactly(compressed);
        using var decoder = new Decompressor();
        byte[] buffer = new byte[2 * 1024 * 1024];
        int length;
        try
        {
            length = decoder.Unwrap(compressed.AsSpan(), buffer.AsSpan());
        }
        catch (ZstdException)
        {
            // Other core revisions must remain usable for explicit input-only playback.
            return null;
        }
        ReadOnlySpan<byte> state = buffer.AsSpan(0, length);
        if (!state.StartsWith("ActivatedWaterboxHost_v1"u8))
            return null;

        // 2.11 BSNESv115+ NTSC, base vs CX4 layout. The same video timing
        // words also occur in unrelated pages. Never search for a loose match.
        int offset = game == OriginalGame.X1 ? 0x2F048 : 0x33048;
        ReadOnlySpan<byte> timing = [6,1,0,0,84,5,0,0,225,0,0,0,0,0,0,0,6,1,0,0,84,5,0,0];
        if (state.Length < offset + 8192 || !state[..offset].EndsWith(timing))
            return null;
        return new BizHawkStart(game.Value, state.Slice(offset, 8192));
    }
}
