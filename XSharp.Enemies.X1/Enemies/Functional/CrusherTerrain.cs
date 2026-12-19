using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

internal static class CrusherTerrain
{
    internal static (int Columns, int Neighbors) BreakGround(Vector origin, Func<Vector, byte> tile, Action<Vector, int> set)
    {
        // $82:89B9 (USA Rev 1) opens the right column before the left.
        // Each provisional map must already be visible to the adjacent probes.
        int columns = 0, neighbors = 0;
        var center = origin.RoundToFloor() + (0, 24);
        BreakColumn(center + (8, 0));
        BreakColumn(center + (-8, 0));
        return (columns, neighbors);

        void BreakColumn(Vector point)
        {
            byte code = tile(point);
            if (code < 0x34)
                return;
            columns++;
            int flags = code == 0x35 ? 8 : 0;
            set(point, flags != 0 ? 0x304 : 0x307);

            // $82:8AE0 also refreshes the map above, but it has no mask bit.
            flags |= Probe(point + (16, 0), 1);
            flags |= Probe(point + (-16, 0), 4);
            flags |= Probe(point + (0, 16), 2);
            Probe(point + (0, -16), 0);
            set(point, Map(flags));
        }

        int Probe(Vector neighbor, int bit)
        {
            byte code = tile(neighbor);
            if (code >= 0x34)
                return bit;
            if (code is 0x0F or 0x10)
            {
                // $82:8B62 rebuilds a broken neighbor from its own three
                // solid edges, without propagating to the next broken map.
                neighbors++;
                int flags = code == 0x10 ? 8 : 0;
                if (tile(neighbor + (16, 0)) >= 0x34) flags |= 1;
                if (tile(neighbor + (-16, 0)) >= 0x34) flags |= 4;
                if (tile(neighbor + (0, 16)) >= 0x34) flags |= 2;
                set(neighbor, Map(flags));
            }
            return 0;
        }

        static int Map(int flags) => Crusher.Data.Art.OriginalAnimation.Read(0x86C0EA + flags * 2, false);
    }
}
