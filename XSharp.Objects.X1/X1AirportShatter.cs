using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>$87:B69F allocates small effect $10/$13. $82:ED9E initializes
/// group $7E without drawing, then presents until the script's end bit.</summary>
public sealed class X1AirportShatter : SpriteEffect, IX1SmallPoolEffect
{
    private long initialized;
    private int age;
    public int NativeSlot { get; set; }
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + NativeSlot;
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override byte? OriginalObjectQueue => 0;
    public override byte? OriginalObjectPalette => 5;
    public override byte? OriginalObjectPriority => 3;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    [Precache]
    internal static void Precache() => Engine.PrecacheX1Airport(0x7E);

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = X1AirportPrograms.GlassSheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initialized = Engine.FrameCounter;
        HasGravity = KillOnOffscreen = CheckCollisionWithSolidSprites = Visible = Animating = false;
        age = 0;
        SetCurrentAnimationByName("Original", 6);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || initialized == Engine.FrameCounter) return;
        if (++age > 8)
        {
            Visible = false;
            Kill();
            return;
        }
        SetCurrentAnimationByName("Original", 6 + System.Math.Min(3, age / 2));
        Animating = false;
        Visible = InX1Viewport();
    }
}
