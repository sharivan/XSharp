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

/// <summary>Earth Commander assembly 09. Render the existing indexed poses from
/// the body sheet using the selector periods at $3F:85B8.</summary>
public abstract class EarthCommanderSprite : ContentEnemy
{
    // $00:DC59 submits projectile records before $00:DCC0 scans the
    // body pool. Both walks run in ascending address order.
    protected sealed override byte? OriginalObjectQueue => this is EarthCommander ? (byte)4 : (byte)6;
    protected sealed override int? ObjectSubmissionIndex =>
        this is EarthCommander ? 0x10000 + CameraEventSlotAddress : CameraEventSlotAddress;
    public sealed override byte? OriginalObjectPriority => 2;
    public sealed override byte? OriginalObjectPalette => PaletteName == "flashingPalette" ? (byte)0 : (byte)5;
    public sealed override bool OwnsPlayerCollisionPass => true;
    protected override bool AutomaticallyRetireOffscreen => !Engine.UseOriginalObjectSlots;
    public sealed override EnemyDefinition Definition => EarthCommander.Data;
    public sealed override bool UsesGenericController => false;
    public override int ControllerAge => age;
    private int age, selector, poseTime;

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        Velocity = Vector.NULL_VECTOR;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }

    protected override void OnPostSpawn()
    {
        Vector origin = Origin, velocity = Velocity;
        Direction direction = Direction;
        base.OnPostSpawn();
        Origin = origin;
        Velocity = velocity;
        Direction = direction;
        ShowPose();
    }

    protected void Pose(int script)
    {
        selector = script;
        poseTime = 0;
        ShowPose();
    }

    protected void AdvancePose()
    {
        age++;
        poseTime++;
        ShowPose();
    }

    private void ShowPose()
    {
        int frame = selector switch
        {
            0 => (poseTime / 6 % 8) switch { 5 => 30, 7 => 31, var index => index % 4 },
            1 => 4 + poseTime / 2 % 5,
            2 => 9 + poseTime / 6 % 4,
            3 => 13 + poseTime / 2 % 4,
            4 => (poseTime / 2 % 4) switch { 0 => 17, 2 => 15, _ => 18 },
            5 => (poseTime % 4) switch { 0 => 19, 2 => 20, _ => 27 },
            6 => (poseTime % 4) switch { 0 => 21, 2 => 29, _ => 22 },
            7 => (poseTime % 4) switch { 0 => 23, 2 => 24, _ => 28 },
            _ => throw new InvalidOperationException()
        };
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    protected override void DoPhysics() { }
    protected void MoveWithTerrain() => base.DoPhysics();
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) => Velocity;
    protected override bool ClearHorizontalVelocityOnBlockedMotion => false;
}

// Both damageable parts use receiver 03, but each has its own submission
// flag, weapon scan and mode 0A timer. Arcs only test player contact.
public abstract class EarthCommanderReceiver : EarthCommanderSprite, IX3WeaponTarget
{
    private int drillTicks;
    internal bool Submitted { get; private set; }
    internal abstract bool Retiring { get; }
    protected bool Stunned => drillTicks != 0;
    bool IX3WeaponTarget.Submitted => Submitted;
    bool IX3WeaponTarget.ActiveForTargeting => Submitted && !Retiring && !Stunned;
    public sealed override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        drillTicks = 0;
        Submitted = false;
    }

    protected bool AdvanceStun()
    {
        bool retire = X3EnemyDamage.AdvanceDrillStun(this, ref drillTicks, out bool submitted);
        Submitted = submitted;
        return retire;
    }

    protected void CheckContacts()
    {
        if (Submitted)
        {
            if (OwnsWeaponCollisionPass) CheckFirstX3Weapon();
            if (Retiring || MarkedToRemove)
            {
                // $07:995D and $04:EBB0 return before enqueueing a
                // defeated receiver. Its slot lives until breakup.
                if (CameraEventSlotAddress != 0 && Health <= 0) Visible = false;
                return;
            }
            X3EnemyContact.CheckPlayer(this, Hitbox);
        }
        Submitted = X3ProjectileSlots.InDrawWindow(Origin);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage) =>
        !Stunned && !Retiring && base.OnTakeDamage(attacker, ref damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (damage <= 0) return;
        if (Health <= 0)
        {
            HitResponse = HitResponse.IGNORE;
            CheckTouchingEntities = false;
            QueueDefeat();
        }
        else if (X3EnemyDamage.IsDrill(attacker))
            drillTicks = 17;
    }

    protected abstract void QueueDefeat();

    public override BombReaction ParasiticBombReaction => BombReaction.Seek;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver03(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);
}

public sealed class EarthCommanderFragment : X3ShatterPiece, IX3TaskActor
{
    X3TaskActor IX3TaskActor.Visit => new(0x2B, Stage: 9);

    // $07:9B68 and $04:EBD8 both select queue 2 before $02:D9E5
    // copies the selector into +$12 of each newly claimed record.
    protected override byte? OriginalObjectQueue => 2;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(ShatterSlot);

    [Precache]
    internal static void Precache() { }

    // $3F:864B and $3F:8650 select existing assembly 09 frames 25 and 26.
    internal static void Emit(EarthCommander body) => EmitPieces<EarthCommanderFragment>(body, [25, 25, 26, 26]);
    internal static void Emit(EarthCommanderRotor rotor) => EmitPieces<EarthCommanderFragment>(rotor, [25, 26]);
}

/// <summary>Projectile 03, $04:EB26. Its owner copies the body position each flight tick.</summary>
public sealed class EarthCommanderRotor : EarthCommanderReceiver, INativeProjectileContact, IX3TaskActor
{
    X3TaskActor IX3TaskActor.Visit => new(NativeProjectileId,
        (byte)(Retiring ? 4 : 2), Parent: Owner?.Target?.BodyPage ?? 0);

    // $04:EB4A
    public override bool IgnoresTriadThunderField => true;

    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 3;
    // $04:EB42 clears contact damage. $04:EB46 still assigns receiver three.
    public byte? ShieldResponse => 3;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    private bool retiring, pendingExplosion;
    internal override bool Retiring => retiring || pendingExplosion;
    protected override void QueueDefeat() => pendingExplosion = true;
    public EntityReference<EarthCommander> Owner { get; set; }

    [Precache]
    internal static void Precache() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        retiring = pendingExplosion = false;
        if (CameraEventSlotAddress != 0) Visible = CheckTouchingEntities = false;
        KillOnOffscreen = CameraEventSlotAddress == 0;
        ContactDamage = 0;
        Health = 12;
        if (Owner?.Target is { } body) Direction = body.Direction;
        Pose(1);
    }

    // $07:9BE3 copies only +05 and +08. The rotor retains its own +04/+07.
    internal void FollowBody(Vector origin)
    {
        Origin = CameraEventSlotAddress == 0 ? origin : origin.RoundToFloor() + (Origin - Origin.RoundToFloor());
    }

    protected override bool OnBreak()
    {
        if (CameraEventSlotAddress == 0 && !Retiring) return base.OnBreak();
        if (!Retiring)
        {
            pendingExplosion = true;
            HitResponse = HitResponse.IGNORE;
            Visible = CheckTouchingEntities = false;
        }
        return false;
    }

    protected override void UpdateController()
    {
        // A streamed body allocates its rotor at $07:9971 after that
        // update's projectile sweep. Initialization consumes the next one.
        bool allocatedAfterSweep = Owner?.Target is { StreamedBody: true };
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring, allocatedAfterSweep)) return;
        if (pendingExplosion)
        {
            // $04:EBD2 queues the explosion one dispatch before releasing the record.
            Visible = false;
            EarthCommanderFragment.Emit(this);
            Engine.EmitX3SmallExplosion(Origin, GetType().FullName);
            retiring = true;
            return;
        }
        bool native = CameraEventSlotAddress != 0;
        if (!Stunned) AdvancePose();
        if (Owner?.Target is not { Alive: true, MarkedToRemove: false, Retiring: false } body ||
            native && !X3ProjectileSlots.InDrawWindow(Origin, 64))
        {
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }
        if (!native) Origin = body.Origin;
        if (Stunned)
        {
            if (AdvanceStun()) X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }
        // $04:EBB0 precedes the 32-pixel submission test at $04:EBBC.
        CheckContacts();
        if (!native || Retiring || MarkedToRemove) return;
        if (!Submitted) X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
        else CheckTouchingEntities = true;
    }

    protected override Box GetHitbox() => new(-12, -16, 24, 8);
    protected override void DropItems() { }
}

/// <summary>Projectile 04, $04:EC0A. The two modes share the owner projection
/// at $04:ED4F but use different lifetimes, collision boxes and poses.</summary>
public sealed class EarthCommanderArc : EarthCommanderSprite, INativeProjectileContact, IX3TaskActor
{
    X3TaskActor IX3TaskActor.Visit
    {
        get
        {
            var owner = Owner?.Target;
            byte variant = (byte)(Rotating ? Mirrored ? 0x80 : 0x81 : 0);
            return new(NativeProjectileId, (byte)(retiring ? 4 : Rotating ? 6 : remaining == 0 ? 0 : 2),
                remaining, owner?.BodyPage ?? 0, variant)
            {
                ArcSegment = Rotating ? (byte)segment : null,
                ArcMirrored = Mirrored,
                ReleasedArcVelocity = Rotating && owner is { Dead: true, KilledOnOffscreen: true, SpawnOnNear: true }
                    ? ((short)(owner.Velocity.X.RawValue >> 8), (short)-(owner.Velocity.Y.RawValue >> 8)) : null
            };
        }
    }

    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 4;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    private bool retiring, submitted;
    public EntityReference<EarthCommander> Owner { get; set; }
    public bool Mirrored { get; set; }
    public bool Rotating { get; set; }
    private int remaining, segment;

    [Precache]
    internal static void Precache() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        retiring = submitted = false;
        if (CameraEventSlotAddress != 0) Visible = CheckTouchingEntities = false;
        KillOnOffscreen = CameraEventSlotAddress == 0;
        Health = 1;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 3;
        Invincible = true;
        remaining = Rotating ? 5 : 7;
        segment = 2;
        UpsideDown = Rotating && !Mirrored;
        if (Owner?.Target is { } body) Face(body.Direction);
        Pose(Rotating ? 4 + segment : 3);
    }

    private void Face(Direction facing, bool invert = false)
    {
        Direction = Mirrored != invert ? (facing == Direction.RIGHT ? Direction.LEFT : Direction.RIGHT) : facing;
    }

    protected override void UpdateController()
    {
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        bool native = CameraEventSlotAddress != 0;
        var body = Owner?.Target;
        bool active = body is { Alive: true, MarkedToRemove: false, Retiring: false };
        if (body == null || !native && !active)
        {
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }
        // $04:ECB0 writes mode 4 but returns to $04:EC7E for one last
        // projection, contact and submission. $04:ECD5 frees on the next pass.
        if (!Rotating && (--remaining == 0 || !body.Flying))
        {
            if (!native)
            {
                Kill();
                return;
            }
            retiring = true;
        }
        // $02:D917 leaves the motion coordinates in the released record.
        // A streamed owner can have reset to its placement before this
        // final visit. The placement assignment saved that point in LastOrigin.
        var anchor = native && body is { Dead: true, KilledOnOffscreen: true, SpawnOnNear: true }
            ? body.LastOrigin : body.Origin;
        var projection = anchor + body.Velocity;
        if (Rotating)
        {
            // $04:ECDA seeds +38 opposite the owner. The current arc facing
            // encodes this cached direction until Face updates it below.
            // $04:ECC3 leaves carry set for $04:ED55 except on a right-to-left turn.
            var cached = Mirrored ? Direction : Direction.Oposite();
            if (native && (body.Direction == Direction.RIGHT || body.Direction == cached))
                projection += (FixedSingle.FromSubpixels(1), 0);
            Face(body.Direction, invert: native);
            if (--remaining == 0)
            {
                remaining = 6;
                segment = (segment + 1) & 3;
                Pose(4 + segment);
            }
        }
        // $04:EC85 tests the parent after projecting. Both fractional
        // bytes survive release and can be reused by the next projectile.
        Origin = projection;
        if (!active || native && !body.Submitted)
        {
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }
        AdvancePose();
        if (native && !X3ProjectileSlots.InDrawWindow(Origin, 64))
        {
            X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
            return;
        }
        if (submitted) X3EnemyContact.CheckPlayer(this, Hitbox);
        submitted = X3ProjectileSlots.InDrawWindow(Origin);
        if (native)
        {
            Visible = submitted;
            CheckTouchingEntities = submitted && !retiring;
        }
    }

    protected override Box GetHitbox()
    {
        // $04:CC5C uses the same signed centers for player contact and
        // shield scans. $D17D, $D15F and $D173 extend right with bit 6
        // clear. Entity.Hitbox mirrors them when the arc faces right.
        if (!Rotating) return new(0, -6, 24, 12);
        // $04:ED33 selects the box by variant. Only $81 sets bit 7,
        // flipping the vertical center of $D173 from +12 to -12.
        return Mirrored ? new(0, -6, 32, 12) : new(0, 0, 24, 24);
    }

    protected override void DropItems() { }
}
