using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>
/// One $3E child. All three clocks tick independently. A publication
/// replaces the room byte even when the preceding sibling wrote it.
/// </summary>
[XSharp.Serialization.Serializable]
public sealed class RexTimerControl
{
    public int Ticks { get; private set; }
    public int Remaining { get; private set; }
    public Vector Origin { get; private set; }
    public bool Retiring { get; private set; }

    public void Start(int variant)
    {
        if (variant is < 1 or > 3) throw new ArgumentOutOfRangeException(nameof(variant));
        Origin = (2496 + 160 * variant, 552);
        Remaining = 9;
        Ticks = 300;
        Retiring = false;
    }

    // $3C:B482..B4D1. The last request still emits the patch but
    // publishes no zero byte and does not move the child again.
    public bool Advance(bool parentReady, out Vector patch)
    {
        patch = default;
        if (!parentReady || Retiring)
        {
            Retiring = true;
            return false;
        }
        if (--Ticks != 0) return false;
        Ticks = 300;
        patch = Origin - (72, 32);
        if (--Remaining == 0) Retiring = true;
        else Origin += (0, 16);
        return true;
    }
}
