using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Crag Man waits above the floor, drops when approached and rebounds before
/// enabling its aimed rock attack. Later body and child controllers remain separate.</summary>
public sealed class CragMan : ContentEnemy
{
    private enum Arrival { Waiting, Triggered, Falling, Rebound, Ready }

    private static readonly FixedSingle FallingGravity = FixedSingle.FromSubpixels(0x40);

    public static EnemyDefinition Data { get; } = new(typeof(CragMan), new(EnemyMotion.Stationary, EnemyAttack.Aimed, EnemyDefense.ClosedUntilNear, Health: 8, Damage: 2, Speed: 0, Range: 176, Period: 104, Active: 32, JumpSpeed: 4, ShotSpeed: 4), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override int ControllerAge => controllerAge;

    private Arrival arrival;
    private int controllerAge;

    [Precache] internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<CragManRock>();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        controllerAge = 0;
        arrival = Arrival.Waiting;
        CheckCollisionWithSolidSprites = false;
    }

    public override FixedSingle GetGravity() =>
        arrival is Arrival.Falling or Arrival.Rebound ? FallingGravity : 0;

    protected override void UpdateController()
    {
        controllerAge++;
        if (arrival == Arrival.Ready)
        {
            base.UpdateController();
            return;
        }

        // $83:D8E6 compares the horizontal distance only, with a strict $50 cutoff.
        if (arrival == Arrival.Triggered)
        {
            arrival = Arrival.Falling;
            CurrentAnimationName = "Move";
        }
        else if (arrival == Arrival.Waiting &&
            Engine.Player is { Alive: true, Dying: false } player && (Origin.X - player.Origin.X).Abs < 80)
        {
            arrival = Arrival.Triggered;
        }
    }

    protected override void DoPhysics()
    {
        var incomingSpeed = FixedSingle.Min(Velocity.Y + FallingGravity, TerminalDownwardSpeed);
        base.DoPhysics();
        if (!Landed || MarkedToRemove) return;

        if (arrival == Arrival.Falling)
        {
            arrival = Arrival.Rebound;
            Velocity = (0, -incomingSpeed / 4);
            PlayNativeSound(0x20, "Crag Man first landing"); // $83:D928, before the rebound.
        }
        else if (arrival == Arrival.Rebound)
        {
            arrival = Arrival.Ready;
            Velocity = Vector.NULL_VECTOR;
            CurrentAnimationName = "Idle";
        }
    }

    protected override void Fire(Vector target)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8) return;
        CragManRock rock = Engine.Entities.Create<CragManRock>();
        rock.Origin = Origin + (Direction.GetHorizontalSignal() * 22, -8);
        rock.Subtype = 0x17; rock.AimTarget = target; rock.Facing = Direction; rock.Spawn();
    }
}

/// <summary>X1 projectile 17, nonzero subtype ($83:A749..A7AA, A803..A85B).
/// Subtype 0's parent-linked falling/capture form and breakup debris are separate,
/// currently unported roles. Native collision/culling services remain engine adapters.</summary>
internal sealed class CragManRock : OriginalAnimatedEnemy
{
    public CragManRock() { }
    public override EnemyDefinition Definition => CragMan.Data;
    public Vector AimTarget { get; set; }
    public Direction Facing { get; set; }
    public byte AimCode { get; private set; }
    private short vx, vy;
    [Precache] internal static void Precache() { }
    protected override void InitializeOriginalControl()
    {
        Health = ContactDamage = 2; HitResponse = HitResponse.ACCEPT; Direction = Facing;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        var data = Definition.Art.OriginalAnimation;
        int code = NativeAim32.Select(unchecked((ushort)Origin.X.Floor()), unchecked((ushort)Origin.Y.Floor()),
            unchecked((ushort)AimTarget.X.Floor()), unchecked((ushort)AimTarget.Y.Floor()),
            index => (byte)data.Read(0x86BB5A + index, true));
        // $83:A76E..A792: constrain the shot to the owner's forward +/-45-degree arc.
        code = Direction == Direction.RIGHT ? System.Math.Clamp(code, 4, 12) : System.Math.Clamp(code, 20, 28);
        AimCode = (byte)code;
        vx = unchecked((short)(data.Read(0x86EE37 + code * 4, false) << 1));
        vy = unchecked((short)(data.Read(0x86EE39 + code * 4, false) << 1));
        Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
        SetOriginalAnimation(12);
    }
    protected override void ThinkOriginalControl() => MoveOriginal(vx, vy);
    protected override Box GetHitbox() => new(-8, -8, 16, 16); // $86:C2D5.
    protected override void OnContactDamage(Player player) { base.OnContactDamage(player); Kill(); }
}
