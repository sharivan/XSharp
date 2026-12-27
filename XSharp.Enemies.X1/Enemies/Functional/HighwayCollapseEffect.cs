using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

internal sealed class HighwayCollapseEffect : Sprite, IX1GravityPoolEffect, IX1HighwayController, IMovieActorState
{
    object IMovieActorState.DescribeMovieActor() => new
    {
        debris = Motion?.Debris,
        palette = Motion?.Palette,
        phase = Motion?.Initialized == true ? 1 : 0,
        variant = Motion?.Variant,
        attributes = Motion?.Attributes,
        sheet = Motion?.Sheet,
        image = Motion?.Image,
        remaining = Motion?.Timer,
        cursor = Motion?.Cursor,
        flags = Motion?.AnimationFlags,
        gravity = Motion?.Gravity
    };

    public override byte? OriginalObjectPalette => Motion == null ? null : Motion.Debris ? (byte)7 : (byte)2;

    void IX1HighwayController.Measure(ref XSharp.Engine.Timing.X1HighwayMainWork work, int x)
    {
        if (work.CollapsingRoad)
            work.RoadEffect(x, Motion.Visible, Motion.Debris, Motion.Image, FrameCounter == 0 ? NativeSlot : null);
    }

    byte IX1GravityPoolEffect.StoredGravity => Motion.Gravity;
    public int NativeSlot { get; private set; }
    public override int ControllerPriority => 200 + NativeSlot;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    internal HighwayCollapseEffectMotion Motion { get; private set; } = null!;

    internal bool Imported { get; private set; }
    private int sourceMap = -1;

    [Precache]
    internal static void Precache() => HighwayEffectPresentation.Precache(Engine);

    internal static Sprite? ImportImpact(BaseEngine engine, int slot, ReadOnlySpan<byte> record)
    {
        if (HighwayCollapseEffectMotion.RestoreImpact(record) is not { } motion)
            return null;
        HighwayCollapseEffect effect = engine.Entities.Create<HighwayCollapseEffect>();
        if (effect == null)
            return null;
        effect.Imported = true;
        effect.NativeSlot = slot;
        effect.Motion = motion;
        effect.Origin = motion.Origin;
        effect.ConfigurePresentation();
        return effect;
    }

    private void ConfigurePresentation()
    {
        if (Motion is { Debris: false, Variant: 2 })
        {
            MultiAnimation = true;
            HighwayEffectPresentation.Configure(Engine, this);
        }
    }

    internal static bool Emit(Vector origin, bool debris, byte variant, bool right, int sourceMap = -1)
    {
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot)
            return false;
        HighwayCollapseEffect effect = Engine.Entities.Create<HighwayCollapseEffect>();
        if (effect == null)
            return false;
        effect.NativeSlot = slot;
        effect.Origin = origin;
        effect.sourceMap = sourceMap;
        Engine.RetainX1SmallEffectPosition(effect, slot);
        // $82:EA5C passes the road's +11 and +18 to fragments. The
        // stationary impact starts with just its own horizontal flip.
        byte attributes = debris ? HighwayCollapse.ObjectAttributes : right ? (byte)0x40 : (byte)0;
        byte palette = debris ? HighwayCollapse.ObjectTileBase : (byte)0;
        effect.Motion = new(effect.Origin, debris, variant, attributes, palette,
            retainedVelocity: effect.Velocity, retainedGravity: Engine.RetainedX1EffectGravity(effect));
        effect.ConfigurePresentation();
        effect.Spawn();
        return true;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Animating = KillOnOffscreen = false;
        if (Imported)
            Sync();
        else
            AdvanceEffect();
    }

    protected override void OnThink()
    {
        base.OnThink();
        AdvanceEffect();
    }

    private void AdvanceEffect()
    {
        var view = Engine.WorldCameraLeftTop;
        var clock = Engine.Player?.X1LogicPhase ?? (int)Engine.FrameCounter;
        bool alive = Motion.Advance((byte)clock, view.X.Floor(), view.Y.Floor());
        Sync();
        if (!alive)
            Kill();
    }

    private void Sync()
    {
        PlaceWithoutCollision(Motion.Origin);
        Velocity = Motion.Velocity;
        Visible = Motion.Visible;
        if (Motion is { Debris: false, Variant: 2 })
            HighwayEffectPresentation.Apply(this, Motion);
    }

    public override void Render(IRenderTarget target)
    {
        if (sourceMap < 0 || !Motion.Debris)
        {
            base.Render(target);
            return;
        }
        if (!Alive || MarkedToRemove || !Visible || InvisibleOnNextFrame || Engine.ForegroundTilemap == null)
            return;

        // Reuse an 8x8 chip from the detached road's original foreground cell.
        int corner = (Motion.Image - 1) % 3;
        var source = new Box(sourceMap % 32 * 16 + (corner & 1) * 8,
            sourceMap / 32 * 16 + (corner >> 1) * 8, 8, 8);
        Engine.TryRenderRegion(Engine.ForegroundTilemap, Engine.World.ForegroundLayout.Palette, FadingControl,
            source, Origin.RoundToFloor() - (4, 4), XSharp.Math.Geometry.Matrix.Scaling((float)Engine.DrawScale));
    }

    protected override void DoPhysics() { }
}
