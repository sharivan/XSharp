using System.Buffers.Binary;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Optional CPU-side X2 Mode 1 display memories. This follows ordinary
/// sprite uploads, weapon palettes and two streaming 16-pixel cell maps.
/// The observer neither advances the clock nor writes to the source state.
/// </summary>
internal sealed class X2Mode1VideoMemory
{
    private readonly ReadOnlyMemory<byte> image;
    private readonly byte[] tiles, colors, staging;
    private byte selectedWeapon;

    internal ReadOnlySpan<byte> Vram => tiles;
    internal ReadOnlySpan<byte> Cgram => colors;

    internal X2Mode1VideoMemory(ReadOnlyMemory<byte> image, ReadOnlySpan<byte> vram,
        ReadOnlySpan<byte> cgram, ReadOnlySpan<byte> paletteShadow)
    {
        if (vram.Length != 65536 || cgram.Length != 512 || paletteShadow.Length != 512)
            throw new ArgumentException("Expected full VRAM, CGRAM and the $0300 palette buffer.");
        this.image = image;
        tiles = vram.ToArray();
        colors = cgram.ToArray();
        staging = paletteShadow.ToArray();
    }

    private ReadOnlySpan<byte> Source(int address, int length)
    {
        int low = address & 0x7FFF;
        int offset = ((address >> 16) & 0x7F) * 0x8000 + low;
        if ((uint)address > 0xFFFFFF || (address & 0x408000) != 0x8000 ||
            length <= 0 || length > 0x8000 - low || length > image.Length - offset)
            throw new InvalidDataException("Expected a bounded X2 LoROM transfer.");
        return image.Span.Slice(offset, length);
    }

    private ushort Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(Source(address, 2));

    internal void StageColors(ushort source, int destination, int words)
    {
        if ((uint)destination >= staging.Length || words <= 0 || words > (staging.Length - destination) / 2)
            throw new InvalidDataException("Palette write leaves the X2 color buffer.");
        Source(0x050000 + source, 2 * words).CopyTo(staging.AsSpan(destination));
    }

    // $01:8000 doubles just the low byte of X. $01:8011 enters
    // with zero bias. The row's own index is then doubled in 16 bits.
    internal void StageProgram(ushort selector, byte bias)
    {
        if (selector > 0xFFFE - 0x817A)
            throw new InvalidDataException("Palette selector leaves the X2 program bank.");
        int pointer = Word(0x06817A + selector);
        while (true)
        {
            int start = 0x060000 + pointer;
            int count = Source(start, 1)[0];
            if (count == 0) return;
            var row = Source(start, 4);
            StageColors(BinaryPrimitives.ReadUInt16LittleEndian(row[1..]),
                2 * row[3] + ((2 * bias) & 255), count);
            pointer += 4;
        }
    }

    // $08:BF8E updates the icon and $08:BF9D writes the normal player
    // row. The latter is also the row restored between charge flashes.
    internal void StageWeapon(byte weapon)
    {
        if (weapon > 20 || (weapon & 1) != 0) throw new ArgumentOutOfRangeException(nameof(weapon));
        selectedWeapon = weapon;
        StageProgram((ushort)(0x40 + weapon), 0x30);
        StageBuster();
    }

    // $08:BE18 selects a program before +$82 toggles. An unlit
    // buster or a later $08:C411 restore selects the ordinary row.
    internal void StageBuster(byte? applied = null)
    {
        if (applied is not (null or 0 or 2 or 4 or 6))
            throw new ArgumentOutOfRangeException(nameof(applied));
        ushort selector = applied.HasValue ? Word(0x06AF88 + applied.Value) : (ushort)0;
        if (selector == 0) StageProgram((ushort)(0x100 + selectedWeapon), 0);
        else StageProgram(selector, 0x10);
    }

    // $7E:2043 grants $A1 precedence over $A2. The latter copies
    // 48 colors starting at index $90, including the other two rows.
    internal void Upload(ReadOnlySpan<X2SpriteTileTransfer> transfers, bool fullPalette,
        bool playerPalette, ushort decodedBase, ReadOnlySpan<byte> decoded)
    {
        foreach (var entry in transfers)
        {
            int destination = 2 * entry.DestinationWord;
            if (entry.VramIncrement != 0x80 || entry.ByteCount == 0 || destination + entry.ByteCount > tiles.Length)
                throw new NotSupportedException("Expected a contiguous in-range VRAM upload.");
            ReadOnlySpan<byte> data;
            if ((entry.SourceAddress >> 16) == 0x7F)
            {
                int source = entry.SourceAddress & 0xFFFF;
                int offset = source - decodedBase;
                if (offset < 0 || source + entry.ByteCount > 65536 || offset + entry.ByteCount > decoded.Length)
                    throw new InvalidDataException("Transfer leaves the decoded X2 resource.");
                data = decoded.Slice(offset, entry.ByteCount);
            }
            else
                data = Source(entry.SourceAddress, entry.ByteCount);
            data.CopyTo(tiles.AsSpan(destination));
        }
        if (fullPalette)
            staging.CopyTo(colors, 0);
        else if (playerPalette)
            staging.AsSpan(0x120, 96).CopyTo(colors.AsSpan(0x120));
    }

    // $00:B3A9/B3B7 select the entering edge on an eight-pixel
    // crossing. The packet writers operate on complete 16-pixel cells.
    internal void Stream(ushort previousX, ushort previousY, ushort x, ushort y,
        bool background, int definitions, Func<bool, ushort, ushort, ushort> readMap)
    {
        int dx = X2CameraTileQueue.Difference(previousX, x);
        int dy = X2CameraTileQueue.Difference(previousY, y);
        if (dx != 0)
        {
            ushort column = unchecked((ushort)(dx < 0 ? x + 256 : x));
            for (int i = 0; i < 16; i++)
                Cell(column, unchecked((ushort)(y + 16 * i)));
        }
        if (dy != 0)
        {
            ushort row = unchecked((ushort)(dy < 0 ? y + 232 : y));
            for (int i = 0; i < 18; i++)
                Cell(unchecked((ushort)(x + 16 * i)), row);
        }

        void Cell(ushort left, ushort top)
        {
            // $B449 and $B560 wrap the 64 by 32 tilemap as two
            // consecutive 32 by 32 screens, with the columns first.
            int at = (background ? 0xB000 : 0xA000) + ((left & 256) << 3)
                + ((top & 240) << 3) + ((left & 240) >> 2);
            int index = readMap(background, (ushort)(left & 0xFFF0), (ushort)(top & 0xFFF0));
            var cell = Source(checked(definitions + 8 * index), 8);
            cell[..4].CopyTo(tiles.AsSpan(at));
            cell[4..].CopyTo(tiles.AsSpan(at + 64));
        }
    }
}
