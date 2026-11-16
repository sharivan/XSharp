using XSharp.Engine.Graphics;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Functional HangedReploid controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class HangedReploid : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(HangedReploid), new(EnemyMotion.Stationary, EnemyAttack.None, EnemyDefense.Normal, Health: 8, Damage: 2, Speed: 2, Range: 160, Period: 150, Active: 80, JumpSpeed: 4, ShotSpeed: 2));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
    private bool released;
    public bool Released => released;
    protected override EnemyProfile SelectProfile() => released
        ? Data.Profile with { Motion = EnemyMotion.Patrol, Attack = EnemyAttack.Spread, Speed = 0.5 }
        : Data.Profile;
    protected override void OnSpawn() { released = false; base.OnSpawn(); }
    protected override void OnLanded()
    {
        base.OnLanded();
        if (released) PlayNativeSound(0x09, "Hanged Reploid landing"); // $01:C02D, bottom-contact branch.
    }
    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (damage > 0) { released = true; RefreshProfile(); }
    }

}
