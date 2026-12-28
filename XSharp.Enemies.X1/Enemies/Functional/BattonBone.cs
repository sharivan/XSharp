using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Engine.Timing;

namespace XSharp.Enemies.X1;

/// <summary>Bone variant of the original Batton controller, using assembly $4B and resource $4A.</summary>
public sealed class BattonBone : BattonControl, IX1StageGraphicsController
{
    protected override byte? OriginalObjectQueue => 4;

    void IX1StageGraphicsController.Measure(ref X1StageGraphicsWork work) => work.BattonBone();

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

    public override EnemyDefinition Definition => Data;

    // $87:A09E..A0AC selects row 1 for Bone ($84:A37F, Rev 1 $84:A384).
    protected override void DropItems() => Engine.DropOriginalX1Item(Origin, 1);

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<BattonBoneTrail>();
    }
}
