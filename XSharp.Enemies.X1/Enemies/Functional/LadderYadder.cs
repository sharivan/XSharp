using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X1;

/// <summary>Functional LadderYadder controller. Health initialization at $87A9F0; Damage initialization at $87A9F8
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class LadderYadder : ContentEnemy
{
    // $87:A9DF..ABA2 has climbing/extension/contact states, not a projectile attack.
    public static EnemyDefinition Data { get; } = new(typeof(LadderYadder), new(EnemyMotion.Extend, EnemyAttack.None, EnemyDefense.Normal, Health: 3, Damage: 2, Speed: 2, Range: 112, Period: 120, Active: 52, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
