using XSharp.Engine.Parity;
using XSharp.Engine.Players;

namespace XSharp.Gameplay.X2;

public sealed partial class X2LockedFallStageTasks
{
    internal readonly record struct HoldPass(long Player, long AfterPlayer, long AfterEffects);

    /// <summary>
    /// $00:CE75 to $00:CED7 while the gate holds the player in $18.
    /// A negative charge particle still runs in the frozen $0B48 pool.
    /// </summary>
    internal static HoldPass HoldGatePlayer(SnesNtscCpuClock clock, Span<byte> ram, ReadOnlySpan<byte> image)
    {
        ArgumentNullException.ThrowIfNull(clock);
        if (ram.Length != 0x20000)
            throw new ArgumentException("Expected the map pages in X2 work RAM.", nameof(ram));
        var x = ram.Slice(X2SceneMemory.PlayerAddress, 0xB0);
        bool entering = x[0xA3] == 0x98 && x[2] is 8 or 0x22 && x[3] == 2 &&
            x[0x6A] == x[2] && x[0xA6] == x[3];
        if (ram[0x1F24] != 0 || ram[0x1F25..0x1F29].Contains((byte) 0) || ram[0x1F2B] != 0 ||
            ram[0x1F35] != 0 || ram[0x1F36] != 0 || Word(ram, 0x1F40) != 0 || ram[0xCC8] != 0 ||
            (ram[0xCD8] & 64) != 0 || (ram[0x1FD0] & 2) != 0 || ram[0xEA] >= 32 ||
            x[1] != 2 || (!entering && (Word(x, 2) != 0x18 || x[0xA3] != 0)) || x[0x6E] == 0 ||
            Word(x, 0x20) != 0xA153 || Word(x, 0x2B) != 0 || x[0x2E] != 0 || Word(x, 0x1A) != 0 ||
            x[0x27] is 0 or >= 128 || x[0x33] != 0 || x[0x6B] != 0 || x[0x70] != 0 ||
            x[0x74] != 0 || x[0x7C] != 0 || x[0x7D] != 0 || x[0x7E] is not (0 or 0x40) ||
            x[0x69] is not (0 or 64) || x[0xA5] > 1 || x[0xAB] != 0 || x[0x9C..0xA0].ContainsAnyExcept((byte) 0) ||
            x[0xA4] != (x[0x17] & 127) || x[0x87] != 0 || (x[0x3A] & 128) != 0 ||
            x[0x5B] is not (0 or 2) || x[0x5B] == 2 && (x[0x5A] is not (1 or 2) || x[0x58] != 6))
            throw new NotSupportedException("Expected a stationary hatch hold with an ordinary buster.");
        for (int slot = 0x10D8; slot < 0x1518; slot += 64)
            if (ram[slot] != 0)
                throw new NotSupportedException("A weapon or auxiliary object requires a separate frozen visit.");

        var particle = X2ChargeParticleTask.FromInitialState(ram[..X2SceneMemory.BytesPerFrame]);
        if (particle.Active && (x[0x58] < 4 || ram[particle.Address + 15] != (particle.Image == 21 ? 128 : 0)))
            throw new NotSupportedException("Expected a continuing charge particle.");

        void Spend(int work)
        {
            if (clock.AdvanceCpuWork(work).VBlankEdges != 0)
                throw new NotSupportedException("Interrupted X2 player hold.");
        }

        // $CE95 selects the alternate JSR and BRA for the vehicle.
        Spend(X2MainActorWorkPlanner.NormalEntryMasterCycles - 6 + 22);
        x[5..7].CopyTo(x[0x22..]);
        x[8..10].CopyTo(x[0x24..]);
        ram[0x9CC]++;
        ram[0x1F1E] = 0;
        long player = clock.MasterCycles;
        Spend(StationaryPlayer(ram, x, image));
        if (entering)
        {
            // $08:9611 calls $B99E before $C664 changes the mode.
            PutHatchWord(x, 2, 0x18);
            x[0xA3] = 0;
            Spend(474);
        }
        long afterPlayer = clock.MasterCycles;
        x[0x2C] = 0;

        // $CEA8, selectors, and the held weapon and short-slot sweeps.
        // A live negative short header goes through $D14D and $FA05.
        var pools = X2MainActorWorkPlanner.HeldGatePools(VisitHeldParticle(particle, x, ram));
        Spend(pools.ThroughEffects);
        long afterEffects = clock.MasterCycles;
        Spend(pools.Auxiliary);
        return new(player, afterPlayer, afterEffects);
    }

    private static int StationaryPlayer(Span<byte> ram, Span<byte> x, ReadOnlySpan<byte> image)
    {
        x[0x5E] = 0;
        x[0x8A] = (byte)(ram[0x1F1D] | x[0x30] | x[0x88]);
        x[0x72] <<= 1;
        PutHatchWord(x, 0x29, 0x0800);
        SampleHatchTerrain(ram, image, Word(x, 5), (ushort)(Word(x, 8) + 8));
        x[0x3A..0x3C].CopyTo(x[0xA0..]);

        var timers = new X2PlayerDispatchTimers(x[0x7F], x[0x80], x[0x54], x[0x51], x[0x52], x[0x75],
            x[0x4E], x[0x4F], x[0x53]);
        var arm = new X2ArmDispatchState(x[0x7E], 0, x[0xA5], x[0x69], 0, x[0x5B])
        {
            PaletteCountdown5A = x[0x5A], PaletteSelector82 = x[0x82]
        };
        // $CEA4..$95FF excluding $D71C, then the two JSRs into the
        // directional timers, $BBD1, $C520, $BB8D and the locked return.
        int work = 274 + 242 + 364 + 2838 + 622 + 738 + 220 +
            2 * 46 + 250 + 52 + 460 + 156 + 204 + 170 + 1174;
        if (x[0x56] != 0)
        {
            x[0x56]--;
            work += 38;
        }
        work += X2PlayerDispatchWorkPlanner.HoldGateControls(ref timers, ref arm, x[0x11],
            Word(x, 0x36), Word(x, 0x3A), ram[0x9CC], out var display, out x[0x65]);
        ram[0] = (byte)(arm.Direction69 != 0 ? 1 : 2);
        x[0x7F] = timers.Sequence;
        x[0x80] = timers.SequenceTime;
        x[0x54] = timers.Tap;
        x[0x51] = timers.TapTime;
        x[0x53] = timers.TapDirection;
        x[0x5A] = arm.PaletteCountdown5A;
        x[0x82] = arm.PaletteSelector82;
        if (display.CopiedSelector is byte selector)
            ApplyHeldPalette(ram, image, selector);

        bool low = x[0x27] <= ram[0x1FD1] >> 2;
        work += low ? 240 : 252;
        if (!low && x[0x73] != 0)
            work += x[0x6A] != 0 ? 154 : 178;
        x[0x73] = (byte)(low ? 30 : 0);
        x[0x66] = x[0x65];
        x[0x19] = 0;
        x[0x11] = (byte)((x[0x11] & 15) | x[0xA2] | arm.Direction69);
        return work;
    }

    private static void SampleHatchTerrain(Span<byte> ram, ReadOnlySpan<byte> image, int x, int y)
    {
        // $08:C051 leaves the probe at (0,+8). $CB60 retains the
        // alignment bytes even though the player cannot move.
        int cell = TerrainCell(x, y);
        if (HatchTile(ram, image, x, y) == 14)
            throw new NotSupportedException("Water entry requires a separate player visit.");
        PutHatchWord(ram, 0, x);
        PutHatchWord(ram, 2, y);
        PutHatchWord(ram, 4, x >> 8 & 31);
        PutHatchWord(ram, 6, cell);
        PutHatchWord(ram, 10, y & 0xFFF0);
        ram[12] = (byte)((x & 15) + 1);
        ram[14] = (byte)((y & 15) + 1);
        ram[0x9C2..0x9C6].CopyTo(ram[0x10..]);
    }

    private static void ApplyHeldPalette(Span<byte> ram, ReadOnlySpan<byte> image, byte color)
    {
        // $08:BE28 selects $018000 with a bias or $018011 without.
        int selector = Word(HatchRom(image, 6, 0xAF88 + color, 2), 0);
        int bias = selector == 0 ? 0 : 32;
        if (selector == 0)
            selector = 0x100;
        LoadGatePalette(ram, image, selector, bias);
        ram[0xA1] = 0;
        ram[0xA2]++;
    }

    private static void LoadGatePalette(Span<byte> ram, ReadOnlySpan<byte> image, int selector, int bias)
    {
        int pointer = Word(HatchRom(image, 6, 0x817A + selector, 2), 0);
        var row = HatchRom(image, 6, pointer, 5);
        if (row[0] != 16 || row[4] != 0)
            throw new NotSupportedException("Expected one buster palette row.");
        int source = Word(row, 1);
        int destination = bias + row[3] * 2;
        HatchRom(image, 5, source, 32).CopyTo(ram.Slice(0x300 + destination, 32));
        PutHatchWord(ram, 0, 0);
        PutHatchWord(ram, 2, bias);
        PutHatchWord(ram, 0x10, pointer + 4);
        PutHatchWord(ram, 0x14, source);
        ram[0x16] = 5;
        ram[0xA1] = 1;
    }

    private static int VisitHeldParticle(X2ChargeParticleTask task, Span<byte> x, Span<byte> ram)
    {
        if (!task.Active) return 0;
        var charge = new SnesBusterChargeControl.State(x[0x57], x[0x58], x[0x5B], x[0x5A], x[0x82]);
        ushort px = Word(x, 5), py = Word(x, 8);
        x[0xA5] = task.Visit(x[0xA5], charge, x[0x27], false, px, py, x[0x11], Word(ram, 0x1E5D), Word(ram, 0x1E60));
        var record = ram.Slice(task.Address, 32);
        PutHatchWord(record, 5, px);
        PutHatchWord(record, 8, py);
        record[14] &= 127;
        record[15] = (byte)(task.Image == 21 ? 128 : 0);
        record[16] = (byte)(task.Flags11 & 15);
        record[17] = task.Flags11;
        PutHatchWord(record, 20, 0xD3A5 + 3 * task.Image);
        record[22] = task.Group;
        record[23] = (byte)(task.Image | 128);
        if (task.Submitted)
        {
            record[14] = 0x81;
            PutHatchWord(ram, 0x780 + 2 * ram[0xEA]++, task.Address);
        }
        return task.HandlerMasterCycles;
    }
}
