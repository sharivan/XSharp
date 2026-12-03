using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X2 small-pool10 forehead glint, allocated by action38's old
/// flag01 marker. Geometry and graphics come from its raw request16, not compressed gfx9B.</summary>
public sealed class X2CapsuleCrystalEffect : SpriteEffect
{
    [Precache]
    internal new static void Precache() => X2CapsulePresentation.PrecacheCrystal(Engine);
    private X2CapsulePlayerAnimation control;
    private long initializedFrame;
    private Direction sampledDirection;
    public X2CapsulePlayerAnimation.State? ControlState => control?.Snapshot;
    public override bool InitializeInCurrentUpdate => true;
    protected override void OnCreate()
    {
        base.OnCreate(); SetAnimationNames("Original"); InitialAnimationName = "Original";
        SpawnOnNear = Respawnable = KillOnOffscreen = false;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }
    protected override void OnCreated()
    { base.OnCreated(); SpriteSheetName = PaletteName = X2CapsulePresentation.CrystalKey; }
    public override void Spawn() { sampledDirection = Direction; base.Spawn(); }
    protected override void OnSpawn()
    {
        base.OnSpawn(); DefaultDirection = Direction.RIGHT; Direction = sampledDirection;
        Visible = Animating = false; Invincible = true;
        control = new(true); initializedFrame = Engine.FrameCounter; Advance();
    }
    protected override void OnPostSpawn() { base.OnPostSpawn(); Direction = sampledDirection; }
    protected override void OnThink()
    { base.OnThink(); if (!Engine.Paused && Engine.FrameCounter != initializedFrame) Advance(); }
    private void Advance()
    {
        var step = control.Advance(); Visible = step.Draw;
        if (step.Draw) { SetCurrentAnimationByName("Original", step.Image); Animating = false; }
        if (step.Finished) Kill();
    }
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => Box.EMPTY_BOX;
}
