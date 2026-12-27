using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

internal sealed class HighwayImpactDebris : Sprite, IX1GravityPoolEffect, IMovieActorState
{
    object IMovieActorState.DescribeMovieActor() => new
    {
        kind = Motion?.Kind,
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

    public int NativeSlot { get; private set; }
    public override int ControllerPriority => 200 + NativeSlot;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    byte IX1GravityPoolEffect.StoredGravity => Motion.Gravity;
    internal HighwayImpactDebrisMotion Motion { get; private set; } = null!;

    // The platform and loose rotor atlases also contain the original
    // fragment poses. Select the sheet before Spawn creates resources.
    private void ConfigureArt()
    {
        bool deck = Motion.Kind == 0x24;
        var definition = deck ? BeeBladerDeck.Data : BeeBladerRotor.Data;
        if (definition == null)
            return;
        SpriteSheetName = definition.Key;
        PaletteName = deck ? definition.Key : BeeBlader.BodyPalette;
        MirrorAnimationFromDirection = false;
        SetAnimationNames("Original");
    }

    public override byte? OriginalObjectPalette => Motion == null ? null : (byte)((Motion.Attributes >> 1) & 7);

    internal static bool Emit(Vector origin, byte kind, byte variant, byte attributes)
    {
        if (!HighwayImpactDebrisMotion.Supports(kind, variant) ||
            Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot)
            return false;
        HighwayImpactDebris effect = Engine.Entities.Create<HighwayImpactDebris>();
        if (effect == null)
            return false;
        effect.NativeSlot = slot;
        effect.Origin = origin.RoundToFloor();
        Engine.RetainX1SmallEffectPosition(effect, slot);
        effect.Motion = new(effect.Origin, kind, variant, attributes, Engine.RetainedX1EffectGravity(effect));
        effect.ConfigureArt();
        effect.Spawn();
        return true;
    }

    internal static Sprite? Import(BaseEngine engine, int slot, ReadOnlySpan<byte> record)
    {
        if (HighwayImpactDebrisMotion.Restore(record) is not { } motion)
            return null;
        HighwayImpactDebris effect = engine.Entities.Create<HighwayImpactDebris>();
        if (effect == null)
            return null;
        effect.NativeSlot = slot;
        effect.Motion = motion;
        effect.Origin = motion.Origin;
        effect.ConfigureArt();
        return effect;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Animating = KillOnOffscreen = false;
        if (SpriteSheet != null)
            SetCurrentAnimationByName("Original", Motion.Image);
        if (Motion.Initialized)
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
        Motion.Advance((byte)clock, view.X.Floor(), view.Y.Floor());
        // The pool keeps the post-motion fractions, speeds and gravity even
        // when a piece is already outside the window on its first dispatch.
        Sync();
        if (!Motion.Alive)
            Kill();
    }

    private void Sync()
    {
        PlaceWithoutCollision(Motion.Origin);
        Velocity = Motion.Velocity;
        Visible = Motion.Visible;
    }

    protected override void DoPhysics() { }
}
