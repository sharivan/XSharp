using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 $07:C064..C2FB. Opening is latched. Only the single-use mount closes again.</summary>
public sealed class MetaCapsule : ContentEnemy, IX3TaskActor
{
    internal ushort TaskSlot => CameraEventSlotAddress;
    X3TaskActor IX3TaskActor.Visit => new(0x16, phase switch
    {
        Phase.Extending => 2,
        Phase.Firing => 3,
        Phase.Holding => 4,
        _ => 255
    }, phase == Phase.Holding ? hold : elapsed);

    public static EnemyDefinition Data { get; } = new(typeof(MetaCapsule),
        new(EnemyMotion.Stationary, EnemyAttack.Aimed, EnemyDefense.ShieldWhenIdle,
            Health: 5, Damage: 2, Speed: 0, Range: 112, ShotSpeed: 2), nativeAnimation: true)
    {
        PlacementParameters = (variant, origin) => new
        {
            Origin = origin, CeilingMounted = (variant & 1) != 0, SingleUse = (variant & 2) != 0
        }
    };

    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    // $07:C084. The mount precedes the body in OAM even though BG1 can cover it.
    protected override byte? OriginalObjectQueue => 6;
    protected override int? ObjectSubmissionIndex => Engine?.CurrentGame == OriginalGame.X3
        ? X3SubmissionOrder(CameraEventSlotAddress) : base.ObjectSubmissionIndex;
    public override byte? OriginalObjectPriority => 2;
    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference<MetaCapsuleMount> mount;
    public bool CeilingMounted { get; set; }
    public bool SingleUse { get; set; }
    public int Cooldown { get; private set; }

    private enum Phase { Dormant, Opening, Ready, Extending, Firing, Holding, Retracting, Rest, Closing }
    private enum Exit { None, Defeated, Offscreen, Withdrawn }
    private Exit exit;
    private byte dropRow;
    internal bool Retiring => exit != Exit.None;
    internal bool ShowMount => !Retiring && phase is (Phase.Dormant or Phase.Opening or Phase.Closing);
    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    private Phase phase;
    private int age, elapsed, hold;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<MetaCapsuleShot>();
        Engine.CallPrecacheAction<MetaCapsuleMount>();
        Engine.CallPrecacheAction<MetaCapsuleFragment>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        SpawnFacedToPlayer = false;
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        UpsideDown = CeilingMounted;
        Velocity = Vector.NULL_VECTOR;
        age = hold = Cooldown = 0;
        exit = Exit.None;
        dropRow = 3;
        mount = MetaCapsuleMount.Emit(this);
        Enter(SingleUse ? Phase.Opening : Phase.Dormant);
        ShowPose();
    }

    private void Enter(Phase next)
    {
        phase = next;
        elapsed = 0;
        HitResponse = next switch
        {
            Phase.Dormant => HitResponse.IGNORE,
            Phase.Extending or Phase.Firing or Phase.Holding or Phase.Retracting => HitResponse.ACCEPT,
            _ => HitResponse.REFLECT
        };
    }

    protected override void UpdateController()
    {
        // $07:C12B distinguishes lethal damage from both silent exits.
        if (Retiring)
        {
            if (exit == Exit.Defeated)
            {
                exit = Exit.None;
                Break();
            }
            else if (SingleUse)
                Kill();
            else
                RetireForProximity();
            return;
        }

        age++;
        if (SpawnOnCameraColumn && age == 1)
        {
            Visible = false;
            return;
        }
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (!Visible && KillOnOffscreen)
        {
            StartExit(Exit.Offscreen);
            return;
        }
        // The original reads the animation end bit before advancing the script.
        switch (phase)
        {
            case Phase.Dormant:
                if (Engine.Player is not { } player ||
                    System.Math.Abs(Origin.X.Floor() - player.Origin.X.Floor()) >= Data.Profile.Range)
                    return;
                Enter(Phase.Opening);
                break;
            case Phase.Opening when elapsed == 20:
                // $07:C1CA consumes a roll here even though firing overwrites the timer.
                Engine.RNG.NextValue();
                Enter(Phase.Ready);
                break;
            case Phase.Ready:
                Enter(Phase.Extending);
                break;
            case Phase.Extending when elapsed == 14:
                Fire(Origin);
                hold = 48;
                Enter(Phase.Firing);
                break;
            case Phase.Firing when elapsed == 4:
                Enter(Phase.Holding);
                goto case Phase.Holding;
            case Phase.Holding:
                if (--hold == 0)
                    Enter(Phase.Retracting);
                break;
            case Phase.Retracting when elapsed == 14:
                Cooldown = (Engine.RNG.NextValue() & 1) == 0 ? 240 : 176;
                Enter(Phase.Rest);
                break;
            case Phase.Rest:
                if (SingleUse)
                {
                    Enter(Phase.Closing);
                    mount = MetaCapsuleMount.Emit(this);
                }
                else if (--Cooldown == 0)
                    Enter(Phase.Ready);
                break;
            case Phase.Closing when elapsed == 20:
                StartExit(Exit.Withdrawn);
                return;
        }

        // $07:C0ED selects the receiver after the state change. A lethal
        // weapon contact skips both the animation advance and player pass.
        if (Visible && OwnsWeaponCollisionPass) CheckFirstX3Weapon();
        if (Retiring || MarkedToRemove) return;
        elapsed++;
        ShowPose();
        if (Visible) X3EnemyContact.CheckPlayer(this, Hitbox);
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        // The opaque 32x32 mount wins OBJ selection before BG1 hides it.
        // Clip in frame coordinates so the ceiling flip keeps the same pivot.
        if (mount?.Target is { Alive: true, MarkedToRemove: false, Visible: true, InvisibleOnNextFrame: false } cover &&
            cover.PixelOrigin == PixelOrigin + (0, CeilingMounted ? -32 : 32))
        {
            var frame = animation.CurrentFrameBoundingBox;
            var exposed = 16 - frame.Mins.Y;
            if (exposed <= 0) return;
            if (exposed < frame.Height)
            {
                animation.RenderRegion(target, new Box(0, 0, frame.Width, exposed));
                return;
            }
        }
        base.RenderAnimation(target, animation);
    }

    private void ShowPose()
    {
        // Selectors 1, 3, 6, 4, 5 and 13 at $3F:9650 all use two-tick frames.
        int step = elapsed / 2;
        int frame = phase switch
        {
            Phase.Dormant => 24,
            Phase.Opening => 10 - step,
            Phase.Extending => step == 0 ? 0 : 10 + step,
            Phase.Firing => 17 + step,
            Phase.Holding => 17,
            Phase.Retracting => step == 7 ? 0 : 17 - step,
            Phase.Closing => step,
            _ => 0
        };
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    protected override void Fire(Vector target)
    {
        if (!MetaCapsuleShot.TryAllocate(Origin + (0, CeilingMounted ? 8 : -8), out var shot))
            return;

        shot.Owner = Engine.Entities.GetReferenceTo(this);
        shot.Spawn();
        PlayNativeSound(0x2F, "Meta Capsule shot");
    }

    private void StartExit(Exit reason)
    {
        exit = reason;
        CheckTouchingEntities = false;
        HitResponse = HitResponse.IGNORE;
    }

    public override BombReaction ParasiticBombReaction => BombReaction.Anchor;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (!AcceptShots) return 0;
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column } &&
            column < X3EnemyDamageData.Receiver04.Length)
        {
            byte response = X3EnemyDamageData.Receiver04[column];
            return response == 0x84 ? 0 : response;
        }
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (ReflectShots && X3EnemyDamage.TryReceiver0D(attacker, damage, out bool reflect) && !reflect)
        {
            if (attacker is Weapon shot) NotifyBlockedWeapon(shot);
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (damage <= 0 || Health > 0) return;
        dropRow = X3WeaponDrops.SelectRow(attacker, 3);
        StartExit(Exit.Defeated);
    }

    protected override bool OnBreak() => !Retiring && base.OnBreak();

    protected override void OnBroke()
    {
        MetaCapsuleFragment.Emit(this);
        base.OnBroke();
    }

    protected override void OnExplode() => Engine.EmitX3SmallExplosion(Origin, GetType().FullName);
    protected override void DropItems() => X3WeaponDrops.Roll(Engine, Origin, dropRow);

    // $06:C079 centers at Y +2. Sprite.Hitbox applies the ceiling flip.
    protected override Box GetHitbox() => new(-12, -7, 24, 18);
    protected override Box GetCollisionBox() => GetHitbox();
}

// $07:C2A7 requests effect 16 with selector 08. It occupies a separate
// small-effect record until the owner sets +3B to 02 ($02:F717).
public sealed class MetaCapsuleMount : SpriteEffect
{
    private EntityReference<MetaCapsule> owner;
    [XSharp.Serialization.NamedSnapshotOnly] private ushort slot;
    [XSharp.Serialization.NamedSnapshotOnly] private bool submittedOnRelease;
    internal ushort ReleasedSubmission => submittedOnRelease && Alive && MarkedToRemove ? slot : (ushort)0;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(slot);
    // $02:F70A clears bits 4 and 5 on the mount, preserving the body's
    // palette and flip. Its opaque lower half belongs behind the ground.
    public override byte? OriginalObjectPriority => 0;
    protected override byte? OriginalObjectQueue => 0;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal static void Precache() { }

    internal static EntityReference<MetaCapsuleMount> Emit(MetaCapsule body)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return null;
        var slots = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (slots is { Pool.HasFree: false } || !Engine.Entities.TryCreate<MetaCapsuleMount>(out var reference)) return null;
        var mount = reference.Target;
        mount.owner = Engine.Entities.GetReferenceTo(body);
        mount.Origin = body.PixelOrigin + (0, body.CeilingMounted ? -32 : 32);
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(mount, out var slot))
                throw new InvalidOperationException("Meta Capsule mount allocation changed.");
            mount.slot = slot.Address;
            mount.Origin = slot.ApplyFractions(mount.Origin);
        }
        mount.Layer = body.Layer;
        mount.Spawn();
        return reference;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = MetaCapsule.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        submittedOnRelease = false;
        UpsideDown = owner.Target?.CeilingMounted == true;
        KillOnOffscreen = Visible = Animating = false;
        SetCurrentAnimationByName("Original", 23);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (owner.Target is not { Alive: true, MarkedToRemove: false, Retiring: false } body)
        {
            Kill();
            return;
        }
        if (slot != 0 && FrameCounter == 0) return;
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (body.ShowMount) return;

        // $02:D69E appends the mount before $02:D92C clears its slot.
        // Keep just that render entry. The pool is immediately reusable.
        submittedOnRelease = slot != 0 && Visible;
        Kill();
    }

    public override void Render(IRenderTarget target)
    {
        if (ReleasedSubmission != 0 && Visible && !InvisibleOnNextFrame && !Engine.Editing)
            CurrentAnimation?.Render(target);
        else
            base.Render(target);
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}

public sealed class MetaCapsuleFragment : X3ShatterPiece, IX3TaskActor
{
    X3TaskActor IX3TaskActor.Visit => new(0x2B, Stage: 0x2B);

    // $02:D9E5 installs the requested queue before the pieces start moving.
    protected override byte? OriginalObjectQueue => 6;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(ShatterSlot);

    [Precache]
    internal static void Precache() { }

    // $06:A6F7 selects scripts 09..0C, corresponding to poses 24..27.
    internal static void Emit(MetaCapsule body) =>
        EmitPieces<MetaCapsuleFragment>(body, [24, 25, 26, 26, 26, 27, 27],
            randomOrientation: true, upsideDown: body.CeilingMounted);
}
