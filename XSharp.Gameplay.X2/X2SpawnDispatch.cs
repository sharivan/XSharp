using System.Buffers.Binary;

namespace XSharp.Gameplay.X2;

/// <summary>
/// First $CEA4 call for an ordinary healthy X2 USA entrance with an empty
/// player slot, unmodified controls, initial buster and resident program.
/// The controller has already mapped $0A0E and $0A12. An unmapped NMI
/// never consumes an edge here. No command or tile payload is read.
/// </summary>
internal readonly record struct X2SpawnDispatch(byte Weapon, int SwitchCycles, int IntrinsicMasterCycles,
    X2PlayerAnimationState Animation, X2GraphicsTransferQueue Queue)
{
    // Fixed followers occupy $0AE8, $0B08 and $0B28. The helmet
    // changes X's own sheet and never takes a fourth slot.
    internal byte ArmorSlots { get; init; }

    internal static X2SpawnDispatch Measure(X2MainControllerWork input, ushort inventory,
        ReadOnlySpan<byte> bank06, byte equipment, byte cooldown = 0, byte stock = 0, X2GraphicsTransferQueue? queue = null)
    {
        queue ??= new X2GraphicsTransferQueue();
        (byte weapon, int selector) = Select(input, inventory, bank06, cooldown, stock, queue);
        var animation = new X2PlayerAnimationClock();
        animation.Set(0x6F); // $22/00 requests $2F:A49E.
        var graphics = new X2SpriteGraphicsControl();
        var update = graphics.Step(animation.State.FrameFlags, false, 0, 0x9609, 0, X2PlayerGraphicsData.Bank05);
        animation.ApplyGraphicsUpdate(update.FrameFlags);
        queue.Append(update.Transfers);

        // $08:C43E, C452 and C475 test the selected offset during the
        // entry update, before the charge counter can run. Bubble Splash's
        // repeat timer starts at zero and wraps if fire is held.
        int fire = FireWork(weapon, input.Held);
        const int lead = 4744; // $CEA4..$08:946D
        // $08:9470..$CEA8 includes both image transfers and the
        // per-piece initialization paths. The upper bits are unrelated.
        byte followers = (byte)((equipment >> 1) & 7);
        int tail = 10668 + 40 * (equipment & 1) + 228 * System.Numerics.BitOperations.PopCount((uint)followers);
        return new(weapon, selector, lead + selector + tail + fire, animation.State, queue) { ArmorSlots = followers };
    }

    internal static int FireWork(byte weapon, ushort held) => weapon switch
    {
        0x04 => (held & 0x4000) != 0 ? 230 : 62,
        0x06 or 0x0C => 46,
        _ => 0
    };

    internal static (byte Weapon, int Clocks) Select(X2MainControllerWork input, ushort inventory,
        ReadOnlySpan<byte> bank06, byte cooldown, byte stock, X2GraphicsTransferQueue queue, byte current = 0)
    {
        // JSR through RTS at $08:BECC. A positive +$AB consumes this
        // visit even when the decrement reaches zero.
        if (cooldown != 0) return (current, 178);
        if ((input.Pressed & 0x30) == 0) return (current, 740);
        const int enter = 46 + 478 + 42; // call, initial gates through $BF09, return
        int cycles = enter;
        int index = current >> 1;
        if ((input.Held & 0x30) == 0x30)
        {
            cycles += 146; // $BF15 -> $BF38
            index = 0;
        }
        else if ((input.Pressed & 0x20) != 0)
        {
            cycles += 202; // $BF1D
            while (true)
            {
                if (index == 1)
                {
                    cycles += 84;
                    index = 0;
                    break;
                }
                cycles += index == 0 ? 120 : 166;
                index = index == 0 ? 10 : index - 1;
                if ((inventory & (1 << index)) != 0)
                {
                    cycles += 84;
                    break;
                }
                cycles += 100;
            }
        }
        else
        {
            cycles += 240; // $BF45
            while (true)
            {
                if (index == 10)
                {
                    cycles += 68;
                    index = 0;
                    break;
                }
                index++;
                if ((inventory & (1 << index)) != 0)
                {
                    cycles += 228;
                    break;
                }
                cycles += 234;
            }
        }

        byte weapon = (byte)(2 * index);
        if (index == 0)
        {
            cycles += 100;
            queue.PostSelection([], false);
        }
        else
        {
            // $BF56..$BF7D. With no stock, $BD44 resets the charge and
            // restores the old palette. The descriptor cursor is in bytes.
            cycles += 46 + 30 + (stock == 0 ? 16 + 5964 + 90 : 22);
            cycles += 32 + 30 + 14 + 16 + 14;
            var transfers = ReadTransfers(bank06, weapon, out int request);
            queue.PostSelection(transfers, stock == 0);
            cycles += request + 32 + 14 + 16 + 32;
        }
        // Both paths load the body and player palettes, even on L+R.
        queue.Video?.StageWeapon(weapon);
        return (weapon, cycles + 210 + 5102 + 122 + 5026 + 132);
    }

    private static List<X2SpriteTileTransfer> ReadTransfers(ReadOnlySpan<byte> bank, byte weapon, out int cycles)
    {
        var (address, transfers) = bank.IsEmpty ? ResidentTransfers(weapon) : ReadTransferList(bank, weapon);
        cycles = 616;
        // $8713 reads four words per descriptor at Y, Y+2, Y+4 and
        // Y+6. A terminator still reads the first word. Each indirect
        // indexed access crossing the base page costs six clocks.
        int low = address & 255;
        for (int i = 0; i < transfers.Count; i++, low += 7)
        {
            cycles += 1128;
            for (int dy = 0; dy <= 6; dy += 2)
                if (low + dy >= 256) cycles += 6;
        }
        if (low >= 256) cycles += 6;
        return transfers;
    }

    // X2 USA $06:96A2 + twice the slot number. Keep the physical
    // addresses for page crossings and DMA. No tile payload is stored.
    private static (int Address, List<X2SpriteTileTransfer> Transfers) ResidentTransfers(byte weapon)
    {
        static X2SpriteTileTransfer Tile(ushort destination, int source, ushort bytes = 0x40) =>
            new(0x80, destination, source, bytes);
        static List<X2SpriteTileTransfer> Pair(int source) => [Tile(0x6280, source), Tile(0x6380, source + 0x40)];
        return weapon switch
        {
            2 => (0x9788, [Tile(0x6280, 0x2CC000), Tile(0x62F0, 0x2CC040, 0x120),
                Tile(0x6380, 0x2CC160), Tile(0x63C0, 0x2CC1A0, 0x180)]),
            4 => (0x97A5, Pair(0x2CC5E0)),
            6 => (0x97B4, Pair(0x2CE540)),
            8 => (0x97C3, Pair(0x2CD5E0)),
            10 => (0x97D2, Pair(0x2CDDC0)),
            12 => (0x97E1, Pair(0x2CECA0)),
            14 => (0x97F0, [Tile(0x6280, 0x2CF260), Tile(0x62A0, 0x2CF2A0, 0x120),
                Tile(0x6380, 0x2CF3C0), Tile(0x63A0, 0x2CF400, 0x120)]),
            16 => (0x980D, [.. Pair(0x2CFC60), Tile(0x6420, 0x2B8000, 0xC0)]),
            18 => (0x9823, [.. Pair(0x2CFBE0), Tile(0x62A0, 0x2B8F80, 0x1C0), Tile(0x63A0, 0x2B9140, 0x1C0)]),
            20 => (0x9840, [Tile(0x6280, 0x2B9300, 0x180), Tile(0x6380, 0x2B9480)]),
            _ => throw new ArgumentOutOfRangeException(nameof(weapon))
        };
    }

    private static (int Address, List<X2SpriteTileTransfer> Transfers) ReadTransferList(ReadOnlySpan<byte> bank, byte weapon)
    {
        if (bank.Length != 0x8000)
            throw new ArgumentException("Expected the upper half of X2 bank $06.", nameof(bank));
        int table = 0x1664 + 0x3E + weapon;
        int address = BinaryPrimitives.ReadUInt16LittleEndian(bank[table..]) - 0x8000;
        var transfers = new List<X2SpriteTileTransfer>(4);
        for (int y = 0; y < 256; y += 7)
        {
            if (address < 0 || address + y >= bank.Length - 1)
                throw new InvalidDataException("Weapon upload pointer leaves bank $06.");
            var entry = bank[(address + y)..];
            ushort bytes = BinaryPrimitives.ReadUInt16LittleEndian(entry);
            if ((bytes & 1) != 0 && transfers.Count > 0)
                return (address, transfers);
            if (entry.Length < 7 || transfers.Count == 29 || bytes == 0 || (bytes & 15) != 0)
                throw new InvalidDataException("Invalid X2 weapon upload list.");
            ushort dest = BinaryPrimitives.ReadUInt16LittleEndian(entry[2..]);
            int source = BinaryPrimitives.ReadUInt16LittleEndian(entry[4..]);
            if (source + bytes >= 0x10000)
                throw new NotSupportedException("Split-bank weapon uploads require the carry path.");
            transfers.Add(new(0x80, dest, source | (entry[6] << 16), bytes));
        }
        throw new InvalidDataException("Unterminated weapon uploads.");
    }
}
