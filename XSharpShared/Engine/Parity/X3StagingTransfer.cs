using System;
using System.Buffers.Binary;
using System.IO;

namespace XSharp.Engine.Parity;

internal enum X3StagingBoundary { UploadBudget, ScriptMarker, NextResource, Released }

internal sealed record X3StagingTransfer(X3StagingBoundary Boundary, int CpuMasterCycles, int Record,
    int Script, int Source, int Consumed, int Destination, byte Attributes, byte Budget, byte Palette,
    ReadOnlyMemory<byte> Queue);

internal ref partial struct X3TaskReturnClock
{
    private static int ReadObjectWord(ReadOnlySpan<byte> bytes, int at) =>
        BinaryPrimitives.ReadUInt16LittleEndian(bytes[at..]);

    // $B239: slot six finished, so $40 owns this visit. Inside $B2DB
    // the extra saves move the suspended stack and preserve both the
    // group cursor and the script row. The old queue cursor is not live.
    private X3StagingTransfer TransferObject(ReadOnlySpan<byte> image, byte[] state)
    {
        bool nested = Word(0x44) == 0x16C;
        int top = nested ? 0x16C : 0x174;
        if (Word(0x40) != 0x0102 || Word(0x42) != 0xB1FC || Word(0x44) != top || Word(0x46) != 0x17F ||
            memory[0x90] != 0 || memory[0xF5] != 0 || (memory[top + 1] & 0x3C) != 0x24 ||
            Word(top + 6) != 0xB294 || memory[top + 8] != 8 || memory[0x17F] != 6 ||
            (nested ? Word(0x17D) != 0xB249 || Word(0x175) is not (0xB31E or 0xB330) :
                Word(0x17D) is not (0xB238 or 0xB27D)) || (memory[0xA4] & 7) != 0)
            throw new NotSupportedException("Expected a suspended loader with a free staging worker.");

        var (start, end) = StagingGroup(image);
        int cursor = Word(nested ? 0x17B : 0x178);
        bool release = Word(0x17D) == 0xB27D;
        var saved = new ObjectProgress(cursor, memory[0x98], Word(0xEE), Word(0xF0), Word(0x48), memory[0x4A],
            nested ? Word(0x16E) : 0, nested && Word(0x175) == 0xB330, Word(0xF9));
        if (nested && saved.Script == 0)
            throw new NotSupportedException("Missing object script continuation.");
        return TransferObject(image, state, start, end, saved, release);
    }

    private readonly record struct ObjectProgress(int Cursor, int Request, int Source, int Consumed, int Destination,
        byte Attributes, int Script, bool Marker, int Produced);

    private static X3StagingTransfer TransferObject(ReadOnlySpan<byte> image, byte[] state,
        int start, int end, ObjectProgress saved, bool release)
    {
        int cursor = saved.Cursor;
        bool nested = saved.Script != 0;
        if (cursor < start || cursor > end || (cursor - start) % 6 != 0 || (cursor == end) != release)
            throw new NotSupportedException("The loader is not at a transfer or group terminator.");
        if (release)
            return new(X3StagingBoundary.Released, 22 + 216, cursor, 0, saved.Source, saved.Consumed,
                saved.Destination, saved.Attributes, state[0x1F38], state[0xA1], ReadOnlyMemory<byte>.Empty);

        var record = image.Slice(ObjectDirectory + cursor, 6);
        int request = record[0], destination = ReadObjectWord(record, 1);
        int source = 0;
        for (int at = start; at < cursor; at += 6)
            source += X3StagingWorker.Lookup(image, image[ObjectDirectory + at]).Length;
        int length = X3StagingWorker.Lookup(image, request).Length;
        if (saved.Request != request || saved.Produced != source + length || destination == 0x8000 ||
            nested && (saved.Source != source || saved.Destination != destination))
            throw new NotSupportedException("Expected the matching staged resource and VRAM destination.");

        // $08:D7C9 contains word offsets relative to the same directory.
        var bank = image[0x38000..0x48000];
        const int table = 0xD7C9;
        int size = ReadObjectWord(bank, table);
        int first = ReadObjectWord(bank, table + 2 * request);
        if ((size & 1) != 0 || 2 * request >= size || first < size || table + first >= bank.Length)
            throw new InvalidDataException("Invalid object transfer directory.");
        int script = table + first;
        // Check the entire script even if the first operation will yield.
        // A missing terminal flag must not become a later resource's row.
        int limit = bank.Length;
        for (int at = 0; at < size; at += 2)
        {
            int other = table + ReadObjectWord(bank, table + at);
            if (other > script) limit = System.Math.Min(limit, other);
        }
        bank = bank[..limit];
        int total = 0;
        for (int at = script; ;)
        {
            var row = ObjectRow(bank, at);
            total += row.Units * 16;
            if (total > length)
                throw new InvalidDataException("Object script exceeds the staged bytes.");
            if (row.Last) break;
            at += row.Size;
        }

        bool marker = saved.Marker;
        int next = nested ? saved.Script : script;
        int consumed = 0;
        while (script < next)
        {
            var previous = ObjectRow(bank, script);
            if (previous.Last) throw new InvalidDataException("Object cursor follows the terminal row.");
            consumed += previous.Units * 16;
            script += previous.Size;
        }
        if (script != next || consumed >= length || nested && saved.Consumed != consumed)
            throw new NotSupportedException("Inconsistent object script position.");

        // $B31F reloads the shared cursor before testing the budget.
        // $B331 retries the same marker until the next row can be written.
        int cpu = !nested ? 40 + 170 + 674 : marker ? 0 : 96;
        int original = state[0xA4];
        byte attributes = saved.Attributes;
        X3StagingBoundary stop;
        while (true)
        {
            var row = ObjectRow(bank, script);
            if (marker && !row.Marker)
                throw new NotSupportedException("The resumed script marker is missing.");
            if (state[0x1F38] >= 0x40)
            {
                cpu += (marker ? 70 : 64) + 46;
                stop = marker ? X3StagingBoundary.ScriptMarker : X3StagingBoundary.UploadBudget;
                break;
            }
            if (!marker && row.Marker)
            {
                cpu += 70 + 70 + 46;
                stop = X3StagingBoundary.ScriptMarker;
                break;
            }
            cpu += marker ? 152 : 70 + 76;
            marker = false;
            int bytes = row.Units * 16;
            if (state[0xA4] >= 248)
                throw new InvalidDataException("Object transfer exceeds the queue.");

            // $B33F writes a complete eight-byte record after the earlier
            // sprite transfers. The budget counts pairs of sixteen-byte units.
            var entry = state.AsSpan(0x500 + state[0xA4], 8);
            entry[0] = 0x80;
            BinaryPrimitives.WriteUInt16LittleEndian(entry[1..], unchecked((ushort)(destination + row.Page * 256)));
            BinaryPrimitives.WriteUInt16LittleEndian(entry[3..], (ushort)bytes);
            BinaryPrimitives.WriteUInt16LittleEndian(entry[5..], (ushort)(source + consumed));
            entry[7] = 0x7F;
            state[0xA4] += 8;
            state[0x1F38] += (byte)(row.Units >> 1);
            consumed += bytes;
            script += row.Size;
            if (!row.Last)
            {
                cpu += 1092;
                continue;
            }

            // $B398..B24A, apply the palette program, publish $4A and
            // advance X by one record before the ordinary loader yield.
            cpu += 1452 + 422 + ObjectPalette(image, ReadObjectWord(record, 3), record[5]) + 348;
            attributes = (byte)((destination >> 12) | (record[5] >> 3));
            state[0xA1] = 1;
            cursor += 6;
            script = 0;
            stop = X3StagingBoundary.NextResource;
            break;
        }
        return new(stop, cpu + 88, cursor, script, source, consumed, destination, attributes,
            state[0x1F38], state[0xA1], state.AsSpan(0x500 + original, state[0xA4] - original).ToArray());
    }

    private static (int Size, bool Marker, int Units, int Page, bool Last) ObjectRow(ReadOnlySpan<byte> bank, int at)
    {
        if (at >= bank.Length)
            throw new InvalidDataException("Unterminated object transfer.");
        bool marker = bank[at] == 0xFF;
        if (marker) at++;
        if (at + 2 > bank.Length || bank[at] is 0 or 0xFF)
            throw new InvalidDataException("Invalid object transfer row.");
        return (marker ? 3 : 2, marker, bank[at], bank[at + 1] & 127, bank[at + 1] >= 128);
    }

    // $01:804A looks up $06:8180,Y. Only row lengths affect timing.
    // Check both address ranges without reading or storing colour words.
    private static int ObjectPalette(ReadOnlySpan<byte> image, int offset, int adjustment)
    {
        if ((offset & 1) != 0 || offset >= 512)
            throw new InvalidDataException("Invalid object palette offset.");
        int pointer = ReadObjectWord(image, 0x30180 + offset);
        int clocks = 500;
        for (; pointer is >= 0x8380 and <= 0xFFFF; pointer += 4)
        {
            int at = 0x28000 + pointer;
            int count = image[at];
            if (count == 0) return clocks + 248;
            if (pointer > 0xFFFC || adjustment + image[at + 3] + count > 256)
                throw new InvalidDataException("Invalid object palette row.");
            int first = ReadObjectWord(image, at + 1);
            if (first < 0x8000 || first + 2 * count > 0x10000 || 0x58000 + first + 2 * count > image.Length)
                throw new InvalidDataException("Object palette source leaves bank $0C.");
            clocks += 532 + count * 234 - 6 + 22;
        }
        throw new InvalidDataException("Invalid or unterminated object palette program.");
    }
}
