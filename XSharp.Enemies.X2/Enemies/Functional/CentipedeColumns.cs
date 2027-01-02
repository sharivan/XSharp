using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

// Type 0/$15 at $03:E938. The counter is the index of the next
// candidate. A block can stop counting before releasing its column.
internal sealed class CentipedeColumns
{
    // $06:E6EE, indexed by (center - $1030) >> 5.
    private static readonly byte[] Limits =
    [
        0, 3, 8, 8, 5, 4, 4, 4, 7, 10, 10, 10, 6, 3, 1, 1, 1, 1, 10,
        10, 5, 3, 2, 1, 7, 10, 10, 7, 1, 0, 2, 3, 4, 4, 0, 7, 8, 8
    ];
    private readonly byte[] heights = new byte[38];
    private readonly bool[] occupied = new bool[38];
    private int lastAlarm;
    internal int Pending { get; private set; }
    internal int Tier { get; private set; }
    internal bool Closed { get; private set; }

    internal static int Column(int x) => (x - 0x1030) >> 5;

    internal void Advance(int playerX, int cameraX, int cameraY, int alarm, RNG rng,
        Func<int, int, int, bool> admit)
    {
        if (Closed) return;
        if (alarm != 0 && alarm != lastAlarm && Tier < 4) Tier++;
        lastAlarm = alarm;
        if (playerX < 0x1018) return;
        if (playerX >= 0x14D8)
        {
            Closed = true;
            return;
        }

        // Generate all six even at saturation. Across all 65,536 seeds,
        // productive sequences finish in <=16 calls. Avoid a hang on
        // degenerate seeds, e.g. zero in a hand-authored save.
        Span<int> picks = stackalloc int[6];
        int count = 0;
        for (int draw = 0; draw < 16 && count < picks.Length; draw++)
        {
            int candidate = rng.NextValue() & 15;
            if (!picks[..count].Contains(candidate))
                picks[count++] = candidate;
        }
        if (count < picks.Length) return;

        while (Pending < picks.Length)
        {
            int left = ((cameraX + 32 * picks[Pending]) & 0xFFE0) - 128;
            if (left is < 4160 or > 5312) break;
            int x = left + 16;
            int index = Column(x);
            if (occupied[index] || heights[index] >= Limits[index]) break;
            if (!admit(x, (cameraY - 64) & 0xFFE0, 2 + Tier)) break;
            occupied[index] = true;
            Pending++;
        }
    }

    internal void Destroy(int x)
    {
        Pending--;
        Unlock(x);
    }

    internal void Unlock(int x) => occupied[Column(x)] = false;

    // $03:CE53. Occupancy persists during the last animation.
    internal void Land(BaseEngine engine, int x, int y)
    {
        Pending--;
        heights[Column(x)]++;
        CopyRow(engine, x, y - 8);
        CopyRow(engine, x, y + 8);
    }

    internal void Finish(BaseEngine engine, int x, int y)
    {
        if (y >= 0x6B0) CopyRow(engine, x, y + 24);
        Unlock(x);
    }

    // $03:CF10. A zero source leaves Y advanced by 512 for the
    // second call in the pair. Nonzero copies leave the source intact.
    private static void CopyRow(BaseEngine engine, int x, int y)
    {
        var layout = engine.World.ForegroundLayout;
        var empty = engine.ResolveLevelMap("ForegroundTilemap", 0);
        for (int dx = -8; dx <= 8; dx += 16)
        {
            Vector destination = (x + dx, y);
            Vector source = destination + (0, 512);
            if (!layout.BoundingBox.Contains(source) || !layout.BoundingBox.Contains(destination)) return;
            var map = layout.GetMapFrom(source);
            if (map == null || ReferenceEquals(map, empty))
                y += 512;
            else
            {
                layout.SetMapLocal(destination, map);
                if (map.CollisionData == CollisionData.SOLID)
                    engine.Player?.ResolveX2MapInsertion(destination);
            }
        }
    }
}
