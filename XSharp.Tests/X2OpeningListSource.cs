using System.Buffers.Binary;
using XSharp.Gameplay.X2;

namespace XSharp.Tests;

/// <summary>Source-only adapter for the reviewed X2 USA one-transfer lists.</summary>
internal static class X2OpeningListSource
{
    public static X2OpeningListRequest Read(ReadOnlyMemory<byte> image, byte selector)
    {
        if ((selector & 1) != 0)
            throw new ArgumentOutOfRangeException(nameof(selector));

        var bank = image.Span.Slice(6 * 0x8000, 0x8000);
        int address = BinaryPrimitives.ReadUInt16LittleEndian(bank[(0x7831 + selector)..]) - 0x8000;
        if (address < 0 || address > bank.Length - 6 ||
            bank[address] == 255 || (bank[address + 4] & 0x80) == 0 || bank[address + 5] != 255)
            throw new InvalidDataException("Expected one resource with one transfer and an end marker.");

        return ReadResource(image, bank[address], BinaryPrimitives.ReadUInt16LittleEndian(bank[(address + 1)..]));
    }

    public static X2OpeningListRequest ReadResource(ReadOnlyMemory<byte> image, byte resource, ushort uploadBytes)
    {
        var bank = image.Span.Slice(6 * 0x8000, 0x8000);
        var descriptor = X2ObjectGraphicsMetadata.ReadResource(bank, resource);
        int offset = (descriptor.SourceAddress >> 16) * 0x8000 + (descriptor.SourceAddress & 0x7FFF);
        int maximum = 2 * descriptor.OutputSize + (descriptor.OutputSize + 7) / 8;
        if (offset >= image.Length)
            throw new InvalidDataException("Graphics source exceeds the image.");
        return new(resource, descriptor, image.Slice(offset, System.Math.Min(maximum, image.Length - offset)), uploadBytes);
    }
}
