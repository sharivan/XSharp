using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Silent native firing smoke. No owner-following or independent physics tick.</summary>
internal sealed class CannonDriverTrail : Sprite
{
    private CannonDriverTrailMotion motion = null!;
    private SnesObjectSlot slot;
    private Direction facing;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32);
    [Precache]
    internal static void Precache()
    {
    }
    internal void Initialize(Vector origin, Direction direction, SnesObjectSlot allocated)
    {
        slot = allocated;
        Origin = slot.ApplyFractions(origin.RoundToFloor());
        facing = direction;
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = CannonDriver.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false;
        motion = new(Origin);
        Sync();
        Visible = false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
        Visible = false;
    }
    protected override void OnThink()
    {
        base.OnThink();
        motion.Advance();
        if (motion.Finished)
        {
            Kill();
            return;
        }
        Sync();
        Visible = motion.RequestsDraw && X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(), Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }
    private void Sync()
    {
        Origin = motion.Origin;
        Velocity = Vector.NULL_VECTOR;
        Direction = facing;
        SetCurrentAnimationByName("Original", motion.Animation.Frame);
        Animating = false;
    }
    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    protected override void DoPhysics()
    {
    }
    protected override void OnDeath()
    {
        SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        base.OnDeath();
    }
}
