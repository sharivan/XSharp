using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

[Serializable]
public readonly record struct X2SpriteTileTransfer(byte VramIncrement, ushort DestinationWord, int SourceAddress, ushort ByteCount);
public readonly record struct X2SpriteGraphicsUpdate(byte FrameFlags, IReadOnlyList<X2SpriteTileTransfer> Transfers);

/// <summary>
/// X2 USA $08:949C..94B1 / C9B8..CA5B: cached player frame and ROM metadata
/// become VRAM transfer requests, independently of drawing or CPU/DMA timing.
/// </summary>
[Serializable]
public sealed class X2SpriteGraphicsControl
{
    public byte CachedFrame
    {
        get; private set;
    }
    public void Reset(byte cachedFrame)
    {
        CachedFrame = (byte) (cachedFrame & 127);
    }

    /// <param name="bank05">The documented ROM's $05:8000..FFFF bytes; no live bus/device is required.</param>
    public X2SpriteGraphicsUpdate Step(byte frameFlags, bool forceReload, byte destinationPage,
        ushort frameTable, ushort loadedResourceBase, ReadOnlySpan<byte> bank05)
    {
        byte frame = (byte) (frameFlags & 127);
        if ((CachedFrame == frame && !forceReload) || (frameFlags & 128) == 0)
        {
            // Repeated animation entries can retain bit 80 without changing tiles.
            CachedFrame = frame;
            return new(frameFlags, Array.Empty<X2SpriteTileTransfer>());
        }
        if (bank05.Length != 0x8000)
            throw new ArgumentException("Expected ROM bank $05:8000..FFFF.", nameof(bank05));
        int pointer = unchecked((ushort) (frameTable + ReadWord(bank05, frameTable + frame * 2)));
        var transfers = new List<X2SpriteTileTransfer>();
        if (ReadByte(bank05, pointer) != 0)
        {
            for (int count = 0; ; count++, pointer = unchecked((ushort) (pointer + 6)))
            {
                if (count == 128)
                    throw new InvalidDataException("Unterminated sprite transfer list.");
                int units = ReadByte(bank05, pointer);
                if (units == 0)
                    throw new InvalidDataException("Zero-sized sprite transfer after the list begins.");
                int source = (ReadByte(bank05, pointer + 3) << 16) | unchecked((ushort) (ReadWord(bank05, pointer + 1) + loadedResourceBase));
                int destination = ReadWord(bank05, pointer + 4);
                transfers.Add(new(128, unchecked((ushort) ((destination & 0x7FFF) + (destinationPage << 4))), source, (ushort) (units << 4)));
                if ((destination & 0x8000) != 0)
                    break;
            }
        }
        CachedFrame = frame;
        return new(frame, transfers);
    }

    private static byte ReadByte(ReadOnlySpan<byte> bank, int address)
    {
        if (address < 0x8000 || address > 0xFFFF)
            throw new InvalidDataException("Sprite transfer metadata leaves the ROM bank.");
        return bank[address - 0x8000];
    }
    private static ushort ReadWord(ReadOnlySpan<byte> bank, int address)
    {
        return (ushort) (ReadByte(bank, address) | (ReadByte(bank, address + 1) << 8));
    }
}
