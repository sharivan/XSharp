using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 event $57. Terrain descriptor $06:ECE0 + 5 is (0,−2,30,27,4).</summary>
public static class ToxicSeahorseTerrain
{
    public readonly record struct Contact(Vector Position, byte Flags = 0);

    // $13:E5BB enters with $2F clear. $13:E707 sets it at takeoff. Keep it
    // through airborne stagger until $04:C620 cancels it on floor contact.
    public static Contact ResolveBody(Vector proposed, Vector velocity, bool airborne,
        Func<int, int, CollisionData> materialAt)
    {
        var hit = X3FlatTerrain.Probe(proposed - (0, 2), velocity, 30, 27, 4, airborne, materialAt);
        return new(hit.Position + (0, 2), hit.Flags);
    }
}
