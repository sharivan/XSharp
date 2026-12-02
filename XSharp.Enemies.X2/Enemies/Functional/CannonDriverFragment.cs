using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Native introductory type2B pieces, subtypes8B..92; initialized in the small-object phase.</summary>
internal sealed class CannonDriverFragment : Sprite
{
    private X2DebrisMotion motion = new();
    private SnesObjectSlot slot;
    private byte subtype;
    private Direction facing;
    private bool initialized;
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
        initialized = false;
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
        motion.Initialize(Origin, subtype, Engine.RNG.NextValue);
        initialized = true;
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
        // Without native identities, draw every in-window piece. Alternating
        // slot parity is part of the optional original-object compatibility.
        Visible = slot.Address == 0 ? motion.InsideDrawWindow(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()) :
            motion.RequestsDraw(slot.Address, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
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
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (initialized && pool.UsesNativeSlots && slot.Address != 0)
        {
            pool.WriteRetainedWord(Index, 0x1A, unchecked((ushort) motion.VelocityX));
            pool.WriteRetainedWord(Index, 0x1C, unchecked((ushort) motion.VelocityY));
        }
        pool.Release(Index, Origin);
        base.OnDeath();
    }
}
