using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:C606 and $07:C6A5. The custom gunner adds a three-round mortar volley.</summary>
public sealed class HeadGunnerCustomer : HeadGunnerBase
{
    public static EnemyDefinition Data { get; } = CreateDefinition(typeof(HeadGunnerCustomer),
        new(EnemyMotion.Stationary, EnemyAttack.Lob, Health: 18, Damage: 6));
    public override EnemyDefinition Definition => Data;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<HeadGunnerShot>();
        Engine.CallPrecacheAction<HeadGunnerFragment>();
        Engine.CallPrecacheAction<X3MovementTrail>();
    }
}
