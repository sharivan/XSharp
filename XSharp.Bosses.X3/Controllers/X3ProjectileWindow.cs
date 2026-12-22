using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 $02:D636, shared by boss bodies and projectiles. Each caller decides when to sample the window
/// and whether the current or preceding result enables contact.</summary>
public static class X3ProjectileWindow
{
    public static bool Contains(Vector origin, Vector camera) =>
        Contains(origin.X.Floor(), origin.Y.Floor(), camera.X.Floor(), camera.Y.Floor());

    internal static bool Contains(int x, int y, int left, int top) =>
        unchecked((ushort)(x - left + 32)) < 320 &&
        unchecked((ushort)(y - top + 32)) < 288;
}
