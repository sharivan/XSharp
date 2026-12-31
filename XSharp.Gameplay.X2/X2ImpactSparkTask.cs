namespace XSharp.Gameplay.X2;

// Small actor $09, subtype one. This request is made from the weapon
// pool, after the player's effects but before the ordinary small pass.
internal sealed class X2ImpactSparkTask
{
    private readonly NativeAnimation animation = new(0x17, 1);
    private readonly ushort x, y;
    private bool initial = true;
    internal int Slot { get; }
    internal bool Released { get; private set; }
    internal X2Cx4SpriteRecord? Sprite { get; private set; }

    private X2ImpactSparkTask(int slot, ushort x, ushort y)
    {
        Slot = slot;
        this.x = x;
        this.y = y;
    }

    internal static X2ImpactSparkTask? Allocate(ulong occupied, ushort x, ushort y, out int releaseCycles)
    {
        if (occupied >= (1UL << 40))
            throw new ArgumentOutOfRangeException(nameof(occupied));
        int index = System.Numerics.BitOperations.TrailingZeroCount(~occupied);
        releaseCycles = index == 40 ? 7910 : 1412 + 174 * index;
        return index == 40 ? null : new(index, x, y);
    }

    internal int Visit(ushort cameraX, ushort cameraY, bool full = false)
    {
        if (Released)
            throw new InvalidOperationException("The X2 impact spark already ended.");
        Sprite = null;
        int clocks = initial ? 1638 : 0;
        initial = false;
        // $08:C673 is also called on the initialization and removal visits.
        bool done = animation.Marker;
        bool advance = animation.Remaining == 1;
        animation.Advance();
        if (done)
        {
            Released = true;
            return 740;
        }
        clocks += 244 + (advance ? 806 : 232) + (animation.Marker ? 78 : 0);
        // $D859 selects the first priority queue at $D89B.
        if (unchecked((ushort)(x - cameraX + 32)) >= 320) return clocks + 294;
        if (unchecked((ushort)(y - cameraY + 16)) >= 256) return clocks + 458;
        if (full) return clocks + 680;
        Sprite = new X2Cx4SpriteRecord(animation.Sheet, animation.Frame, 0x24, y) { X = x }.InSmallSlot(Slot);
        return clocks + 852;
    }
}
