using XSharp.Enemies.X1;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

/// <summary>Resolve the captive's upward sweep while the player's ordinary physics are suspended.</summary>
internal static class KuwangerCaptureMotion
{
    // $86:A552 + 5, player terrain descriptor.
    internal static readonly X1TerrainCollider Collider = new(0, -1, 7, 17, 8);

    // $87:8F86 and $87:8FA2 write only the integer X word.
    internal static Vector Pin(Vector origin, int x) => origin + new Vector(x - origin.X.Floor(), 0);

    internal static (Vector Position, bool AtCeiling) Lift(Vector origin, Func<int, int, CollisionData> materialAt)
    {
        var result = X1EnemyTerrain.Resolve(origin - new Vector(0, BoomerKuwangerControl.LiftPixels),
            (ushort)origin.X.Floor(), (ushort)origin.Y.Floor(), 0, 0, 8, false, Collider,
            sample => (byte)materialAt(sample.X, sample.Y));
        // $84:9542 adjusts the integer word. Preserve the full engine fraction.
        return (origin + new Vector(0, result.Origin.Y.Floor() - origin.Y.Floor()), (result.Contact & 8) != 0);
    }
}
