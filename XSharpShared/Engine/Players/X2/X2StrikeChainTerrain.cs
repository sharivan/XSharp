using System;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>Integer side and floor probes for the X2 hooks at $01:9973 and $01:A7E0.</summary>
public static class X2StrikeChainTerrain
{
    public static X2StrikeChainContact Probe(Vector origin, int referenceX, int referenceY,
        bool charged, bool right, Func<int, int, CollisionData> materialAt)
    {
        // The first four bytes of $06:B790/$06:BA17 are the receiver box.
        // $08:CE4C uses bytes +5..9 of the same record for terrain instead.
        int center = charged ? (right ? 4 : -4) : 0;
        int radius = charged ? 8 : 7;
        byte flags = 0, material = 0;
        ProbeSide();

        // At both call sites the hook has no vertical speed and its Y still
        // equals +24. $08:CD85 selects the floor with four pixels of lookahead.
        int floorY = origin.Y.Floor() + 8 + 4;
        for (int i = 0; i < 3; i++)
        {
            int x = origin.X.Floor() + center + (i == 0 ? 0 : i == 1 ? -radius : radius);
            var cell = materialAt(x, floorY);
            int type = (int)cell & 63;
            int surface = floorY & ~15;
            bool slope = type is >= 1 and <= 12;
            if (slope)
            {
                if (i != 0 || !SnesSlopeSurface.TryGetHeight(cell, x & 15, out int height)) continue;
                surface += height;
                if (floorY < surface) continue;
            }
            else if (type < 0x33 && type != 0x13) continue;
            origin += new Vector(0, surface - 1 - 8 - origin.Y.Floor());
            flags |= 4;
            if (slope && ((int)cell & 0x40) != 0)
            {
                int drift = type switch { <= 2 => -288, <= 4 => 288, <= 8 => -256, _ => 256 };
                origin += new Vector(FixedSingle.FromSubpixels(drift), 0);
                ProbeSide();
            }
            break;
        }
        return new(origin, flags, material, referenceX, referenceY);

        void ProbeSide()
        {
            int x = origin.X.Floor();
            if (unchecked((ushort)x) == unchecked((ushort)referenceX)) return;
            bool left = unchecked((sbyte)(x - referenceX)) < 0;
            int side = x + center + (left ? -radius : radius);
            byte mask = left ? (byte)2 : (byte)1;
            flags &= (byte)~mask;
            for (int i = 0; i < 3; i++)
            {
                // Both descriptors inset the two extra probes by three.
                int y = origin.Y.Floor() + (i == 0 ? 0 : i == 1 ? -5 : 5);
                material = (byte)materialAt(side, y);
                int type = material & 63;
                if (type == 0x11)
                {
                    // $08:CFAA stops without anchoring, rounding toward +22.
                    int sum = unchecked((ushort)(referenceX + x));
                    int middle = (sum >> 1) + (referenceX >= unchecked((ushort)x) ? sum & 1 : 0);
                    origin += new Vector(middle - x, 0);
                    return;
                }
                if (type < 0x33) continue;
                // $08:CF7D snaps only the integer word. Player displacement
                // is added later by $01:9A4D against the original +22.
                origin += new Vector((left ? 16 : -1) - (side & 15), 0);
                flags |= mask;
                return;
            }
        }
    }
}
