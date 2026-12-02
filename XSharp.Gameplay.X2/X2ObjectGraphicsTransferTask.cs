using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

public enum X2ObjectGraphicsYield : byte
{
    Completed, UploadBudget, ScriptMarker
}

public readonly record struct X2ObjectGraphicsBatch(X2ObjectGraphicsYield Boundary, byte UsedUnits,
    IReadOnlyList<X2SpriteTileTransfer> Transfers);

/// <summary>
/// Device-independent X2 USA $00:AE17..AEFE upload planning. A resume consumes
/// the caller's shared $1F38 budget; waiting never resets that shared counter.
/// This plans queue entries, not CPU time, DMA execution or rendered pixels.
/// </summary>
[Serializable]
public sealed class X2ObjectGraphicsTransferTask
{
    private byte[] script;
    private ushort sourceBase;
    private ushort destination;
    private int cursor;
    private bool markerPending;
    public bool Completed
    {
        get; private set;
    }
    public ushort ConsumedBytes
    {
        get; private set;
    }
    public byte TilePage => (byte) (destination >> 4);
    public byte PaletteBank => (byte) (destination >> 12);

    public X2ObjectGraphicsTransferTask(ReadOnlySpan<byte> transferScript, ushort loadedResourceBase, ushort destinationWord)
    {
        ValidateScript(transferScript);
        script = transferScript.ToArray();
        sourceBase = loadedResourceBase;
        destination = destinationWord;
        // $8000 suppresses uploads but still updates the resource's page metadata.
        Completed = destinationWord == 0x8000 || script[0] == 0;
    }

    public X2ObjectGraphicsBatch Resume(byte usedUnits)
    {
        if (Completed)
            throw new InvalidOperationException("The object graphics transfer task has completed.");
        var transfers = new List<X2SpriteTileTransfer>();
        while (true)
        {
            if (usedUnits >= 0x40)
                return new(markerPending ? X2ObjectGraphicsYield.ScriptMarker : X2ObjectGraphicsYield.UploadBudget, usedUnits, transfers);
            if (script[cursor] == 255 && !markerPending)
            {
                markerPending = true;
                return new(X2ObjectGraphicsYield.ScriptMarker, usedUnits, transfers);
            }
            if (markerPending)
            {
                cursor++;
                markerPending = false;
            }
            int units = script[cursor++];
            byte flags = script[cursor++];
            ushort size = (ushort) (units << 4);
            // AEBC..AEC1 adds only the high destination byte, with byte wrapping.
            ushort target = (ushort) ((destination & 255) | (unchecked((byte) ((destination >> 8) + (flags & 127))) << 8));
            transfers.Add(new(128, target, 0x7F0000 | unchecked((ushort) (sourceBase + ConsumedBytes)), size));
            ConsumedBytes = unchecked((ushort) (ConsumedBytes + size));
            usedUnits = unchecked((byte) (usedUnits + (units >> 1)));
            if ((flags & 128) != 0)
            {
                Completed = true;
                return new(X2ObjectGraphicsYield.Completed, usedUnits, transfers);
            }
        }
    }

    private static void ValidateScript(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length == 1 && bytes[0] == 0)
            return;
        for (int cursor = 0; cursor < bytes.Length;)
        {
            int units = bytes[cursor++];
            if (units == 255)
            {
                if (cursor >= bytes.Length)
                    break;
                units = bytes[cursor++];
            }
            if (units is 0 or 255 || cursor >= bytes.Length)
                break;
            if ((bytes[cursor++] & 128) != 0)
            {
                if (cursor == bytes.Length)
                    return;
                break;
            }
        }
        throw new InvalidDataException("Expected a bounded object graphics transfer script.");
    }
}
