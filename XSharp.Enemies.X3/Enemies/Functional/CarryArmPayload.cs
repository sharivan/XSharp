using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Projectile $0C. The transport and its attachment are logical here.
/// The payload has its own visible frame, damage receiver and independent lifetime.</summary>
public sealed class CarryArmPayload : ContentEnemy, INativeProjectileContact
{
    // $04:F7F1
    public override bool IgnoresTriadThunderField => true;

    internal const int Offset = 24 + 42;
    private const int TargetY = 0x546;
    private enum Delivery { Approach, Align, Lower, Hold, Released }
    private Delivery phase;
    private Vector carrier;
    private int remaining;

    public override EnemyDefinition Definition => CarryArm.Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => (int) FrameCounter;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x0C;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    public EntityReference<CarryArm> Owner { get; set; }
    public bool SecondBay { get; set; }
    public bool Released => phase == Delivery.Released;
    private int TargetX => SecondBay ? 0x14E8 : 0x14B0;

    [Precache]
    internal static void Precache() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        phase = Delivery.Approach;
        remaining = 0;
        KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        // $07:9F28 copies receiver 02 and 18 HP. $04:F7DB clears
        // contact damage and selects assembly $2C, selector 2.
        Health = 18;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
        SetCurrentAnimationByName("Original", 2);
        Animating = false;
        carrier = Origin.RoundToFloor() - (0, Offset);
        int sector = NativeAim32.SelectX1((ushort) carrier.X.Floor(), (ushort) carrier.Y.Floor(),
            (ushort) TargetX, TargetY);
        Velocity = (Component(sector), -Component(sector + 8));
    }

    // $06:B42C shares the X1 octants. $06:E18E holds a different speed table.
    private static FixedSingle Component(int sector)
    {
        ReadOnlySpan<int> speeds = [0, 124, 228, 307, 361, 409, 457, 496, 512];
        int index = sector & 15;
        int speed = speeds[index > 8 ? 16 - index : index];
        return FixedSingle.FromSubpixels((sector & 16) == 0 ? speed : -speed);
    }

    protected override void UpdateController()
    {
        if (Owner?.Target is not { Alive: true, MarkedToRemove: false })
        {
            Kill();
            return;
        }

        // $07:A03F..A0C3. Only the first phase integrates the entry vector.
        // The attachment copies integer positions, dropping the carrier fraction.
        switch (phase)
        {
            case Delivery.Approach:
                carrier += Velocity;
                if (carrier.Y.Floor() >= 0x510)
                {
                    phase = Delivery.Align;
                    remaining = 60;
                }
                break;
            case Delivery.Align:
                carrier += (carrier.X.Floor() < TargetX ? 1 : -1, 0);
                if (carrier.X.Floor() == TargetX)
                    phase = Delivery.Lower;
                break;
            case Delivery.Lower:
                carrier += (0, 1);
                if (carrier.Y.Floor() == TargetY)
                    phase = Delivery.Hold;
                break;
            case Delivery.Hold:
                if (--remaining == 0)
                {
                    // $07:A15A signals the projectile. $04:F841 then admits weapon contact.
                    phase = Delivery.Released;
                    HitResponse = HitResponse.ACCEPT;
                    Velocity = Vector.NULL_VECTOR;
                }
                break;
            case Delivery.Released:
                return;
        }
        // $07:A21C copies just the two integer words into the payload slot.
        Origin += (carrier.X.Floor() - Origin.X.Floor(), carrier.Y.Floor() + Offset - Origin.Y.Floor());
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => new(-24, -24, 48, 48);
    protected override Box GetCollisionBox() => GetHitbox();

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        return X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);
    }

    protected override void DropItems() { }
}
