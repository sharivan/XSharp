using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X1;

/// <summary>Bone variant of the original Batton controller, using assembly $4B and resource $4A.</summary>
public sealed class BattonBone : BattonControl
{
    public static EnemyDefinition Data { get; } = new(typeof(BattonBone), new(EnemyMotion.Dive, EnemyAttack.None, Health: 2, Damage: 1), nativeAnimation: true);
    protected override bool Bone => true;
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
