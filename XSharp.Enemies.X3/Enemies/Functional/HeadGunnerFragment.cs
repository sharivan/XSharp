using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

public sealed class HeadGunnerFragment : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }

    // $07:C556 requests all four selectors at $06:A6FF before the explosion.
    internal static void Emit(HeadGunnerBase gun) =>
        EmitPieces<HeadGunnerFragment>(gun, [22, 23, 24, 25], randomOrientation: true, paletteName: gun.GunnerPalette);
}
