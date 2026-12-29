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

    public void RequestPalette() => PalettePending = true; // $01:8069 STA $A1.

    internal void RequestChargePalette()
    {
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

    internal void ApplyArmDisplay(X2ArmDisplayWork work, bool restore)
    {
        if (work.CopiedSelector.HasValue)
        {
            // $08:BE34/$BE4A clears the word at $A1 before incrementing $A2.
            PalettePending = false;
            PlayerPaletteRequests = 1;
        }
        if (restore)
        {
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

    internal X2NmiWorkResult ServiceNormalNmi(SnesNtscCpuClock clock, ReadOnlySpan<byte> tileSizes, X2NmiAudioState audio)
    {
        Span<ushort> sizes = stackalloc ushort[entries.Length];
        for (int i = 0; i < entries.Length; i++)
            sizes[i] = entries[i].ByteCount;
        var result = X2NormalNmiWorkPlanner.Run(clock, sizes, tileSizes, 0, PalettePending, audio,
            playerPalettePending: PlayerPaletteRequests != 0);
        Acknowledge();
        return result;
    }

    // The caller may already have serviced an NMI using a shared clock.
    internal void Acknowledge()
    {
        // $7E:227A..227C clears the general upload pointer and budget.
        entries = [];
        UsedUnits = 0;
        PalettePending = false;
        PlayerPaletteRequests = 0;
    }
}
