using XSharp.Enemies.Common;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Functional Blecker controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class Blecker : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Blecker), new(EnemyMotion.Drop, EnemyAttack.Aimed, EnemyDefense.ShieldWhenIdle, Health: 4, Damage: 2, Speed: 2, Range: 192, Period: 150, Active: 64, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        // 7C is not a Common command: only the original 5B overlay provides its program.
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Overlay-5B");
    }
    protected override void Fire(Vector target)
    {
        PlayNativeSound(0x7C, "Blecker projectile shot", context: "Overlay-5B"); // $03:A76A, before allocation.
        base.Fire(target);
    }
    protected override void OnLanded()
    {
        base.OnLanded();
        PlayNativeSound(0x33, "Blecker landing impact"); // $03:A717, bottom-contact branch.
    }
}
