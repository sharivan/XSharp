using System;

namespace XSharp.Graphics.Snes;

/// <summary>Decodes direct HDMA tables into per-scanline register values without an emulator.
/// The input is a bounded table, never a host memory pointer.</summary>
public static class SnesHdmaTable
{
    public static byte[] Decode(ReadOnlySpan<byte> table, int bytesPerTransfer, int lines = 224)
    {
        if (bytesPerTransfer is < 1 or > 4 || lines is < 1 or > 256)
            throw new ArgumentOutOfRangeException(nameof(bytesPerTransfer));
        byte[] result = new byte[bytesPerTransfer * lines];
        Span<byte> value = stackalloc byte[4];
        value.Clear();
        int position = 0, line = 0;
        while (line < lines)
        {
            if (position >= table.Length)
                throw new ArgumentException("Truncated HDMA line descriptor.", nameof(table));
            int descriptor = table[position++];
            if (descriptor == 0)
            {
                for (; line < lines; line++)
                    value[..bytesPerTransfer].CopyTo(result.AsSpan(line * bytesPerTransfer, bytesPerTransfer));
                break;
            }
            int count = descriptor & 127;
            if (count == 0)
                count = 128;
            bool transferEveryLine = (descriptor & 128) != 0;
            for (int offset = 0; offset < count && line < lines; offset++, line++)
            {
                if (offset == 0 || transferEveryLine)
                {
                    if (position + bytesPerTransfer > table.Length)
                        throw new ArgumentException("Truncated HDMA register data.", nameof(table));
                    table.Slice(position, bytesPerTransfer).CopyTo(value);
                    position += bytesPerTransfer;
                }
                value[..bytesPerTransfer].CopyTo(result.AsSpan(line * bytesPerTransfer, bytesPerTransfer));
            }
        }
        return result;
    }
}
