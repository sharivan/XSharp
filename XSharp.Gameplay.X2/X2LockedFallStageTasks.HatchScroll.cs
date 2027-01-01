namespace XSharp.Gameplay.X2;

public sealed partial class X2LockedFallStageTasks
{
    // $B560..B699 takes the row below the viewport from each map page.
    // The camera planner has already split the row into pairs of DMA sizes.
    // Keep both the descriptors and their payloads in WRAM until the NMI.
    internal static void WriteHatchRow(Span<byte> ram, ReadOnlySpan<byte> image,
        int x, int y, bool background, ReadOnlySpan<byte> sizes)
    {
        int row = y + 0xE8;
        int bank = background ? 0x9C8 : 0x9C5;
        int head = Word(ram, 0xA6);
        for (int i = 0; i < sizes.Length; i += 2)
        {
            int column = (x & 0xF0) >> 3;
            int length = sizes[i];
            int page = (background ? 0xEC00 : 0xE800) + ((row >> 8 & 31) << 5) + (x >> 8 & 31);
            int table = (background ? Word(ram, 0x1FE8) : 0x2800) + 512 * ram[page];
            int source = table + ((row & 0xF0) << 1) + column;
            int dest = (background ? 0x5800 : 0x5000) + ((x & 0x100) << 2) + ((row & 0xF0) << 2) + column;
            int top = 0xF000 + head, bottom = top + 4 + length;
            ram[top] = ram[bottom] = 128;
            PutHatchWord(ram, top + 1, dest);
            PutHatchWord(ram, bottom + 1, dest + 32);
            ram[top + 3] = ram[bottom + 3] = (byte) length;
            for (int offset = 0; offset < length; offset += 4)
            {
                int tile = Word(ram, bank) + Word(ram, source) * 8;
                source += 2;
                var block = HatchRom(image, ram[bank + 2], tile, 8);
                block[..4].CopyTo(ram[(top + 4 + offset)..]);
                block[4..].CopyTo(ram[(bottom + 4 + offset)..]);
                PutHatchWord(ram, 0x1C, tile + 8);
            }
            PutHatchWord(ram, 2, row);
            PutHatchWord(ram, 4, 0);
            PutHatchWord(ram, 6, 0);
            PutHatchWord(ram, 0xE, table);
            PutHatchWord(ram, 0x10, dest);
            PutHatchWord(ram, 0x14, page);
            PutHatchWord(ram, 0x18, source);
            PutHatchWord(ram, 0x20, top);
            PutHatchWord(ram, 0x24, bottom);
            head += 8 + 2 * length;
            x += 4 * length;
        }
        PutHatchWord(ram, 0xA6, head);
    }

    private static X2TriggerPlacementBuffer HeldPlacements(byte[] ram)
    {
        ushort occupied = 0;
        for (int slot = 0; slot < 15; slot++)
            if (Word(ram, 0xD18 + 64 * slot) != 0)
                occupied |= (ushort) (1 << slot);
        ushort triggers = 0;
        for (int slot = 0; slot < 16; slot++)
            if (Word(ram, 0x1D18 + 16 * slot) != 0)
                triggers |= (ushort)(1 << slot);
        return new X2TriggerPlacementBuffer(triggers, occupied)
        {
            HatchLinks = ram.AsMemory(0xFA02, 0x10000 - 0xFA02)
        };
    }

    // $DD57..DD98 publishes just the new header, integer coordinates,
    // selector and link. The enemy cannot run while the hatch owns X.
    private static void PublishHatchPlacements(Span<byte> ram, X2TriggerPlacementBuffer placements)
    {
        // The search may reserve a splitter or camera lock on the way
        // to the hatch. Item initialization still belongs to the next scan.
        int count = placements.PendingEnemies.Count + placements.Added.Count;
        var items = placements.ItemSlots;
        for (int offset = 0; offset < items.Length; offset += 48)
        {
            if (items[offset] == 0 || ram[0x1518 + offset] != 0)
                continue;
            if (Word(items, offset + 10) != 0x8006)
                throw new NotSupportedException("Expected a placed hatch in the item pool.");
            count++;
            ram[Word(items, offset + 12)] = 1;
            items.Slice(offset, 48).CopyTo(ram[(0x1518 + offset)..]);
        }
        if (placements.AllocationCount != count)
            throw new NotSupportedException("Unexpected allocation during the hatch ride.");
        foreach (var actor in placements.Added)
        {
            int dest = 0x1D18 + actor.Slot * 16;
            ram[actor.PlacementAddress] = ram[dest] = 1;
            PutHatchWord(ram, dest + 5, actor.X);
            PutHatchWord(ram, dest + 8, actor.Y);
            ram[dest + 10] = actor.Id;
            ram[dest + 11] = actor.Packed;
            PutHatchWord(ram, dest + 12, actor.PlacementAddress);
        }
        foreach (var actor in placements.PendingEnemies)
        {
            int dest = 0xD18 + actor.Slot * 64;
            ram[actor.PlacementAddress] = ram[dest] = 1;
            PutHatchWord(ram, dest + 5, actor.X);
            PutHatchWord(ram, dest + 8, actor.Y);
            ram[dest + 10] = actor.Id;
            ram[dest + 11] = actor.Subtype;
            PutHatchWord(ram, dest + 12, actor.PlacementAddress);
        }
    }
}
