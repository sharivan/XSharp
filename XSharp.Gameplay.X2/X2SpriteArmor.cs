using System.Buffers.Binary;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

// $CF80 tests the header before dispatch, $D3F9 tests it again before
// reading the draw gate. A hidden slot is still visited by both routines.
internal readonly record struct X2ArmorSlotWork(bool Active, bool Initialize, X2Cx4SpriteRecord? Record)
{
    internal int UpdateExtra => Active ? 740 + (Initialize ? 172 : 0) : 0;
    internal int ListExtra => !Active ? 0 : Record.HasValue ? 112 + X2SpriteCommandWorkPlanner.RecordMasterCycles : 48;
}

internal readonly record struct X2SpriteArmor(X2ArmorSlotWork Arms, X2ArmorSlotWork Body, X2ArmorSlotWork Legs)
{
    internal int UpdateExtra => Arms.UpdateExtra + Body.UpdateExtra + Legs.UpdateExtra;
    internal int ListExtra => Body.ListExtra + Legs.ListExtra + Arms.ListExtra;
    internal int RecordCount => (Body.Record.HasValue ? 1 : 0) + (Legs.Record.HasValue ? 1 : 0)
        + (Arms.Record.HasValue ? 1 : 0);

    // Persistent task state comes from the three live headers, independently
    // of inventory. A sheet refresh invalidates initialization, not activation.
    internal byte ActiveMask => Mask(Arms.Active, Body.Active, Legs.Active);
    internal byte PendingMask => Mask(Arms.Initialize, Body.Initialize, Legs.Initialize);

    private static byte Mask(bool arms, bool body, bool legs) =>
        (byte) ((arms ? 1 : 0) | (body ? 2 : 0) | (legs ? 4 : 0));

    internal static X2SpriteArmor Follow(byte active, byte pending, X2Cx4SpriteRecord? player)
    {
        X2ArmorSlotWork Slot(int ordinal)
        {
            int bit = 1 << ordinal;
            if ((active & bit) == 0) return default;
            return new(true, (pending & bit) != 0,
                player is { } pose ? pose with
                {
                    Group = (byte) (0x5D + ordinal), OwnerAddress = (ushort)(0xAE8 + ordinal * 32)
                } : null);
        }
        return new(Slot(0), Slot(1), Slot(2));
    }

    internal void CopyTo(Span<X2Cx4SpriteRecord> destination)
    {
        int i = 0;
        if (Body.Record.HasValue) destination[i++] = Body.Record.Value;
        if (Legs.Record.HasValue) destination[i++] = Legs.Record.Value;
        if (Arms.Record.HasValue) destination[i] = Arms.Record.Value;
    }

    internal X2Cx4SpriteRecord[] Records()
    {
        if (RecordCount == 0) return [];
        var records = new X2Cx4SpriteRecord[RecordCount];
        CopyTo(records);
        return records;
    }

    // At $CF49 the old slot contents can differ from X. Predict the
    // $01:82FA copy locally. At $CF4E and $D36D use the published slots.
    internal static X2SpriteArmor Read(ReadOnlySpan<byte> memory, bool beforeCopy) =>
        new(ReadSlot(memory, 0, beforeCopy), ReadSlot(memory, 1, beforeCopy), ReadSlot(memory, 2, beforeCopy));

    private static X2ArmorSlotWork ReadSlot(ReadOnlySpan<byte> memory, int ordinal, bool beforeCopy)
    {
        var slot = memory.Slice(0xAE8 + 32 * ordinal, 32);
        if (slot[0] == 0) return default;
        bool initialize = slot[1] == 0;
        if (slot[1] > 1 || slot[10] != 0 || slot[11] != ordinal || slot[16] != 0x5D ||
            (initialize ? !beforeCopy : slot[22] != slot[16] + ordinal))
            throw new NotSupportedException("Expected a class-zero X2 armor slot at the supplied CPU boundary.");

        var source = beforeCopy ? memory[X2SceneMemory.PlayerAddress..] : slot;
        byte sheet = initialize ? (byte) (slot[16] + ordinal) : slot[22];
        return new(true, initialize, source[14] == 0 ? null :
            new X2Cx4SpriteRecord(sheet, source[23], source[17], BinaryPrimitives.ReadUInt16LittleEndian(source[8..]))
            {
                OwnerAddress = (ushort)(0xAE8 + ordinal * 32),
                X = BinaryPrimitives.ReadUInt16LittleEndian(source[5..]),
                TilePage = initialize ? (byte)0 : slot[24]
            });
    }
}
