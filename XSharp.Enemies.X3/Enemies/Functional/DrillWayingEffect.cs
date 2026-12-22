using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Drill Waying effects 16 and 21 share the owner's existing sheet.</summary>
public sealed class DrillWayingEffect : SpriteEffect
{
    private EntityReference<DrillWaying> anchor;
    private Direction facing;
    private long initializedFrame;
    private int age;
    private bool releasing;

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    [Precache]
    internal static void Precache() { }

    internal static bool Emit(DrillWayingPart bit, bool ceiling)
    {
        // $08:C69C and $08:C6DC write integer coordinates only. The
        // small-effect slot supplies its own previous position fractions.
        var effect = Engine.CreateX3SmallEffect<DrillWayingEffect>(bit.PixelOrigin + (0, ceiling ? -12 : 20));
        if (effect == null) return false;
        effect.facing = bit.Direction;
        effect.Layer = bit.Layer;
        effect.anchor = ceiling ? bit.Owner : null;
        effect.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = DrillWaying.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        age = 0;
        DefaultDirection = Direction.LEFT;
        Direction = facing;
        KillOnOffscreen = CheckCollisionWithSolidSprites = Visible = releasing = false;
        SetCurrentAnimationByName("Original", anchor is null ? 5 : 28);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter) return;
        if (releasing)
        {
            Kill();
            return;
        }
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (anchor is not null)
        {
            // $02:F717 submits the fixed pose until the base releases.
            // This includes the blink interval of the other parts.
            if (anchor.Target is not { Alive: true, MarkedToRemove: false }) Kill();
            return;
        }

        // $02:F89A, selector 05. This caller clears +1C, unlike the
        // rising plume used by Ganseki Mine. Pose 13 flags cleanup.
        if (Visible)
        {
            age++;
            SetCurrentAnimationByName("Original", 5 + age / 2);
            Animating = false;
        }
        releasing = !Visible || age == 16;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}
