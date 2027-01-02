using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>X2 purple root/satellites. Each part retains independent native damage and lifetime.</summary>
[NativeSoundGame(OriginalGame.X2)]
public sealed class X2PurpleBuster : BusterWeapon
{
    private X2ArmBusterControl control = new();
    [XSharp.Serialization.NamedSnapshotOnly] private X2ArmTrailHistory history;
    private long initializedFrame;
    private EntityReference<X2PurpleBuster> core;
    public Player PlayerOwner
    {
        get => (Player) Shooter; set => Shooter = value;
    }
    public X2PurpleBuster Core
    {
        get => core; set => core = Engine.Entities.GetReferenceTo(value);
    }
    // +$0C survives the core and even a later reuse of its slot. Keep
    // this launch address separate from the live entity reference.
    [field: XSharp.Serialization.NamedSnapshotOnly]
    internal ushort? LaunchCoreAddress { get; private set; }

    public override void Spawn()
    {
        LaunchCoreAddress = Variant is 1 or 2 && Core is { Variant: 0 } parent &&
            SnesObjectPoolController.HasX2PlayerWeaponSlot(this) &&
            SnesObjectPoolController.FindX2PlayerWeapons(Engine)?.Pool.TryGetOwnedSlot(parent.Index, out var slot) == true
            ? slot.Address : null;
        base.Spawn();
    }

    public byte PoseIndex { get; set; }
    public byte Variant
    {
        get; set;
    }
    public X2ArmBusterState OriginalState => control.OriginalState;
    internal bool HasArmState => control.Alive;

    protected override int? ObjectSubmissionIndex => HasArmState
        ? SnesObjectPoolController.X2WeaponSubmissionIndex(this) : base.ObjectSubmissionIndex;
    protected override byte? OriginalObjectQueue => ObjectSubmissionIndex.HasValue
        ? OriginalState.RenderClass : base.OriginalObjectQueue;
    internal X2ArmTrailPoint ReadTrail(byte ordinal) =>
        history?.Read(OriginalState.TrailIndex, ordinal) ?? X2ArmTrailPoint.Empty;
    public override BusterProfile Profile => BusterProfile.X2;
    public override byte NativeWeaponIndex => 29;
    public override WeaponAttackIdentity AttackIdentity=>new("buster","super_charged");
    public override bool InitializeInCurrentUpdate => true;
    protected override PlayerWeaponKind Kind => PlayerWeaponKind.Charged;
    protected override FixedSingle GetBaseDamage()
    {
        // $06:F40A, $06:F4A2 and $06:F4C8 all give column $1D ten
        // points. Bosses and other specific receivers resolve their own row.
        return Engine.CurrentGame == OriginalGame.X2 ? 10 : Profile.ChargedDamage;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X Weapons";
    }
    protected override void OnSpawn()
    {
        initializedFrame = Engine.FrameCounter;
        base.OnSpawn();
        Direction = InitialDirection ?? PlayerOwner.NativeArmShotDirection;
        DefaultDirection = Direction.RIGHT;
        ReflectionSoundGame = OriginalGame.X2;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        if (Variant == 0)
        {
            // $2A:C218 calls $01:892B after X moves, as for the first shot.
            if (Engine.UpdatePlayerPhysicsBeforeActors)
                Origin = X2ArmBusterControl.GunOrigin(PlayerOwner.ArmAttachmentOrigin, PoseIndex,
                    Direction == Direction.RIGHT, Origin);
            control.InitializeCore(Direction == Direction.RIGHT, Origin, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
            Engine.PlayNativeSound(OriginalGame.X2, 6, "Upgraded second arm shot", GetType().FullName, channelIndex: 1);
        }
        else
        {
            if (Core != null)
            {
                // $2A:C266/C26B copy only the parent's integer coordinates.
                var fractions = SnesObjectPoolController.HasX2PlayerWeaponSlot(this) ? Origin - PixelOrigin : Vector.NULL_VECTOR;
                Origin = Core.Origin.RoundToFloor() + fractions;
            }
            control.InitializeSatellite(Variant, Direction == Direction.RIGHT, Origin, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
            if (Core != null && Engine.CurrentGame == OriginalGame.X2)
            {
                history = new();
                X2ArmTrailEffect.Emit(this);
            }
        }
        Sync();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();
        // Late initialization can leave the ordinary entity age at zero into
        // the next update. Only the actual initialization frame is skipped.
        if (Engine.FrameCounter != initializedFrame)
            control.Step(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(), Core?.control, history);
        Sync();
        if (!control.Alive)
            Kill();
    }
    private void Sync()
    {
        Origin = control.Origin;
        Velocity = control.Velocity;
        Damage = control.CanDamage ? BaseDamage : 0;
        Visible = control.Visible && OriginalState.Routine != 10;
        if (Visible && (Variant != 0 || ReleasedQueue.HasValue))
            Engine.OrderX2ArmImage(this);
        string name = Variant != 0 ? "ArmSatellite" : OriginalState.Routine == 4 ? "ArmImpact" : "ArmCore";
        if (CurrentAnimation?.Name != Sequence(name))
            SetCurrentAnimationByName(Sequence(name));
        int image = Variant != 0 ? 0 : OriginalState.AnimationFrame - (OriginalState.Routine == 4 ? 5 : 2);
        CurrentAnimation.CurrentFrame = System.Math.Max(0, image);
        Animating = false;
    }

    protected override Box GetHitbox()
    {
        return control.Hitbox;
    }

    public override bool CanHit(Enemy enemy)
    {
        return Damage > 0 && X2BusterControl.Intersects(Hitbox, enemy.Hitbox);
    }

    public override void Reflect()
    {
        control.Reflect();
        Damage = 0;
        PlayReflectionSound();
    }
    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        if (!control.CanDamage)
            return;
        base.OnHit(enemy, damage);
        control.Hit(!enemy.Invincible && damage > 0 && enemy.Health <= damage);
        Damage = 0;
    }
    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        if (victim is Enemy && victim.Health == 0 && SnesObjectPoolController.HasX2PlayerWeaponSlot(this) &&
            control.ConfirmDepletion())
            Damage = BaseDamage;
        base.OnHurt(victim, damage);
    }

    protected override void DoPhysics()
    {
    }
    protected override void OnDeath()
    {
        if (Variant == 0)
            PlayerOwner.NotifyShotEnded(false);
        Engine.RefreshChargedBusterOwnership(PlayerOwner, this);
        base.OnDeath();
    }
}
