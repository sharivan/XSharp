using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Timing inputs for the normal $D42A record. Group, Frame, Flags and Y
/// come from actor offsets $16, $17, $11 and $08 respectively.
/// </summary>
public readonly record struct X2Cx4SpriteRecord(byte Group, byte Frame, byte Flags, ushort Y)
{
    /// <summary>The source slot address, or zero for an isolated timing estimate.
    /// Two entries can have identical art and Y but different horizontal positions.</summary>
    public ushort OwnerAddress { get; init; }
    /// <summary>The world X word from +$05, absent for a timing-only estimate.</summary>
    public ushort? X { get; init; }
    /// <summary>Tile number adjustment from +$18, independent of the OBJ name table.</summary>
    public byte TilePage { get; init; }

    internal X2Cx4SpriteRecord InEnemySlot(int slot) =>
        (uint)slot < 15 ? this with { OwnerAddress = (ushort)(0x0D18 + slot * 64) }
            : throw new ArgumentOutOfRangeException(nameof(slot));

    internal X2Cx4SpriteRecord InSmallSlot(int slot) =>
        (uint)slot < 40 ? this with { OwnerAddress = (ushort)(0x1818 + slot * 32) }
            : throw new ArgumentOutOfRangeException(nameof(slot));
}

/// <summary>
/// HG51B page zero work for X2 USA. Counts instructions, taken branches,
/// skips and ROM waits along the command-zero paths. Only the component
/// count, size flag and vertical displacement affect these paths. No sprite
/// output, tile data or copy of the source image is retained.
/// </summary>
public readonly struct X2Cx4SpriteWork
{
    public int DeviceCycles { get; }
    public int Examined { get; }
    public int Accepted { get; }
    public int Unused { get; }

    private X2Cx4SpriteWork(int cycles, int examined, int accepted, int unused)
    {
        DeviceCycles = cycles;
        Examined = examined;
        Accepted = accepted;
        Unused = unused;
    }

    // $0D:8AB6 selects the component streams for group $19. This one
    // stationary HUD record never mirrors or exhausts the remaining OAM.
    internal static X2Cx4SpriteWork Ready(ushort cameraY, X2Cx4SpriteRecord record)
    {
        const int reserved = 16;
        ReadOnlySpan<byte> counts = [1, 1, 3, 3, 5, 5, 7, 7, 9, 10, 11, 11, 11, 1];
        int frame = record.Frame & 127;
        if (record is not { Group: 0x19, Flags: 0x32, OwnerAddress: 0x1CF8 } || frame >= counts.Length ||
            record.Y != unchecked((ushort)(cameraY + 112)))
            throw new NotSupportedException("Expected the centered X2 READY record.");
        // The component offsets span -8..1. Signed word extension places
        // all components in view, or all above it across the $7FFF edge.
        int count = counts[frame];
        int origin = unchecked((short)record.Y - (short)cameraY);
        int accepted = origin == 112 ? count : 0;
        // The exact count of both paths makes this bound tight.
        int cycles = Cx4SpriteWork.MinimumCycles(reserved, 1, count, accepted, 0);
        return new(cycles, count, accepted, 128 - reserved - accepted);
    }

    // The $3C descent frame shares six vertical offsets across the two
    // X sheets and all three armor layers. Landing and charge effects
    // require their whole component envelopes to be in view.
    internal static X2Cx4SpriteWork StageEntry(ushort cameraY, ReadOnlySpan<X2Cx4SpriteRecord> records)
    {
        const int reserved = 16;
        int examined = 0, accepted = 0, mirrors = 0;
        foreach (var record in records)
        {
            if ((record.Flags & 0x80) != 0)
                throw new NotSupportedException("Unexpected vertically flipped X2 entry sprite.");
            int origin = unchecked((short)record.Y - (short)cameraY);
            int frame = record.Frame & 127;
            int count;
            if (frame == 0x3C && record.Group is 0 or 0x18 or 0x5D or 0x5E or 0x5F)
            {
                count = 6;
                for (int dy = -32; dy <= 8; dy += 8)
                    if (origin + dy is >= -15 and < 224) ++accepted;
            }
            else if (record.Group == 0x0D && frame is <= 6 or >= 18 and <= 20 or >= 22 and <= 27
                || record.Group == 0x10 && frame is >= 6 and <= 13
                || record.Group == 0x26 && frame <= 2 || record.Group == 0x3B && frame is 1 or 2
                || record.Group == 0x7D && frame is 4 or 12 or 13 or 14 or 21)
            {
                var body = record.Group switch
                {
                    0x10 => X2EntrySpriteCounts.Crystal(frame),
                    0x26 => X2EntrySpriteCounts.Burner(frame),
                    0x3B => X2EntrySpriteCounts.Scrap(frame),
                    0x7D => X2EntrySpriteCounts.DiskBoy(frame),
                    _ => X2EntrySpriteCounts.Reploid(frame)
                };
                count = body.Length;
                foreach (int dy in body)
                    if (origin + dy is >= -15 and < 224) ++accepted;
            }
            else if (record.Group == 0x10 && frame == 3 || record.Group == 0x11 && frame <= 2
                || record.Group == 0x38 && frame <= 3)
            {
                // Two components in each row. The upper row can still
                // be clipped as the camera admits the lower row.
                count = 4;
                if (record.Group == 0x38)
                    origin += frame switch { 0 => -1, 2 => 1, _ => 0 };
                if (origin is >= -15 and < 224) accepted += 2;
                if (origin - 8 is >= -15 and < 224) accepted += 2;
            }
            else if (record.Group is >= 0x6F and <= 0x71 && frame < 22 && origin is >= 14 and <= 206)
            {
                // The 22-frame particle loop adds a pair every other
                // frame up to eight pieces, then shrinks symmetrically.
                count = 2 * System.Math.Min(4, 1 + System.Math.Min(frame, 21 - frame) / 2);
                accepted += count;
            }
            else
            {
                count = X2EntrySpriteCounts.Visible(record.Group, frame, origin);
                accepted += count;
            }
            examined += count;
            if ((record.Flags & 0x40) != 0) mirrors += count;
        }
        int cycles = Cx4SpriteWork.MinimumCycles(reserved, records.Length, examined, accepted, mirrors);
        return new(cycles, examined, accepted, 128 - reserved - accepted);
    }

    /// <summary>
    /// Supply a headerless LoROM, camera word $1E60, reserved OAM count $E4
    /// and the ordered $6220 records, including the player when visible.
    /// The ordinary header has a low-table displacement of four times $E4.
    /// </summary>
    public static X2Cx4SpriteWork Measure(ReadOnlySpan<byte> image, ushort cameraY, int reserved,
        ReadOnlySpan<X2Cx4SpriteRecord> records)
    {
        if (records.Length > 64)
            throw new ArgumentOutOfRangeException(nameof(records));
        Span<Cx4SpriteRecord> inputs = stackalloc Cx4SpriteRecord[records.Length];
        for (int i = 0; i < inputs.Length; i++)
        {
            var r = records[i];
            inputs[i] = new(r.Group, r.Frame, r.Flags, r.Y);
        }
        var work = Cx4SpriteWork.Measure(image, cameraY, reserved, inputs);
        return new(work.DeviceCycles, work.Examined, work.Accepted, work.Unused);
    }
}
