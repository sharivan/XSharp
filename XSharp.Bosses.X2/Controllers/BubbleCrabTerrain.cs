using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Terrain = XSharp.Bosses.X2.BubbleCrabControl.Terrain;

namespace XSharp.Bosses.X2;

/// <summary>X2 foreground probes for both Bubble Crab rooms. Positions are unsigned 16.8.</summary>
public static class BubbleCrabTerrain
{
    // $06:C644 and C64E have the same terrain half even when the guard expands.
    public static Terrain Resolve(int previousX, int previousY, int movedX, int movedY, short upward,
        bool right, bool flight, Func<int, int, CollisionData> materialAt) =>
        Probe(previousX, previousY, movedX, movedY, upward, right ? 2 : -2, 0, 16, 16, 12, flight, materialAt);

    public static Terrain ResolveProjectile(int xRaw, int yRaw, int horizontal, int upward, Box box,
        int inset, bool flight, Func<int, int, CollisionData> materialAt) =>
        Probe(xRaw - horizontal, yRaw + upward, xRaw, yRaw, upward, box.Center.X.Floor(), box.Center.Y.Floor(),
            box.Width.Floor() / 2, box.Height.Floor() / 2, inset, flight, materialAt);

    private static Terrain Probe(int previousX, int previousY, int movedX, int movedY, int upward,
        int offsetX, int offsetY, int radiusX, int radiusY, int inset, bool flight,
        Func<int, int, CollisionData> materialAt)
    {
        var hit = X2FlatTerrain.Resolve(movedX, movedY, previousX, previousY, upward,
            offsetX, offsetY, radiusX, radiusY, inset, materialAt, flight);
        int contact = hit.Wall ? movedX < previousX ? 2 : 1 : 0;
        if (hit.Floor) contact |= 4;
        if (hit.Ceiling) contact |= 8;
        return new Terrain(hit.X256 & 0xFFFFFF, hit.Y256 & 0xFFFFFF, (byte)contact);
    }
}
