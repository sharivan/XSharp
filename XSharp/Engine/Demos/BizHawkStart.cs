using System;
using System.Buffers.Binary;
using System.IO;
using System.IO.Compression;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using ZstdSharp;

namespace XSharp.Engine.Demos;

/// <summary>Startup observations from a supported BizHawk state. Never pass this to the XSharp serializer.</summary>
public sealed class BizHawkStart
{
    public OriginalGame Game { get; }
    public ReadOnlyMemory<byte> LowRam { get; }
    /// <summary>Absolute master clocks at the initial VBlank, when preserved
    /// by a verified core layout. Missing timing is distinct from power-on.</summary>
    public long? InitialMasterCycles { get; private init; }
    /// <summary>Remaining clocks of the saved X3 scheduler branch when
    /// the suspended instruction and CPU substep can both be verified.</summary>
    internal X3SchedulerWait? InitialX3Wait { get; private init; }
    /// <summary>Saved absolute post read. RTI resumes the branch at $00:8106.</summary>
    internal X3SchedulerWait? InitialX3Load { get; private init; }
    /// <summary>Saved staging task. RTI resumes at $00:B779.</summary>
    internal X3SchedulerWait? InitialX3Jump { get; private init; }
    /// <summary>X3's saved gameplay records behind the normal pause menu.</summary>
    internal ReadOnlyMemory<byte> InitialX3PauseEffects { get; private init; }
    /// <summary>Optional claim byte of each saved X3 camera event.</summary>
    internal ReadOnlyMemory<byte> InitialX3EventLinks { get; private init; }
    /// <summary>Six action masks read by X3 $00:E49E from $7E:FFC0.</summary>
    internal ReadOnlyMemory<byte> InitialX3ControlBindings { get; private init; }
    /// <summary>Six action masks read by X2 $00:E52E from $7E:FFC0.</summary>
    public ReadOnlyMemory<byte> InitialX2ControlBindings { get; private init; }
    internal ReadOnlyMemory<byte> InitialX2Oam { get; private init; }
    internal ReadOnlyMemory<byte> InitialX2PendingOam { get; private init; }
    internal ReadOnlyMemory<byte> InitialX2Vram { get; private init; }
    internal ReadOnlyMemory<byte> InitialX2Cgram { get; private init; }
    /// <summary>Remaining clocks of a verified X2 $00:8100 LDA $09CE at V225 H0.</summary>
    public int? InitialX2LoadClocks { get; private init; }
    public X2PortState? InitialX2Port { get; private init; }
    public int? InitialX2ReceiverPulse { get; private init; }
    // Only the eight Maverick slots carry acquisition flags. Charge and
    // first-use bits are independent of the stage's cleared state.
    internal bool HasX3Weapon(int slot) => Game == OriginalGame.X3 && slot is >= 1 and <= 8 &&
        (LowRam.Span[0x1FBA + 2 * slot] & 0x40) != 0;
    internal ReadOnlyMemory<byte> X1EventTable { get; private init; }
    public int Stage { get; }
    public int PlayerX256 { get; }
    public int PlayerY256 { get; }
    public int CameraX { get; }
    public int CameraY { get; }
    internal int PlayerSlot => Game == OriginalGame.X1 ? 0xBA8 : 0x9D8;
    public bool PlayerInitialized => LowRam.Span[PlayerSlot + 1] == 2;
    public int ReadyFrames => PlayerInitialized ? 0 : Game switch
    {
        OriginalGame.X1 => RemainingReadyFrames(LowRam.Span),
        OriginalGame.X2 => X2StageOpening.ReadRemaining(LowRam.Span),
        OriginalGame.X3 => X3StageOpening.ReadRemaining(LowRam.Span),
        _ => 0
    };

    // The checkpoint selects the initial package resources. A saved game may
    // already have crossed several lines. $1F08..0A hold the requested key,
    // which can precede completion of the object and background transfers.
    internal static LevelResourceState? X1Resources(LevelPackage package, ReadOnlySpan<byte> ram)
    {
        if (package is not { Game: OriginalGame.X1 } || package.Stage != ram[0x1F7A] ||
            ram[0xBA9] != 2 || ram[0xD2] != 4 || ram[0xD3] != 4 ||
            ram[0x40] != 0 || ram[0x50] != 0 || ram[0x90] != 0 || ram[0xF4] != 0)
            return null;

        var state = new LevelResourceState(ram[0x1F08], ram[0x1F09], ram[0x1F0A]);
        return package.AvailableResourceStates.Contains(state) ? state : null;
    }

    // X2 $00:ADBC retires the object task after the last upload.
    // A saved selection can outlive both the marker and the decoder.
    internal static LevelResourceState? X2Resources(LevelPackage package, ReadOnlySpan<byte> ram)
    {
        if (ram.Length != 8192 || package is not { Game: OriginalGame.X2 } || package.Stage != ram[0x1FAD] ||
            ram[0x9D9] != 2 || !ram[0xD0..].StartsWith<byte>([2, 4, 4, 0]))
            return null;
        return IdleResourceKey(package, ram);
    }

    // $39:C030 changes the request before the object loader has run.
    // Import only a complete package binding from ordinary stage play.
    internal static LevelResourceState? X3Resources(LevelPackage package, ReadOnlySpan<byte> ram)
    {
        if (ram.Length != 8192 || package is not { Game: OriginalGame.X3 } || package.Stage != ram[0x1FAE] ||
            ram[0x9D9] != 2 || ram[0xD2] != 4 || ram[0xD3] != 0)
            return null;
        return IdleResourceKey(package, ram);
    }

    private static LevelResourceState? IdleResourceKey(LevelPackage package, ReadOnlySpan<byte> ram)
    {
        if (ram[0x40] != 0 || ram[0x50] != 0 || ram[0x90] != 0 || ram[0xF4] != 0 || ram[0xF5] != 0)
            return null;

        var state = new LevelResourceState(ram[0x1F18], ram[0x1F19], ram[0x1F1A]);
        return package.AvailableResourceStates.Contains(state) ? state : null;
    }

    internal bool LoadingCheckpoint => LoadingIntro ||
        Game == OriginalGame.X2 && ReadyFrames > 0 && LowRam.Span[0xD3] == 0 ||
        Game == OriginalGame.X3 && ReadyFrames > 0 && LowRam.Span[0xD2] == 0;

    internal static int RemainingReadyFrames(ReadOnlySpan<byte> ram) => X1StageOpening.ReadRemaining(ram);

    internal bool LoadingIntro => Game == OriginalGame.X1 && !PlayerInitialized && X1StageOpening.LoadingIntro(LowRam.Span);

    public int PlayerState { get; }
    public int HP { get; }
    public int HealthCapacity { get; }
    public ArmorLoadout Armor { get; }

    // The upper half of $1FD1 contains sub-tanks. X3 tests the matching
    // chip in the upper half of $1FD7 (e.g. $04:A97E for another air dash).
    internal static ArmorLoadout DecodeArmor(OriginalGame game, byte mask, byte modelsAndChips)
    {
        ArmorPartEquipment Part(int bit) => (mask & bit) == 0 ? null :
            new(game, game == OriginalGame.X3 && (modelsAndChips & (bit << 4)) != 0);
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
        Armor = DecodeArmor(game, ram[equipment], game == OriginalGame.X3 ? ram[0x1FD7] : (byte)0);
        HealthCapacity = ram[equipment + 1];
        int camera = first ? 0x1E4D : 0x1E5D;
        CameraX = BinaryPrimitives.ReadUInt16LittleEndian(ram[camera..]);
        CameraY = BinaryPrimitives.ReadUInt16LittleEndian(ram[(camera + 3)..]);
    }

    internal static BizHawkStart TryRead(string core, string sha, ZipArchiveEntry entry) =>
        TryRead(core, sha, entry, includeX2Video: false);

    internal static BizHawkStart TryRead(string core, string sha, ZipArchiveEntry entry, bool includeX2Video)
    {
        if (entry?.FullName != "Core.bin.zst" || entry.Length > 2 * 1024 * 1024)
            return null;
        OriginalGame? game = (core, sha?.ToUpperInvariant()) switch
        {
            ("Snes9x", "449A00631208FBCC8D58209E66D0D488674B7FB1") => OriginalGame.X1,
            ("BSNESv115+", "C65216760BA99178100A10D98457CF11496C2097") => OriginalGame.X1,
            ("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C") => OriginalGame.X2,
            ("BSNESv115+", "B226F7EC59283B05C1E276E2F433893F45027CAC") => OriginalGame.X3,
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

        if (core == "Snes9x")
        {
            var ram = Snes9xWaterbox.LowRam(state);
            // READY stack pointers have only been reviewed on X1 Rev 1.
            if (ram.IsEmpty || ram[0xBA9] != 2) return null;
            return new BizHawkStart(game.Value, ram);
        }

        // 2.11 BSNESv115+ NTSC, base vs CX4 layout. The same video timing
        // words also occur in unrelated pages. Never search for a loose match.
        int offset = game == OriginalGame.X1 ? 0x2F048 : 0x33048;
        ReadOnlySpan<byte> timing = [6,1,0,0,84,5,0,0,225,0,0,0,0,0,0,0,6,1,0,0,84,5,0,0];
        if (state.Length < offset + 8192 || !state[..offset].EndsWith(timing))
            return null;
        long? master = BsnesCx4Waterbox.MasterCycles(state, game.Value, out var video, includeX2Video);
        var port = game == OriginalGame.X2 && master.HasValue
            ? BsnesCx4Waterbox.PendingPort(state, master.Value) : null;
        return new BizHawkStart(game.Value, state.Slice(offset, 8192))
        {
            InitialMasterCycles = master,
            InitialX3Wait = game == OriginalGame.X3 && master.HasValue
                ? BsnesCx4Waterbox.PendingX3Branch(state, master.Value) : null,
            InitialX3Load = game == OriginalGame.X3 && master.HasValue
                ? BsnesCx4Waterbox.PendingX3Load(state, master.Value, state[offset + 0x9CE]) : null,
            InitialX3Jump = game == OriginalGame.X3 && master.HasValue
                ? BsnesCx4Waterbox.PendingX3Jump(state, master.Value, state.Slice(offset, 8192)) : null,
            InitialX3PauseEffects = game == OriginalGame.X3 && master.HasValue && state[offset + 0x1ED9] == 4
                ? BsnesCx4Waterbox.X3PauseEffects(state) : default,
            InitialX3EventLinks = game == OriginalGame.X3 && master.HasValue
                ? BsnesCx4Waterbox.X3EventLinks(state) : default,
            InitialX3ControlBindings = game == OriginalGame.X3 && master.HasValue && state.Length >= offset + 0xFFC6
                ? state.Slice(offset + 0xFFC0, 6).ToArray() : default,
            InitialX2ControlBindings = game == OriginalGame.X2 && master.HasValue && state.Length >= offset + 0xFFC6
                ? state.Slice(offset + 0xFFC0, 6).ToArray() : default,
            InitialX2LoadClocks = game == OriginalGame.X2 && master.HasValue
                ? BsnesCx4Waterbox.PendingX2Load(state, master.Value, state[offset + 0x9CE]) : null,
            InitialX2Port = port,
            InitialX2Oam = video.Oam,
            InitialX2PendingOam = video.PendingOam,
            InitialX2Vram = video.Vram,
            InitialX2Cgram = video.Cgram,
            InitialX2ReceiverPulse = port.HasValue ? BsnesCx4Waterbox.FirstReceiverPulse(state) : null,
            X1EventTable = game == OriginalGame.X1 && state.Length >= offset + 0x10000
                ? state.Slice(offset + 0xF800, 2048).ToArray() : default
        };
    }
}
