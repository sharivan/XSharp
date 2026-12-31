using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>$0CC8 submits the captured actor independently of the
/// suspended player. Group $33 uses its own local pose indices.</summary>
internal sealed class X3MacCaptive : Sprite
{
    private EntityReference<Mac>? owner;
    private static readonly int[] Standing = [0, 1, 2, 51, 52];
    private static readonly int[] Trapped = [0, 1, 3, 4, 5, 42, 43];
    public override bool UpdateAfterCamera => true;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 1;
    protected override byte? OriginalObjectQueue => 4;
    internal ushort Address => 0x0CC8;

    internal void Start(Mac source)
    {
        owner = Engine.Entities.GetReferenceTo(source);
        SpriteSheetName = PaletteName = Mac.CapturedSheet;
        Spawn();
    }

    protected override void OnCreateResources()
    {
        if (!ResourcesCreated && SpriteSheet?.GetFrameSequence("Original") != null) SetAnimationNames("Original");
        base.OnCreateResources();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        CanGoOutOfMapBounds = true;
        Visible = Animating = false;
        Direction = DefaultDirection = Direction.RIGHT;
        Layer = 0;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void RenderAnimation(IRenderTarget target, Animation animation) =>
        Engine.RenderScenePose(animation, target, X3IntroArmor.Pose(Engine, Mac.CapturedSheet, animation.CurrentFrame));

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, MarkedToRemove: false, Fixed: { Completed: false } scene })
        {
            Kill();
            return;
        }
        Origin = scene.Origin;
        Visible = scene.Visible;
        if (!Visible) return;
        int index = Array.IndexOf(scene.Group == 0 ? Standing : Trapped, scene.Pose);
        if (index >= 0 && SpriteSheet?.GetFrameSequence("Original") != null)
            SetCurrentAnimationByName("Original", index + (scene.Group == 0 ? 0 : Standing.Length));
    }
}
