namespace XSharp.Tools.Enemies;

public sealed record X3StageSpriteUpload(int Address, int SourceOffset, int ByteCount, int DestinationWord);

/// <summary>X3 USA00:B2DB..B3A7. Reads bank08:D7C9's scatter-DMA layout.
/// A resource's decoded bytes are sequential; VRAM destinations need not be.
/// This extracts upload metadata without depending on an emulator or renderer.</summary>
public static class X3StageSpriteUploads
{
    public static IReadOnlyList<X3StageSpriteUpload> Read(RomImage rom, int graphicsId, int destinationBase = 0)
    {
        if (rom.Profile.Game != "x3" || graphicsId is < 0 or > 254 || destinationBase is < 0 or > 0x7FFF)
            throw new InvalidDataException("Unsupported X3 stage graphics layout.");
        const int table = 0x88D7C9;
        int pointer = (table & 0xFF0000) | ((table + rom.Number(table + graphicsId * 2, 2)) & 65535);
        int offset = 0;
        var result = new List<X3StageSpriteUpload>();
        for (int index = 0; index < 256; index++)
        {
            if (pointer >> 16 != 0x88 || (pointer & 65535) > 0xFFFE)
                throw new InvalidDataException("X3 stage layout leaves its source bank.");
            int length = rom.Number(pointer);
            if (length == 0)
                return result;
            if (length == 255)
            {
                pointer++;
                continue;
            } // Native queue-drain marker, not an upload.
            int destination = rom.Number(pointer + 1);
            int bytes = length * 16;
            int word = (((destination & 127) << 8) + destinationBase) & 0x7FFF;
            if (bytes % 32 != 0 || word % 16 != 0)
                throw new InvalidDataException("Unreviewed X3 stage tile alignment.");
            result.Add(new(pointer, offset, bytes, word));
            offset += bytes;
            if ((destination & 128) != 0)
                return result;
            pointer += 2;
        }
        throw new InvalidDataException("Unterminated X3 stage graphics layout.");
    }
}
