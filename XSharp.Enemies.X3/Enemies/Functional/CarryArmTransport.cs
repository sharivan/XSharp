using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>$07:9ED0. The rotor and claw are two independent enemy slots.
/// The projectile pool runs before both slots and observes release on its next pass.</summary>
public sealed class CarryArmTransport : ContentEnemy
{
    private enum Delivery { Approach, Align, Lower, Hold, Lift, Depart, Retire }
    private const int TargetY = 0x546;
    private Delivery phase;
    private int remaining, elapsed;

    internal EntityReference<CarryArm> Owner { get; set; } = null!;
    internal EntityReference<CarryArmTransport>? Head { get; set; }
    internal EntityReference<CarryArmRotor>? Rotor { get; set; }
    internal EntityReference<CarryArmTransport>? Claw { get; set; }
    internal EntityReference<CarryArmPayload>? Cargo { get; set; }
    internal bool SecondBay { get; set; }
    internal bool Open => phase >= Delivery.Lift;
    internal int Pose { get; private set; }
    private int TargetX => SecondBay ? 0x14E8 : 0x14B0;

    public override EnemyDefinition Definition => MetaCapsule.Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => elapsed;
    public override int ControllerPriority => Head is null ? 0 : 1;
    public override byte? OriginalObjectPriority => 3;
    public override byte? OriginalObjectPalette => 5;
    protected override byte? OriginalObjectQueue => 4;
    protected override bool UsesX3CommonResistance => Head is not null;

    [Precache]
    internal static void Precache() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        if (Engine.GetSpriteSheetByName(CarryArm.Carrier) != null)
        {
            SpriteSheetName = CarryArm.Carrier;
            PaletteName = null;
        }
        SpawnFacedToPlayer = MirrorAnimationFromDirection = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        Layer = 1;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        phase = Delivery.Approach;
        elapsed = remaining = 0;
        Health = 18;
        ContactDamage = 2;
        HitResponse = HitResponse.ACCEPT;
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        if (Head is null)
        {
            int sector = NativeAim32.SelectX1((ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(),
                (ushort)TargetX, TargetY);
            Velocity = (Component(sector), -Component(sector + 8));
        }
        ShowPose(Head is null ? 8 : 24);
    }

    // $06:B42C shares the X1 octants. $06:E18E holds a different speed table.
    private static FixedSingle Component(int sector)
    {
        ReadOnlySpan<int> speeds = [0, 124, 228, 307, 361, 409, 457, 496, 512];
        int index = sector & 15;
        int speed = speeds[index > 8 ? 16 - index : index];
        return FixedSingle.FromSubpixels((sector & 16) == 0 ? speed : -speed);
    }

    private void ShowPose(int pose)
    {
        Pose = pose;
        SetCurrentAnimationByName("Original", pose);
        Animating = false;
    }

    protected override void UpdateController()
    {
        if (Owner?.Target is not { Alive: true, MarkedToRemove: false })
        {
            Kill();
            return;
        }
        elapsed++;
        if (Head is not null)
        {
            UpdateClaw();
            return;
        }

        // $07:A03F..A106. Only approach and departure integrate the
        // stored vector. Integer edits leave both slot fractions intact.
        switch (phase)
        {
            case Delivery.Approach:
                Origin += Velocity;
                if (Origin.Y.Floor() >= 0x510) phase = Delivery.Align;
                break;
            case Delivery.Align:
                Origin += (Origin.X.Floor() < TargetX ? 1 : -1, 0);
                if (Origin.X.Floor() == TargetX) phase = Delivery.Lower;
                break;
            case Delivery.Lower:
                Origin += (0, 1);
                if (Origin.Y.Floor() == TargetY)
                {
                    phase = Delivery.Hold;
                    remaining = 60;
                }
                break;
            case Delivery.Hold:
                if (--remaining == 0)
                {
                    phase = Delivery.Lift;
                    remaining = 16;
                }
                break;
            case Delivery.Lift:
                Origin -= (0, 1);
                if (--remaining == 0)
                {
                    phase = Delivery.Depart;
                    Velocity = -Velocity;
                }
                break;
            case Delivery.Depart:
                Origin += Velocity;
                var at = Origin.RoundToFloor() - Engine.Camera.LeftTop.RoundToFloor();
                if (at.Y < -64 || at.X < -64 || at.X >= Engine.Camera.Width + 64)
                {
                    phase = Delivery.Retire;
                    remaining = 2;
                    Visible = false;
                }
                break;
            case Delivery.Retire:
                if (--remaining == 0) Kill();
                return;
        }

        bool contact = phase is Delivery.Approach or Delivery.Hold or Delivery.Depart;
        HitResponse = contact ? HitResponse.ACCEPT : HitResponse.IGNORE;
        CheckTouchingEntities = contact;
        ShowPose((elapsed % 45) switch { < 10 => 8, < 17 => 9, < 24 => 10, < 31 => 11, < 38 => 10, _ => 9 });
    }

    private void UpdateClaw()
    {
        if (Head?.Target is not { Alive: true, MarkedToRemove: false } head)
        {
            Kill();
            return;
        }
        CopyWords(head.Origin, 24);
        if (!head.Open)
        {
            if (Cargo?.Target is { Alive: true, MarkedToRemove: false } payload)
                payload.FollowClaw(Origin);
            return;
        }

        if (!Open)
        {
            phase = Delivery.Lift;
            remaining = 0;
        }
        ShowPose(remaining++ switch { < 3 => 24, < 7 => 22, < 11 => 23, < 15 => 22, _ => 24 });
    }

    private void CopyWords(Vector source, int height)
    {
        Origin += (source.X.Floor() - Origin.X.Floor(), source.Y.Floor() + height - Origin.Y.Floor());
    }

    protected override void OnExplode()
    {
        if (!Open && Cargo?.Target is { Alive: true, MarkedToRemove: false } payload)
            payload.Break();
        base.OnExplode();
    }

    protected override void OnDeath()
    {
        Rotor?.Target?.Kill();
        Claw?.Target?.Kill();
        base.OnDeath();
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        Head is null && X3EnemyDamage.TryReceiver02(attacker, damage, out var result)
            ? result : base.GetWeaponDamage(attacker, damage);

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Head is null ? new(-17, -11, 34, 22) : new(-24, -17, 48, 28);
    protected override Box GetCollisionBox() => GetHitbox();
    protected override void DropItems() { }
}
