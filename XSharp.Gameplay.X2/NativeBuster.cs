using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
namespace XSharp.Gameplay.X2;

/// <summary>Engine adapter for X2's native buster controller. Visual projection is kept separate from motion.</summary>
public sealed class NativeBuster : Weapon, INativeWeaponAttack
{
    private X2BusterControl control = new();
    private SnesObjectSlot slot;
    public Player PlayerOwner
    {
        get => (Player) Shooter; set => Shooter = value;
    }
    public byte WeaponId
    {
        get; set;
    }
    public XSharp.Engine.Content.OriginalGame WeaponGame => XSharp.Engine.Content.OriginalGame.X2;
    public byte NativeWeaponIndex => WeaponId;
    public override WeaponAttackIdentity AttackIdentity=>new("buster",WeaponId switch{1=>"semi_charged",3=>"charged",6=>"dash",_=>"normal"});
    public bool UsesOriginalWeaponDamage => Engine.PlayerBuster.SourceGame == WeaponGame;
    public XSharp.Engine.Content.PlayerWeaponKind BusterKind => WeaponId switch
    {
        0 or 6 => XSharp.Engine.Content.PlayerWeaponKind.Lemon,
        1 => XSharp.Engine.Content.PlayerWeaponKind.SemiCharged,
        3 => XSharp.Engine.Content.PlayerWeaponKind.Charged,
        _ => throw new InvalidOperationException("Unsupported X2 buster weapon index.")
    };
    public bool IsDashBuster => WeaponId == 6;
    public bool FacingRight
    {
        get; set;
    }
    public byte PoseIndex
    {
        get; set;
    }
    public ushort NativeSlotAddress => slot.Address;
    public X2BusterState OriginalState => control.OriginalState;
    internal void AssignSlot(SnesObjectSlot value)
    {
        slot = value;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X Weapons";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = FacingRight ? XSharp.Engine.Direction.RIGHT : XSharp.Engine.Direction.LEFT;
        DefaultDirection = XSharp.Engine.Direction.RIGHT;
        CheckCollisionWithWorld = false;
        CheckCollisionWithSolidSprites = false;
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
        control.Initialize(WeaponId, PoseIndex, Direction == Direction.RIGHT,
            slot.ApplyFractions(X2BusterControl.GunOrigin(PlayerOwner.RequestedPhysicsOrigin, PoseIndex, Direction == Direction.RIGHT)),
            WeaponId == 3 ? SnesObjectPoolController.X2BusterSlotVelocity(this) : null);
        Sync();
        Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X2,
            WeaponId is 0 or 6 ? (byte) 1 : WeaponId == 1 ? (byte) 4 : (byte) 5,
            "Buster " + (WeaponId is 0 or 6 ? "Lemon" : WeaponId == 1 ? "SemiCharged" : "Charged"), GetType().FullName, channelIndex: 1);
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();
        bool contactEffect = FrameCounter != 0 && WeaponId is 0 or 6 && control.OriginalState.Routine is 6 or 8;
        if (FrameCounter != 0)
            control.Step(PlayerOwner.RequestedPhysicsOrigin, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        Sync();
        if (!control.Alive)
        {
            if (contactEffect)
                Engine.Entities.OfType<PlayerWeaponController>().Single().SpawnImpact(this, control.ImpactPoint);
            Kill();
        }
    }
    private void Sync()
    {
        Origin = control.Origin;
        Velocity = control.Velocity;
        Damage = control.CanDamage ? Engine.PlayerBuster.GetDamage(BusterKind, IsDashBuster) : 0;
        if (WeaponId is 1 or 3)
        {
            X2BusterPresentation.Apply(this, control);
            return;
        }
        SetCurrentAnimationByName(Engine.PlayerBuster.Sequence("LemonShot"));
        Animating = false;
    }
    public override bool CanHit(Enemy enemy)
    {
        return Damage > 0 && X2BusterControl.Intersects(Hitbox, enemy.Hitbox);
    }

    public override void Reflect()
    {
        if (control.Reflect())
        {
            Damage = 0;
            PlayReflectionSound();
        }
    }
    protected override Box GetHitbox()
    {
        return control.RightFacingHitbox;
    }

    protected override void DoPhysics()
    {
    }
    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        if (!control.CanDamage)
            return;
        base.OnHit(enemy, damage);
        Vector contact = X2BusterControl.ContactPoint(enemy.Hitbox, Hitbox, Origin);
        control.Hit(enemy.Health <= damage, contact);
        Damage = 0;
    }
    protected override void OnDeath()
    {
        Engine.Entities.OfType<PlayerWeaponController>().Single().Release(this);
        PlayerOwner.NotifyShotEnded(WeaponId is 1 or 3);
        base.OnDeath();
    }

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        if (victim is Enemy && victim.Health == 0 && SnesObjectPoolController.HasX2PlayerWeaponSlot(this) &&
            control.ConfirmDepletion())
            Damage = Engine.PlayerBuster.GetDamage(BusterKind, IsDashBuster);
        base.OnHurt(victim, damage);
    }
}
