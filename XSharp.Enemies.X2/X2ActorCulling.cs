namespace XSharp.Enemies.X2;

/// <summary>Integer camera window used by X2 USA $00:D813, independently of rendering.</summary>
internal static class X2ActorCulling
{
    internal static bool IsOutsideCamera(int x, int y, int cameraX, int cameraY)
    {
        return unchecked((ushort) (x - cameraX + 64)) >= 384 ||
        unchecked((ushort) (y - cameraY + 64)) >= 352;
    }

    /// <summary>The tighter draw-only window at $00:D859; leaving it does not remove an effect.</summary>
    internal static bool IsInsideDrawWindow(int x, int y, int cameraX, int cameraY)
    {
        return unchecked((ushort) (x - cameraX + 32)) < 320 && unchecked((ushort) (y - cameraY + 16)) < 256;
    }

    /// <summary>Larger body draw window at $00:D834; distinct from projectile D859.</summary>
    internal static bool IsInsideLargeDrawWindow(int x, int y, int cameraX, int cameraY)
    {
        return unchecked((ushort) (x - cameraX + 96)) < 448 && unchecked((ushort) (y - cameraY + 80)) < 384;
    }
}
