using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Type 1 $3A. Body trails alternate by remaining time. Shots
/// use the logic counter instead. Both keep a fixed pose and position.</summary>
internal sealed class QuartzTrail : Sprite
{
    private bool shot;
    private int frame, timer, priority;
    private Direction facing;
    public override int ControllerPriority => priority;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    [Precache]
    internal static void Precache() { }

    internal static void Emit(Sprite source, int pose, bool projectile)
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<QuartzTrail>(out var result)) return;
        var trail = result.Target;
        if (!pool.TryReserveUntilDeath(trail, out var slot))
            throw new InvalidOperationException("The checked Quartz trail slot became unavailable.");
        trail.priority = 200 + (slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32);
        trail.Origin = slot.ApplyFractions(source.PixelOrigin);
        trail.shot = projectile;
        trail.facing = source.Direction;
        trail.frame = pose;
        trail.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        if (Engine.GetSpriteSheetByName(MagnaQuartz.SheetName)?.GetFrameSequence("Original") == null) return;
        SpriteSheetName = PaletteName = MagnaQuartz.SheetName;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false;
        timer = shot ? 4 : 6;
        Visible = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (--timer < (shot ? 1 : 0))
        {
            Kill();
            return;
        }
        Direction = facing;
        if (CurrentAnimation != null) SetCurrentAnimationByName("Original", frame);
        Animating = false;
        int phase = shot ? X2EnemyFactories.EnsureDispatcher(Engine).CurrentLogicCounter : timer;
        Visible = (phase & 1) == 0 && X2ActorCulling.IsInsideDrawWindow(
            PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(), Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}
