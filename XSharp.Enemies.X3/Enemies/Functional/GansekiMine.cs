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

public enum GansekiMineDeployment { ThrowLeft, ThrowRight, Drop, CarriedLeft, CarriedRight, CarriedDrop, Inactive }

/// <summary>X3 USA $07:C777..CB65. The carrier owns the held position and signals release.</summary>
public sealed class GansekiMine : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(GansekiMine),
        new(EnemyMotion.Hop, Health: 5, Damage: 2, Speed: 2.5), nativeAnimation: true)
    {
        PlacementParameters = (variant, origin) => new
        {
            Origin = origin,
            Deployment = variant switch
            {
                0 => GansekiMineDeployment.ThrowLeft,
                1 => GansekiMineDeployment.ThrowRight,
                2 => GansekiMineDeployment.Drop,
                0x80 => GansekiMineDeployment.CarriedLeft,
                0x81 => GansekiMineDeployment.CarriedRight,
                0x82 => GansekiMineDeployment.CarriedDrop,
                _ => GansekiMineDeployment.Inactive
            }
        }
    };

    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    public GansekiMineDeployment Deployment { get; set; }

    private enum Phase { Flight, Rolling, Dropping, StartRoll, Held, Rest, Replace }
    private Phase phase;
    private Vector placement;
    private bool released, gravity;
    private int age, remaining, spin, animationAge;
    private short speedX, speedY; // Signed 8.8, positive Y points up.
    private sbyte drag; // $02:D7C2 subtracts both signed acceleration bytes.

    [Precache]
    internal static void Precache() => EnemyDefinition.Precache(Data);

    public void Release() => released = true;

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        placement = Origin;
        age = remaining = animationAge = spin = 0;
        speedX = speedY = 0;
        drag = 0;
        gravity = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        switch (Deployment)
        {
            case GansekiMineDeployment.ThrowLeft:
            case GansekiMineDeployment.ThrowRight:
                Throw(Deployment == GansekiMineDeployment.ThrowRight);
                break;
            case GansekiMineDeployment.Drop:
                phase = Phase.Dropping;
                speedY = -0x400;
                CheckCollisionWithWorld = true;
                break;
            case GansekiMineDeployment.Inactive:
                phase = Phase.Rest;
                break;
            default:
                phase = Phase.Held;
                break;
        }
        UpdateVelocity();
        ShowPose();
    }

    // The dispatch owns both the acceleration and the timing of the collision sweep.
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) => Velocity;
    protected override bool ClearHorizontalVelocityOnBlockedMotion => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => new(-17, -17, 34, 34);
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void UpdateController()
    {
        age++;
        if (phase == Phase.Replace)
        {
            if (--remaining == 0)
                Replace();
            return;
        }

        if (phase == Phase.Held)
        {
            if (released)
            {
                released = false;
                if (Deployment == GansekiMineDeployment.CarriedDrop)
                {
                    CheckCollisionWithWorld = true;
                    phase = Phase.Dropping;
                    gravity = true;
                }
                else
                {
                    bool right = Deployment == GansekiMineDeployment.CarriedRight;
                    if (right) Direction = Direction.RIGHT; // $07:CA3A sets horizontal flip on release.
                    Throw(right);
                }
            }
        }
        else if (KillOnOffscreen && OutsideLiveArea())
        {
            if (Deployment == GansekiMineDeployment.Drop)
                BeginReplacement();
            else
                RetireForProximity();
            return;
        }
        else if (phase == Phase.StartRoll)
            StartRoll(right: false);
        else if (phase != Phase.Rest)
        {
            speedX = (short) (speedX - drag);
            if (gravity) speedY -= 0x40;
            UpdateVelocity();
            base.DoPhysics();
            if (phase == Phase.Dropping)
                CheckDrop();
            else if ((speedX < 0 && BlockedLeft) || (speedX > 0 && BlockedRight))
                ReverseAtWall();
            else if (phase == Phase.Flight)
                CheckFlight();
            else
                CheckRolling();
        }
        UpdateVelocity();
        animationAge++;
        ShowPose();
    }

    private bool OutsideLiveArea()
    {
        int x = Origin.X.Floor() - Engine.Camera.Left.Floor();
        int y = Origin.Y.Floor() - Engine.Camera.Top.Floor();
        return x is < -64 or >= 320 || y is < -64 or >= 288;
    }

    private void Throw(bool right)
    {
        phase = Phase.Flight;
        CheckCollisionWithWorld = true;
        speedX = (short) (right ? 0x280 : -0x280);
        speedY = 0x80;
        gravity = true;
        SetSpin(right);
    }

    private void CheckFlight()
    {
        if (!Landed)
        {
            if (speedY < -0x400) speedY = -0x400;
            if (speedX > 0x280) speedX = 0x280;
            return;
        }

        // $07:C8FD complements the incoming speed before the arithmetic shift.
        if (speedY <= -0x80)
            speedY = (short) (~speedY >> 1);
        else
        {
            gravity = false;
            speedY = 0;
            phase = Phase.Rolling;
        }
    }

    private void ReverseAtWall()
    {
        // $07:C93B uses EOR, without the increment of a two's-complement negate.
        if (drag != 0) drag = (sbyte) ~drag;
        speedX = (short) ~speedX;
        SetSpin(spin == 1);
    }

    private void CheckRolling()
    {
        if (!Landed)
        {
            gravity = true;
            drag = 0;
            speedY = -0x80;
            phase = Phase.Flight;
        }
        else if (speedX >= 0x280 || speedX < -0x280)
        {
            speedX = (short) (speedX < 0 ? -0x280 : 0x280);
            drag = 0;
        }
    }

    private void CheckDrop()
    {
        if (!Landed) return;
        if (!gravity)
        {
            // Only the placed drop starts with a fixed fall and gets this rebound.
            speedY = (short) ((ushort) ~speedY >> 1);
            gravity = true;
            return;
        }
        gravity = false;
        speedY = 0;
        if (SlopeAt(-11) is 1 or 2)
            StartRoll(right: false);
        else if (SlopeAt(17) is 3 or 4)
            StartRoll(right: true);
        else
            phase = Deployment == GansekiMineDeployment.Drop ? Phase.StartRoll : Phase.Rest;
    }

    private byte SlopeAt(int x)
    {
        var point = Origin + (x, 18) + Consts.WORLD_OFFSET;
        return (byte) (Engine.World.ForegroundLayout.GetMapFrom(point)?.CollisionData ?? 0);
    }

    private void StartRoll(bool right)
    {
        speedX = 0;
        drag = (sbyte) (right ? -0x40 : 0x40);
        phase = Phase.Rolling;
        SetSpin(right);
    }

    private void SetSpin(bool right)
    {
        spin = right ? 2 : 1;
        animationAge = 0;
    }

    private void ShowPose()
    {
        // $3F:9C43 selectors 0/1/2. The two directions have different periods.
        int image = spin switch
        {
            1 => (animationAge / 4) & 3,
            2 => -(animationAge / 6) & 3,
            _ => 0
        };
        SetCurrentAnimationByName("Original", image);
        Animating = false;
    }

    private void UpdateVelocity() =>
        Velocity = (FixedSingle.FromSubpixels(speedX), FixedSingle.FromSubpixels(-speedY));

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        // $06:E9D1 receiver 0C. Both special handler 80 and zero leave HP unchanged.
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: < 38 } attack)
            return attack.NativeWeaponIndex is 25 or 26 or 34 or 35 or 36 ? 16 : 0;
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override bool OnBreak()
    {
        if (phase == Phase.Replace) return false;
        if (Deployment != GansekiMineDeployment.Drop) return base.OnBreak();
        BeginReplacement();
        OnExplode();
        return false;
    }

    private void BeginReplacement()
    {
        phase = Phase.Replace;
        remaining = 120;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        Visible = CheckCollisionWithWorld = false;
        Velocity = Vector.NULL_VECTOR;
    }

    private void Replace()
    {
        if (Engine.Entities.Count < Consts.MAX_ENTITIES)
        {
            GansekiMine next = Engine.Entities.Create<GansekiMine>(new { Origin = placement, Deployment });
            // Transfer the placement so that the old slot cannot also proximity-respawn.
            if (SpawnOnNear)
            {
                next.Place(Respawnable, SpawnOnlyOnDirection);
                Unplace();
            }
            if (!next.Spawning) next.Spawn();
        }
        Kill();
    }
}
