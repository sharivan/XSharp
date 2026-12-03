using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

public sealed class X3SaberImpactEffect : SpriteEffect
{
    [Graphics.Precache] internal new static void Precache() { }
    private X3SaberAnimation animation = new();
    private long initializedFrame;
    public override bool InitializeInCurrentUpdate => true;
    protected override void OnCreate()
    { base.OnCreate(); SpriteSheetName = BaseEngine.SaberWeaponSheet; SetAnimationNames("Original"); InitialAnimationName = "Original"; }
    protected override void OnSpawn()
    {
        var facing = Direction; base.OnSpawn(); Direction = facing; DefaultDirection = Direction.RIGHT; initializedFrame = Engine.FrameCounter;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false; PaletteName = BaseEngine.SaberWeaponSheet;
        animation.Select(true, 15); SetCurrentAnimationByName("Original", animation.Image); Animating = false;
    }
    protected override void OnThink()
    {
        base.OnThink(); if (Engine.Paused || Engine.FrameCounter == initializedFrame) return;
        if ((animation.Flags & 128) != 0) { Kill(); return; }
        animation.Advance(); SetCurrentAnimationByName("Original", animation.Image); Animating = false;
    }
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
