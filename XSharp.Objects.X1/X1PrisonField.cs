using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>Mode four of $10/$2E. This child keeps looping until the
/// owner retires it, even if a full scroll conceals it.</summary>
public sealed class X1PrisonField : SpriteEffect, IX1SmallPoolEffect, IMovieActorState
{
    private long initialized;
    public int NativeSlot { get; set; }
    public byte Step { get; private set; }
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + NativeSlot;
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override byte? OriginalObjectQueue => 4;
    public override byte? OriginalObjectPalette => 5;
    public override byte? OriginalObjectPriority => 2;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    [Precache]
    internal static void Precache() => Engine.PrecacheEntityAssets<X1VileCapsule>();

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false;
        SpriteSheetName = X1VileCapsule.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initialized = Engine.FrameCounter;
        HasGravity = KillOnOffscreen = CheckCollisionWithSolidSprites = Visible = Animating = false;
        Step = 0;
        SetCurrentAnimationByName("Original", 1);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || initialized == Engine.FrameCounter)
            return;
        Step = (byte)((Step + 1) % 15);
        SetCurrentAnimationByName("Original", 1 + Step);
        Animating = false;
        Visible = InX1Viewport();
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        phase = 1, mode = 4, subtype = 0x2E, NativeSlot, image = 1 + Step, cursor = 0xE49F + 3 * Step,
        flags = Step == 14 ? 128 : 0, remaining = 1
    };
}
