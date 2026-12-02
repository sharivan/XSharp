using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X1;

/// <summary>M-501 variant of the original Batton controller, using assembly $4C and resource $4B.</summary>
public sealed class BattonM501 : BattonControl
{
    public static EnemyDefinition Data { get; } = new(typeof(BattonM501), new(EnemyMotion.Dive, EnemyAttack.None, Health: 2, Damage: 1), nativeAnimation: true);
    protected override bool Bone => false;
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        SmallHealthDropOdd = BigHealthDropOdd = SmallAmmoDropOdd = BigAmmoDropOdd = NothingDropOdd = 0;
        LifeUpDropOdd = 100;
    }

}
