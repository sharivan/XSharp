using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

public enum HighwayCollapseSection
{
    LowerLeft,
    UpperLeft,
    UpperRight,
    Center,
    RightEnd,
    LeftEnd
}

/// <summary>X1 USA 1.1 $82:E727..EAC3. The road stays in the map during the
/// warning, then the actor owns the detached slab and its rider.</summary>
[XSharp.Serialization.Serializable]
public sealed class HighwayCollapseMotion
{
    private readonly HighwayCollapseSection section;

    public Vector Origin { get; private set; }
    public short Upward { get; private set; }
    public byte Mode { get; private set; }
    public byte Delay { get; private set; }
    public bool Falling => (Mode & 2) == 0;
    public bool CarryPlayer { get; private set; }
    public Vector PlayerDisplacement { get; private set; }
    public byte PlayerContact { get; private set; }

    public HighwayCollapseMotion(Vector origin, HighwayCollapseSection section)
    {
        this.section = section;
        Origin = origin;
        Mode = section switch
        {
            HighwayCollapseSection.LowerLeft or HighwayCollapseSection.UpperLeft or HighwayCollapseSection.UpperRight => 2,
            HighwayCollapseSection.Center => 6,
            HighwayCollapseSection.RightEnd => 10,
            HighwayCollapseSection.LeftEnd => 14,
            _ => throw new ArgumentOutOfRangeException(nameof(section))
        };
    }

    /// <summary>Supply the current player box and the ground flag from before final terrain
    /// resolution. Tile probes and patch anchors are absolute integer positions.
    /// Each fracture(right, initial) draws one debris pattern, even when its pool is full.</summary>
    public void Advance(Box? player, bool landed, Func<Vector, byte> tile,
        Action<bool, bool> fracture, Action<int, Vector> patch)
    {
        PlayerDisplacement = Vector.NULL_VECTOR;
        PlayerContact = 0;
        if (Falling)
        {
            Fall(player, landed);
            return;
        }

        Vector anchor = Origin.RoundToFloor();
        bool Solid(int dx) => tile(anchor + (dx, 0)) >= 0x34;
        bool single = Mode == 2;
        bool right = section == HighwayCollapseSection.UpperRight;

        // $E7C2/$E809: a neighboring edit can free the center even without a player.
        if (Mode == 6 && (Delay == 0 ? !Solid(32) && !Solid(-32) : !Solid(0)))
        {
            Release(player, landed);
            return;
        }

        if (Delay == 0)
        {
            if (!landed || player is not Box box || !Overlap(box, out int dx, out int dy) ||
                System.Math.Abs(dx) >= 16 || dy > 0)
                return;
            Delay = 30;
            if (single)
                fracture(right, true);
            else
            {
                if (Solid(32))
                    fracture(true, true);
                if (Solid(-32))
                    fracture(false, true);
            }
            return;
        }

        if (--Delay != 0)
            return;

        if (single)
        {
            // $E96B uses the single-section row $86:DA39, then emits a second burst.
            int id = section switch
            {
                HighwayCollapseSection.LowerLeft => 3,
                HighwayCollapseSection.UpperLeft => 4,
                _ => 5
            };
            patch(id, anchor - (32, 32));
            fracture(right, false);
        }
        else
        {
            // Joined sections sample their neighbors again and emit debris BEFORE
            // writing the map. Far supports only select a patch, never another burst.
            int mask = 0;
            int offset;
            switch (section)
            {
                case HighwayCollapseSection.Center:
                    offset = 64;
                    if (Solid(32))
                    {
                        fracture(true, false);
                        mask |= 1;
                    }
                    if (Solid(-32))
                    {
                        fracture(false, false);
                        mask |= 4;
                    }
                    break;
                case HighwayCollapseSection.RightEnd:
                    offset = 96;
                    fracture(true, false);
                    if (Solid(-32))
                    {
                        fracture(false, false);
                        mask |= 2;
                    }
                    if (Solid(-64))
                        mask |= 4;
                    break;
                default:
                    offset = 32;
                    fracture(false, false);
                    if (Solid(32))
                    {
                        fracture(true, false);
                        mask |= 2;
                    }
                    if (Solid(64))
                        mask |= 1;
                    break;
            }
            ReadOnlySpan<byte> patches = [6, 7, 6, 8, 9, 10, 11]; // $86:DA3C
            patch(patches[mask], anchor - (offset, 34));
        }
        Release(player, landed);
    }

    private void Release(Box? player, bool landed)
    {
        // Single slabs return from the debris loop with an 8-bit index
        // ($82:E992, Rev 1 $82:E999). They first resolve the rider in Fall.
        // The joined slab paths can already have a rider at release.
        bool single = Mode == 2;
        Mode += 2;
        CarryPlayer = !single && landed && player is Box box && Overlap(box, out _, out _);
        if (CarryPlayer)
            PlayerContact = 4;
    }

    // $84:9C0E compares integer centers and includes both edges of $86:DA55.
    private bool Overlap(Box player, out int dx, out int dy)
    {
        dx = player.Center.X.Floor() - Origin.X.Floor();
        dy = player.Center.Y.Floor() - Origin.Y.Floor();
        return System.Math.Abs(dx) <= 12 + player.Width.Floor() / 2 &&
               System.Math.Abs(dy) <= 28 + player.Height.Floor() / 2;
    }

    private void Fall(Box? player, bool landed)
    {
        // $82:E79A integrates gravity first. $84:AB81 transfers only the change
        // in whole pixels to a previous rider who has no other support.
        int previousY = Origin.Y.Floor();
        Upward = unchecked((short)(Upward - 48));
        Origin -= (0, FixedSingle.FromSubpixels(Upward));
        bool carry = CarryPlayer;
        CarryPlayer = false;
        if (player is not Box box)
            return;
        if (carry && !landed)
            PlayerDisplacement = (0, Origin.Y.Floor() - previousY);

        int halfWidth = box.Width.Floor() / 2;
        int halfHeight = box.Height.Floor() / 2;
        if (Overlap(box + PlayerDisplacement, out int dx, out int dy))
        {
            int xDepth = 12 + halfWidth - System.Math.Abs(dx);
            int yDepth = 28 + halfHeight - System.Math.Abs(dy);
            if (xDepth < yDepth)
            {
                int amount = System.Math.Min(8, xDepth);
                PlayerDisplacement += (dx > 0 ? amount : -amount, 0);
                PlayerContact = dx > 0 ? (byte)1 : (byte)2;
            }
            else if (dy <= 0)
            {
                PlayerDisplacement -= (0, System.Math.Min(8, yDepth));
                CarryPlayer = true;
                PlayerContact = 4;
            }
            else if (!landed)
                PlayerContact = 8;
        }

        // $84:AB56 rechecks the displaced player with $86:DA5A (0,+2,20,26).
        Vector center = box.Center + PlayerDisplacement;
        dx = center.X.Floor() - Origin.X.Floor();
        dy = center.Y.Floor() - Origin.Y.Floor() - 2;
        if (System.Math.Abs(dx) <= 20 + halfWidth && System.Math.Abs(dy) <= 26 + halfHeight)
            PlayerContact |= dx > 0 ? (byte)0xC0 : (byte)0x80;
    }
}
