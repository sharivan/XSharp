using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional Amenhopper controller. Health initialization at $82AB23; Damage initialization at $82AB1F
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class Amenhopper : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Amenhopper), new(EnemyMotion.Hop, EnemyAttack.None, EnemyDefense.Normal, Health: 2, Damage: 2, Speed: 2, Range: 176, Period: 52, Active: 32, JumpSpeed: 4.5, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
