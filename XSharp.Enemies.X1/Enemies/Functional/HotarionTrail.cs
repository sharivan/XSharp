using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Native small30 cosmetic afterimage, sharing only the five own trail frames.</summary>
public sealed class HotarionTrail : SpriteEffect, IX1SmallPoolEffect
{
    public int NativeSlot { get; set; }
    public Direction Facing { get; set; }
    public X1HotarionTrailControl OriginalControl { get; } = new();
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    [Precache] internal static void Precache() { }
    protected override void OnCreate()
    {
        base.OnCreate(); SpriteSheetName = PaletteName = Hotarion.Data.Key;
        SetAnimationNames("Original"); InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn(); CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        HasGravity = false; Animating = false;
    }
    protected override void OnPostSpawn() { base.OnPostSpawn(); Direction = Facing; OriginalControl.Initialize(Origin); Sync(); }
    protected override void OnThink()
    {
        base.OnThink(); OriginalControl.Advance(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(),
            Engine.Camera.Width.Floor(), Engine.Camera.Height.Floor());
        Sync(); if (!OriginalControl.Alive) Kill();
    }
    private void Sync()
    {
        Origin = OriginalControl.Origin; Velocity = OriginalControl.Velocity; Visible = OriginalControl.Visible;
        SetCurrentAnimationByName("Original", OriginalControl.Animation.Frame); Animating = false;
    }
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
