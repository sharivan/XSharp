using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Own small2B chip/half images12..14, never a complete body projectile.</summary>
public sealed class SkyClawFragment : SpriteEffect, IX1SmallPoolEffect
{
    public SkyClawFragmentKind Kind { get; set; }
    public int NativeSlot { get; set; }
    public Direction Facing { get; set; }=Direction.LEFT;
    public X1SkyClawFragmentControl OriginalControl { get; }=new();
    public override bool InitializeInCurrentUpdate=>true;
    public override bool UpdateAfterCamera=>true;
    protected override bool AutomaticallyRetireOffscreen=>false;
    [Precache]
    internal static void Precache() { } // The body prepares the shared15-frame sheet.
    protected override void OnCreate()
    {
        base.OnCreate(); DefaultDirection=Direction.LEFT; SpriteSheetName=PaletteName=SkyClaw.Data.Key;
        SetAnimationNames("Original");InitialAnimationName="Original";
    }
    protected override Box GetHitbox()=>Box.EMPTY_BOX;
    protected override void OnSpawn()
    {
        base.OnSpawn();CheckCollisionWithWorld=CheckCollisionWithSolidSprites=CheckTouchingEntities=false;HasGravity=false;Animating=false;
    }
    protected override void OnPostSpawn() { base.OnPostSpawn();Direction=Facing;OriginalControl.Initialize(Origin,Kind,NativeSlot);Sync(); }
    protected override void OnThink()
    {
        base.OnThink();OriginalControl.Advance(()=>Engine.RNG.NextValue(),Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor());
        Sync();if(!OriginalControl.Alive)Kill();
    }
    private void Sync()
    {
        Origin=OriginalControl.Origin;Velocity=OriginalControl.Velocity;Visible=OriginalControl.Visible;
        SetCurrentAnimationByName("Original",OriginalControl.Animation.Frame);Animating=false;
    }
    protected override void DoPhysics() { }
}
