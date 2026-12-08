using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Five terrain bytes at a native descriptor+5; the preceding combat box is independent.</summary>
public readonly record struct X1TerrainCollider(sbyte X, sbyte Y, byte HalfWidth, byte HalfHeight, byte Inset);
public readonly record struct X1TerrainSample(byte Phase, ushort X, ushort Y);
public readonly record struct X1TerrainResult(Vector Origin, byte Contact, byte Below, byte Side, byte Airborne, byte Gravity)
{
    // Native slot29/2A retain the last probe offsets after the integer correction.
    // A subsequent8490A0 lookup uses the corrected origin plus these offsets.
    public sbyte ProbeOffsetX { get; init; }
    public sbyte ProbeOffsetY { get; init; }
}

/// <summary>
/// X1 USA $84:91BE..9957, non-player context ($1F1C=0). Integer corrections
/// retain coordinate fractions. The three ordered probe families and all64
/// masked tile dispatches are explicit; original player damage/movement side
/// effects belong to the player controller, not this enemy terrain service.
/// </summary>
public static class X1EnemyTerrain
{
    public static X1TerrainResult Resolve(Vector moved, ushort previousX, ushort previousY,
        short upward, byte gravity, byte airborne, bool mirrored, X1TerrainCollider box,
        Func<X1TerrainSample, byte> sample, byte previousBelow = 0, byte previousSide = 0)
    {
        var service = new Resolver(moved, previousX, previousY, upward, gravity, airborne, mirrored, box, sample, previousBelow, previousSide);
        service.Run();
        return new(service.Origin, service.Contact, service.Below, service.Side, service.Airborne, service.Gravity)
        { ProbeOffsetX = service.ProbeOffsetX, ProbeOffsetY = service.ProbeOffsetY };
    }

    private sealed class Resolver(Vector origin, ushort previousX, ushort previousY, short upward,
        byte gravity, byte airborne, bool mirrored, X1TerrainCollider box, Func<X1TerrainSample, byte> sample, byte below, byte side)
    {
        internal Vector Origin = origin;
        internal byte Contact, Below = below, Side = side, Airborne = airborne, Gravity = gravity;
        private int X => unchecked((ushort) Origin.X.Floor());
        private int Y => unchecked((ushort) Origin.Y.Floor());
        private int CenterX => mirrored ? unchecked((sbyte) -box.X) : box.X;
        private int probeX, probeY, tileTop, column, row, padMask, depth;
        private byte raw;
        internal sbyte ProbeOffsetX => unchecked((sbyte) probeX);
        internal sbyte ProbeOffsetY => unchecked((sbyte) probeY);

        internal void Run()
        {
            Horizontal();
            short dy = unchecked((short) (Y - previousY));
            if (dy < 0 || dy == 0 && upward > 0)
                Head();
            else
                Floor();
        }
        private void SetX(int value)
        {
            Origin = (FixedSingle.FromPixelsAndSubPixels(unchecked((ushort) value), (byte) (Origin.X.RawValue >> 8)), Origin.Y);
        }

        private void SetY(int value)
        {
            Origin = (Origin.X, FixedSingle.FromPixelsAndSubPixels(unchecked((ushort) value), (byte) (Origin.Y.RawValue >> 8)));
        }

        private void MoveX(int subpixels)
        {
            Origin = (FixedSingle.FromRawValue(unchecked(Origin.X.RawValue + (subpixels << 8))), Origin.Y);
        }

        private byte Lookup(byte phase)
        {
            ushort x = unchecked((ushort) (X + unchecked((sbyte) probeX)));
            ushort y = unchecked((ushort) (Y + unchecked((sbyte) probeY)));
            column = (x & 15) + 1;
            row = (y & 15) + 1;
            tileTop = y & 0xFFF0;
            return raw = sample(new(phase, x, y));
        }
        private void Horizontal()
        {
            // SEP20 preserves Z from the preceding16-bit subtraction. The
            // zero test uses the whole displacement; BIT00 later uses its low
            // byte's sign, independently of the stored velocity.
            short displacement = unchecked((short) (X - previousX));
            if (displacement == 0)
                return;
            sbyte dx = unchecked((sbyte) displacement);
            probeX = unchecked((sbyte) (CenterX + (dx < 0 ? -box.HalfWidth : box.HalfWidth)));
            foreach (int y in new[] { (int) box.Y, box.Y - box.HalfHeight + box.Inset, box.Y + box.HalfHeight - box.Inset })
            {
                probeY = unchecked((sbyte) y);
                Side = Lookup(1);
                int tile = Side & 63;
                byte bit = probeX < 0 ? (byte) 2 : (byte) 1;
                if (tile == 0x11)
                {
                    int current = X, sum = unchecked((ushort) (previousX + current));
                    SetX((sum >> 1) + ((sum & 1) != 0 && previousX >= current ? 1 : 0));
                    Contact &= unchecked((byte) ~bit);
                    return;
                }
                if (tile >= 0x33)
                {
                    SetX(X + (probeX < 0 ? 17 - column : -column));
                    Contact |= bit;
                    return;
                }
                Contact &= unchecked((byte) ~bit);
            }
        }
        private void Head()
        {
            probeY = unchecked((sbyte) (box.Y - box.HalfHeight));
            foreach (int x in new[] { CenterX, CenterX - box.HalfWidth, CenterX + box.HalfWidth })
            {
                probeX = unchecked((sbyte) x);
                Contact &= 0xF7;
                Below = Lookup(2);
                int tile = Below & 63;
                if (tile >= 0x33)
                {
                    SetY(Y + 17 - row);
                    Contact |= 8;
                    return;
                }
            }
        }
        private void Floor()
        {
            padMask = 0x80 | (Airborne == 0 ? 4 : 0);
            probeY = unchecked((sbyte) (box.Y + box.HalfHeight));
            foreach (int x in new[] { CenterX, CenterX - box.HalfWidth, CenterX + box.HalfWidth })
            {
                probeX = unchecked((sbyte) x);
                int offset = probeY;
                probeY = unchecked((sbyte) (probeY + (padMask & 127)));
                Below = Lookup(3);
                probeY = offset;
                if (FloorDispatch())
                    return;
                padMask &= 127;
            }
        }
        private bool FloorDispatch()
        {
            if (++depth > 1024)
                throw new InvalidOperationException("Unterminated X1 terrain step-up chain.");
            try
            {
                Contact &= 0xFB;
                int tile = Below & 63;
                bool hit;
                switch (tile)
                {
                    case 1:
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                    case 6:
                    case 7:
                    case 8:
                    case 9:
                    case 10:
                    case 11:
                    case 12:
                        hit = Slope(tile);
                        break;
                    case 0x11:
                        Origin = (Origin.X, FixedSingle.FromRawValue(unchecked(Origin.Y.RawValue + 0x2000)));
                        // $9945 writes scratch $1E (D=0), not slot $1E,X.
                        Airborne = 8;
                        hit = true;
                        break;
                    case 0x13:
                    case 0x34:
                    case 0x35:
                    case 0x36:
                    case 0x3B:
                    case 0x3C:
                    case 0x3D:
                        hit = Flat();
                        break;
                    case 0x37:
                    case 0x38:
                        hit = Flow(tile == 0x38);
                        break;
                    case 0x39:
                    case 0x3A:
                        hit = StepUp();
                        break;
                    case 0x33:
                    case 0x3E:
                    case 0x3F:
                        if (unchecked((sbyte) (row - (padMask & 127) - 2)) < 0)
                            hit = false;
                        else
                        {
                            row = unchecked((byte) (row - 2));
                            hit = Flat();
                        }
                        break;
                    default:
                        hit = false;
                        break; // empty/ladder/water and unused aliases
                }
                if (hit)
                    Contact |= 4;
                return hit;
            }
            finally { depth--; }
        }
        private bool Flat()
        {
            SetY(Y + (padMask & 127) - row);
            Airborne = 0;
            return true;
        }
        private bool Slope(int tile)
        {
            if ((padMask & 128) == 0)
                return false;
            int height, adjust, drift;
            if (tile <= 2)
            {
                height = 16 - (column >> 1) - (tile == 2 ? 8 : 0);
                adjust = tileTop + 15 - (column >> 1) - (tile == 2 ? 8 : 0) - (byte) probeY;
                drift = -288;
            }
            else if (tile <= 4)
            {
                height = (column >> 1) + (tile == 3 ? 8 : 0);
                adjust = tileTop + height - (byte) probeY - 1;
                drift = 288;
            }
            else if (tile <= 8)
            {
                height = 16 - (tile - 5) * 4 - (column >> 2);
                adjust = tileTop + height - (byte) probeY - 1;
                drift = -256;
            }
            else
            {
                height = 12 - (tile - 9) * 4 + (column >> 2);
                adjust = tileTop + height - (byte) probeY - 1;
                drift = 256;
            }
            if (height >= row)
                return false;
            bool conveyor = (raw & 64) != 0;
            SetY(adjust);
            // BIT $17 executes in M16: V reads raw terrain byte $18 bit6,
            // not a flag in scratch byte $17. Drift then rechecks the sides.
            if (conveyor)
            {
                MoveX(drift);
                Horizontal();
            }
            return true;
        }
        private bool Flow(bool right)
        {
            Flat();
            MoveX(right ? 128 : -128);
            Horizontal();
            return true;
        }
        private bool StepUp()
        {
            int original = Below;
            SetY(Y + (padMask & 127) - 16);
            Below = Lookup(3);
            if ((padMask & 128) != 0)
            {
                row = 128;
                FloorDispatch();
                return true;
            }
            SetY(Y + 16 - (padMask & 127));
            return (original & 64) == 0 ? Flat() : Flow((original & 63) == 0x3A);
        }
    }
}
