using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

public sealed class X2SpeedBurnerTrailEffect : SpriteEffect
{
    // The emitting weapon declares the shared atlas during level precache.
    [Graphics.Precache] internal new static void Precache() { }
    private X2SpeedBurnerTrailControl control = new();
    private long initializedFrame;
    public SnesObjectSlot NativeSlot { get; set; }
    public override bool InitializeInCurrentUpdate => true;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.SpeedBurnerSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        var facing = Direction;
        var position = Origin;
        base.OnSpawn();
        Direction = facing;
        DefaultDirection = Direction.LEFT;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        initializedFrame = Engine.FrameCounter;
        control.Begin(NativeSlot.ApplyFractions(position), facing == Direction.RIGHT, Engine.RNG.NextValue);
        control.Step(initializedFrame, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        Sync();
    }

    protected override void OnPostSpawn() { base.OnPostSpawn(); Sync(); }
    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initializedFrame)
            control.Step(Engine.FrameCounter, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        if (!control.Alive) { Kill(); return; }
        Sync();
    }

    private void Sync()
    {
        Origin = control.Origin;
        Velocity = control.Velocity;
        Visible = control.Draw;
        PaletteName = BaseEngine.SpeedBurnerSheet;
        SetCurrentAnimationByName("Original", control.Image);
        Animating = false;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void OnDeath()
    {
        if (NativeSlot.Address != 0)
            SnesObjectPoolController.GetOrCreate(Engine, 0xB48, 32, 12).Pool.Release(Index, Origin);
        NativeSlot = default;
        base.OnDeath();
    }
}
