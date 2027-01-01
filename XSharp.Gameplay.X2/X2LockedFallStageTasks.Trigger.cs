using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

public sealed partial class X2LockedFallStageTasks
{
    /// <summary>From the active item sweep through the first hold at $00:CF26.</summary>
    internal static HatchWait EnterGateHatch(SnesNtscCpuClock clock, byte[] ram, byte[] image, int itemSlot) =>
        VisitHeldHatch(clock, ram, image, itemSlot, HatchPhase.Contact);

    // $08:D865. Both boxes in this scene are centered horizontally and
    // the player's vertical offset is signed. A gap of zero still hits.
    internal static int? HatchContactWork(ReadOnlySpan<byte> x, ReadOnlySpan<byte> door, ReadOnlySpan<byte> image)
    {
        var body = HatchRom(image, 6, Word(x, 0x20), 4);
        var gate = HatchRom(image, 6, Word(door, 0x20), 4);
        if (body[0] != 0 || gate[0] != 0 || (sbyte)body[1] >= 0 || gate[1] != 0 || (door[0x11] & 64) != 0)
            throw new NotSupportedException("Unexpected X2 hatch collision descriptors.");
        int dx = (short)(Word(door, 5) - Word(x, 5));
        int dy = (short)(Word(door, 8) - Word(x, 8) - (sbyte)body[1]);
        if (System.Math.Abs(dx) > body[2] + gate[2] || System.Math.Abs(dy) > body[3] + gate[3])
            return null;
        // $D8FD and $D944 take an extra absolute-value path on the
        // negative side. $D8CB mirrors even a zero offset when facing right.
        return 3036 + (dx < 0 ? 54 : 0) + (dy < 0 ? 54 : 0) - ((x[0x11] & 64) == 0 ? 32 : 0);
    }

    private static int StartHatchHold(Span<byte> ram, ReadOnlySpan<byte> image, int itemSlot)
    {
        var x = ram.Slice(X2SceneMemory.PlayerAddress, 0xB0);
        var door = ram.Slice(0x1518 + 48 * itemSlot, 48);
        if (ram[0x1F25..0x1F2B].ContainsAnyExcept((byte)0) || Word(ram, 0xA6) != 0 ||
            (ram[0x9D3] & ~30) != 0 || x[0x30] != 0 || Word(x, 0x33) != 0 ||
            x[0xA3] >= 128 || x[2] is not (8 or 0x22) || x[3] != 2 || Word(door, 0x20) != 0xE361)
            throw new NotSupportedException("Expected first contact with the Intro hatch during a fall.");
        // $CFA1 visits all preceding items without the held-slot filter.
        for (int i = 0; i < itemSlot; i++)
            if (ram[0x1518 + 48 * i] != 0)
                throw new NotSupportedException("A preceding active item needs its own visit.");
        int hit = HatchContactWork(x, door, image) ??
            throw new NotSupportedException("X has not reached the hatch.");
        PutHatchWord(door, 0x22, Word(door, 5));
        PutHatchWord(door, 0x24, Word(door, 8));
        door[14] &= 127;

        // $08:DC64 defers the switch to mode $18 until the next player
        // pass. The two routes save different actions and velocities.
        x[0x6A] = x[2];
        x[0xA6] = x[3];
        x[0x6E] = 1;
        x[0xA3] = 0x98;
        x[0xA5] &= 127;
        PutHatchWord(door, 0x1C, Word(x, 0x1C));
        LoadGatePalette(ram, image, 0x100, 0);
        x[14] |= 1;
        ram[0x1F25..0x1F2B].Fill(1);

        // $01:DD1B. The item sweep erases the active slot too. The
        // handler restores just the header before calling $01:DE92.
        int clearing = ClearHatchPools(ram, image);
        PutHatchWord(door, 0, 0x04FF);
        const int saveAction = 550, palette = 5026, freezePools = 276;
        return 888 + itemSlot * 242 + hit + 44 + saveAction + 214 + palette + freezePools +
            clearing + 92 + OpenHatchMaps(ram, image, door);
    }

    private static int ClearHatchPools(Span<byte> ram, ReadOnlySpan<byte> image)
    {
        for (int a = 0xD18; a < 0x1818; a += a < 0x1518 ? 64 : 48)
        {
            ram.Slice(a, 4).Clear();
            PutHatchWord(ram, a + 14, 0);
            if (a < 0x10D8)
                PutHatchWord(ram, a + 0x27, 0);
        }

        // $08:DF3D skips a type-one particle by ID, even when inactive.
        int cost = 4608 + 2168 + 4168 + 6834;
        for (int a = 0xB48; a < 0xCC8; a += 32)
        {
            if (ram[a + 10] == 1)
                cost -= 86;
            else
                ram.Slice(a, 4).Clear();
        }
        var x = ram[X2SceneMemory.PlayerAddress..];
        x[0x67] = HatchRom(image, 6, 0xAF56 + (x[0x33] >> 1), 1)[0];
        x[0x63] = x[0x35] = x[0x7D] = x[0x8D] = x[0xAA] = x[0x89] = 0;
        ram[0x1F45] = ram[0x1F32] = ram[0x1F64] = ram[0x1F35] = 0;
        x[0xA5] &= 0xFB;
        return cost;
    }

    private static void EnqueueHatchCommand(Span<byte> ram, ushort command)
    {
        int head = ram[0x9D3];
        PutHatchWord(ram, 0x9A2 + head, command);
        ram[0x9D3] = (byte)((head + 2) & 30);
    }
}
