using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Moving variant of X3 projectile $18, $08:C9FF and $08:CA91.</summary>
public sealed class GansekiCarrierShot : ContentEnemy, INativeProjectileContact
{
    public override EnemyDefinition Definition => GansekiCarrier.Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x18;
    public Direction Facing { get; set; }

    private int age;

    [Precache]
    internal static void Precache()
    {
        // The carrier supplies the sheet.
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        Direction = Facing;
        Velocity = (3 * Facing.GetHorizontalSignal(), 0);
        Health = 1;
        ContactDamage = 2;
        HitResponse = HitResponse.IGNORE;
        SetCurrentAnimationByName("Original", 22);
        Animating = false;
    }

    protected override Box GetHitbox() => new(-8, -4, 16, 8);

    protected override void UpdateController()
    {
        if (++age == 60)
        {
            Kill();
            return;
        }
        Origin += Velocity;
        var leadingEdge = Origin + (8 * Facing.GetHorizontalSignal(), 0);
        var map = Engine.World.ForegroundLayout.GetMapFrom(leadingEdge + Consts.WORLD_OFFSET);
        if (map?.CollisionData.IsSolid() == true)
            Kill();
    }

    protected override void DoPhysics()
    {
        // $08:CA91 checks expiry before integrating, collision afterwards.
    }

    protected override void OnContactDamage(Player player)
    {
        base.OnContactDamage(player);
        Kill();
    }

    protected override void DropItems()
    {
    }
}
