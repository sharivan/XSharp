using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X1;

/// <summary>Explicit on-foot variant of the native Armor Soldier gunner; not a death child.</summary>
public sealed class ArmorSoldierPilot : ArmorSoldier
{
    public new static EnemyDefinition Data
    {
        get;
    } = new(typeof(ArmorSoldierPilot),
        new(EnemyMotion.Stationary, Health: 3, Damage: 2), nativeAnimation: true)
    {
        PlacementParameters = ArmorSoldier.Data.PlacementParameters
    };
    public override EnemyDefinition Definition => Data;
    protected override bool StartsAsGunner => true;
    [Precache]
    internal new static void Precache()
    {
        EnemyDefinition.Precache(Data);
        PrecacheGreen(Data);
        Engine.CallPrecacheAction<ArmorSoldierShot>();
    }
}
