using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Projectile 1C, $03:E216. The launch samples position and facing only once.</summary>
internal sealed class TiranosProjectile : Enemy, INativeProjectileContact
{
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x1C;
    public bool DefersPlayerRecoil => true;
    public override bool OwnsPlayerCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X2;
    internal EntityReference<Tiranos> Source { get; private set; } = null!;
    private Direction facing;
    private int age;
    [XSharp.Serialization.NamedSnapshotOnly]
    private ushort slotAddress;
    public override int ControllerPriority => slotAddress == 0 ? 0 : -100 + (slotAddress - 0x1318) / 64;

    [Precache]
    internal static void Precache()
    {
    }

    internal void Initialize(Tiranos source, SnesObjectSlot slot = default)
    {
        Source = Engine.Entities.GetReferenceTo(source);
        // $03:CA30 / CA38 copy only the integer position words.
        slotAddress = slot.Address;
        Origin = slot.ApplyFractions(source.Origin.RoundToFloor() + (0, 2));
        facing = source.Direction;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Tiranos.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Health = ContactDamage = 2;
        // $03:E27B checks X or his vehicle through $08:D752. Unlike the
        // owner, the round never runs the $08:D79A player weapon scan.
        HitResponse = HitResponse.IGNORE;
        Direction = facing;
        Velocity = (3 * facing.GetHorizontalSignal(), 0);
        age = 0;
        SetCurrentAnimationByName("Original", 14);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        Origin += Velocity;
        // $03:E277 moves before $08:D752 checks the previous submission.
        // A rejected hit continues to the camera and lifetime checks.
        if (age != 0 && Visible && CheckTouchingEntities &&
            Engine.Player is { Alive: true, MarkedToRemove: false, Dying: false, NoClip: false,
                CheckTouchingEntities: true, MountedVehicle: null } player && IntersectsInclusiveHitboxes(player))
        {
            Hurt(player, ContactDamage);
            if (MarkedToRemove) return;
        }
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        var camera = Engine.Camera.EventScroll;
        int left = camera.X.Floor(), top = camera.Y.Floor();
        // $39 counts 42 down through zero. On each subsequent negative
        // value $3A decrements from 16, with immediate removal at zero.
        if (++age >= 59 || X2ActorCulling.IsOutsideCamera(x, y, left, top))
        {
            Kill();
            return;
        }
        // $03:E2B5 branches on $09CC, including an imported phase.
        Visible = (age <= 42 || (ILogicClockSource.GetTick(this) & 1) != 0) &&
            X2ActorCulling.IsInsideDrawWindow(x, y, left, top);
    }

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (victim is Player) Kill();
    }

    // $08:D865 uses $06:E122 + 2 and + 3, independent of the 8x8 frame.
    protected override Box GetHitbox() => new(-1, -1, 2, 2);
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics()
    {
    }
}
