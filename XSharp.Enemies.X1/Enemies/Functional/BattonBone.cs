using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X1;

/// <summary>Bone variant of the original Batton controller, using assembly $4B and resource $4A.</summary>
public sealed class BattonBone : BattonControl
{
    public static EnemyDefinition Data { get; } = new(typeof(BattonBone), new(EnemyMotion.Dive, EnemyAttack.None, Health: 2, Damage: 1), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new
        {
            Origin = origin,
            SpawnOnCameraColumn = true,
            LimitVerticalPursuit = (source & 128) != 0
        }
    };
    protected override bool Bone => true;
    public override bool OwnsWeaponCollisionPass => SpawnOnCameraColumn && Engine.UpdatePlayerPhysicsBeforeActors;

    protected override void ThinkOriginalControl()
    {
        base.ThinkOriginalControl();
        // The projectile has moved before the bat checks contact, ahead of small effects.
        if (OwnsWeaponCollisionPass && Alive && !MarkedToRemove)
            CheckOriginalWeapons();
    }

    public override EnemyDefinition Definition => Data;

    // $87:A09E..A0AC selects row 1 for Bone ($84:A37F, Rev 1 $84:A384).
    protected override void DropItems() => Engine.DropOriginalX1Item(Origin, 1);

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
