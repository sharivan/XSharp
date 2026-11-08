using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional Planty controller. Health initialization at $81C25B; Damage initialization at $81C25F
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class Planty : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Planty), new(EnemyMotion.Stationary, EnemyAttack.Spawn, EnemyDefense.ClosedUntilNear, Health: 2, Damage: 3, Speed: 0.0, Range: 144, Period: 96, Active: 32, JumpSpeed: 4, ShotSpeed: 3, ChildType: typeof(Iworm)));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
