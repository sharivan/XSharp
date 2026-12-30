using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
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
    protected override bool IsCustomer => !armorLost;
    private bool armorLost;
    private bool firedUpperShot;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<VictoroidBullet>();
        Engine.CallPrecacheAction<VictoroidGrenade>();
        Engine.CallPrecacheAction<VictoroidArmor>();
        Engine.CallPrecacheAction<VictoroidArmorFragment>();
    }

    protected override void OnSpawn()
    {
        armorLost = false;
        base.OnSpawn();
        firedUpperShot = false;
        // $07:D478 requests the auxiliary receiver once, before the first volley.
        if (X3ProjectileSlots.TryCreate(Origin, out VictoroidArmor armor))
        {
            armor.Owner = Engine.Entities.GetReferenceTo(this);
            armor.Spawn();
            HitResponse = HitResponse.IGNORE;
        }
    }

    internal void LoseArmor()
    {
        armorLost = true;
        HitResponse = HitResponse.ACCEPT;
        InitializeBody();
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
        // $07:D723 indexes $06:C133 before decrementing the remaining count.
        // Aim uses the integer body X, independent of the alternating port.
        int x = Origin.X.Floor();
        int offset = (ShotsRemaining & 1) == 0 ? 2 : 14;
        int dx = (Engine.Player?.Origin.X.Floor() ?? x) - x;
        var velocityX = FixedSingle.FromSubpixels(unchecked((short) (dx * 8)));
        var muzzle = new Vector(x + Direction.GetHorizontalSignal() * offset, Origin.Y.Floor() - 26);
        if (!X3ProjectileSlots.TryCreate(muzzle, out VictoroidGrenade shot)) return;
        shot.Facing = Direction;
        shot.LaunchVelocity = new Vector(velocityX, -4);
        shot.Spawn();
        PlayNativeSound(0x42, "Victoroid Customer grenade");
    }
}

/// <summary>Projectile $0E, grenade branch at $04:FB56, $04:FC67.</summary>
public sealed class VictoroidGrenade : ContentEnemy, INativeProjectileContact
{
    // $04:FB78
    public override bool IgnoresTriadThunderField => true;

    public override EnemyDefinition Definition => VictoroidCustomer.Data;
    public override bool UsesGenericController => false;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x0E;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    protected override bool AutomaticallyRetireOffscreen => CameraEventSlotAddress == 0;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    private bool retiring, pendingImpact;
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
        retiring = pendingImpact = false;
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
        // $04:FC45 distinguishes an impact from a silent offscreen release.
        if (pendingImpact)
        {
            Engine.EmitX3SmallExplosion(Origin, GetType().FullName);
            Kill();
            return;
        }
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        // $04:FC22 submits the previous position, then checks the wider live area.
        if (CameraEventSlotAddress != 0)
        {
            Visible = X3ProjectileSlots.InDrawWindow(Origin);
            if (!Visible && !X3ProjectileSlots.InDrawWindow(Origin, 64))
            {
                X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
                return;
            }
        }
        // $02:D7C2 applies gravity before advancing the position.
        Velocity += new Vector(0, FixedSingle.FromSubpixels(0x40));
        base.DoPhysics();
        if (Landed || BlockedUp || BlockedLeft || BlockedRight)
        {
            Detonate();
            return;
        }
        // $04:FC67 checks the moved box against the pilot or vehicle first.
        if (!Visible) return;
        X3EnemyContact.CheckPlayer(this, Hitbox);
        if (!retiring && !MarkedToRemove && OwnsWeaponCollisionPass)
            CheckFirstX3Weapon();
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

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver0D(attacker, damage, out _) ? 0 : base.GetWeaponDamage(attacker, damage);

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!X3EnemyDamage.TryReceiver0D(attacker, damage, out bool reflect))
            return base.OnTakeDamage(attacker, ref damage);
        if (attacker is Weapon weapon)
        {
            if (reflect)
            {
                weapon.ReflectionSoundGame = OriginalGame.X3;
                weapon.Reflect();
            }
            else NotifyBlockedWeapon(weapon);
        }
        damage = 0;
        return false;
    }

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (damage > 0 && (victim is Player || victim == Engine.Player?.MountedVehicle))
            Detonate();
    }

    private void Detonate()
    {
        if (MarkedToRemove || retiring) return;
        if (CameraEventSlotAddress == 0)
            OnExplode();
        else
            pendingImpact = true;
        X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
    }

    protected override void DropItems()
    {
        // Projectile destruction does not use the body drop table.
    }
}

public sealed class VictoroidArmorFragment : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }

    internal static void Emit(VictoroidCustomer owner) => EmitPieces<VictoroidArmorFragment>(owner, [30]);
}

/// <summary>Projectile 0E, variant 4. The Customer body handles touch damage.
/// The invisible receiver occupies its own record through armor destruction.</summary>
public sealed class VictoroidArmor : ContentEnemy, INativeProjectileContact
{
    public override EnemyDefinition Definition => VictoroidCustomer.Data;
    public override bool UsesGenericController => false;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x0E;
    public bool ExcludeFromShieldScan => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    public EntityReference<VictoroidCustomer> Owner { get; set; }
    private int countdown;
    private bool retiring;

    [Precache]
    internal static void Precache() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = Visible = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        HitResponse = HitResponse.ACCEPT;
        Health = 10;
        ContactDamage = 0;
    }

    protected override Box GetHitbox() => new(-19, -34, 38, 50); // $06:D2A9
    protected override void DoPhysics() { }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);

    protected override void OnDeath()
    {
        // A direct engine removal can bypass the native destruction timer.
        if (!retiring && Owner?.Target is { Alive: true, MarkedToRemove: false, IgnoreShots: true } owner)
            owner.LoseArmor();
        base.OnDeath();
    }

    protected override bool OnBreak()
    {
        // $04:FCD5 enters the destruction phase without freeing the record.
        if (countdown == 0) countdown = 96;
        CheckTouchingEntities = false;
        return false;
    }

    protected override void UpdateController()
    {
        if (retiring)
        {
            Kill();
            return;
        }
        if (FrameCounter == 0) return;
        if (Owner?.Target is not { Alive: true, MarkedToRemove: false, Exiting: false } owner)
        {
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }
        if (countdown == 0)
        {
            if (OwnsWeaponCollisionPass && X3ProjectileSlots.InDrawWindow(Origin))
                CheckFirstX3Weapon();
            return;
        }

        // $04:FCDE samples the countdown before decrementing it.
        EmitX3DestructionBurst(-8, 0x11, 7);
        if ((countdown & 31) == 16)
            VictoroidArmorFragment.Emit(owner);
        if (--countdown == 0)
        {
            // $04:FD18 clears the variant and resets the body dispatcher.
            owner.LoseArmor();
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
        }
    }
}
