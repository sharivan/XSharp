using System;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

/// <summary>USA X2 Giga window/color protocol ($08:9E7D..A5DB).
/// The byte buffers deliberately share a bank: row256 aliases other buffers.
/// This device-independent state is separate from Player motion and SNES lag.</summary>
[Serializable]
public sealed class X2GigaWindowControl
{
    private byte[] bank = new byte[65536];
    private byte[] registers = new byte[13], savedRegisters = new byte[13];
    private byte[] table = new byte[20], channels = new byte[14];
    private byte savedTmw, savedObjectLogic;
    private bool side;
    private ushort centerX, lineY;
    public int MappedOverflowReads
    {
        get; private set;
    }
    public bool Active
    {
        get; private set;
    }
    /// <summary>Shadows00C1..00CD. C4 is owned by the NMI HDMA scheduler and
    /// is not advanced by this controller.</summary>
    public ReadOnlySpan<byte> Registers => registers;
    public ReadOnlySpan<byte> Tables => table;
    public ReadOnlySpan<byte> Channels => channels;
    public byte MainWindowMask { get; private set;
    }
    public byte ObjectWindowLogic { get; private set;
    }
    public ReadOnlySpan<byte> Memory(int address, int count)
    {
        return bank.AsSpan(address, count);
    }

    /// <summary>Decode the two native HDMA streams into visible WH0/1 and
    /// WH2/3 rows. Disabled streams have empty bounds; their selectors are off.</summary>
    public void CopyWindowRows(Span<byte> first, Span<byte> second)
    {
        if (first.Length < 448 || second.Length < 448)
            throw new ArgumentException("Window output is too small.");
        Decode(0, first);
        Decode(1, second);
    }
    private void Decode(int stream, Span<byte> output)
    {
        for (int i = 0; i < 448; i += 2)
        {
            output[i] = 255;
            output[i + 1] = 0;
        }
        if (channels[stream * 7] == 0)
            return;
        bool indirect = (channels[stream * 7 + 1] & 64) != 0;
        int at = stream * 10, end = at + 10, row = 0;
        while (at < end && row < 224)
        {
            byte count = table[at++];
            if (count == 0)
                break;
            int rows = (count & 127) == 0 ? 128 : count & 127;
            bool repeat = (count & 128) != 0;
            int source = indirect ? table[at] | table[at + 1] << 8 : at;
            for (int i = 0; i < rows && row < 224; i++, row++)
            {
                int offset = (repeat ? i : 0) * 2;
                output[row * 2] = indirect ? bank[(source + offset) & 65535] : table[source + offset];
                output[row * 2 + 1] = indirect ? bank[(source + offset + 1) & 65535] : table[source + offset + 1];
            }
            at += indirect || !repeat ? 2 : rows * 2;
        }
    }

    public sealed record State(byte[] Bank, byte[] Registers, byte[] SavedRegisters, byte[] Tables, byte[] Channels,
        byte MainWindow, byte ObjectLogic, byte SavedMainWindow, byte SavedObjectLogic,
        bool Side, bool Active, ushort CenterX, ushort LineY, int OverflowReads);
    public State Snapshot => new((byte[]) bank.Clone(), (byte[]) registers.Clone(), (byte[]) savedRegisters.Clone(),
        (byte[]) table.Clone(), (byte[]) channels.Clone(), MainWindowMask, ObjectWindowLogic, savedTmw, savedObjectLogic, side, Active, centerX, lineY, MappedOverflowReads);
    public void Restore(State value)
    {
        if (value == null || value.Bank?.Length != 65536 || value.Registers?.Length != 13 || value.SavedRegisters?.Length != 13 ||
            value.Tables?.Length != 20 || value.Channels?.Length != 14 || value.OverflowReads < 0)
            throw new ArgumentException("Invalid Giga window state.");
        // Validate every enabled packet before mutating this instance. A corrupt
        // optional save extension must not escape later as a render-time index.
        for (int stream = 0; stream < 2; stream++)
        {
            if (value.Channels[stream * 7] == 0)
                continue;
            byte mode = value.Channels[stream * 7 + 1];
            if ((mode & 7) != 1)
                throw new ArgumentException("Unsupported window HDMA transfer mode.");
            bool indirect = (mode & 64) != 0;
            int at = stream * 10, end = at + 10, row = 0;
            while (at < end && row < 224)
            {
                byte count = value.Tables[at++];
                if (count == 0)
                    break;
                int rows = (count & 127) == 0 ? 128 : count & 127;
                int payload = indirect || (count & 128) == 0 ? 2 : rows * 2;
                if (at + payload > end)
                    throw new ArgumentException("Truncated window HDMA packet.");
                at += payload;
                row += rows;
            }
        }
        value.Bank.CopyTo(bank, 0);
        value.Registers.CopyTo(registers, 0);
        value.SavedRegisters.CopyTo(savedRegisters, 0);
        value.Tables.CopyTo(table, 0);
        value.Channels.CopyTo(channels, 0);
        MainWindowMask = value.MainWindow;
        ObjectWindowLogic = value.ObjectLogic;
        savedTmw = value.SavedMainWindow;
        savedObjectLogic = value.SavedObjectLogic;
        side = value.Side;
        Active = value.Active;
        centerX = value.CenterX;
        lineY = value.LineY;
        MappedOverflowReads = value.OverflowReads;
    }

    /// <summary>One-time source/context setup or restore. It imports data,
    /// never a CPU or ROM; normal hosts can start with cleared working buffers.</summary>
    public void Initialize(ReadOnlySpan<byte> shadow, byte mainWindowMask, byte windowLogic,
        ReadOnlySpan<byte> nativeBank, ReadOnlySpan<byte> indirectTables, ReadOnlySpan<byte> dmaChannels)
    {
        if (shadow.Length != 13 || nativeBank.Length != 65536 || indirectTables.Length != 20 || dmaChannels.Length != 14)
            throw new ArgumentException("Incomplete Giga presentation context.");
        shadow.CopyTo(registers);
        nativeBank.CopyTo(bank);
        indirectTables.CopyTo(table);
        dmaChannels.CopyTo(channels);
        MainWindowMask = mainWindowMask;
        ObjectWindowLogic = windowLogic;
        Active = side = false;
        centerX = lineY = 0;
        MappedOverflowReads = 0;
    }

    public void Step(byte phase, Vector player, int cameraX, int cameraY, byte radius, byte inner, byte timer, bool extendedWindows)
    {
        if ((phase is 2 or 4 or 12) && radius > 127)
            throw new ArgumentOutOfRangeException(nameof(radius), "Circle radii exceed the native attack's range.");
        if (phase == 12 && inner > 126)
            throw new ArgumentOutOfRangeException(nameof(inner), "The inner circle exceeds the native attack's range.");
        int px = player.X.Floor(), py = player.Y.Floor();
        switch (phase)
        {
            case 26:
                registers.CopyTo(savedRegisters, 0);
                savedTmw = MainWindowMask;
                savedObjectLogic = ObjectWindowLogic;
                Active = side = true;
                registers[0] &= 0xFB;
                MainWindowMask = registers[0];
                registers[1] = 0;
                registers[4] = registers[5] = extendedWindows ? (byte) 0x33 : (byte) 3;
                registers[7] = 0x20;
                registers[8] = 0x12;
                registers[9] = 0x7F;
                SetColor(8, 8, 8);
                channels[0] = channels[7] = 0;
                CopyConfig(0, 0);
                CopyTable(0, 0);
                FillWindow(0xB800, 0, 255);
                FillWindow(0xC640, 0, 255);
                break;
            case 2:
            case 4:
                Array.Clear(bank, 0xBA00, 254);
                Circle(0xBA00, radius);
                Plot(0xBA00, false, px, py, cameraX, cameraY);
                side = !side;
                if (phase == 2)
                    SetColor((byte) System.Math.Min(31, timer + 2), (byte) System.Math.Min(31, timer + 2), (byte) System.Math.Min(31, timer + 2));
                else
                {
                    SetColor((byte) System.Math.Min(31, timer + 1), (byte) ((registers[11] + 3) & 31), (byte) ((registers[12] + 4) & 31));
                    if (radius == 0)
                    {
                        lineY = unchecked((ushort) (System.Math.Max(0, (int) unchecked((short) (py - cameraY))) * 2));
                        CopyTable(0, 0);
                    }
                }
                break;
            case 8:
                WriteWindow(0xB800, lineY, Left((byte) centerX, radius), Right((byte) centerX, radius));
                if (radius + 16 > 255)
                {
                    SetColor(31, 31, 31);
                    registers[7] = 0xA0;
                    registers[4] = registers[5] = extendedWindows ? (byte) 0xBB : (byte) 0x0B;
                    ObjectWindowLogic = 8;
                    CopyConfig(1, 7);
                    CopyTable(2, 10);
                    FillWindow(0xC840, 255, 0);
                    FillWindow(0xCA40, 255, 0);
                }
                break;
            case 12:
                Array.Clear(bank, 0xBA00, 254);
                Array.Clear(bank, 0xCC40, 254);
                Circle(0xBA00, radius);
                Circle(0xCC40, inner);
                Plot(0xBA00, false, px, py, cameraX, cameraY);
                Plot(0xCC40, true, px, py, cameraX, cameraY);
                side = !side;
                break;
            case 14:
                registers[7] = 0x20;
                registers[4] = registers[5] = extendedWindows ? (byte) 0x33 : (byte) 3;
                channels[7] = 0;
                centerX = unchecked((ushort) (px - cameraX));
                CopyConfig(2, 0);
                CopyTable(4, 0);
                break;
            case 16:
                table[1] = table[4] = Left((byte) centerX, radius);
                table[2] = table[5] = Right((byte) centerX, radius);
                if (radius > (byte) centerX && (byte) centerX + radius > 255)
                {
                    foreach (int i in new[] { 0, 1, 4, 5, 7, 8, 9, 10, 11, 12 })
                        registers[i] = savedRegisters[i];
                    MainWindowMask = savedTmw;
                    ObjectWindowLogic = savedObjectLogic;
                    channels[0] = channels[7] = 0;
                    Active = false;
                }
                break;
            case 20:
                if (timer > 1)
                    SetColor((byte) (timer - 1), (byte) (timer - 1), (byte) (timer - 1));
                break;
        }
    }

    private void SetColor(byte red, byte green, byte blue)
    {
        registers[10] = red;
        registers[11] = green;
        registers[12] = blue;
    }
    private void CopyConfig(int index, int destination)
    {
        X2GigaCrushData.WindowConfigs.AsSpan(index * 7, 7).CopyTo(channels.AsSpan(destination));
    }

    private void CopyTable(int index, int destination)
    {
        X2GigaCrushData.WindowTables.AsSpan(index * 10, 10).CopyTo(table.AsSpan(destination));
    }

    private void FillWindow(int start, byte left, byte right)
    {
        for (int at = 0; at < 512; at += 2)
            WriteWindow(start, at, left, right);
    }
    private void WriteWindow(int start, int offset, byte left, byte right)
    {
        bank[unchecked((ushort) (start + offset))] = left;
        bank[unchecked((ushort) (start + offset + 1))] = right;
    }
    private static byte Left(byte center, byte extent)
    {
        return (byte) System.Math.Max(0, center - extent);
    }

    private static byte Right(byte center, byte extent)
    {
        return (byte) System.Math.Min(255, center + extent);
    }

    private void Circle(int start, byte radius)
    {
        if (radius == 0)
            return;
        int x = 0, y = radius, lower = 127 - radius, upper = 127;
        short error = (short) (3 - 2 * radius);
        while (y >= x)
        {
            bank[start + lower + 1] = (byte) x;
            bank[start + upper + 1] = (byte) y;
            // Preserve the second ADC's carry. At a signed-zero crossing this
            // differs by one from a textbook Bresenham implementation.
            int sum = unchecked((ushort) (error < 0 ? x * 4 : (x - y) * 4)) + unchecked((ushort) error);
            int add = error < 0 ? 6 : 10;
            if (error >= 0)
            {
                y--;
                lower++;
            }
            error = unchecked((short) ((sum & 65535) + add + (sum > 65535 ? 1 : 0)));
            x++;
            upper--;
        }
    }

    private void Plot(int scratch, bool inside, int px, int py, int cameraX, int cameraY)
    {
        centerX = unchecked((ushort) (px - cameraX));
        int top = System.Math.Clamp((int) unchecked((short) (py - cameraY)), 0, 224) * 2, bottom = top;
        int target = inside ? (side ? 0xCA40 : 0xC840) : (side ? 0xC640 : 0xB800);
        CopyTable(inside ? (side ? 3 : 2) : (side ? 1 : 0), inside ? 10 : 0);
        int index = 127;
        while (true)
        {
            int read = scratch + index;
            byte extent;
            if (read > 65535)
            {
                // Absolute indexed reads carry DB7F into mirrored LoROM80.
                // An underflowed X starts atFFFF and encounters the extracted
                // terminating zero before leaving these bounded source windows.
                var data = scratch == 0xBA00 ? X2GigaCrushData.WindowOverflowOuter : X2GigaCrushData.WindowOverflowInner;
                int offset = 65535 - index;
                if ((uint) offset >= data.Length)
                    throw new InvalidOperationException("Window overflow exceeded its reviewed source extent.");
                extent = data[offset];
                MappedOverflowReads++;
            }
            else
                extent = bank[read];
            if (extent == 0)
                break;
            WriteWindow(target, top, Left((byte) centerX, extent), Right((byte) centerX, extent));
            WriteWindow(target, bottom, Left((byte) centerX, extent), Right((byte) centerX, extent));
            if (top != 0)
                top -= 2;
            if (bottom != 512)
                bottom += 2;
            index = unchecked((ushort) (index - 1));
        }
        while (true)
        {
            WriteWindow(target, top, 255, 0);
            WriteWindow(target, bottom, 255, 0);
            // A588 returns the bottom INC flags until bottom was already0200;
            // only that branch loads top for the caller's BNE. Even top0 must
            // finish the bottom tail and write the aliased row256 once.
            bool bottomWasFull = bottom == 512;
            if (top != 0)
                top -= 2;
            if (bottom != 512)
                bottom += 2;
            if (bottomWasFull && top == 0)
                break;
        }
    }
}
