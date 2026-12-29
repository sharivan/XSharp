using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Small $26. The linked record changes dispatch on seeing the
/// body enter defeat. Only the pursuit advances its script on that path.</summary>
public sealed class MosquitusWings : SpriteEffect
{
    private EntityReference<Mosquitus> body;
    private NativeSpriteAnimation pose;
    private bool exiting;
    private long initialized;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => body?.Target?.OriginalObjectPalette ?? (byte)4;
    protected override byte? OriginalObjectQueue => 0;

    [Precache]
    internal static void Precache() { }

    internal static void Allocate(Mosquitus owner)
    {
        var wings = Engine.CreateX3SmallEffect<MosquitusWings>(owner.PixelOrigin);
        if (wings == null) return;
        wings.body = Engine.Entities.GetReferenceTo(owner);
        wings.Layer = owner.Layer;
        wings.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Mosquitus.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        exiting = false;
        initialized = Engine.FrameCounter;
        KillOnOffscreen = Animating = Visible = false;
        CanGoOutOfMapBounds = true;
        pose = new();
        pose.Set(MosquitusControl.Scripts, 7, Mosquitus.Read);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter == initialized) return;
        if (body?.Target is not { Alive: true, MarkedToRemove: false, Terminal: false } owner)
        {
            Kill();
            return;
        }
        PlaceWithoutCollision(owner.PixelOrigin + (Origin - PixelOrigin));
        Direction = owner.Direction;
        if (owner.Hidden)
        {
            Visible = false;
            return;
        }
        if (exiting && owner.Control.Escape >= 8) pose.Advance(0x3F0000, Mosquitus.Read);
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (Visible) SetCurrentAnimationByName("Original", pose.Frame);
        if (!exiting) pose.Advance(0x3F0000, Mosquitus.Read);
        exiting = owner.Control.Phase == MosquitusPhase.Defeat;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}
