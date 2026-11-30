using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Type 2B debris allocated during death and initialized by the later small-object phase.</summary>
internal sealed class DiskBoyFragment : Sprite
{
    private X2DebrisMotion motion = new();
    private SnesObjectSlot slot;
    private byte subtype;
    private Direction facing;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32);
    [Precache]
    internal static void Precache()
    {
    }
    internal void Initialize(Vector origin, Direction direction, byte part, SnesObjectSlot allocated)
    {
        slot = allocated;
        Origin = slot.ApplyFractions(origin.RoundToFloor());
        facing = direction;
        subtype = part;
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = DiskBoy08.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false;
        motion.Initialize(Origin, subtype, Engine.RNG.NextValue);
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
        if (!motion.Step(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
        {
            Kill();
            return;
        }
        Sync();
        Visible = motion.RequestsDraw(slot.Address, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }
    private void Sync()
    {
        Origin = motion.Origin;
        Velocity = (FixedSingle.FromSubpixels(motion.VelocityX), FixedSingle.FromSubpixels(-motion.VelocityY));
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
