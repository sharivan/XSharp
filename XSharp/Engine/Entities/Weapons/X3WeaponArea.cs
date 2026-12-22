using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>Integer-origin tests for the X3 submission ($02:D636) and lifetime ($02:D58A) windows.</summary>
public static class X3WeaponArea
{
    public static bool Contains(Vector origin, Camera camera, int margin = 32) =>
        camera == null || Contains(origin, camera.LeftTop, camera.Width.Floor(), camera.Height.Floor(), margin);

    internal static bool Contains(Vector origin, Vector camera, int width, int height, int margin = 32)
    {
        int x = origin.X.Floor() - camera.X.Floor();
        int y = origin.Y.Floor() - camera.Y.Floor();
        return x >= -margin && x < width + margin && y >= -margin && y < height + margin;
    }
}
