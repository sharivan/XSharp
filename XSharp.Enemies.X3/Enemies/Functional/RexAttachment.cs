using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>$01:D390. Small $29 submits only after its setup pass.</summary>
public sealed class RexAttachment : SpriteEffect
{
    private EntityReference<Rex> body;
    private NativeSpriteAnimation pose = new();
    private long initialized;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => (byte)((body?.Target?.OriginalObjectPalette ?? 4) + 1);

    [Precache]
    internal static void Precache() { }

    internal static void Allocate(Rex owner)
    {
        var part = Engine.CreateX3SmallEffect<RexAttachment>(owner.PixelOrigin);
        if (part == null) return;
        part.body = Engine.Entities.GetReferenceTo(owner);
        part.Layer = owner.Layer;
        part.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Rex.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initialized = Engine.FrameCounter;
        KillOnOffscreen = Animating = Visible = false;
        CanGoOutOfMapBounds = true;
        pose = new();
        pose.Set(RexControl.Scripts, 5, Rex.Read);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter == initialized) return;
        if (body?.Target is not { Alive: true, MarkedToRemove: false } owner)
        {
            Kill();
            return;
        }
        if (owner.Control.Phase == RexPhase.Defeat || owner.Countdown == 3)
        {
            Engine.EmitX3SmallExplosion(PixelOrigin, nameof(RexAttachment));
            Kill();
            return;
        }
        ReadOnlySpan<int> offsets = [0, -7, -6, -5];
        Origin += owner.PixelOrigin + (0, offsets[owner.Control.Flags & 3]) - PixelOrigin;
        pose.Advance(0x3F0000, Rex.Read);
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (Visible) SetCurrentAnimationByName("Original", pose.Frame);
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}
