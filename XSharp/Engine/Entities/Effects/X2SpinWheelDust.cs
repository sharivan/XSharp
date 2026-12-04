using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Small actor07 ($01:8589): non-damaging ground animation. The wheel
/// owns placement/draw requests; this actor owns its native animation clock.</summary>
public sealed class X2SpinWheelDust : SpriteEffect
{
    [Precache] internal new static void Precache() => Engine.PrecacheSpinWheelArt();
    private X2SpinWheelDustControl control = new();
    private long initializedFrame;
    public bool DrawEnabled { get; set; } = true;
    public void RequestSelector(byte selector) => control.RequestSelector(selector);
    protected override void OnCreate() { base.OnCreate(); SpriteSheetName = BaseEngine.SpinWheelSheet; SetAnimationNames("Original"); }
    protected override void OnSpawn()
    {
        base.OnSpawn(); initializedFrame = Engine.FrameCounter; DefaultDirection = Direction.LEFT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false; control.Begin(); Sync();
    }
    protected override void OnPostSpawn() { base.OnPostSpawn(); Sync(); }
    protected override void OnThink() { base.OnThink(); if (Engine.FrameCounter != initializedFrame) control.Step(DrawEnabled); Sync(); }
    private void Sync() { Visible = control.Visible; SetCurrentAnimationByName("Original", control.Image); Animating = false; PaletteName = BaseEngine.SpinWheelSheet; }
    protected override void DoPhysics() { }
}
