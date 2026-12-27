using System.Buffers.Binary;
using XSharp.Gameplay.X2;

namespace XSharp.Tests;

/// <summary>
/// Test-only X2 USA source adapter. Supply the unheadered, revision-checked
/// image from BootstrapGraphicsSource. Retain compressed slices in memory
/// only for running the existing decoder. Layout work needs counts alone.
/// </summary>
internal static class X2OpeningPointSourceReader
{
    public static X2OpeningPointSource Read(ReadOnlyMemory<byte> image) => Read(image, stage: 0);
    public static X2StageEntrySource ReadStageFive(ReadOnlyMemory<byte> image) => new(
        Read(image, stage: 5), image.Slice(5 * 0x8000, 0x8000), image.Slice(6 * 0x8000, 0x8000));

    private static X2OpeningPointSource Read(ReadOnlyMemory<byte> image, int stage)
    {
        ReadOnlySpan<byte> bank06 = image.Span.Slice(6 * 0x8000, 0x8000);
        ReadOnlySpan<byte> bank2A = image.Span.Slice(0x2A * 0x8000, 0x8000);
        const int points = 0x24C5;
        int index = stage == 0 ? 3 : 0;
        int point = points + Word(bank06, points + Word(bank06, points + 2 * stage) + 2 * index);
        if (stage == 0)
        {
            if (point != 0x25BA || Word(bank06, point) != 0 || Word(bank06, point + 2) != 0 ||
                Word(bank06, point + 8) != 0x1000 || Word(bank06, point + 10) != 0x600 ||
                Word(bank06, point + 12) != 0 || bank06[point + 28] != 0x10)
                throw new InvalidDataException("Unexpected first opening point selectors or camera.");
        }
        else if (point != 0x2826 || Word(bank06, point) != 0 || Word(bank06, point + 2) != 0x200 ||
            Word(bank06, point + 4) != 128 || Word(bank06, point + 6) != 272 || Word(bank06, point + 8) != 0 ||
            Word(bank06, point + 10) != 272 || Word(bank06, point + 12) != 0 || Word(bank06, point + 14) != 136 ||
            bank06[point + 28] != 0 || bank06[point + 29] != 18 || bank06[point + 30] != 0x40)
            throw new InvalidDataException("Unexpected first stage-five checkpoint.");

        // Both $B101 tasks have an empty list. $B1B2 handles two rows or one.
        int tiles = FirstList(bank06, 0x1D6A, stage);
        int palette = FirstList(bank06, 0x1DD1, stage);
        int rows = stage == 0 ? 2 : 1;
        if (Word(bank06, tiles) != 0 || Word(bank06, palette) == 0xFFFF ||
            (rows == 2 && Word(bank06, palette + 3) == 0xFFFF) || Word(bank06, palette + 3 * rows) != 0xFFFF)
            throw new InvalidDataException("Unexpected opening tile or post-load palette list.");
        ushort initial = (ushort) (0x60 + 2 * stage);
        foreach (ushort selector in new ushort[] { initial, 0, 0x40, 0x1C, 0xA0 })
        {
            byte[] counts = PaletteRows(bank06, selector);
            if (counts.Length != 1 || counts[0] != (selector == initial ? 128 : 16))
                throw new InvalidDataException("Unexpected opening common palette.");
        }

        CheckEventCounts(image.Span.Slice(0x29 * 0x8000, 0x8000), stage);
        var loads = X2ObjectGraphicsMetadata.ReadLoadSet(bank2A, stage, 0);
        var jobs = new X2ObjectGraphicsJob[loads.Length];
        for (int i = 0; i < loads.Length; i++)
        {
            var load = loads[i];
            var descriptor = X2ObjectGraphicsMetadata.ReadResource(bank06, load.Resource);
            var resource = X2OpeningListSource.ReadResource(image, load.Resource, descriptor.OutputSize);
            byte[] transfers = load.DestinationWord == 0x8000 ? [0] :
                X2ObjectGraphicsMetadata.ReadTransferScript(bank2A, load.Resource);
            jobs[i] = new(load, descriptor, resource.Compressed, transfers, PaletteRows(bank06, load.PaletteOffset));
        }

        return new(ReadLayer(image.Span, 0x0888 + 3 * stage), ReadLayer(image.Span, 0x0AB3 + 3 * stage), jobs);
    }

    private static void CheckEventCounts(ReadOnlySpan<byte> bank, int stage)
    {
        int at = Word(bank, 0x53D1 + 2 * stage) - 0x8000;
        int last = -1, groups = 0, records = 0;
        while ((uint) at < bank.Length)
        {
            int index = bank[at++];
            if (last == index)
            {
                if ((groups, records, last) == (stage == 0 ? (46, 74, 229) : (64, 119, 238)))
                    return;
                break;
            }
            if (index < last)
                break;
            last = index;
            groups++;
            do
            {
                if (at > bank.Length - 7)
                    throw new InvalidDataException("Incomplete opening event record.");
                records++;
                at += 7;
            }
            while ((bank[at - 1] & 128) == 0);
        }
        throw new InvalidDataException("Unexpected opening event directory.");
    }

    private static int FirstList(ReadOnlySpan<byte> bank, int start, int stage) =>
        start + Word(bank, start + Word(bank, start + 2 * stage));

    private static ushort Word(ReadOnlySpan<byte> bank, int offset) =>
        BinaryPrimitives.ReadUInt16LittleEndian(bank[offset..]);

    private static byte[] PaletteRows(ReadOnlySpan<byte> bank, ushort selector)
    {
        int at = Word(bank, 0x017A + selector) - 0x8000;
        var rows = new List<byte>();
        while ((uint) at < bank.Length)
        {
            if (bank[at] == 0)
                return rows.ToArray();
            rows.Add(bank[at]);
            at += 4;
        }
        throw new InvalidDataException("Unterminated opening palette descriptor.");
    }

    private static X2LayoutLayerCounts ReadLayer(ReadOnlySpan<byte> image, int directory)
    {
        int entry = 6 * 0x8000 + directory;
        int address = Word(image, entry);
        if (address < 0x8000)
            throw new InvalidDataException("Invalid opening layout address.");
        int at = image[entry + 2] * 0x8000 + address - 0x8000;
        int width = image[at++], height = image[at++], scenes = image[at++];
        int cells = 0, runs = 0, incrementing = 0;
        for (; at < image.Length; at += 2)
        {
            byte control = image[at];
            if (control == 0xFF)
            {
                if (cells != width * height)
                    throw new InvalidDataException("Incomplete opening layout.");
                return new(width, height, scenes, runs, incrementing);
            }
            int length = control & 127;
            if (length == 0 || cells + length > width * height)
                throw new InvalidDataException("Invalid opening layout run.");
            runs++;
            cells += length;
            if (control < 128)
                incrementing += length;
        }
        throw new InvalidDataException("Unterminated opening layout.");
    }
}
