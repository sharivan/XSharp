using XSharp.Engine;
using XSharp.Engine.Entities.Items;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal static class X2RowThreeDrop
{
    // $08:DFF5, row three at $06:B0AE. The health bins are empty.
    // The roll happens even when all sixteen recovery slots are busy.
    internal static byte Spawn(BaseEngine engine, Vector origin)
    {
        byte roll = (byte)engine.RNG.NextValue();
        byte kind = (byte)(roll < 220 ? 0 : roll < 244 ? 3 : 4);
        if (kind != 0)
            Item.DropX2Ammo(engine, origin, large: kind == 4);
        return kind;
    }
}
