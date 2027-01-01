using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

public sealed partial class X2LockedFallStageTasks
{
    private enum HatchPhase { Contact = 2, Opening = 4, Descending = 6, Closing = 8 }

    internal readonly record struct HatchWait(long Enemies, long AfterEnemies, long Contact, long AfterContact);

    /// <summary>
    /// $01:DDC3 to $00:CF26 on a nonterminal hatch visit. A held pool
    /// still counts all of its slots and the normal terrain check still runs.
    /// </summary>
    internal static HatchWait WaitForHatch(SnesNtscCpuClock clock, byte[] ram, byte[] image, int itemSlot) =>
        VisitHeldHatch(clock, ram, image, itemSlot, HatchPhase.Closing);

    /// <summary>$00:CED7 through $00:CF26 while the hatch carries X down.</summary>
    internal static HatchWait DescendWithHatch(SnesNtscCpuClock clock, byte[] ram, byte[] image, int itemSlot) =>
        VisitHeldHatch(clock, ram, image, itemSlot, HatchPhase.Descending);

    /// <summary>Run the opening script and the held pools before the first downward step.</summary>
    internal static HatchWait OpenGateHatch(SnesNtscCpuClock clock, byte[] ram, byte[] image, int itemSlot) =>
        VisitHeldHatch(clock, ram, image, itemSlot, HatchPhase.Opening);

    private static HatchWait VisitHeldHatch(SnesNtscCpuClock clock, byte[] ram, byte[] image, int itemSlot,
        HatchPhase phase)
    {
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(ram);
        ArgumentNullException.ThrowIfNull(image);
        if (ram.Length != 0x20000)
            throw new ArgumentException("Expected X2 work RAM and the loaded scene maps.", nameof(ram));
        if ((uint) itemSlot >= 16)
            throw new ArgumentOutOfRangeException(nameof(itemSlot));
        int address = 0x1518 + itemSlot * 48;
        var door = ram.AsSpan(address, 48);
        var x = ram.AsSpan(X2SceneMemory.PlayerAddress, 0xB0);
        bool moving = phase == HatchPhase.Descending;
        bool entering = phase == HatchPhase.Contact;
        if (door[0] != (entering ? 1 : 0xFF) || door[1] != (byte)phase || Word(door, 10) != 0x8006 ||
            ((door[15] & 128) != 0) != moving ||
            door[18] != 4 || ram[0xEB] > 32 || (!entering && (ram[0x1F27] == 0 || ram[0x1F28] == 0)) ||
            ram[0x1F35] != 0 || ram[0x1F2B] != 0 || ram[0x1F2E] != 0 ||
            x[1] != 2 || (!entering && (Word(x, 2) != 0x18 || x[0x6E] == 0 || x[0xA3] != 0)) ||
            Word(x, 0x20) != 0xA153 || x[0x64] != 0 || x[0x2F] == 0 || (short)Word(x, 0x1C) > 0 ||
            Word(x, 5) != Word(x, 0x22) || (!entering && Word(x, 8) != Word(x, 0x24)))
            throw new NotSupportedException("Expected a held player and the current hatch phase.");

        int beforeReturn = entering ? StartHatchHold(ram, image, itemSlot) : 0;
        int items = HeldTail(ram, address + 48, 0x1818, 48);
        int enemies = HeldTail(ram, 0xD18, 0x10D8, 64);
        if (moving)
            beforeReturn = MoveWithHatch(ram, image, itemSlot);
        bool startRide = false;
        if (phase == HatchPhase.Opening)
        {
            beforeReturn = HeldHatchSweep(ram, itemSlot) + AdvanceHatchCell(door, image);
            if ((door[15] & 128) != 0)
            {
                // $01:DD5C changes the target now. The first downward
                // step belongs to the next item pass.
                beforeReturn += OpenHatchMaps(ram, image, door) + 334;
                door[1] = 6;
                PutHatchWord(x, 0x1C, -192);
                PutHatchWord(ram, 0x1E78, Word(door, 26) + 8);
                PutHatchWord(ram, 0x1E7E, 0x510);
                startRide = true;
            }
        }
        if (!moving && !startRide)
        {
            // $D859 tests horizontal range first. A full queue leaves the
            // visible flag set but cannot publish a thirty-third address.
            bool horizontal = (ushort)(Word(door, 5) - Word(ram, 0x1E5D) + 32) < 320;
            bool visible = horizontal && (ushort)(Word(door, 8) - Word(ram, 0x1E60) + 16) < 256;
            int draw = !horizontal ? 294 : !visible ? 458 : ram[0xEB] == 32 ? 670 : 842;
            door[14] = visible ? (byte)0x81 : (byte)0;
            if (visible && ram[0xEB] < 32)
                PutHatchWord(ram, 0x7C0 + 2 * ram[0xEB]++, address);
            beforeReturn += 62 + draw;
        }
        if (entering)
        {
            // $01:DD3A sends two parameterized effects and one bare
            // command. Each pair wraps independently at $20.
            EnqueueHatchCommand(ram, 0x01F6);
            EnqueueHatchCommand(ram, 0x01F1);
            EnqueueHatchCommand(ram, 0x0036);
            beforeReturn += 610 + 594 + 544;
        }
        // Three returns, held item tail and exit. The enemy branch has
        // its own prologue before the same per-slot test.
        // $CFB3 branches to the held loop on the transition visit.
        return FinishHatchContact(clock, ram, image, beforeReturn + 42 + 44 + 42 + (entering ? 266 : 256) + items,
            70 + 92 - 6 + 64 + enemies);
    }

    private static HatchWait FinishHatchContact(SnesNtscCpuClock clock, byte[] ram, byte[] image,
        int itemClocks, int enemyClocks)
    {
        var x = ram.AsSpan(X2SceneMemory.PlayerAddress, 0xB0);
        ushort px = Word(x, 5), py = Word(x, 8);
        byte ReadClear(ushort probeX, ushort probeY)
        {
            int tile = HatchTile(ram, image, probeX, probeY) & 63;
            return tile == 0 ? (byte)0 : throw new NotSupportedException("The waiting player needs a clear probe.");
        }
        var contact = X2LatePlayerWorkPlanner.Measure(px, Word(x, 0x24), px, py, (short)Word(x, 0x1C), x[0x11],
            x[0x2F], x[0x64], Word(x, 0x20), ReadClear);
        if (contact.Contacts2B != 0 || contact.X != px || contact.Y != py)
            throw new NotSupportedException("Unexpected terrain contact before the opening.");

        void Spend(int work)
        {
            if (clock.AdvanceCpuWork(work).VBlankEdges != 0)
                throw new NotSupportedException("Interrupted hatch wait.");
        }

        Spend(itemClocks);
        long enemyEntry = clock.MasterCycles;
        Spend(enemyClocks);
        long afterEnemies = clock.MasterCycles;
        Spend(150);
        long contactEntry = clock.MasterCycles;
        Spend(contact.IntrinsicMasterCycles);
        long afterContact = clock.MasterCycles;
        Spend(X2MainActorWorkPlanner.AfterLatePlayerMasterCycles);

        // $08:D184 finishes on the right floor probe, keeping the
        // center position in $10/$12. The player descriptor is unchanged.
        PutHatchWord(x, 0x29, 0x1006);
        PutHatchWord(x, 0x2B, 0);
        x[0x70] &= 0xFE;
        x[0x1E] = 64;
        PutHatchWord(x, 0x5F, 0xFA80);
        PutHatchWord(ram, 0, (px + 6) & 255);
        PutHatchWord(ram, 2, 16);
        PutHatchWord(ram, 4, (px + 6) >> 8 & 31);
        PutHatchWord(ram, 6, TerrainCell(px + 6, py + 16));
        ram[8] = 0;
        PutHatchWord(ram, 10, (py + 16) & 0xFFF0);
        ram[12] = (byte)(((px + 6) & 15) + 1);
        ram[14] = (byte)((py & 15) + 1);
        PutHatchWord(ram, 0x10, px);
        PutHatchWord(ram, 0x12, py);
        PutHatchWord(ram, 0x14, 0);
        ram[0x18] = 0;
        PutHatchWord(ram, 0x2C, X2SceneMemory.PlayerAddress);
        return new(enemyEntry, afterEnemies, contactEntry, afterContact);
    }

    // $01:DD7D moves X in 16.8 coordinates while the camera catches up.
    // The equality check uses the position before this display's camera pass.
    private static int MoveWithHatch(Span<byte> ram, ReadOnlySpan<byte> image, int itemSlot)
    {
        int sweep = HeldHatchSweep(ram, itemSlot);
        var door = ram.Slice(0x1518 + itemSlot * 48, 48);
        var x = ram.Slice(X2SceneMemory.PlayerAddress, 0xB0);
        int speed = (short) Word(x, 0x1C);
        if (speed >= 0)
            throw new NotSupportedException("Expected the downward hatch velocity.");
        int cameraY = Word(ram, 0x1E60);
        bool closing = cameraY == Word(ram, 0x1E78);
        if (closing)
        {
            int head = ram[0x9D3];
            if ((head & ~0x1E) != 0)
                throw new NotSupportedException("Expected an aligned effect command pair.");

            // $08:C690 loads the first cell of action three in the item's
            // own script directory. This visit omits the visibility pass.
            sweep += SelectHatchPose(door, image, 3);
            door[1] = 8;
            PutHatchWord(door, 8, Word(door, 26) + 16);
            PutHatchWord(ram, 12, door[22]);
            PutHatchWord(ram, 14, (cameraY & 0xFF00) | 3);
            EnqueueHatchCommand(ram, 0x37);
        }
        int position = (Word(x, 8) << 8 | x[7]) - speed;
        x[7] = (byte) position;
        PutHatchWord(x, 8, position >> 8);
        // To the common RTS at $01:DDB3. The final call includes
        // script selection, the height update and one $8549 command.
        return sweep + (closing ? 2788 : 744);
    }

    private static int SelectHatchPose(Span<byte> door, ReadOnlySpan<byte> image, int action)
    {
        var directory = HatchRom(image, 0x2F, 0xA000 + door[22] * 3, 3);
        int table = Word(directory, 0);
        int offset = Word(HatchRom(image, directory[2], table + 2 * action, 2), 0);
        int cursor = (ushort) (table + offset);
        var cell = HatchRom(image, directory[2], cursor, 3);
        door[19] = cell[0];
        door[15] = cell[1];
        door[23] = (byte) (cell[2] | 128);
        PutHatchWord(door, 20, cursor);
        return HatchPageClocks(cursor);
    }

    private static int TerrainCell(int x, int y) =>
        ((y & 0xF0) << 1) + ((x & 0xF0) >> 3);

    private static byte HatchTile(ReadOnlySpan<byte> ram, ReadOnlySpan<byte> image, int x, int y)
    {
        int page = 0xE800 + ((y >> 8 & 31) << 5) + (x >> 8 & 31);
        int offset = (ushort)(ram[page] * 512 + TerrainCell(x, y));
        int tile = Word(ram, 0x2800 + offset);
        return HatchRom(image, ram[0x9C4], Word(ram, 0x9C2) + tile, 1)[0];
    }

    private static int HeldTail(ReadOnlySpan<byte> ram, int start, int end, int stride)
    {
        int clocks = 0;
        for (int a = start; a < end; a += stride)
        {
            if (ram[a] >= 128 || ram[a] != 0 && ram[a + 14] >= 128)
                throw new NotSupportedException("A live or visible held slot needs its own visit.");
            clocks += ram[a] == 0 ? 242 : 310;
        }
        return clocks;
    }
}
