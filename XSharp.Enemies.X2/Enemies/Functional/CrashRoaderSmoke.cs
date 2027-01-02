using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>$2A:DEE5. The stationary $10/$2B exhaust shares sheet $17 with Cannon Driver.</summary>
internal sealed class CrashRoaderSmoke : Sprite, IX2CameraSlotExpiry, IX2ObjectLayout
{
    private static readonly X2ObjectPiece[] Smoke = [new(-4, -4, 8)];
    System.ReadOnlySpan<X2ObjectPiece> IX2ObjectLayout.ObjectPieces => Smoke;

    private const int Lifetime = 8;
    bool IX2CameraSlotExpiry.ExpiresOnNextVisit => age + 1 >= Lifetime;
    private SnesObjectSlot slot;
    private int age;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (slot.Address - 0x1818) / 32;
    protected override byte? OriginalObjectQueue => 0;
    protected override int? ObjectSubmissionIndex => slot.Address;
    public override byte? OriginalObjectPalette => 2;

    internal static void Request(Vector origin, Direction facing, bool wall)
    {
        var slots = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        if (!slots.Pool.HasFree || !Engine.Entities.TryCreate<CrashRoaderSmoke>(out var instance)) return;
        var smoke = instance.Target;
        if (!slots.TryReserveUntilDeath(smoke, out smoke.slot))
            throw new InvalidOperationException("Crash Roader exhaust slot became unavailable.");
        int sign = facing.GetHorizontalSignal();
        smoke.Origin = smoke.slot.ApplyFractions(origin + (wall ? 14 * sign : -18 * sign, wall ? 6 : -12));
        smoke.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = CannonDriverAmbient.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = Direction.LEFT;
        age = 0;
        Visible = Animating = KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (++age >= Lifetime)
        {
            Kill();
            return;
        }
        SetCurrentAnimationByName("Original", 27 + age / 2);
        Animating = false;
        var camera = Engine.Camera.EventScroll;
        Visible = X2ActorCulling.IsInsideDrawWindow(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
            camera.X.Floor(), camera.Y.Floor());
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}
