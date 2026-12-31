using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

public readonly record struct X2BackgroundCameraWork(ushort X, ushort Y, int IntrinsicMasterCycles);

/// <summary>
/// Input for one visit of the direct background routine. Without a
/// registered owner the older comparison coordinates remain in +$22/24.
/// </summary>
public readonly record struct X2BackgroundAnchor
{
    private readonly bool attached;
    private readonly ushort x, y, offsetX, offsetY;

    private X2BackgroundAnchor(bool attached, ushort x, ushort y, ushort offsetX, ushort offsetY) =>
        (this.attached, this.x, this.y, this.offsetX, this.offsetY) = (attached, x, y, offsetX, offsetY);

    public static X2BackgroundAnchor Retain(ushort previousX, ushort previousY) =>
        new(false, previousX, previousY, 0, 0);

    public static X2BackgroundAnchor Follow(ushort ownerX, ushort ownerY, ushort offsetX, ushort offsetY) =>
        new(true, ownerX, ownerY, offsetX, offsetY);

    /// <summary>$CF29 JSR through $D24F RTS, before the background pass.</summary>
    public int AdjustmentMasterCycles => attached ? 614 : X2TrackingCameraWorkPlanner.NoBackgroundAdjustmentMasterCycles;

    internal (ushort PreviousX, ushort PreviousY, ushort TargetX, ushort TargetY) Resolve(
        ushort currentX, ushort currentY, ushort foregroundX, ushort foregroundY)
    {
        // $E26D takes a snapshot. $D228 uses the new foreground and
        // the owner's words at +$12/14, then consumes the owner link.
        if (!attached)
            return (x, y, currentX, currentY);
        return (currentX, currentY, unchecked((ushort) (foregroundX + offsetX - x)),
            unchecked((ushort) (foregroundY + offsetY - y)));
    }
}

/// <summary>
/// Optional X2 USA camera upload work for the normal NMI's separate $A6
/// queue. Each record has a four-byte header followed by its tile bytes.
/// Only lengths and CPU work are produced. The caller owns refresh and DMA.
/// </summary>
[Serializable]
public sealed class X2CameraTileQueue
{
    private byte[] sizes = [];
    public ReadOnlySpan<byte> Sizes => sizes;
    public int QueueBytes { get; private set; }

    /// <summary>
    /// Resume the $F000 queue before its first normal NMI. The caller supplies
    /// exactly $A6 bytes. Only the +3 lengths survive the import.
    /// </summary>
    internal static X2CameraTileQueue FromDescriptors(ReadOnlySpan<byte> records)
    {
        if (records.Length >= 0x800)
            throw new ArgumentException("The X2 tile queue must fit in its page.", nameof(records));
        Span<byte> sizes = stackalloc byte[0x800 / 4];
        int count = 0;
        while (!records.IsEmpty)
        {
            if (records.Length < 4 || records[3] == 0 || records.Length < 4 + records[3])
                throw new ArgumentException("Invalid X2 tile queue descriptor.", nameof(records));
            sizes[count++] = records[3];
            records = records[(4 + records[3])..];
        }
        var queue = new X2CameraTileQueue();
        queue.Append(sizes[..count]);
        return queue;
    }

    /// <summary>Clear after the normal NMI has consumed Sizes.</summary>
    public void Clear()
    {
        sizes = [];
        QueueBytes = 0;
    }

    internal static int Difference(ushort previous, ushort current) =>
        unchecked((short) ((previous & 0xFFF8) - (current & 0xFFF8)));

    /// <summary>
    /// One active layer, from $B3A9 (foreground) or $B3B7 (background) through
    /// $B3D6 RTS. The caller's JSR and camera tracking work are external.
    /// The return value is intrinsic master clocks, including queue production.
    /// </summary>
    public int AppendLayer(ushort previousX, ushort previousY, ushort x, ushort y, bool background = false)
    {
        Span<byte> batch = stackalloc byte[8]; // One pair of columns and up to three pairs of rows.
        int count = 0;
        int clocks = background ? 894 : 916; // $B803 or $B7CC and the foreground BRA.
        int dx = Difference(previousX, x);
        int dy = Difference(previousY, y);
        clocks += dx == 0 ? 302 : 296; // $B3D7, BEQ at $B3C6.
        if (dx != 0)
        {
            // $B3F9..B418, $B449..B55F. A column always contains 16
            // blocks. Wrapping vertically selects the next scene mid-loop.
            clocks += dx < 0 ? 434 : 390;
            clocks += 1960 + 626 + 16 * 1548 + 134;
            if ((y & 0xF0) != 0)
                clocks += 444 + 626;
            batch[count++] = 64;
            batch[count++] = 64;
        }

        clocks += dy == 0 ? 302 : 296; // $B3E8, BEQ at $B3CE.
        if (dy != 0)
        {
            // $B419..B438, $B560..B699. Split the 18 blocks at each scene
            // edge. A row transmits a pair of four-byte units per block.
            clocks += dy < 0 ? 434 : 390;
            clocks += BuildRow(batch, ref count, x);
        }
        if (count != 0)
            Append(batch[..count]);
        return clocks + 134;
    }

    // $B35A..B365 emits two rows before the scheduler regains control.
    // Return only the two $B560 bodies. The caller owns the $B441 wrappers.
    internal int AppendFillPair(ushort x)
    {
        Span<byte> batch = stackalloc byte[12];
        int count = 0;
        int first = BuildRow(batch, ref count, x);
        int second = BuildRow(batch, ref count, x);
        Append(batch[..count]);
        return first + second;
    }

    private static int BuildRow(Span<byte> batch, ref int count, ushort x)
    {
        int clocks = 1624;
        int remaining = 18;
        int blocks = 16 - ((x >> 4) & 15);
        while (true)
        {
            batch[count++] = (byte) (blocks * 4);
            batch[count++] = (byte) (blocks * 4);
            clocks += 1206 + 1572 * blocks - 6;
            remaining -= blocks;
            if (remaining == 0)
                break;
            clocks += 172 + (remaining >= 16 ? 778 : 700);
            blocks = System.Math.Min(16, remaining);
        }
        return clocks + 234;
    }

    private void Append(ReadOnlySpan<byte> batch)
    {
        int bytes = QueueBytes + 4 * batch.Length;
        for (int i = 0; i < batch.Length; i++)
            bytes += batch[i];
        if (bytes >= 0x800)
            throw new InvalidOperationException("The X2 tile upload queue would wrap.");
        sizes = [.. sizes, .. batch];
        QueueBytes = bytes;
    }

    /// <summary>
    /// Active background routine 2 with +12 clear. Runs from $CF2C JSR to
    /// $CF2F, including its own AppendLayer call. The foreground is separate.
    /// </summary>
    public X2BackgroundCameraWork AppendHalfSpeedBackground(ushort previousX, ushort previousY,
        ushort foregroundX, ushort foregroundY, short offsetX = 0, short offsetY = 0)
    {
        int clocks = 1258 + 354; // $DEDC..DF08, $DF24..DFB4 and $E07B..E08E.
        return AppendBackground(previousX, previousY, unchecked((ushort) ((foregroundX >> 1) + offsetX)),
            unchecked((ushort) ((foregroundY >> 1) + offsetY)), clocks);
    }

    /// <summary>Active routine $0A. $E078 bypasses half-speed target generation.</summary>
    public X2BackgroundCameraWork AppendDirectBackground(ushort currentX, ushort currentY,
        ushort foregroundX, ushort foregroundY, X2BackgroundAnchor anchor)
    {
        var (oldX, oldY, targetX, targetY) = anchor.Resolve(currentX, currentY, foregroundX, foregroundY);
        return AppendBackground(oldX, oldY, targetX, targetY, 1026);
    }

    private X2BackgroundCameraWork AppendBackground(ushort previousX, ushort previousY,
        ushort targetX, ushort targetY, int clocks)
    {
        ushort x = Follow(previousX, targetX, ref clocks);
        ushort y = Follow(previousY, targetY, ref clocks);
        clocks += AppendLayer(previousX, previousY, x, y, background: true);
        return new(x, y, clocks);
    }

    private static ushort Follow(ushort previous, ushort target, ref int clocks)
    {
        int delta = unchecked((short) (target - previous));
        if (delta < 0)
            clocks += 44;
        int distance = System.Math.Abs(delta);
        if (distance < 16)
            return target;
        if (distance >= 0x108)
        {
            clocks += 170;
            return unchecked((ushort) (target + (delta < 0 ? 256 : -256)));
        }
        clocks += delta < 0 ? 154 : 176;
        return unchecked((ushort) (previous + (delta < 0 ? -16 : 16)));
    }
}
