using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X1;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>X1 projectile02 and its four non-damaging history draws. Child waves
/// retain independent delays, collisions and lifetimes; they are not a single wide hitbox.</summary>
[NativeSoundGame(OriginalGame.X1)]
public sealed class X1ArmBusterWeapon : BusterWeapon
{
    [Precache]
    internal new static void Precache()
    {
        Engine.CallPrecacheAction<X1ArmMuzzleWeapon>();
        var sheet = Engine.CreateSpriteSheet("X1 Native Arm Buster", true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromAsset("Sprites.X.X1ArmBuster.png");
        for (int image = 0; image < 6; image++)
            sheet.AddFrame(new Box(image * 32 + 15, 15, image * 32, 0, 32, 32), Box.EMPTY_BOX);
        sheet.ReleaseCurrentTexture();
    }

    private X1ArmBusterControl control = new();
    private long initializedFrame;
    private bool trailsStarted;
    private readonly Vector[] trailOrigins = new Vector[4];
    private readonly bool[] trailVisible = new bool[4];
    public Player PlayerOwner
    {
        get => (Player) Shooter; set => Shooter = value;
    }
    public byte Variant
    {
        get; set;
    }
    public byte PoseIndex
    {
        get; set;
    }
    /// <summary>Optional original-slot seed for replay adapters. General host
    /// allocations start cleared; exact native pool recycling is a separate policy.</summary>
    [field: XSharp.Serialization.NotSerializable]
    public Vector RetainedVelocity
    {
        get; set;
    }
    public override BusterProfile Profile => BusterProfile.X1;
    public override byte NativeWeaponIndex => 2;
    public override WeaponAttackIdentity AttackIdentity=>new("buster","super_charged");
    protected override PlayerWeaponKind Kind => PlayerWeaponKind.Charged;
    protected override FixedSingle GetBaseDamage()
    {
        return Profile.ChargedDamage;
    }

    public override bool InitializeInCurrentUpdate => true;
    public X1ArmBusterState OriginalState => control.OriginalState;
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
        ReflectionSoundGame = OriginalGame.X1;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        trailsStarted = false;
        System.Array.Clear(trailVisible);
        control.Initialize(Variant, Direction == Direction.RIGHT, Origin, RetainedVelocity);
        if (Variant == 0)
            Engine.PlayNativeSound(OriginalGame.X1, 5, "Upgraded arm shot", GetType().FullName, channelIndex: 1);
        Sync();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }
    protected override void OnPostThink()
    {
        base.OnPostThink();
        if (Engine.FrameCounter == initializedFrame)
        {
            control.CompleteInitialPlayerMotion(PlayerOwner.Origin, PoseIndex);
            Sync();
        }
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initializedFrame)
        {
            // The captured small-actor pass follows the weapon history write.
            // Allocation selects scripts without a draw; subsequent updates
            // read offsets08/10/18/1C from that update's ring head.
            control.Step(PlayerOwner.RequestedPhysicsOrigin, PoseIndex, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
            if (trailsStarted)
            {
                for (int i = 0; i < 4; i++)
                    trailVisible[i] = control.TryHistory(X1ArmBusterControl.TrailHistoryOffset(i), out trailOrigins[i]);
            }
            if (control.StartTrail)
                trailsStarted = true;
            if (control.SpawnChildren)
                foreach (byte variant in new byte[] { 4, 2 })
                {
                    if (!Engine.CanAllocateX1ArmPart(PlayerOwner))
                        break;
                    X1ArmBusterWeapon part = Engine.Entities.Create<X1ArmBusterWeapon>(new
                    {
                        PlayerOwner,
                        Variant = variant,
                        PoseIndex,
                        Origin = Origin.RoundToFloor(),
                        InitialDirection = Direction
                    });
                    part.Spawn();
                }
        }
        Sync();
        if (!control.Alive)
            Kill();
    }
    private void Sync()
    {
        Origin = control.Origin;
        Velocity = control.Velocity;
        Damage = control.CanDamage ? BaseDamage : 0;
        string name = Sequence(OriginalState.Routine == 4 ? "ChargedShotExplode" : "ChargedShot");
        if (CurrentAnimation?.Name != name)
            SetCurrentAnimationByName(name);
        // Reviewed native images read the model's animation clock. The legacy
        // contact-art fallback is independent of the model's collision/lifetime.
        Animating = OriginalState.Routine == 4;
        PaletteName = null;
    }
    internal static int NativeImage(byte frame)
    {
        return frame switch
        {
            12 => 0,
            13 => 1,
            14 => 2,
            15 => 3,
            19 => 4,
            20 => 5,
            _ => -1
        };
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        var sheet = Engine.GetSpriteSheetByName("X1 Native Arm Buster");
        for (int i = 3; i >= 0; i--)
            if (trailVisible[i])
                animation.Render(target, sheet.GetFrame(i < 2 ? 1 : i), trailOrigins[i]);
        byte frame = OriginalState.AnimationFrame;
        if ((frame & 128) != 0)
            return; // Native children carry hidden leading images.
        int image = NativeImage(frame);
        if (image >= 0)
            animation.Render(target, sheet.GetFrame(image));
        else if (OriginalState.Routine == 4)
            base.RenderAnimation(target, animation);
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
        if (!control.CanDamage)
            return;
        control.Reflect(Origin);
        Damage = 0;
        PlayReflectionSound();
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
        if (Variant == 0)
            PlayerOwner.NotifyShotEnded(false);
        Engine.RefreshChargedBusterOwnership(PlayerOwner, this);
        base.OnDeath();
    }
}
