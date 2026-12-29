using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public sealed partial class Beetron
{
    [NamedSnapshotOnly] private Vector struckMap;

    // $08:CD5E uses the integer center after integration and preserves
    // both fractions on correction. The first solid side probe supplies
    // $2D even if another row of the same strip has a different material.
    private byte Sweep(out CollisionData sideMaterial)
    {
        sideMaterial = CollisionData.NONE;
        if (Velocity == Vector.NULL_VECTOR) return 0;
        Vector requested = Origin + Velocity;
        if (flightPhase == FlightPhase.Rebound)
        {
            // $D42A integrates without running the terrain routine.
            Origin = requested;
            return 0;
        }
        var terrain = flightPhase == FlightPhase.Falling ?
            new X2TerrainSweep(0, -2, 26, 15, 8) : new X2TerrainSweep(13, 0, 39, 11, 8);
        CollisionData first = CollisionData.NONE;
        Vector cell = Vector.NULL_VECTOR;
        CollisionData Read(int x, int y)
        {
            var material = Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
                ?.CollisionData ?? CollisionData.NONE;
            if (first == CollisionData.NONE && ((int)material & 63) >= 0x33)
            {
                first = material;
                cell = new Vector(x & ~15, y & ~15) + Consts.WORLD_OFFSET;
            }
            return material;
        }
        Origin = terrain.Resolve(Origin, requested, Velocity.Y.RawValue >> 8, Read, out byte contacts, airborne: true);
        if ((contacts & 1) != 0)
        {
            sideMaterial = first;
            struckMap = cell;
        }
        return contacts;
    }

    private void OpenWall()
    {
        BodyPieces();
        // $07:D47B calls $2A:A800 before requesting the explosion. The
        // three scripts replace a vertical strip of six foreground maps.
        // Anchor the edit at the actual struck column so translated rooms
        // and other placements of the same scene stay independent.
        var layout = Engine.World.ForegroundLayout;
        Vector first = struckMap;
        Vector step = (0, Consts.MAP_SIZE);
        for (int i = 0; i < 3 && layout.GetMapFrom(first - step)?.CollisionData == CollisionData.LAVA; i++)
            first -= step;
        if (first.Y >= Consts.MAP_SIZE &&
            layout.GetMapFrom(first - step)?.CollisionData == CollisionData.SOLID &&
            layout.GetMapFrom(first + 4 * step)?.CollisionData == CollisionData.SOLID &&
            Enumerable.Range(0, 4).All(i => layout.GetMapFrom(first + i * step)?.CollisionData == CollisionData.LAVA))
        {
            var maps = ResolveWallMaps();
            if (maps != null)
                for (int i = 0; i < maps.Length; i++)
                    layout.SetMapLocal(first + (i - 1) * step, maps[i]);
        }
        // $07:D4CB. Only successful searches advance Y or consume a
        // random X. The initial Y is 24 pixels below the upper cap.
        Vector next = first - Consts.WORLD_OFFSET + (0, 8);
        for (int i = 0; i < 16; i++)
            if (EmitPiece(0xCC, next, scatter: true)) next += (0, 4);
        X2EnemyFactories.EnsureDispatcher(Engine).SpawnExplosion(Origin);
    }

    private Map[]? ResolveWallMaps()
    {
        // $04:E1E6..E200. Only the upper strip has a different lower cap.
        int foot = (ushort)Origin.Y.Floor() < 0x580 ? 22 : 6;
        var maps = new Map[6];
        try
        {
            for (int i = 0; i < maps.Length; i++)
            {
                maps[i] = Engine.ResolveLevelMap("ForegroundTilemap", i == 5 ? foot : i + 1);
                if (maps[i]?.CollisionData != (i is 0 or 5 ? CollisionData.SOLID : CollisionData.NONE))
                    return null;
            }
        }
        catch (ArgumentOutOfRangeException)
        {
            // An authored room may lack the stage's replacement tilemap.
            return null;
        }
        return maps;
    }
}
