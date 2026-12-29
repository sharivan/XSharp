using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 hostile projectile $15 at $08:C761. The body owns the recall order.</summary>
public sealed class HammaHammaMace : ContentEnemy, INativeProjectileContact
{
    public override EnemyDefinition Definition => HammaHamma.Data;
    protected override byte? OriginalObjectQueue => 4;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x15;
    public bool ExcludeFromShieldScan => true;
    public EntityReference<HammaHamma> Owner { get; set; }
    public Direction Facing { get; set; }
    public bool RearArm { get; set; }
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    public bool Extended => phase == Flight.Hold;
    internal bool Returning => phase == Flight.Return;
    internal bool Falling => phase == Flight.Fall;
    internal bool Retiring => retiring;
    internal bool OwnerDefeated { get; set; }

    private enum Flight { Aim, Extend, Hold, Return, Fall }
    private Flight phase;
    private Vector anchor;
    private int age, steps;
    private bool recalled, retiring;

    [Precache]
    internal static void Precache()
    {
        // The body prepares the shared sheet and palette.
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
        KillOnOffscreen = false;
        Direction = Facing;
        ContactDamage = Health = 2;
        Invincible = true;
        phase = Flight.Aim;
        age = steps = 0;
        recalled = retiring = OwnerDefeated = false;
        if (CameraEventSlotAddress != 0) Visible = CheckTouchingEntities = false;
        anchor = Origin;
        Velocity = Vector.NULL_VECTOR;
        SetCurrentAnimationByName("Original", RearArm ? 23 : 22);
        Animating = false;
    }

    protected override Box GetHitbox() => new(-15, -15, 30, 30); // $06:D3B1
    protected override Box GetCollisionBox() => GetHitbox();
    protected override void DoPhysics()
    {
        // $08:C860 and $08:C86F integrate explicitly. Hold keeps the stored vector.
    }

    internal void Recall() => recalled = true;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver0D(attacker, damage, out _) ? 0 : base.GetWeaponDamage(attacker, damage);

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!X3EnemyDamage.TryReceiver0D(attacker, damage, out bool reflect))
            return base.OnTakeDamage(attacker, ref damage);
        if (!Falling && !retiring && attacker is Weapon weapon)
        {
            if (reflect)
            {
                weapon.ReflectionSoundGame = OriginalGame.X3;
                weapon.Reflect();
            }
            else NotifyBlockedWeapon(weapon);
        }
        damage = 0;
        return false;
    }

    protected override void UpdateController()
    {
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        age++;
        if (!Falling)
        {
            var body = Owner?.Target;
            if (OwnerDefeated || body is { MarkedToRemove: true, Health: var hp } && hp <= 0)
            {
                phase = Flight.Fall;
                ContactDamage = 0;
                CheckTouchingEntities = false;
            }
            else if (body is not { Alive: true, MarkedToRemove: false })
            {
                X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
                return;
            }
        }

        // $08:C7F4 submits before integration. A tethered mace can return
        // from outside the draw window. A falling mace retires there.
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        CheckTouchingEntities = Visible && !Falling;
        switch (phase)
        {
            case Flight.Aim:
                Aim();
                phase = HammaHammaLink.EmitChain(this, steps) ? Flight.Extend : Flight.Hold;
                break;
            case Flight.Extend:
                Origin += Velocity;
                if (--steps == 0)
                    phase = Flight.Hold;
                break;
            case Flight.Hold when recalled:
                Velocity = (-Velocity.X / 2, -Velocity.Y / 2);
                phase = Flight.Return;
                break;
            case Flight.Return:
                Origin += Velocity;
                if (System.Math.Abs(Origin.X.Floor() - anchor.X.Floor()) < 3 &&
                    System.Math.Abs(Origin.Y.Floor() - anchor.Y.Floor()) < 3)
                {
                    if (CameraEventSlotAddress == 0) Kill();
                    else
                    {
                        // The guard can recall the next arm before $08:C81F
                        // releases this record. Keep this last submission.
                        retiring = true;
                        CheckTouchingEntities = false;
                    }
                }
                break;
            case Flight.Fall:
                if (!Visible)
                {
                    X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
                    return;
                }
                Velocity += (0, FixedSingle.FromSubpixels(0x40));
                Origin += Velocity;
                break;
        }
        // $08:C803. Linked maces receive before the body. The detached
        // action bypasses both contacts even while still visible.
        if (OwnsWeaponCollisionPass && Visible && !Falling && !retiring && !MarkedToRemove)
            CheckFirstX3Weapon();
    }

    // $04:D308 uses the same 32-sector ratio comparisons as NativeAim32.
    // $06:B42C supplies the X3 sector codes. $06:E18E is symmetric by quadrant.
    private static ReadOnlySpan<byte> Octants =>
    [
        0, 1, 2, 3, 4, 0, 0, 0, 8, 7, 6, 5, 4, 0, 0, 0,
        16, 15, 14, 13, 12, 0, 0, 0, 8, 9, 10, 11, 12, 0, 0, 0,
        0, 31, 30, 29, 28, 0, 0, 0, 24, 25, 26, 27, 28, 0, 0, 0,
        16, 17, 18, 19, 20, 0, 0, 0, 24, 23, 22, 21, 20, 0, 0, 0
    ];

    private static int Component(int angle)
    {
        ReadOnlySpan<int> quarter = [0, 124, 228, 307, 361, 409, 457, 496, 512];
        int index = angle & 15;
        int speed = quarter[index <= 8 ? index : 16 - index] * 2;
        return (angle & 16) != 0 ? -speed : speed;
    }

    private void Aim()
    {
        var target = Engine.Player?.Origin ?? anchor;
        int angle = NativeAim32.Select((ushort) anchor.X.Floor(), (ushort) anchor.Y.Floor(),
            (ushort) target.X.Floor(), (ushort) target.Y.Floor(), static i => Octants[i]);
        // $08:C8D7 redirects a target in the opposite half to a short horizontal throw.
        bool facingRight = Facing == Direction.RIGHT;
        steps = 24;
        if ((angle < 16) != facingRight)
        {
            angle = facingRight ? 8 : 24;
            steps = 14;
        }
        Velocity = (FixedSingle.FromSubpixels(Component(angle)), FixedSingle.FromSubpixels(-Component(angle + 8)));
    }
}
