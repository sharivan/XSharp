using System;
using System.Buffers.Binary;
using System.Collections.Generic;

namespace XSharp.Engine.Parity;

/// <summary>
/// Lengths consumed from $A4 by the ordinary X3 NMI. A tile upload
/// uses a separate cursor at $A6. No tile or pixel data is copied here.
/// </summary>
internal sealed class X3ObjectUploadQueue
{
    private readonly List<ushort> sizes = new();
    public IReadOnlyList<ushort> Sizes => sizes;
    public int Cursor => sizes.Count * 8;
    // $04:BCF1 adds whole 32-byte units per pose packet to $1F38.
    // The general $00:872F list only changes the upload cursor.
    public byte PoseUnits { get; private set; }

    private void Append(int bytes)
    {
        if (bytes == 0)
            throw new NotSupportedException("A zero length requests a 64 KiB DMA.");
        if (Cursor == 248)
            throw new NotSupportedException("An X3 upload would wrap the $A4 cursor.");
        sizes.Add(checked((ushort)bytes));
    }

    private static int Word(ReadOnlySpan<byte> bank, int at)
    {
        if (bank.Length != 0x8000 || at is < 0x8000 or >= 0xFFFF)
            throw new NotSupportedException("Expected a full bank and an in-bank X3 upload word.");
        return BinaryPrimitives.ReadUInt16LittleEndian(bank[(at - 0x8000)..]);
    }

    // $04:BCA2 after the pose gate. The first byte gives the number of
    // 16-byte units. $1F38 discards the low bit and cannot recover this size.
    public void AppendPose(ReadOnlySpan<byte> bank05, ushort table, byte image)
    {
        if (table < 0x8000) throw new NotSupportedException("Expected a pose directory in bank $05.");
        int record = table + Word(bank05, table + 2 * (image & 127));
        if (record > 0xFFFF) throw new NotSupportedException("Pose list leaves bank $05.");
        record -= 0x8000;
        if (bank05[record] == 0) return;
        for (; record <= bank05.Length - 6; record += 6)
        {
            Append(bank05[record] << 4);
            PoseUnits = unchecked((byte)(PoseUnits + (bank05[record] >> 1)));
            if ((bank05[record + 5] & 128) != 0) return;
        }
        throw new NotSupportedException("Unterminated pose list in bank $05.");
    }

    // $00:872F. Y is a byte offset into the directory. An odd length ends
    // the list. $879E splits a crossing at $10000, excluding an exact end.
    public void AppendRequest(ReadOnlySpan<byte> bank06, byte offset)
    {
        int start = Word(bank06, 0x97AD + offset);
        for (int y = 0; y < 256; y += 7)
        {
            int count = Word(bank06, start + y);
            if ((count & 1) != 0) return;
            int source = Word(bank06, start + y + 4);
            int toEdge = 0x10000 - source;
            if (count > toEdge)
            {
                Append(toEdge);
                count -= toEdge;
            }
            Append(count);
        }
        throw new NotSupportedException("Unterminated upload request in bank $06.");
    }

    // Only the consumer-visible byte counts belong to this clock.
    public void WriteLengths(Span<byte> memory)
    {
        if (memory.Length != 8192)
            throw new ArgumentException("Expected X3 low WRAM.", nameof(memory));
        memory[0xA4] = (byte)Cursor;
        for (int i = 0; i < sizes.Count; i++)
            BinaryPrimitives.WriteUInt16LittleEndian(memory[(0x503 + 8 * i)..], sizes[i]);
    }
}
