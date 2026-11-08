using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional RayField controller. Functional health and contact damage defaults; native review pending.
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class RayField : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(RayField), new(EnemyMotion.Stationary, EnemyAttack.Beam, EnemyDefense.Armored, Health: 8, Damage: 3, Speed: 0, Range: 192, Period: 90, Active: 32, JumpSpeed: 4, ShotSpeed: 4));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
