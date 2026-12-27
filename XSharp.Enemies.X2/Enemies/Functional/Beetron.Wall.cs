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

    private bool TryHitWall()
    {
        if (Engine.CurrentGame != OriginalGame.X2) return false;
        Box probe = WorldCollider.RightCollider + Consts.STEP_RIGHT_VECTOR;
        foreach (var placement in Engine.World.GetCollisionPlacements(probe, CollisionFlags.TOP_LADDER, true, false, this))
        {
            // $07:D3B8..D425. Other solid walls still reverse the full sweep.
            if (placement.CollisionData != CollisionData.LAVA) continue;
            struckMap = placement.ObstableBox.LeftTop;
            ReleaseLinks();
            Velocity = Vector.NULL_VECTOR;
            ContactDamage = 0;
            flightPhase = FlightPhase.WallImpact;
            return true;
        }
        return false;
    }

    private void OpenWall()
    {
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
