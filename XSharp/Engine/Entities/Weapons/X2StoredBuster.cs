using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>First X2 equipped-arm semi/full shot, using the shared native controller.</summary>
[NativeSoundGame(OriginalGame.X2)]
public sealed class X2StoredBuster : BusterWeapon
{
    private X2BusterControl control = new();
    private long initializedFrame;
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
        // $01:8AED resolves both axes after the player moves. The initial
        // reservation precedes that motion, unlike the weapon update.
        if (Engine.UpdatePlayerPhysicsBeforeActors)
            Origin = X2ArmBusterControl.GunOrigin(PlayerOwner.ArmAttachmentOrigin, PoseIndex,
                Direction == Direction.RIGHT, Origin);
        control.Initialize(WeaponId, PoseIndex, Direction == Direction.RIGHT, Origin);
        Sync();
        Engine.PlayNativeSound(OriginalGame.X2, 6, "Upgraded first arm shot", GetType().FullName, channelIndex: 1);
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initializedFrame)
            control.Step(PlayerOwner.RequestedPhysicsOrigin, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        Sync();
        if (!control.Alive)
            Kill();
    }
    private void Sync()
    {
        Origin = control.Origin;
        Velocity = control.Velocity;
        Damage = control.CanDamage ? BaseDamage : 0;
        var state = OriginalState;
        string name = Kind == PlayerWeaponKind.SemiCharged ? "SemiChargedShot" : "ChargedShot";
        name += state.Routine == 4 ? "Explode" : state.Routine == 8 && state.State != 4 ? "Hit" : control.Preparing ? "Firing" : "";
        if (CurrentAnimation?.Name != Sequence(name))
            SetCurrentAnimationByName(Sequence(name));
        // Existing source atlas presentation; native OAM is independent of the verified clock.
        Animating = true;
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
}
