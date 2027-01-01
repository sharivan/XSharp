using XSharp.Enemies.Common.Native;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.Minibosses.ThunderSlimer;

// $84:B7BA creates $2B/$23. The small sweep owns this fragment even
// after the controller has opened the exit and released the camera.
internal sealed class SlimerFragment : Sprite, IX1GravityPoolEffect
{
    private NativeSpriteAnimation animation = new();
    private long initialized;
    private int age, horizontal, upward;
    internal bool Bounced { get; private set; }
    public int NativeSlot { get; private set; }
    public byte StoredGravity => 0x40;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + NativeSlot;
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override byte? OriginalObjectQueue => 0;
    public override byte? OriginalObjectPriority => 3;
    public override byte? OriginalObjectPalette => 5;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    [Precache]
    internal static void Precache() => Engine.PrecacheSlimer();

    internal static void Emit(Vector center)
    {
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot ||
            !Engine.Entities.TryCreate<SlimerFragment>(out var reference)) return;
        var part = reference.Target;
        part.NativeSlot = slot;
        // The two random calls only occur after a successful allocation.
        var (x, y, speed) = (Engine.RNG.NextAccumulatorValue() & 12) switch
        {
            0 => (-20, -20, -512),
            4 => (-29, -23, -256),
            8 => (29, -23, 256),
            _ => (20, -20, 512)
        };
        int extra = Engine.RNG.NextAccumulatorValue() & 255;
        part.horizontal = speed + (speed < 0 ? -extra : extra);
        part.upward = 757;
        part.Origin = center + (x, y);
        Engine.RetainX1SmallEffectPosition(part, slot);
        part.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        Layer = 1;
        SpriteSheetName = BaseEngine.SlimerGooSheet;
        MirrorAnimationFromDirection = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initialized = Engine.FrameCounter;
        Visible = Animating = KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        animation.Set(BaseEngine.GooAnimations, 1, Engine.ReadSlimerAnimation);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || initialized == Engine.FrameCounter) return;
        // $83:F9B5 tests the previous integer Y before gravity, retaining
        // its fraction even on the single bounce.
        if (!Bounced && Origin.Y.Floor() > 952)
        {
            Bounced = true;
            PlaceWithoutCollision(Origin + (0, 952 - Origin.Y.Floor()));
            upward = -upward >> 1;
        }
        int x = Origin.X.Floor() - Engine.Camera.Left.Floor();
        int y = Origin.Y.Floor() - Engine.Camera.Top.Floor();
        if (x < -64 || x >= Engine.Camera.Width + 64 || y < -64 || y >= Engine.Camera.Height + 64)
        {
            Visible = false;
            Kill();
            return;
        }
        upward -= 64;
        Velocity = (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
        PlaceWithoutCollision(Origin + Velocity);
        animation.Advance(0xAF0000, Engine.ReadSlimerAnimation);
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
        Visible = (++age & 1) != (NativeSlot & 1) && InX1Viewport();
    }
}
