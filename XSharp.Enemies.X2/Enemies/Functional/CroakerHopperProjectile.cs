using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 projectile 05 ($01:CE56). The owner has already selected the trajectory.</summary>
internal sealed class CroakerHopperProjectile : Enemy, INativeProjectileContact
{
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x05;
    internal Vector Launch { get; private set; }
    private int remaining;
    [XSharp.Serialization.NamedSnapshotOnly] private SnesObjectSlot slot;
    [XSharp.Serialization.NamedSnapshotOnly] private bool initializePending;
    public override int ControllerPriority => slot.Address == 0 ? 0 : -100 + (slot.Address - 0x1318) / 64;

    [Precache]
    internal static void Precache()
    {
    }

    internal void Initialize(Vector origin, Direction facing, int horizontal, int upward, SnesObjectSlot allocated = default)
    {
        // $07:A9A8..A9D0 writes integer coordinates and both velocity
        // words before the first $01:CE56 dispatch, retaining subpixels.
        slot = allocated;
        Origin = slot.Address == 0 ? origin : slot.ApplyFractions(origin);
        DefaultDirection = facing;
        Launch = (FixedSingle.FromSubpixels(facing.GetHorizontalSignal() * horizontal), FixedSingle.FromSubpixels(-upward));
        if (slot.Address != 0)
        {
            Direction = facing;
            Velocity = Launch;
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = CroakerHopper.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 255;
        ContactDamage = 1;
        HitResponse = HitResponse.REFLECT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        remaining = 96;
        initializePending = slot.Address != 0;
        if (initializePending)
            CheckTouchingEntities = Visible = false;
        SetCurrentAnimationByName("Original", 19);
        Animating = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (slot.Address != 0)
            Origin = slot.ApplyFractions(Origin);
        Velocity = Launch;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (initializePending)
        {
            // $01:CE82 increments phase and returns before contact or motion.
            initializePending = false;
            CheckTouchingEntities = true;
            return;
        }
        if (X2ActorCulling.IsOutsideCamera(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
        {
            Kill();
            return;
        }
        Origin += Launch;
        if (--remaining == 0)
            Kill();
        else if (slot.Address == 0)
            Visible = remaining >= 16 || (Engine.FrameCounter & 1) == 0;
        else
            // $01:CE9E uses the logic counter even if the host clock differs.
            Visible = (remaining >= 16 || (ILogicClockSource.GetTick(this) & 1) == 0) &&
                X2ActorCulling.IsInsideDrawWindow(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
                    Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }

    protected override Box GetHitbox() => new(-4, -4, 8, 8);
    protected override void DoPhysics()
    {
    }
}
