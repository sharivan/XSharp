using XSharp.Engine;
using XSharp.Engine.Entities.Items;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal static class X2RowOneDrop
{
    internal static void Precache(BaseEngine engine)
    {
        engine.PrecacheEntityAssets<SmallHealthRecover>();
        engine.PrecacheEntityAssets<BigHealthRecover>();
        engine.PrecacheEntityAssets<SmallAmmoRecover>();
        engine.PrecacheEntityAssets<BigAmmoRecover>();
        engine.PrecacheEntityAssets<LifeUp>();
    }

    // $08:DFF5 consumes one roll against $06:B09E even if all $1518 slots
    // are occupied. This row has no empty outcome.
    internal static void Spawn(BaseEngine engine, Vector origin)
    {
        byte roll = (byte) engine.RNG.NextValue();
        var position = origin.RoundToFloor();
        if (roll < 145) Item.DropX2Health(engine, position, large: roll >= 60);
        else if (roll < 240) Item.DropX2Ammo(engine, position, large: roll >= 195);
        else X2RowZeroDrop.SpawnItem(engine, position, 5);
    }
}
