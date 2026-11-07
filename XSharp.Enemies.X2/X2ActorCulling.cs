namespace XSharp.Enemies.X2;

/// <summary>Integer camera window used by X2 USA $00:D813, independently of rendering.</summary>
internal static class X2ActorCulling
{
    internal static bool IsOutsideCamera(int x, int y, int cameraX, int cameraY) =>
        unchecked((ushort)(x - cameraX + 64)) >= 384 ||
        unchecked((ushort)(y - cameraY + 64)) >= 352;
}
