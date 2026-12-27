using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Items;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal static class X2RowFourDrop
{
    // $08:DFF5..E00A, $06:B0B6. The single draw precedes the item
    // slot search. Even a full bank leaves the selected bin observable.
    internal static byte Spawn(BaseEngine engine, Vector origin)
    {
        byte roll = (byte)engine.RNG.NextValue();
        byte kind = (byte)(roll < 128 ? 0 : roll < 216 ? 1 : 2);
        if (kind != 0 && engine.CurrentGame == OriginalGame.X2)
            Item.DropX2Health(engine, origin, large: kind == 2);
        return kind;
    }
}
