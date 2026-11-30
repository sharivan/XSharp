using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X1;

/// <summary>Functional SlideCannon; original assembly resources, approximate control and timing.</summary>
public sealed class SlideCannon : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(SlideCannon), new(EnemyMotion.Slide, EnemyAttack.Aimed, Health: 6, Damage: 2, Speed: 1.5, Period: 160, Active: 72, DeathChildType: typeof(SlideCannonBase), Solid: true));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnProjectileCreated(EnemyShot projectile)
    {
        PlayNativeSound(0x33, "Slide Cannon laser launch"); // $87:B43C, successful projectile 13/subtype 3 allocation.
    }
}
