using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>Runtime projection of the reviewed core/orbiters; each part retains its own collision state.</summary>
[NativeSoundGame(OriginalGame.X3)]
public sealed class X3ArmOrbWeapon : X3BusterWeapon
{
    [Precache]
    internal new static void Precache()
    {
        var sheet = Engine.CreateSpriteSheet("X3 Native Arm Buster", true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromAsset("Sprites.X.X3ArmBuster.png");
        for (int image = 0; image < 9; image++)
            sheet.AddFrame(new Box(image * 64 + 31, 31, image * 64, 0, 64, 64), Box.EMPTY_BOX);
        sheet.ReleaseCurrentTexture();
    }

    // null retains the existing unreviewed contact-art projection; -1 means
    // that the original dispatcher submits no draw. A live logical carrier
    // must not be mistaken for a visible ring or a lingering drained orbiter.
    internal static int? NativePresentationImage(X3ArmOrbState state)
    {
        // The first $0A can still run the moving slot's submission.
        // The following dispatch starts the drain and clears that draw.
        if (state is { Routine: 10, State: 0, Variant: >= 1 and <= 3, Sheet: 58,
            AnimationFrame: 7, RenderClass: 2 or 6 })
            return 5 + state.Variant;
        if (state.Routine == 10 || state.Variant == 0 && state.State == 0 && state.Routine is 2 or 6)
            return -1;
        if (state.Variant == 0 && state.Sheet == 84 && state.AnimationFrame < 6)
            return state.AnimationFrame;
        if (state.Variant is >= 1 and <= 3 && state.Sheet == 58 && state.AnimationFrame == 7 && state.Routine is 2 or 6)
            return 5 + state.Variant;
        return null;
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (NativePresentationImage(OriginalState) is { } image)
        {
            if (image >= 0)
                animation.Render(target, Engine.GetSpriteSheetByName("X3 Native Arm Buster").GetFrame(image));
            return;
        }
        base.RenderAnimation(target, animation);
    }

    private X3ArmOrbControl control = new();
    // The readers persist the circular page. This pass-local signal never
    // changes the established shot snapshot layout.
    [XSharp.Serialization.NotSerializable]
    private long historyFrame = -1;
    [XSharp.Serialization.NotSerializable]
    private X3ArmOrbWrite historyWrite;

    internal void UpdateHistory(X3ArmOrbHistory page)
    {
        if (historyFrame == SimulationFrame)
            page.Advance(historyFrame, historyWrite, control.Origin, control.OriginalState.RenderClass);
    }

    private EntityReference<X3ArmOrbWeapon> coreReference;
    public Player PlayerOwner
    {
        get => (Player) Shooter; set => Shooter = value;
    }
    public X3ArmOrbWeapon Core
    {
        get => coreReference; set => coreReference = Engine.Entities.GetReferenceTo(value);
    }
    public byte Variant
    {
        get; set;
    }
    public override BusterProfile Profile => BusterProfile.X3;
    protected override PlayerWeaponKind Kind => PlayerWeaponKind.Charged;
    public override byte NativeWeaponIndex => 29;
    // $01:C14B allocates the orbiters in the following weapon records.
    // Each initializes during the same pass, then moves on the next tick.
    public override bool InitializeInCurrentUpdate => Variant != 0;
    public override WeaponAttackIdentity AttackIdentity=>new("buster","super_charged");
    // +$0E drives the next dispatch even for a core with no visible art.
    internal bool InDisplayWindow => control.InDisplayWindow;
    public X3ArmOrbState OriginalState => control.OriginalState;
    // $01:C119 gives the logical carrier selector $0C. $01:C3D2
    // alternates each moving part above and below the player.
    protected override byte? OriginalObjectQueue => Engine?.CurrentGame == OriginalGame.X3
        ? OriginalState.RenderClass : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => Engine?.CurrentGame == OriginalGame.X3 &&
        ShotSlots is { } slots && slots.Pool.TryGetOwnedSlot(Index, out var slot)
            ? X3SubmissionOrder(slot.Address) : base.ObjectSubmissionIndex;

    protected override FixedSingle GetBaseDamage()
    {
        return X3BusterDamageData.Common(NativeWeaponIndex);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X Weapons";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = InitialDirection ?? PlayerOwner.NativeArmShotDirection;
        ReflectionSoundGame = OriginalGame.X3;
        DefaultDirection = Direction.RIGHT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        PublishHitbox(Variant == 0 ? (ushort)0xBB1A : (ushort)0xBB1E);
        if (Variant == 0)
        {
            control.InitializeCore(Direction == Direction.RIGHT, Origin, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
            for (byte variant = 3; variant > 0; variant--)
            {
                if (!Engine.CanAllocateX3ArmPart(PlayerOwner))
                    break;
                X3ArmOrbWeapon child = Engine.Entities.Create<X3ArmOrbWeapon>(new
                {
                    PlayerOwner,
                    Core = this,
                    Variant = variant,
                    Origin = control.Origin.RoundToFloor(),
                    InitialDirection = Direction
                });
                child.Spawn();
            }
            Engine.PlayNativeSound(OriginalGame.X3, 5, "Upgraded arm shot", GetType().FullName, channelIndex: 1);
        }
        else
        {
            control.InitializeOrbiter(Variant, Direction == Direction.RIGHT, Origin, Engine.Camera.Left.Floor(),
                Engine.Camera.Top.Floor(), SlotContactInhibitor);
            historyFrame = -1;
            // $01:C2D0 selects the history page. +$3A survives slot release.
            ShotSlots?.Pool.WriteRetainedWord(Index, 0x39, (ushort)((0xB7 + Variant) << 8));
            X3ArmOrbTrail.Emit(this);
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
        if (FrameCounter != 0 || Variant != 0 && SimulationFrame != SpawnFrame)
        {
            NativeX3Buster full = null;
            if (Variant == 0)
                full = Engine.Entities.OfType<NativeX3Buster>().FirstOrDefault(shot => shot.Shooter == PlayerOwner && shot.Alive &&
                    !shot.MarkedToRemove && control.CanFuse(shot.OriginalState, shot.Origin, shot.Hitbox - shot.Origin));
            else
            {
                historyFrame = SimulationFrame;
                historyWrite = control.PendingHistoryWrite;
            }
            byte? previous = OriginalObjectQueue;
            control.Step(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(), Core?.control,
                full?.OriginalState, full?.Origin ?? default, full == null ? default : full.Hitbox - full.Origin);
            if (previous != OriginalObjectQueue)
                RefreshObjectOrder();
            if (control.ConsumedFullShot)
                full?.ConsumeForArmFusion();
            if (control.EmittedCrossParts)
                for (int variant = 4; variant >= 0; variant--)
                {
                    if (!Engine.CanAllocateX3ArmPart(PlayerOwner))
                        break;
                    X3CrossShotWeapon part = Engine.Entities.Create<X3CrossShotWeapon>(new
                    {
                        PlayerOwner,
                        Variant = (byte) variant,
                        Origin = Origin.RoundToFloor(),
                        FacingRight = Direction == Direction.RIGHT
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
        if (Engine.CurrentGame == OriginalGame.X3 && ShotSlots != null)
            Visible = control.InDisplayWindow && NativePresentationImage(OriginalState) != -1;
        SlotContactInhibitor = OriginalState.DamageFlags;
        Damage = control.CanDamage ? BaseDamage : 0;
        string name = Variant != 0 ? "ArmOrb" : OriginalState.State == 0 ? "ArmCore" : "ArmFusion";
        if (CurrentAnimation?.Name != "X3/" + name)
            SetCurrentAnimationByName("X3/" + name, 0);
        Animating = false;
    }
    protected override Box GetHitbox()
    {
        return Direction == Direction.LEFT ? control.Hitbox.Mirror(Vector.NULL_VECTOR) : control.Hitbox;
    }

    public override bool CanHit(Enemies.Enemy enemy)
    {
        return Damage > 0 && X3BusterControl.Intersects(Hitbox, enemy.Hitbox);
    }

    protected override void DoPhysics()
    {
    }
    public override void Reflect()
    {
        control.Reflect();
        SlotContactInhibitor = OriginalState.DamageFlags;
        Damage = 0;
        PlayReflectionSound();
    }
    protected override void OnHit(Enemies.Enemy enemy, FixedSingle damage)
    {
        if (!control.CanDamage)
            return;
        base.OnHit(enemy, damage);
        control.Hit(enemy.Health <= damage);
        SlotContactInhibitor = OriginalState.DamageFlags;
        if (!control.CanDamage)
            Damage = 0;
    }
    protected override void OnDeath()
    {
        RetainShotVelocity();
        if (Variant == 0)
            PlayerOwner.NotifyShotEnded(false);
        Engine.RefreshChargedBusterOwnership(PlayerOwner, this);
        base.OnDeath();
    }
}
