using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 event $54 and projectile $24 on flat foreground tiles in stage pixels.</summary>
public static class CrushCrawfishTerrain
{
    public readonly record struct Contact(Vector Position, byte Flags = 0)
    {
        public bool Wall => (Flags & 3) != 0;
        public bool Grounded => (Flags & 4) != 0;
        public bool Ceiling => (Flags & 8) != 0;
        public bool Any => Flags != 0;
    }

    // $03:D126 selects $06:EC65 for the descent and both dashes.
    public static Contact ResolveBody(Vector proposed, Vector velocity, Func<int, int, CollisionData> materialAt) =>
        Probe(proposed, velocity, 34, 24, 4, false, materialAt);

    // $06:EF74/EF88/EF7E. Only the volley sets $2F to suppress the floor lookahead.
    public static Contact ResolveProjectile(Vector proposed, Vector velocity, CrushCrawfishProjectile kind,
        Func<int, int, CollisionData> materialAt) => kind switch
    {
        CrushCrawfishProjectile.Claw => Probe(proposed, velocity, 22, 18, 3, false, materialAt),
        CrushCrawfishProjectile.Volley => Probe(proposed, velocity, 8, 8, 4, true, materialAt),
        CrushCrawfishProjectile.Contact => Probe(proposed, velocity, 18, 18, 3, false, materialAt),
        _ => new(proposed)
    };

    private static Contact Probe(Vector proposed, Vector velocity, int radiusX, int radiusY, int inset,
        bool jumping, Func<int, int, CollisionData> materialAt)
    {
        var hit = X3FlatTerrain.Probe(proposed, velocity, radiusX, radiusY, inset, jumping, materialAt);
        return new(hit.Position, hit.Flags);
    }
}
