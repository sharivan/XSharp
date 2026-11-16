using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Functional DiskBoy08 controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class DiskBoy08 : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(DiskBoy08), new(EnemyMotion.Patrol, EnemyAttack.Returning, EnemyDefense.ShieldWhenIdle, Health: 8, Damage: 2, Speed: 0.5, Range: 192, Period: 100, Active: 48, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
    protected override void Fire(Vector target)
    {
        // $05:8DD5 queues before the disk allocation helper, including allocation failure.
        PlayNativeSound(0x3B, "Disk Boy disk throw");
        base.Fire(target);
    }
    protected override void OnLanded()
    {
        base.OnLanded();
        PlayNativeSound(0x09, "Disk Boy landing"); // $05:8E35, bottom-contact branch.
    }
}
