using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:D614..D667. Customer alternates the common volleys with a grenade sequence.</summary>
public sealed class VictoroidCustomer : VictoroidBase
{
    public static EnemyDefinition Data { get; } = new(typeof(VictoroidCustomer),
        new(EnemyMotion.Stationary, EnemyAttack.Horizontal, Health: 30, Damage: 8), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    protected override bool IsCustomer => true;
    private bool firedUpperShot;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<VictoroidBullet>();
        Engine.CallPrecacheAction<VictoroidGrenade>();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        firedUpperShot = false;
    }

    protected override void UpdateSpecialAttack()
    {
        if (ScriptFlags == 0) return;
        if (ScriptFlags == 1)
        {
            LaunchGrenade();
            // $07:D61F consumes the release even if the projectile pool was full.
            if (--ShotsRemaining == 0)
                WaitAfterAttack();
            return;
        }

        SetScript(0x0F);
        if (--Timer == 0)
        {
            Timer = 16;
            firedUpperShot = false;
            SetScript(0x18);
            return;
        }

        // $0A07 is player +$2F. Jump and hurt set it, landing clears it.
        if (!firedUpperShot && Engine.Player is { } player &&
            (player.Jumping || player.Falling || player.State == PlayerState.GOING_UP || player.TakingDamage))
        {
            ShootHorizontal(2);
            firedUpperShot = true;
        }
    }

    private void LaunchGrenade()
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8) return;

        // $07:D723 indexes $06:C133 before decrementing the remaining count.
        // Aim uses the integer body X, independent of the alternating port.
        int x = Origin.X.Floor();
        int offset = (ShotsRemaining & 1) == 0 ? 2 : 14;
        int dx = (Engine.Player?.Origin.X.Floor() ?? x) - x;
        var velocityX = FixedSingle.FromSubpixels(unchecked((short) (dx * 8)));
        VictoroidGrenade shot = Engine.Entities.Create<VictoroidGrenade>();
        shot.Origin = new Vector(x + Direction.GetHorizontalSignal() * offset, Origin.Y.Floor() - 26);
        shot.Facing = Direction;
        shot.LaunchVelocity = new Vector(velocityX, -4);
        shot.Spawn();
        PlayNativeSound(0x42, "Victoroid Customer grenade");
    }
}

/// <summary>Projectile $0E, grenade branch at $04:FB56, $04:FC67.</summary>
public sealed class VictoroidGrenade : ContentEnemy, INativeProjectileContact
{
    public override EnemyDefinition Definition => VictoroidCustomer.Data;
    public override bool UsesGenericController => false;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x0E;
    public Direction Facing { get; set; }

    [Precache]
    internal static void Precache()
    {
        // Uses the Customer sheet and palette.
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 9;
        ContactDamage = 6;
        Direction = Facing;
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = false;
        // Script $1A at $3F:94C8 holds the grenade frame for its whole flight.
        SetCurrentAnimationByName("Original", 29);
        Animating = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Direction = Facing;
        Velocity = LaunchVelocity;
    }

    protected override void UpdateController()
    {
        // $02:D7C2 applies gravity before advancing the position.
        Velocity += new Vector(0, FixedSingle.FromSubpixels(0x40));
        base.DoPhysics();
        if (Landed || BlockedUp || BlockedLeft || BlockedRight)
            Detonate();
    }

    protected override void DoPhysics()
    {
        // Motion and collision run together in the projectile handler.
    }

    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) => Velocity;
    public override FixedSingle GetGravity() => 0;

    // $06:D295 contains identical, centered collision and contact bounds.
    protected override Box GetHitbox() => new(-5, -5, 10, 10);
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnContactDamage(Player player)
    {
        base.OnContactDamage(player);
        Detonate();
    }

    private void Detonate()
    {
        if (MarkedToRemove) return;
        OnExplode();
        Kill();
    }

    protected override void DropItems()
    {
        // Projectile destruction does not use the body drop table.
    }
}
