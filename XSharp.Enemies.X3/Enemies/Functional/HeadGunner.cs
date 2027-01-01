using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA event 18. Both gunners share the stationary alternating shot sequence.</summary>
public sealed class HeadGunner : HeadGunnerBase, IX3CameraEnemyImport
{
    public static EnemyDefinition Data { get; } = CreateDefinition(typeof(HeadGunner),
        new(EnemyMotion.Stationary, EnemyAttack.Horizontal, Health: 18, Damage: 6));
    public override EnemyDefinition Definition => Data;

    IX3CameraEnemyState? IX3CameraEnemyImport.ReadActiveBody(ReadOnlySpan<byte> record, Vector placement) =>
        InitialFacing == HeadGunnerFacing.Player && Engine.ShouldReinforceX3HeadGunner()
            ? HeadGunnerStart.Read(this, record, placement) : null;

    // $07:C475 skips the standard gun's reinforcement after Blast Hornet.
    // The custom gun always receives the bonus and the reinforced cycle.
    private static readonly EnemyProfile AfterHornet = Data.Profile with { Health = 12, Damage = 4 };
    private enum SpawnModel : byte { Unspecified, Masspro, Customer }

    // The native +38 flag outlives later changes in progress or console settings.
    // ContentEnemy rebuilds its transient profile after a snapshot. Older saves
    // without the flag retain their original progress-based lookup.
    [XSharp.Serialization.NamedSnapshotOnly]
    private SpawnModel model;
    protected override bool Reinforced => model == SpawnModel.Customer ||
        model == SpawnModel.Unspecified && Engine.ShouldReinforceX3HeadGunner();
    protected override EnemyProfile SelectProfile() => Reinforced ? Data.Profile : AfterHornet;

    protected override void OnSpawn()
    {
        model = Engine.ShouldReinforceX3HeadGunner() ? SpawnModel.Customer : SpawnModel.Masspro;
        base.OnSpawn();
    }

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        // An ordinary placement can load the Customer palette even on maps
        // with no fixed Customer actors. Prepare it before the first spawn.
        Engine.CallPrecacheAction<HeadGunnerCustomer>();
        Engine.CallPrecacheAction<HeadGunnerShot>();
        Engine.CallPrecacheAction<HeadGunnerFragment>();
        Engine.CallPrecacheAction<X3MovementTrail>();
    }
}

public enum HeadGunnerFacing { Player, Right, Left }

/// <summary>X3 USA $07:C43F..C776. The volley variant replaces the long reload with a mortar cycle.</summary>
public abstract class HeadGunnerBase : ContentEnemy, IX3WeaponTarget, IMovieActorState, IX3TaskActor
{
    X3TaskActor IX3TaskActor.Visit => new(0x18, (byte)ActionCode,
        AnimationSelector == 1 && !retiring && !pendingDeath && DrillTicks == 0 ? AttackTicks : 0);
    object IMovieActorState.DescribeMovieActor() => new
    {
        action = ActionCode, submitted, AttackTicks, AnimationFrame, animationRemaining = AnimationTicks,
        IsCustom, facingRight = Direction == Direction.RIGHT
    };

    private bool submitted;
    bool IX3WeaponTarget.Submitted => submitted;
    bool IX3WeaponTarget.ActiveForTargeting => submitted && !retiring && !pendingDeath && DrillTicks == 0;

    protected static EnemyDefinition CreateDefinition(Type actor, EnemyProfile profile) =>
        new(actor, profile, nativeAnimation: true)
        {
            PlacementParameters = (placement, origin) => new
            {
                Origin = origin,
                InitialFacing = (placement & 0x7F) switch
                {
                    0 => HeadGunnerFacing.Player,
                    1 => HeadGunnerFacing.Right,
                    _ => HeadGunnerFacing.Left
                }
            }
        };

    public HeadGunnerFacing InitialFacing { get; set; }
    public bool IsCustom => this is HeadGunnerCustomer;
    internal static string PaletteFor(bool reinforced) =>
        reinforced ? HeadGunnerCustomer.Data.Key : HeadGunner.Data.Key;
    internal string GunnerPalette => PaletteFor(Reinforced);
    // $07:C455. Both variants join the same OBJ2 list as the stage 01 boxes.
    protected override byte? OriginalObjectQueue => 6;
    protected override int? ObjectSubmissionIndex => Engine?.CurrentGame == OriginalGame.X3
        ? X3SubmissionOrder(CameraEventSlotAddress) : base.ObjectSubmissionIndex;
    public override byte? OriginalObjectPriority => 2;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    public int AttackTicks { get; private set; }
    public int RemainingRounds { get; private set; }
    public int ActionCode => mortarCycle ? 2 : 0;
    public int AnimationSelector { get; private set; }
    public int AnimationTicks { get; private set; }
    public int AnimationFrame { get; private set; }

    private int age, pose;
    private bool pendingDeath;
    private byte dropRow;
    private bool lowerMuzzle, released, mortarCycle, retiring;
    protected override bool AutomaticallyRetireOffscreen => false;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        // $07:C48E..C4A3 loads palette $01D2 into this OBJ row for either
        // reinforced path. Keep the placement's sheet and its indexed poses.
        PaletteName = GunnerPalette;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Direction = InitialFacing switch
        {
            HeadGunnerFacing.Left => Direction.LEFT,
            HeadGunnerFacing.Right => Direction.RIGHT,
            _ => Engine.Player is { } player && player.Origin.X.Floor() >= Origin.X.Floor()
                ? Direction.RIGHT : Direction.LEFT
        };
        Origin += (0, -8);
        Velocity = Vector.NULL_VECTOR;
        DrillTicks = 0;
        age = 0;
        submitted = false;
        pendingDeath = retiring = mortarCycle = released = false;
        dropRow = 0;
        lowerMuzzle = true;
        AttackTicks = 48;
        RemainingRounds = 3;
        StartSequence(1);
        ShowPose();
    }

    protected override void OnPostSpawn()
    {
        // Entity reapplies map properties here. Keep the eight-pixel adjustment
        // made during spawn without changing the stored position for respawns.
        Vector origin = Origin;
        base.OnPostSpawn();
        Origin = origin;
    }

    internal void RestoreIdle(HeadGunnerStart state)
    {
        // +01=02 has already passed the streamed actor's one initialization dispatch.
        // The record supplies no absolute age. Only the first-update gate uses it.
        age = 1;
        Origin = state.Origin;
        Direction = state.Facing;
        AttackTicks = state.AttackTicks;
        lowerMuzzle = state.LowerMuzzle;
        RemainingRounds = state.Rounds;
        released = state.Released;
        submitted = state.Submitted;
        if (SpawnOnCameraColumn) Visible = submitted;
        AnimationTicks = 0xFE;
        ShowPose();
    }

    // $07:C50D selects the first receiver using +38 (reinforcement).
    // $06:C095, C09F and C0A9 store offsets and half extents for left facing.
    private static readonly Box ReinforcedUpper = new((-3, -6), (-12, -8), (12, 8));
    private static readonly Box StandardUpper = new((0, -10), (-16, -11), (16, 11));
    private static readonly Box Lower = new((-4, 12), (-19, -12), (19, 12));
    protected virtual bool Reinforced => true;
    private Box Upper => Reinforced ? ReinforcedUpper : StandardUpper;
    [XSharp.Serialization.NotSerializable] private int receiverPass;

    protected override Box GetHitbox() => receiverPass switch
    {
        1 => Upper,
        2 => Lower,
        _ => Upper | Lower
    };

    public override int HitboxPartCount => Alive && receiverPass == 0 ? 2 : 1;
    public override Box GetHitboxPart(int index)
    {
        if (HitboxPartCount == 1) return base.GetHitboxPart(index);
        Box box = index switch
        {
            0 => Upper,
            1 => Lower,
            _ => throw new System.ArgumentOutOfRangeException(nameof(index))
        };
        box += Origin;
        return Direction == DefaultDirection ? box : box.Mirror(Origin);
    }

    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }

    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    public int DrillTicks { get; private set; }
    private long drillStart;

    public override BombReaction ParasiticBombReaction => BombReaction.Anchor;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column } &&
            column < X3EnemyDamageData.Receiver04.Length)
        {
            // $04:D00E links column 08 to its receiver without an HP debit.
            byte response = X3EnemyDamageData.Receiver04[column];
            return response == 0x84 ? 0 : response;
        }
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        // $04:CB74 skips weapon resolution while the receiver timer is set.
        if (DrillTicks > 0 && attacker is Weapon) return false;
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (Health <= 0 && damage > 0)
        {
            dropRow = X3WeaponDrops.SelectRow(attacker, 0);
            pendingDeath = Engine.UseOriginalObjectSlots;
            ContactDamage = 0;
            return;
        }
        if (damage > 0 && attacker is X3TornadoFangWeapon)
        {
            // $04:CF68..CFA2 puts the receiver into routine 0A.
            DrillTicks = 16;
            drillStart = Engine.FrameCounter;
        }
    }

    protected override bool OnBreak() => !pendingDeath && base.OnBreak();

    protected override void OnBroke()
    {
        HeadGunnerFragment.Emit(this);
        base.OnBroke();
    }

    protected override void DropItems() => X3WeaponDrops.Roll(Engine, Origin, dropRow);

    protected override void OnContactDamage(Player player)
    {
        // Routine 0A bypasses the ordinary $04:CB31 player contact pass.
        if (DrillTicks == 0) base.OnContactDamage(player);
    }

    protected override void UpdateController()
    {
        age++;
        if (pendingDeath)
        {
            pendingDeath = false;
            Break();
            return;
        }
        // $07:C451 initializes a streamed actor without executing $07:C4FA.
        if (SpawnOnCameraColumn && age == 1)
        {
            Visible = false;
            return;
        }
        // $07:C4F5 -> $02:DDF6 decrements on subsequent updates. Even the
        // tick restoring routine 02 omits attack and animation dispatch.
        if (DrillTicks > 0 && Engine.FrameCounter != drillStart)
        {
            DrillTicks--;
            // $07:C4F5 -> $02:DDF6 still submits the hurt actor at $02:DE90.
            if (X3EnemyVisibility.BeginRetirement(this, Engine.Camera, 64, out submitted))
            {
                retiring = true;
                DrillTicks = 0;
            }
            if (SpawnOnCameraColumn) Visible = submitted;
            return;
        }

        // $07:C502 tests the previous camera through $02:D58A. Routine
        // 04/02 releases the placement one dispatch after leaving the margin.
        if (retiring)
        {
            RetireForProximity();
            return;
        }
        if (X3EnemyVisibility.BeginRetirement(this, Engine.Camera, 64, out submitted))
        {
            retiring = true;
            return;
        }

        // Leaving the 32-pixel submission window keeps the gun alive
        // through the wider 64-pixel retirement check.
        if (SpawnOnCameraColumn) Visible = submitted;

        // $07:C717 tests the sign of body X minus player X. Equality advances the left-facing gun.
        // A target behind the gun freezes the countdown, but the current animation still runs.
        if (Engine.Player is { } player &&
            (Origin.X.Floor() < player.Origin.X.Floor()) == (Direction == Direction.RIGHT) && --AttackTicks == 0)
        {
            if (mortarCycle)
                AdvanceMortarCycle(player.Origin);
            else
                BeginHorizontalAttack();
        }
        else if (AnimationSelector < 2 || pose == (AnimationSelector == 6 ? 1 : 4))
        {
            StartSequence(Reinforced ? 1 : 0);
        }
        else if (pose == 3 && !released)
        {
            released = true;
            FireHorizontal();
        }

        // $07:C51F runs after attack selection, using the drill's new phase
        // even when the shot never left this receiver between contacts.
        if (submitted && OwnsWeaponCollisionPass)
        {
            // $07:C51F tries all shots against the upper region before
            // exposing the base. Keep the matching box for impact placement.
            try
            {
                receiverPass = 1;
                if (!CheckFirstX3Weapon())
                {
                    receiverPass = 2;
                    CheckFirstX3Weapon();
                }
            }
            finally
            {
                receiverPass = 0;
            }
        }
        if (!Alive || MarkedToRemove || pendingDeath) return;

        // $04:B94A advances after action dispatch, including the update that set a new selector.
        if (--AnimationTicks == 0)
        {
            pose++;
            AnimationTicks = AnimationSelector == 6 ? 8 : 4;
        }
        ShowPose();
    }

    private void BeginHorizontalAttack()
    {
        lowerMuzzle = !lowerMuzzle;
        released = false;
        if (lowerMuzzle)
        {
            AttackTicks = Reinforced ? 144 : 96;
            mortarCycle = Reinforced;
            StartSequence(Reinforced ? 5 : 4);
        }
        else
        {
            AttackTicks = Reinforced ? 64 : 48;
            StartSequence(Reinforced ? 3 : 2);
        }
    }

    private void AdvanceMortarCycle(Vector target)
    {
        if (RemainingRounds == 0)
        {
            mortarCycle = released = false;
            RemainingRounds = 3;
            AttackTicks = 64;
            return;
        }
        RemainingRounds--;
        AttackTicks = 48;
        StartSequence(6);
        FireRound(target);
        // $07:C620 runs even if the projectile request failed.
        X3MovementTrail.Emit(this, 0, -17, stationary: true);
    }

    private void StartSequence(int selector)
    {
        AnimationSelector = selector;
        AnimationTicks = selector < 2 ? 255 : 4;
        pose = 0;
    }

    private void ShowPose()
    {
        // $3F:95B6. Each windup starts on its idle image and uses four consecutive images.
        AnimationFrame = AnimationSelector switch
        {
            6 => pose == 0 ? 1 : 18,
            < 2 => AnimationSelector,
            _ when pose == 0 => AnimationSelector & 1,
            _ => 1 + (AnimationSelector - 2) * 4 + pose
        };
        SetCurrentAnimationByName("Original", AnimationFrame);
        Animating = false;
    }

    protected override void Fire(Vector target)
    {
        if (IsCustom)
            FireRound(target);
        else
            FireHorizontal();
    }

    private void FireRound(Vector target)
    {
        // $06:C0C3 supplies integer muzzle offsets. Every round samples the current target.
        int x = Origin.X.Floor() + (Direction == Direction.RIGHT ? 4 : -4);
        int y = Origin.Y.Floor() - 20;
        int height = y - target.Y.Floor();
        // $07:C6F7 complements the difference, then shifts the word three times.
        // The resulting sign (before height correction) selects addition or subtraction.
        short horizontal = unchecked((short) (~(x - target.X.Floor()) << 3));
        short speed = unchecked((short) (horizontal + (horizontal < 0 ? -height : height)));
        if (SpawnRound(new Vector(x, y), new Vector(FixedSingle.FromSubpixels(speed), -5), true))
            PlayNativeSound(0x42, "Head Gunner Custom ballistic shot");
    }

    private void FireHorizontal()
    {
        int side = Direction.GetHorizontalSignal();
        Vector muzzle = new(Origin.X.Floor() + side * (lowerMuzzle ? 15 : 12),
            Origin.Y.Floor() - (lowerMuzzle ? 4 : 8));
        Vector velocity = new(FixedSingle.FromSubpixels(side * (Reinforced ? 0x370 : 0x270)), 0);
        if (SpawnRound(muzzle, velocity, false))
            PlayNativeSound(0x13, "Head Gunner shot");
    }

    protected bool SpawnRound(Vector muzzle, Vector velocity, bool ballistic)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return false;
        var pool = SnesObjectPoolController.X3EnemyProjectiles(Engine);
        if (pool is { Pool.HasFree: false }) return false;
        HeadGunnerShot shot = Engine.Entities.Create<HeadGunnerShot>();
        shot.Configure(IsCustom, Reinforced, ballistic, Direction);
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(shot, out var slot))
                throw new System.InvalidOperationException("Head Gunner projectile slot changed during allocation.");
            muzzle = slot.ApplyFractions(muzzle);
            shot.SlotAddress = slot.Address;
        }
        shot.Origin = muzzle;
        shot.LaunchVelocity = velocity;
        shot.Spawn();
        return true;
    }
}
