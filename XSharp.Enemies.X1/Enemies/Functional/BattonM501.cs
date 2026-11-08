using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional BattonM501; original assembly resources, approximate control and timing.</summary>
public sealed class BattonM501 : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(BattonM501), new(EnemyMotion.Dive, EnemyAttack.None, Health: 2, Damage: 1, Speed: 1, Period: 100, Active: 48));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
    protected override void OnSpawn()
    {
        base.OnSpawn();
        SmallHealthDropOdd = BigHealthDropOdd = SmallAmmoDropOdd = BigAmmoDropOdd = NothingDropOdd = 0;
        LifeUpDropOdd = 100;
    }

}
