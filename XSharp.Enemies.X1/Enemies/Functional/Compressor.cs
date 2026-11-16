using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional Compressor controller. Health initialization at $83E215; Damage initialization at $83E21B
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class Compressor : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Compressor), new(EnemyMotion.Drop, EnemyAttack.None, EnemyDefense.Armored, Health: 1, Damage: 4, Speed: 3, Range: 192, Period: 160, Active: 56, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
    protected override void OnLanded()
    {
        base.OnLanded();
        PlayNativeSound(0x3D, "Compressor ground impact"); // $83:E369, descent collision/shake branch.
    }
}
