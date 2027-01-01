using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>X2 semi/full charge, fired directly or as the first stored arm shot.</summary>
[NativeSoundGame(OriginalGame.X2)]
public sealed class X2StoredBuster : BusterWeapon
{
    private X2BusterControl control = new();
    private long initializedFrame;
    private int? basicMuzzleOffsetX;

    internal void SpawnBasicCharge()
    {
        // A mixed player profile can supply a muzzle without an X2 pose.
        // Capture its signed offset before the player moves or turns.
        basicMuzzleOffsetX = Origin.X.Floor() - PlayerOwner.Origin.X.Floor();
        SpawnBasicShot();
    }

    public Player PlayerOwner
    {
        get => (Player) Shooter; set => Shooter = value;
    }
    public byte WeaponId
    {
        get; set;
    }
    public byte PoseIndex
    {
        get; set;
    }
    public override BusterProfile Profile => BusterProfile.X2;
    public override byte NativeWeaponIndex => WeaponId;
    public X2BusterState OriginalState => control.OriginalState;

    // $08:B073 clears +$12 for either first stock. $08:B87E does the
    // same for a direct charge. Both are submitted on the early pass.
    protected override int? ObjectSubmissionIndex => SnesObjectPoolController.X2WeaponSubmissionIndex(this);
    protected override byte? OriginalObjectQueue => ObjectSubmissionIndex.HasValue
        ? (byte)0 : base.OriginalObjectQueue;

    protected override PlayerWeaponKind Kind => WeaponId == 1 ? PlayerWeaponKind.SemiCharged : PlayerWeaponKind.Charged;
    protected override FixedSingle GetBaseDamage()
    {
        return Profile.GetDamage(Kind);
    }

    public override bool InitializeInCurrentUpdate => true;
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
        if (basicMuzzleOffsetX.HasValue)
        {
            PoseIndex = X2LaunchPose ?? 0;
            PlayShotSound();
            return;
        }
        // $01:8AED resolves both axes after the player moves. The initial
        // reservation precedes that motion, unlike the weapon update.
        if (Engine.UpdatePlayerPhysicsBeforeActors)
            Origin = X2ArmBusterControl.GunOrigin(PlayerOwner.ArmAttachmentOrigin, PoseIndex,
                Direction == Direction.RIGHT, Origin);
        InitializeControl();
        Sync();
        Engine.PlayNativeSound(OriginalGame.X2, 6, "Upgraded first arm shot", GetType().FullName, channelIndex: 1);
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // Basic shots receive their reserved slot fractions and integrated
        // launch position in BusterWeapon.OnPostSpawn.
        if (basicMuzzleOffsetX.HasValue)
            InitializeControl();
        Sync();
    }

    private void InitializeControl() => control.Initialize(WeaponId, PoseIndex, Direction == Direction.RIGHT, Origin,
        WeaponId == 3 ? SnesObjectPoolController.X2BusterSlotVelocity(this) : null);

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initializedFrame)
            control.Step(PlayerOwner.RequestedPhysicsOrigin, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(),
                X2LaunchPose.HasValue ? null : basicMuzzleOffsetX);
        Sync();
        if (!control.Alive)
            Kill();
    }
    private void Sync()
    {
        Origin = control.Origin;
        Velocity = control.Velocity;
        Damage = control.CanDamage ? BaseDamage : 0;
        X2BusterPresentation.Apply(this, control);
    }
    protected override Box GetHitbox()
    {
        return control.RightFacingHitbox;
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
    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        if (!control.CanDamage)
            return;
        base.OnHit(enemy, damage);
        control.Hit(enemy.Health <= damage, X2BusterControl.ContactPoint(enemy.Hitbox, Hitbox, Origin));
        Damage = 0;
    }
    protected override void DoPhysics()
    {
    }
    protected override void OnDeath()
    {
        PlayerOwner.NotifyShotEnded(false);
        Engine.RefreshChargedBusterOwnership(PlayerOwner, this);
        base.OnDeath();
    }

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        if (victim is Enemy && victim.Health == 0 && SnesObjectPoolController.HasX2PlayerWeaponSlot(this) &&
            control.ConfirmDepletion())
            Damage = BaseDamage;
        base.OnHurt(victim, damage);
    }
}
