using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Independent expanding/compact water vapor, sourced from X2 large31.
/// Its emitter's lifetime does not control this effect's script or motion.</summary>
public sealed class X2WaterVaporEffect : SpriteEffect
{
    [Graphics.Precache] internal new static void Precache() => Engine.PrecacheX2WaterVaporArt();
    private X2WaterVaporControl control = new();
    private long initializedFrame;
    public bool Compact { get; set; }
    public SnesObjectSlot NativeSlot { get; set; }
    public override bool InitializeInCurrentUpdate => true;

    protected override void OnCreate()
    {
        base.OnCreate(); SpriteSheetName = BaseEngine.WaterVaporSheet; SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        var position = Origin; var facing = Direction;
        base.OnSpawn(); Direction = facing; DefaultDirection = Direction.LEFT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false; initializedFrame = Engine.FrameCounter;
        control.Begin(NativeSlot.ApplyFractions(position), Compact); Sync();
    }

    protected override void OnPostSpawn() { base.OnPostSpawn(); Sync(); }
    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initializedFrame) control.Step(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        if (!control.Alive) { Kill(); return; }
        Sync();
    }

    private void Sync()
    {
        Origin = control.Origin; Velocity = control.Velocity; Visible = control.Draw;
        PaletteName = BaseEngine.WaterVaporSheet;
        SetCurrentAnimationByName("Original", control.Image); Animating = false;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void OnDeath()
    {
        if (NativeSlot.Address != 0)
            SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        NativeSlot = default; base.OnDeath();
    }
}
