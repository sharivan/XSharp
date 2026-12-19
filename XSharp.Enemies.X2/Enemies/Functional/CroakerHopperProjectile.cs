using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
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

    [Precache]
    internal static void Precache()
    {
    }

    internal void Initialize(Vector origin, Direction facing, int horizontal, int upward)
    {
        Origin = origin;
        DefaultDirection = facing;
        Launch = (FixedSingle.FromSubpixels(facing.GetHorizontalSignal() * horizontal), FixedSingle.FromSubpixels(-upward));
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
        SetCurrentAnimationByName("Original", 19);
        Animating = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Velocity = Launch;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (X2ActorCulling.IsOutsideCamera(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
        {
            Kill();
            return;
        }
        Origin += Launch;
        if (--remaining == 0)
            Kill();
        else
            Visible = remaining >= 16 || (Engine.FrameCounter & 1) == 0;
    }

    protected override Box GetHitbox() => new(-4, -4, 8, 8);
    protected override void DoPhysics()
    {
    }
}
