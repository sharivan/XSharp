using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 event $59 and projectile $22 on the flat foreground of Gravity Beetle's arena.</summary>
public static class GravityBeetleTerrain
{
    public readonly record struct Contact(Vector Position, int Flags = 0)
    {
        public bool Wall => (Flags & 3) != 0;
        public bool Grounded => (Flags & 4) != 0;
        public bool Ceiling => (Flags & 8) != 0;
        public bool Any => Flags != 0;
    }

    // $06:ED06/ED10 + 5. The four-pixel dash offset belongs only to combat.
    // $13:F4FF sets $2F for the jump, including airborne stun. $13:F540 clears it on landing.
    public static Contact ResolveBody(Vector proposed, Vector velocity, bool dashing, bool jumping,
        Func<int, int, CollisionData> materialAt) =>
        Probe(proposed, velocity, 22, dashing ? 20 : 24, 8, jumping, materialAt);

    // $08:A62C/A6AF/A6CE. The radius grows only after the colliding movement.
    public static Contact ResolveOrb(Vector proposed, Vector velocity, int radius, Func<int, int, CollisionData> materialAt)
    {
        if (radius is not (4 or 8 or 12))
            throw new ArgumentOutOfRangeException(nameof(radius));
        return Probe(proposed, velocity, radius, radius, radius, false, materialAt);
    }

    // $06:EF1D and $06:EF46. The field's stationary combat descriptor is never used for ascent.
    public static Contact ResolveCarry(Vector proposed, Vector velocity, Func<int, int, CollisionData> materialAt) =>
        Probe(proposed, velocity, 20, 18, 0, false, materialAt);

    public static Contact ResolveField(Vector proposed, Vector velocity, Func<int, int, CollisionData> materialAt) =>
        Probe(proposed, new Vector(0, velocity.Y), 12, 12, 12, false, materialAt);

    private static Contact Probe(Vector proposed, Vector velocity, int radiusX, int radiusY, int inset,
        bool jumping, Func<int, int, CollisionData> materialAt)
    {
        var hit = X3FlatTerrain.Probe(proposed, velocity, radiusX, radiusY, inset, jumping, materialAt);
        return new(hit.Position, hit.Flags);
    }
}
