using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 event $58 and projectile $27. Positions are in stage pixels.</summary>
public static class VoltCatfishTerrain
{
    public readonly record struct Contact(Vector Position, byte Flags = 0)
    {
        public bool Wall => (Flags & 3) != 0;
        public bool Grounded => (Flags & 4) != 0;
        public bool Ceiling => (Flags & 8) != 0;
        public bool Any => Flags != 0;
    }

    // $13:EB30 selects $06:ECF2. Use actual displacement even when the dash retains Y speed.
    public static Contact ResolveBody(Vector proposed, Vector velocity, bool airborne,
        Func<int, int, CollisionData> materialAt)
    {
        var hit = X3FlatTerrain.Probe(proposed, velocity, 24, 24, 0, airborne, materialAt);
        return new(hit.Position, hit.Flags);
    }

    // $08:AEFD selects $06:EFF7. Only the single and outgoing volleys call $04:C0F7.
    public static Contact ResolveProjectile(Vector proposed, Vector velocity, VoltCatfishProjectile kind,
        Func<int, int, CollisionData> materialAt)
    {
        if (kind is not (VoltCatfishProjectile.Single or VoltCatfishProjectile.FirstVolley or VoltCatfishProjectile.SecondVolley))
            return new(proposed);

        var hit = X3FlatTerrain.Probe(proposed, velocity, 6, 6, 4, false, materialAt);
        return new(hit.Position, hit.Flags);
    }

    // $13:EE8C tests both player side bits ($0A03 & 3), regardless of the pull direction.
    public static bool PullBlocked(bool blockedLeft, bool blockedRight) => blockedLeft || blockedRight;

    // $13:EEA0/EEAC modify only $09DD. Preserve the high byte and the subpixel remainder.
    public static Vector ApplyPull(Vector player, int delta)
    {
        int low = player.X.Floor() & 255;
        return player + (((low + delta) & 255) - low, 0);
    }
}
