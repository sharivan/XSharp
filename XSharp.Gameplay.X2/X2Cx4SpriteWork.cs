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
