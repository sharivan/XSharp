using XSharp.Engine.Parity;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

/// <summary>
/// X2 USA sprite and object transfers sharing $0500, $A4 and $1F38.
/// This queue is independent of the renderer and contains no tile data.
/// </summary>
[Serializable]
public sealed class X2GraphicsTransferQueue
{
    private X2SpriteTileTransfer[] entries = [];

    public ReadOnlySpan<X2SpriteTileTransfer> Transfers => entries;
    public byte UsedUnits { get; private set; }
    public bool PalettePending { get; private set; }
    [field: XSharp.Serialization.NamedSnapshotOnly]
    public byte PlayerPaletteRequests { get; private set; }
    [field: XSharp.Serialization.NotSerializable]
    internal X2Mode1VideoMemory? Video { get; set; }

    public void RequestPalette() => PalettePending = true; // $01:8069 STA $A1.

    internal void RequestChargePalette(byte? applied = null)
    {
        Video?.StageBuster(applied);
        PalettePending = false;
        PlayerPaletteRequests = 1;
    }

    // $08:BF70 posts $00:8707 descriptors. The selector then adds a
    // flat $20 to $1F38 independently of their total size. The buster
    // path only requests the player palette at $08:BFA3.
    internal void PostSelection(IReadOnlyList<X2SpriteTileTransfer> transfers, bool clearCharge)
    {
        byte before = UsedUnits;
        Append(transfers);
        if (transfers.Count != 0)
            UsedUnits = unchecked((byte)(before + 32));
        PalettePending = false;
        PlayerPaletteRequests = unchecked((byte)(PlayerPaletteRequests + (clearCharge ? 2 : 1)));
    }

    // $00:8707 restores the ordinary weapon page when the carried flame ends.
    // The descriptors advance $A4 without using the $08:C9B8 tile budget.
    internal void RestoreWeaponPage()
    {
        byte used = UsedUnits;
        Append([new(128, 0x6280, 0x2CFC60, 64), new(128, 0x6380, 0x2CFCA0, 64),
            new(128, 0x6420, 0x2B8000, 192)]);
        UsedUnits = used;
    }

    internal void ApplyArmDisplay(X2ArmDisplayWork work, bool restore)
    {
        if (work.CopiedSelector.HasValue)
        {
            Video?.StageBuster(work.CopiedSelector.Value);
            // $08:BE34/$BE4A clears the word at $A1 before incrementing $A2.
            PalettePending = false;
            PlayerPaletteRequests = 1;
        }
        if (restore)
        {
            Video?.StageBuster();
            // $08:C411 clears only the low byte. A copy on the marker
            // visit and the following restore still require just one DMA.
            PalettePending = false;
            PlayerPaletteRequests = unchecked((byte)(PlayerPaletteRequests + 1));
        }
    }

    /// <summary>
    /// Supply consecutive states around one full-charge preparation or flight Step.
    /// $01:8AF1 selects $05:9CC1. $01:8B09 calls $08:C9B8 before the camera check,
    /// so the final update can still queue tiles when the shot leaves the view.
    /// </summary>
    public void AppendChargedBusterFlight(X2BusterState before, X2BusterState after,
        ReadOnlySpan<byte> bank05, byte destinationPage = 0, ushort loadedResourceBase = 0)
    {
        if (before.Id != 3 || after.Id != 3 || before.Routine is not (2 or 6) ||
            after.AnimationScript == 0 || before.AnimationScript == after.AnimationScript)
            return;

        // Each newly selected entry sets +17 bit 7 at $08:C6D0..C6D6.
        // There is no player frame cache on this path, even when the next
        // entry selects the same picture as the preceding one.
        var request = new X2SpriteGraphicsControl().Step((byte) (after.AnimationFrame | 128),
            true, destinationPage, 0x9CC1, loadedResourceBase, bank05);
        Append(request.Transfers);
    }

    public void Append(IReadOnlyList<X2SpriteTileTransfer> transfers)
    {
        ArgumentNullException.ThrowIfNull(transfers);
        if (transfers.Count == 0)
            return;
        // $A4 advances by eight per entry. The supported normal driver
        // cannot distinguish a wrapped queue pointer from an empty queue.
        if (transfers.Count > 31 - entries.Length)
            throw new InvalidOperationException("The X2 general upload queue would wrap.");
        int used = UsedUnits;
        foreach (var transfer in transfers)
        {
            int bytes = transfer.ByteCount;
            if (bytes is 0 or > 0xFF0 || (bytes & 15) != 0)
                throw new ArgumentOutOfRangeException(nameof(transfers));
            // $08:C9F9 and $00:AE80 shift each individual 16-byte count.
            used += bytes >> 5;
        }
        entries = [.. entries, .. transfers];
        UsedUnits = unchecked((byte) used);
    }

    internal X2NmiWorkResult ServiceNormalNmi(SnesNtscCpuClock clock, ReadOnlySpan<byte> tileSizes,
        X2NmiAudioState audio, X2ObjectGraphicsLoader? loader = null)
    {
        Span<ushort> sizes = stackalloc ushort[entries.Length];
        for (int i = 0; i < entries.Length; i++)
            sizes[i] = entries[i].ByteCount;
        var result = X2NormalNmiWorkPlanner.Run(clock, sizes, tileSizes, 0, PalettePending, audio,
            playerPalettePending: PlayerPaletteRequests != 0);
        Video?.Upload(entries, PalettePending, PlayerPaletteRequests != 0,
            loader?.LoadedBase ?? 0, loader == null ? default : loader.Decoder.Output);
        Acknowledge();
        return result;
    }

    // Object tiles are 32 bytes, at VRAM words $6000..$7FFF. Keep
    // source offsets alongside the actual queue entries until the host
    // acknowledges them. Zero means that the writer is unknown.
    [XSharp.Serialization.NamedSnapshotOnly] private int[]? pendingSources;
    [XSharp.Serialization.NamedSnapshotOnly] private int[]? residentSources;

    internal (byte Resource, int Offset)? ResidentTile(int tile)
    {
        if (residentSources == null || (uint)tile >= 512) return null;
        int source = residentSources[tile];
        return source == 0 ? null : ((byte)((source >> 16) - 1), source & 0xFFFF);
    }

    internal void ForgetObjectSources() => residentSources = pendingSources = null;

    internal void AppendObject(IReadOnlyList<X2SpriteTileTransfer> transfers,
        byte resource, ushort decodedBase, int decodedLength)
    {
        int first = entries.Length;
        Append(transfers);
        for (int i = first; i < entries.Length; i++)
        {
            int offset = (entries[i].SourceAddress - decodedBase) & 0xFFFF;
            if (offset + entries[i].ByteCount <= decodedLength)
                (pendingSources ??= new int[31])[i] = ((resource + 1) << 16) | offset;
        }
    }

    private void CommitObjectSources()
    {
        for (int i = 0; i < entries.Length; i++)
        {
            var transfer = entries[i];
            // A host can append transfers outside the ordinary word stream.
            // Their destination pattern cannot be inferred from length alone.
            if (transfer.VramIncrement != 0x80)
            {
                residentSources = null;
                continue;
            }
            int source = pendingSources?[i] ?? 0;
            if (source == 0 && residentSources == null) continue;
            for (int offset = 0; offset < transfer.ByteCount;)
            {
                int address = (transfer.DestinationWord * 2 + offset) & 0xFFFF;
                int length = System.Math.Min(32 - (address & 31), transfer.ByteCount - offset);
                if (address >= 0xC000)
                {
                    int tile = (address - 0xC000) >> 5;
                    if (source != 0 && length == 32)
                        (residentSources ??= new int[512])[tile] = source + offset;
                    else if (residentSources != null)
                        residentSources[tile] = 0;
                }
                offset += length;
            }
        }
        pendingSources = null;
    }

    // The caller may already have serviced an NMI using a shared clock.
    internal void Acknowledge()
    {
        if (pendingSources != null || residentSources != null) CommitObjectSources();
        // $7E:227A..227C clears the general upload pointer and budget.
        entries = [];
        UsedUnits = 0;
        PalettePending = false;
        PlayerPaletteRequests = 0;
    }
}
