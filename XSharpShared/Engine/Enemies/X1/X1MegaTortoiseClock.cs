using System;
using System.Buffers.Binary;

namespace XSharp.Gameplay.X1;

/// <summary>Controller-owned animation cells of X1 assembly $98. Two visually
/// equal cells can select different actions. The $AF:E172 program directory
/// is shared by enemy $5B and projectile $25.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1MegaTortoiseClock
{
    private readonly record struct Cell(ushort Cursor, byte Ticks, byte Image, byte Flags = 0);

    // Semantic timing metadata only. The renderer uses the existing sheet.
    private static readonly Cell[] Cells =
    [
        new(0xE180, 6, 0), new(0xE183, 6, 1, 128),
        new(0xE188, 8, 2), new(0xE18B, 8, 3, 128),
        new(0xE190, 12, 6), new(0xE193, 1, 5, 1), new(0xE196, 5, 5),
        new(0xE199, 30, 4), new(0xE19C, 1, 7, 2), new(0xE19F, 5, 7),
        new(0xE1A2, 11, 6), new(0xE1A5, 127, 6, 128),
        new(0xE1B8, 3, 12), new(0xE1BB, 4, 13), new(0xE1BE, 8, 14, 128),
        new(0xE1C3, 8, 12, 128),
        new(0xE1C8, 8, 15), new(0xE1CB, 9, 16), new(0xE1CE, 8, 15), new(0xE1D1, 9, 17, 128)
    ];

    private int index;
    public ushort ScriptAddress => Cells[index].Cursor;
    public byte Remaining { get; private set; }
    public byte Frame => Cells[index].Image;
    public byte Flags => Cells[index].Flags;

    internal void Select(int program)
    {
        index = program switch
        {
            0 => 0, 1 => 2, 2 => 4, 4 => 12, 5 => 15, 6 => 16,
            _ => throw new ArgumentOutOfRangeException(nameof(program))
        };
        Remaining = Cells[index].Ticks;
    }

    internal void Advance()
    {
        if (--Remaining != 0) return;
        // $84:8EEA follows a relative branch on the final cell of each loop.
        index = ScriptAddress switch
        {
            0xE183 => 0, 0xE18B => 2, 0xE1A5 => 11, 0xE1BE => 12,
            0xE1C3 => 15, 0xE1D1 => 16, _ => index + 1
        };
        Remaining = Cells[index].Ticks;
    }

    internal bool RestoreBody(ReadOnlySpan<byte> row)
    {
        int cursor = BinaryPrimitives.ReadUInt16LittleEndian(row[20..]);
        // The short phase-six transition only sees the first cell of
        // program 1. Both terminal flags hand off immediately at $87:ECE4.
        bool valid = row[1] switch
        {
            2 => cursor is 0xE180 or 0xE183,
            4 => cursor is 0xE188 or 0xE18B,
            6 => cursor == 0xE188 || cursor is >= 0xE190 and <= 0xE1A2,
            _ => false
        };
        if (!valid) return false;
        int cell = Array.FindIndex(Cells, candidate => candidate.Cursor == cursor);
        if (cell < 0 || row[19] == 0 || row[19] > Cells[cell].Ticks || row[15] != Cells[cell].Flags ||
            (row[23] & 127) != Cells[cell].Image)
            return false;
        index = cell;
        Remaining = row[19];
        return true;
    }
}
