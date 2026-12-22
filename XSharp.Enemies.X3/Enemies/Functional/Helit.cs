using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:A90A..ACC0. Height crossings or a horizontal approach lead
/// to two missile releases, animation-driven reloading and an accelerating exit.</summary>
public sealed class Helit : OriginalAnimatedEnemy, IX3WeaponTarget
{
    // $07:A92C and $07:A98A
    public override bool IgnoresTriadThunderField => true;

    public static EnemyDefinition Data { get; } = new(typeof(Helit),
        new(EnemyMotion.Fly, EnemyAttack.Horizontal, Health: 5, Damage: 2, Burst: 2), nativeAnimation: true)
    {
        PlacementParameters = (variant, origin) => new { Origin = origin, HorizontalApproach = (variant & 0x80) != 0 }
    };
    public override EnemyDefinition Definition => Data;
    public bool HorizontalApproach { get; set; }

    private enum Phase { Approach, Reload, Escape }
    private Phase phase;
    private int countdown, reloadDelay, shots;
    private short vx, vy;
    private byte accelerationY;
    private int accelerationX;
    private bool braking, submitted, pendingExplosion, exploded;
    private int drillTicks;
    bool IX3WeaponTarget.Submitted => submitted;
    bool IX3WeaponTarget.ActiveForTargeting => submitted && !Retiring && drillTicks == 0;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage) =>
        drillTicks == 0 && base.OnTakeDamage(attacker, ref damage);

    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    internal bool Retiring { get; private set; }
    protected override bool AutomaticallyRetireOffscreen => !Engine.UseOriginalObjectSlots;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<HelitMissile>();
        Engine.CallPrecacheAction<HelitRotor>();
        Engine.CallPrecacheAction<HelitFragment>();
        Engine.CallPrecacheAction<X3MovementTrail>();
    }

    protected override void InitializeOriginalControl()
    {
        X3LegacyAnimation.Attach(this, GetConfigurationValue<object?>, SetConfigurationValue<object>);
        phase = Phase.Approach;
        countdown = 64;
        shots = reloadDelay = accelerationX = accelerationY = 0;
        braking = false;
        vx = 0;
        vy = -0x130;
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = false;
        FaceTarget();
        StoreVelocity();
        SetOriginalAnimation(6);
        Retiring = submitted = pendingExplosion = exploded = false;
        drillTicks = 0;
        HelitRotor.Attach(this);
    }

    protected override Box GetHitbox() => new(0, 0, -16, -16, 32, 32); // $06:BD47
    protected override Box GetCollisionBox() => new(0, 0, -16, 18, 32, 8); // $06:BD51

    private void FaceTarget()
    {
        if (Engine.Player is { } player)
            Direction = player.Origin.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
    }

    private void StoreVelocity()
    {
        Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
    }

    protected override void ThinkOriginalControl()
    {
        if (OriginalAnimation == null)
        {
            // Older Helit bodies derived directly from ContentEnemy, with no script cursor.
            OriginalAnimation = new();
            InitializeOriginalControl();
        }
        if (pendingExplosion)
        {
            // $07:AB02 requests pieces 3..5 and the blast in mode 04/00.
            // Mode 04/01 only releases the record. No item roll on this path.
            pendingExplosion = false;
            exploded = true;
            submitted = Visible = false;
            HelitFragment.Emit(this);
            Engine.EmitX3SmallExplosion(Origin, GetType().FullName);
            return;
        }
        if (exploded)
        {
            Break();
            return;
        }
        if (Retiring)
        {
            RetireForProximity();
            return;
        }
        if (drillTicks > 0)
        {
            if (AdvanceDrillStun(this, ref drillTicks, out submitted)) Retiring = true;
            return;
        }
        switch (phase)
        {
            case Phase.Approach:
                if (HorizontalApproach)
                    ApproachHorizontally();
                else
                    SeekHeight();
                break;
            case Phase.Reload:
                Reload();
                break;
            case Phase.Escape:
                Escape();
                break;
        }
        StoreVelocity();
        AdvanceOriginalAnimation();
        // $07:A995 and $07:A9A1 use the last submission, with the box
        // at its new position. A lethal hit branches around player contact.
        if (submitted)
        {
            if (OwnsWeaponCollisionPass) CheckFirstX3Weapon();
            if (pendingExplosion || MarkedToRemove) return;
            X3EnemyContact.CheckPlayer(this, Hitbox);
        }
        submitted = X3ProjectileSlots.InDrawWindow(Origin);
        if (Engine.UseOriginalObjectSlots && KillOnOffscreen && !submitted)
        {
            Retiring = true;
            Visible = CheckTouchingEntities = false;
            HitResponse = HitResponse.IGNORE;
        }
    }

    private void MoveApproach()
    {
        MoveOriginal(vx, vy);
        if (vy < 0 && Landed)
            vy = (short)-vy;
    }

    private void SeekHeight()
    {
        MoveApproach();
        FaceTarget();
        var player = Engine.Player;
        if (countdown > 0)
            countdown--;
        else
        {
            countdown = 64;
            vy = player != null && Origin.Y.Floor() + 12 >= player.Origin.Y.Floor() ? (short)0x130 : (short)-0x130;
        }

        // $07:AB2F accepts both -1 and 0. A second consecutive match after
        // reloading counts even when the player never left this two-row band.
        if (player != null && Origin.Y.Floor() + 12 - player.Origin.Y.Floor() is -1 or 0)
            ReleaseMissile();
    }

    private void ApproachHorizontally()
    {
        if (shots != 0)
        {
            if (countdown > 0)
                countdown--;
            else
                ReleaseMissile();
            return;
        }

        MoveApproach();
        var player = Engine.Player;
        if (countdown != 0)
        {
            FaceTarget();
            if (--countdown == 0)
            {
                vy = 0;
                vx = player != null && Origin.X.Floor() < player.Origin.X.Floor() ? (short)0x160 : (short)-0x160;
            }
            return;
        }

        // $02:DA99 with Y=$60 tests [-96,96) after moving, with facing locked.
        if (player != null && player.Origin.X.Floor() - Origin.X.Floor() is >= -96 and < 96)
        {
            countdown = 32;
            ReleaseMissile();
        }
    }

    private void ReleaseMissile()
    {
        shots++;
        phase = Phase.Reload;
        reloadDelay = 2;
        Fire(Origin);
    }

    protected override void Fire(Vector target)
    {
        // Both approach routines request the effect and cue even if $07:ABEC fails.
        var pivot = Origin.RoundToFloor() + (0, 10);
        if (X3ProjectileSlots.TryCreate(pivot, out HelitMissile shot))
        {
            shot.DropBeforeTurn = HorizontalApproach;
            shot.HeightVariant = (byte)(HorizontalApproach && shots == 2 ? 1 : 0);
            shot.Facing = Direction;
            shot.Spawn();
        }
        X3MovementTrail.Emit(this, 0, 10, stationary: true);
        PlayNativeSound(0x13, "Helit missile shot");
    }

    // Event 0D record at $06:E2CA, receiver 03.
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver03(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (damage <= 0) return;
        if (Health > 0)
        {
            if (IsDrill(attacker)) drillTicks = 17;
            return;
        }
        Retiring = pendingExplosion = true;
        CheckTouchingEntities = false;
        HitResponse = HitResponse.IGNORE;
    }

    internal static bool IsDrill(Sprite attacker) => attacker is INativeWeaponAttack
        { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true, NativeWeaponIndex: 0x0E or 0x17 };

    // $04:CF91 stores 16. Both dispatch tables call $02:DDF6 in mode 0A.
    // Count the zero tick too, except when $02:DE0A selects the Tornado
    // Fang path ($10), which resumes on zero instead of underflow.
    internal static bool AdvanceDrillStun(Enemy actor, ref int ticks, out bool visible)
    {
        if (--ticks == 1 && Engine.SelectedSpecialWeapon?.Id == BaseEngine.TornadoFangWeaponId)
            ticks = 0;
        return X3EnemyVisibility.BeginRetirement(actor, Engine.Camera, 64, out visible);
    }

    protected override bool OnBreak() => !pendingExplosion && base.OnBreak();

    protected override void OnExplode()
    {
        if (exploded) return;
        HelitFragment.Emit(this);
        base.OnExplode();
    }

    protected override void DropItems()
    {
        if (!exploded) base.DropItems();
    }

    private void Reload()
    {
        if (reloadDelay > 0)
        {
            if (--reloadDelay == 0)
                SetOriginalAnimation(0);
            return;
        }
        if ((OriginalAnimation.Flags & 0x80) == 0)
            return;
        SetOriginalAnimation(6);
        if (shots < 2)
        {
            phase = Phase.Approach;
            return;
        }
        phase = Phase.Escape;
        CheckCollisionWithWorld = false;
        countdown = 40;
        vx = vy = 0;
        if (HorizontalApproach)
        {
            FaceTarget();
            accelerationX = 48;
        }
        else
            accelerationY = 16;
    }

    private void Escape()
    {
        if (countdown > 0)
        {
            countdown--;
            return;
        }

        int sign = HorizontalApproach ? Direction.GetHorizontalSignal() : 0;
        vx += (short)(sign * (braking ? -accelerationX : accelerationX));
        vy += accelerationY;
        // $02:D736/$02:D753 integrate before $07:AB65 caps stored speeds.
        MoveOriginal(vx, vy);
        if (HorizontalApproach && !braking && --accelerationX == 0)
        {
            accelerationX = 8;
            braking = true;
        }
        accelerationY++;
        vy = (short)System.Math.Min((int)vy, 0x200);
        vx = (short)(sign * System.Math.Clamp(sign * vx, 0, 0x200));
    }
}

/// <summary>X3 USA $04:EEF5..F02D. The missile falls before turning in the high-bit
/// variant. Normal missiles select lateral motion without moving on the turn tick.</summary>
internal sealed class HelitMissile : OriginalAnimatedEnemy, INativeProjectileContact, IX3WeaponTarget
{
    // $04:EF21
    public override bool IgnoresTriadThunderField => true;

    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 8;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    protected override bool AutomaticallyRetireOffscreen => CameraEventSlotAddress == 0;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    private bool pendingExplosion, retiring, submitted;
    private int drillTicks;
    bool IX3WeaponTarget.Submitted => submitted;
    bool IX3WeaponTarget.ActiveForTargeting => submitted && !retiring && !pendingExplosion && drillTicks == 0;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage) =>
        drillTicks == 0 && base.OnTakeDamage(attacker, ref damage);

    public HelitMissile()
    {
    }
    public override EnemyDefinition Definition => Helit.Data;
    public Direction Facing
    {
        get; set;
    }
    public bool DropBeforeTurn { get; set; }
    // The original copies parent byte $35 separately from its event subtype.
    public byte HeightVariant
    {
        get; set;
    }
    private bool lateral;
    private byte lifetime;
    private short vx;
    [Precache]
    internal static void Precache()
    {
    }
    protected override void InitializeOriginalControl()
    {
        pendingExplosion = retiring = submitted = false;
        drillTicks = 0;
        Health = 6;
        ContactDamage = 3;
        Direction = Facing;
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = false;
        lateral = false;
        lifetime = 120;
        vx = 0;
        Velocity = (0, 1);
        SetOriginalAnimation(2);
    }
    protected override void ThinkOriginalControl()
    {
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        if (pendingExplosion)
        {
            // $04:F004 keeps the record occupied until the next dispatch.
            submitted = Visible = false;
            OnExplode();
            pendingExplosion = false;
            retiring = true;
            return;
        }

        if (drillTicks > 0)
        {
            if (Helit.AdvanceDrillStun(this, ref drillTicks, out submitted)) RetireSilently();
            return;
        }
        if (lateral)
        {
            if (--lifetime == 0)
                Impact();
            else
            {
                MoveOriginal(vx, 0);
                CheckTerrainContact();
            }
        }
        else
        {
            if (DropBeforeTurn)
            {
                MoveOriginal(0, -0x100);
                CheckTerrainContact();
            }
            // $04:EF9E compares unsigned integer Y after this tick's descent.
            if (!DropBeforeTurn || Engine.Player is { } player &&
                (ushort)(Origin.Y.Floor() + (HeightVariant == 0 ? 0 : 24)) >= (ushort)player.Origin.Y.Floor())
            {
                vx = (short)(Direction.GetHorizontalSignal() * (HeightVariant == 0 ? 0x260 : 0x240));
                lateral = true;
                Velocity = (FixedSingle.FromSubpixels(vx), 0);
            }
        }
        if (MarkedToRemove) return;
        AdvanceOriginalAnimation();
        // $04:EF6B rejects the outer margin before either contact.
        // $04:EF83 tests the narrower window only if contact did not
        // already branch to the impact routine at $04:EF93.
        bool native = CameraEventSlotAddress != 0;
        if (native && !X3ProjectileSlots.InDrawWindow(Origin, 64))
        {
            RetireSilently();
            return;
        }
        if (submitted && !pendingExplosion)
        {
            if (OwnsWeaponCollisionPass) CheckFirstX3Weapon();
            if (pendingExplosion || MarkedToRemove) return;
            X3EnemyContact.CheckPlayer(this, Hitbox);
            if (pendingExplosion || MarkedToRemove) return;
        }
        submitted = X3ProjectileSlots.InDrawWindow(Origin);
        if (native && !submitted) RetireSilently();
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (Health > 0 && damage > 0 && Helit.IsDrill(attacker)) drillTicks = 17;
    }

    private void RetireSilently()
    {
        submitted = pendingExplosion = false;
        HitResponse = HitResponse.IGNORE;
        X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
    }

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (damage > 0 && (victim is Player || victim == Engine.Player?.MountedVehicle)) Impact();
    }

    private void CheckTerrainContact()
    {
        if (Landed || BlockedUp || BlockedLeft || BlockedRight)
            Impact();
    }

    private void Impact()
    {
        if (CameraEventSlotAddress == 0)
        {
            Kill();
            return;
        }
        pendingExplosion = true;
        CheckTouchingEntities = false;
        HitResponse = HitResponse.IGNORE;
    }

    protected override bool OnBreak()
    {
        if (CameraEventSlotAddress == 0) return base.OnBreak();
        Impact();
        return false;
    }

    protected override void DropItems() { }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver03(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);

    protected override Box GetHitbox()
    {
        return new(-6, -6, 12, 12); // $06:D1EF: center (0,0), half-extents (6,6).
    }

    protected override Box GetCollisionBox()
    {
        return GetHitbox();
    }
}
