using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Crag Man drops when approached, then catches a falling rock before throwing it.</summary>
public sealed class CragMan : ContentEnemy
{
    private enum Arrival
    {
        Waiting, Triggered, Falling, Rebound, Ready, WaitingForRock, Throwing, Settling, Rising
    }

    private const int ReloadUpdates = 30;
    private const byte Acceleration = 0x40;
    private static readonly FixedSingle FallingGravity = FixedSingle.FromSubpixels(Acceleration);
    // $86:D024 and $86:D02E agree on both boxes. The combat half-width
    // is 15. Terrain uses center and +/-14, with its bottom probe at +16.
    private static readonly X1TerrainCollider Terrain = new(0, 0, 14, 16, 0);
    protected override Box GetHitbox() => new(-15, -16, 30, 32);
    protected override Box GetCollisionBox() => new(-14, -16, 28, 32);
    private bool OnSupport => arrival is Arrival.Settling or Arrival.Rising or Arrival.Ready or Arrival.WaitingForRock or Arrival.Throwing;
    public override bool Landed => !lostSupport && OnSupport;

    internal (ushort Cursor, byte Ticks) ScriptClock => (attackAnimation.ScriptAddress, attackAnimation.Remaining);
    internal int ReloadRemaining => reloadUpdates;

    public static EnemyDefinition Data { get; } = new(typeof(CragMan), new(EnemyMotion.Stationary, EnemyAttack.Aimed, EnemyDefense.ClosedUntilNear, Health: 8, Damage: 2, Speed: 0, Range: 176, Period: 104, Active: 32, JumpSpeed: 4, ShotSpeed: 4), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override byte? X1WeaponResponseRow => AcceptShots ? (byte)3 : (byte)0;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } attack
            ? X1EnemyDamageData.Standard[attack.NativeWeaponIndex]
            : base.GetWeaponDamage(attacker, damage);
    public override int ControllerAge => controllerAge;

    private Arrival arrival;
    private int controllerAge;
    private int reloadUpdates;
    private EntityReference<CragManRock> fallingRock;
    private NativeSpriteAnimation attackAnimation = new();
    private bool released;
    private bool lostSupport;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<CragManRock>();
        Engine.CallPrecacheAction<CragManRockFragment>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        controllerAge = 0;
        arrival = Arrival.Waiting;
        reloadUpdates = 0;
        fallingRock = null;
        released = false;
        lostSupport = false;
        attackAnimation = new();
        // $83:D8D6 keeps selector zero at $A94E until first contact.
        SetAttackAnimation(0);
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }

    public override FixedSingle GetGravity()
    {
        return lostSupport || arrival is Arrival.Falling or Arrival.Rebound ? FallingGravity : 0;
    }

    protected override void UpdateController()
    {
        controllerAge++;
        // $83:D9AF, DA0D and DA2E call $84:AC9B on every update, including
        // the catch and throw wind-up. Equal integer X positions face right.
        if (arrival is Arrival.Ready or Arrival.WaitingForRock or Arrival.Throwing &&
            Engine.Player is { Alive: true, Dying: false } target)
            Direction = target.Origin.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;

        // $83:D94F advances selector six throughout the rebound. The
        // second contact latches support but neither restarts the sequence
        // nor arms the reload. Selector five must finish as well.
        if (arrival is Arrival.Rebound or Arrival.Settling or Arrival.Rising)
        {
            AdvanceAttackAnimation();
            if ((attackAnimation.Flags & 0x80) != 0)
            {
                if (arrival == Arrival.Settling)
                {
                    arrival = Arrival.Rising;
                    SetAttackAnimation(5);
                }
                else if (arrival == Arrival.Rising)
                    BeginReload();
            }
            return;
        }
        if (arrival == Arrival.Ready)
        {
            if (Engine.Player is { Alive: true, Dying: false })
            {
                if (--reloadUpdates <= 0)
                {
                    reloadUpdates = ReloadUpdates;
                    // $83:D9B3..DA08: advance RNG before testing the pool, even on rejection.
                    if ((Engine.RNG.NextValue() & 15) >= 10)
                        RequestFallingRock();
                }
            }
            return;
        }
        if (arrival == Arrival.WaitingForRock)
        {
            if (fallingRock?.Target is not ({ Alive: true, MarkedToRemove: false } or { Spawning: true, MarkedToRemove: false }))
                BeginReload();
            return;
        }
        if (arrival == Arrival.Throwing)
        {
            UpdateThrowAnimation();
            return;
        }

        // $83:D8E6 compares the horizontal distance only, with a strict $50 cutoff.
        if (arrival == Arrival.Triggered)
        {
            arrival = Arrival.Falling;
        }
        else if (arrival == Arrival.Waiting &&
            Engine.Player is { Alive: true, Dying: false } player && System.Math.Abs((int) Origin.X.Floor() - (int) player.Origin.X.Floor()) < 80)
        {
            arrival = Arrival.Triggered;
        }
    }

    private static byte ReadTerrain(X1TerrainSample point) =>
        (byte) (Engine.World.ForegroundLayout.GetMapFrom(new Vector(point.X, point.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);

    protected override void DoPhysics()
    {
        if (MarkedToRemove || arrival is Arrival.Waiting or Arrival.Triggered)
            return;

        // $83:D907 sets airborne before the first accelerated step. A host
        // box derived from the visible frame can still be inside the ceiling.
        // Only $84:91BE's floor bit after integration counts as a landing.
        bool airborne = lostSupport || arrival == Arrival.Falling;
        bool moving = airborne || arrival == Arrival.Rebound;
        short upward = moving ? unchecked((short) (-(Velocity.Y.RawValue >> 8) - Acceleration)) : (short) 0;
        Velocity = (0, FixedSingle.FromSubpixels(-upward));
        var result = X1EnemyTerrain.Resolve(Origin + Velocity, (ushort) Origin.X.Floor(), (ushort) Origin.Y.Floor(),
            upward, Acceleration, airborne ? (byte) 0xFF : (byte) 0, false, Terrain, ReadTerrain);
        Origin = result.Origin;
        bool floor = (result.Contact & 4) != 0;
        if (OnSupport)
        {
            // $83:DB67..DB9B probes support independently of the rock cycle.
            // Its first miss clears velocity. Gravity starts on the next update.
            bool unsupported = !floor;
            if (lostSupport != unsupported)
            {
                lostSupport = unsupported;
                Velocity = Vector.NULL_VECTOR;
            }
            return;
        }
        if (!floor)
            return;

        if (arrival == Arrival.Falling)
        {
            arrival = Arrival.Rebound;
            SetAttackAnimation(6);
            Velocity = (0, FixedSingle.FromSubpixels(upward / 4));
            PlayNativeSound(0x20, "Crag Man first landing"); // $83:D928, before the rebound.
        }
        else if (arrival == Arrival.Rebound)
        {
            Velocity = Vector.NULL_VECTOR;
            if ((attackAnimation.Flags & 0x80) == 0)
                arrival = Arrival.Settling;
            else
            {
                arrival = Arrival.Rising;
                SetAttackAnimation(5);
            }
        }
    }

    private void BeginReload()
    {
        arrival = Arrival.Ready;
        reloadUpdates = ReloadUpdates;
        fallingRock = null;
        // $83:D998..D9AC installs receiver row three as soon as
        // selector five finishes and retains it across all rock cycles.
        HitResponse = HitResponse.ACCEPT;
        SetAttackAnimation(16);
    }

    private void RequestFallingRock()
    {
        if (!LaunchRock((Origin.X.Floor(), Engine.Camera.Top.Floor() + 8), false, Vector.NULL_VECTOR))
            return;
        arrival = Arrival.WaitingForRock;
        SetAttackAnimation(7);
    }

    internal bool TryCatchRock(CragManRock rock)
    {
        if (arrival != Arrival.WaitingForRock || fallingRock?.Target != rock || !Hitbox.IsOverlaping(rock.Hitbox))
            return false;

        fallingRock = null;
        arrival = Arrival.Throwing;
        // $83:A7DA sets the catch signal only. $83:DA1E advances
        // the held selector seven once when the parent next runs.
        released = false;
        return true;
    }

    private void SetAttackAnimation(int selector)
    {
        var data = Definition.Art.OriginalAnimation;
        attackAnimation.Set(data.Table, selector, data.Read);
        SetCurrentAnimationByName("Original", attackAnimation.Frame);
        Animating = false;
    }

    private void AdvanceAttackAnimation()
    {
        var data = Definition.Art.OriginalAnimation;
        attackAnimation.Advance(data.Table & 0xFF0000, data.Read);
        SetCurrentAnimationByName("Original", attackAnimation.Frame);
    }

    private void UpdateThrowAnimation()
    {
        AdvanceAttackAnimation();
        if (!released && attackAnimation.ConsumeEventFlags(0x0F) != 0)
        {
            released = true;
            if (Engine.Player is { Alive: true, Dying: false } player)
                Fire(player.Origin);
        }
        if ((attackAnimation.Flags & 0x80) != 0)
            BeginReload();
    }

    protected override void Fire(Vector target)
    {
        LaunchRock((Origin.X.Floor() + Direction.GetHorizontalSignal() * 22, Origin.Y.Floor() - 8), true, target);
    }

    private bool LaunchRock(Vector origin, bool aimed, Vector target)
    {
        // Both $83:D9C1 and $83:DA45 use $82:8358. Only the integer
        // words are overwritten. A failed throw stays latched, while a
        // failed request returns to the ordinary reload countdown.
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return false;
        var bank = Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8) : null;
        if (bank != null && !bank.Pool.HasFree || !Engine.Entities.TryCreate<CragManRock>(out var reference))
            return false;
        var rock = reference.Target;
        rock.Origin = origin;
        rock.Subtype = aimed ? (byte)0x17 : (byte)0;
        rock.AimTarget = target;
        rock.Facing = Direction;
        rock.Receiver = aimed ? null : Engine.Entities.GetReferenceTo(this);
        rock.Spawn();
        if (bank != null)
        {
            if (!bank.TryReserveUntilDeath(rock, out var slot))
            {
                rock.Kill();
                return false;
            }
            rock.Origin = slot.ApplyFractions(origin);
        }
        if (!aimed)
            fallingRock = reference;
        return true;
    }
}

/// <summary>X1 projectile 17. Subtype 0 falls toward its receiver, while the thrown
/// variant keeps its clamped aim. Both share the existing rock frame.</summary>
internal sealed class CragManRock : OriginalAnimatedEnemy
{
    public CragManRock()
    {
    }
    // The $1428 projectile bank runs before the $0E68 enemy bank.
    // A catch can reach the parent in this same pass.
    public override int ControllerPriority => -2;
    public override EnemyDefinition Definition => CragMan.Data;
    public Vector AimTarget
    {
        get; set;
    }
    public Direction Facing
    {
        get; set;
    }
    public EntityReference<CragMan> Receiver
    {
        get; set;
    }
    public byte AimCode
    {
        get; private set;
    }
    private short vx, vy;
    [Precache]
    internal static void Precache()
    {
    }
    protected override void InitializeOriginalControl()
    {
        Health = ContactDamage = 2;
        HitResponse = HitResponse.ACCEPT;
        Direction = Facing;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        vx = vy = 0;
        SetOriginalAnimation(12);
        if (Subtype == 0)
            return;

        var data = Definition.Art.OriginalAnimation;
        int code = NativeAim32.Select(unchecked((ushort) Origin.X.Floor()), unchecked((ushort) Origin.Y.Floor()),
            unchecked((ushort) AimTarget.X.Floor()), unchecked((ushort) AimTarget.Y.Floor()),
            index => (byte) data.Read(0x86BB5A + index, true));
        // $83:A76E..A792: constrain the shot to the owner's forward +/-45-degree arc.
        code = Direction == Direction.RIGHT ? System.Math.Clamp(code, 4, 12) : System.Math.Clamp(code, 20, 28);
        AimCode = (byte) code;
        vx = unchecked((short) (data.Read(0x86EE37 + code * 4, false) << 1));
        vy = unchecked((short) (data.Read(0x86EE39 + code * 4, false) << 1));
        Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
    }
    protected override void ThinkOriginalControl()
    {
        if (Subtype == 0)
            vy -= 0x40;
        MoveOriginal(vx, vy);
        if (Subtype == 0 && Receiver?.Target is { Alive: true, MarkedToRemove: false } receiver && receiver.TryCatchRock(this))
            Kill();
    }
    protected override Box GetHitbox()
    {
        return new(-8, -8, 16, 16); // $86:C2D5.
    }

    protected override void OnContactDamage(Player player)
    {
        base.OnContactDamage(player);
        if (Subtype != 0)
            BreakIntoFragments();
        else
            Kill();
    }

    protected override bool OnBreak()
    {
        if (Subtype == 0)
            return base.OnBreak();
        BreakIntoFragments();
        return false;
    }

    private void BreakIntoFragments()
    {
        if (MarkedToRemove)
            return;
        Kill();

        // $83:A81C..A8BC draws both velocities before each allocation.
        for (int i = 0; i < 4; i++)
        {
            int horizontal = 0x100 + (Engine.RNG.NextValue() & 0x3FF);
            int vertical = (Engine.RNG.NextValue() & 0x1FF) + (i < 2 ? 0x300 : 0);
            if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
                continue;
            var fragment = Engine.Entities.Create<CragManRockFragment>().Target;
            fragment.Origin = (Origin.X.Floor(), Origin.Y.Floor());
            fragment.Frame = 0x18 + (i + 1) / 2;
            fragment.Facing = (i & 1) == 0 ? Direction.LEFT : Direction.RIGHT;
            fragment.InitialVelocity = (FixedSingle.FromSubpixels(horizontal * fragment.Facing.GetHorizontalSignal()),
                FixedSingle.FromSubpixels(-vertical));
            fragment.Spawn();
        }
    }
}

internal sealed class CragManRockFragment : SpriteEffect
{
    public CragManRockFragment()
    {
    }
    public int Frame
    {
        get; set;
    }
    public Direction Facing
    {
        get; set;
    }
    public Vector InitialVelocity
    {
        get; set;
    }

    [Precache]
    internal static void Precache()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = CragMan.Data.Key;
        DefaultDirection = Direction.LEFT;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = true;
        Direction = Facing;
        Velocity = InitialVelocity;
        SetCurrentAnimationByName("Original", Frame);
        Animating = false;
    }

    public override FixedSingle GetGravity()
    {
        return FixedSingle.FromSubpixels(0x40);
    }
}
