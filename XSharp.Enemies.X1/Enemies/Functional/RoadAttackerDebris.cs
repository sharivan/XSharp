using System;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

// X1 small effect 0F, $81:F35E. Uses the car's sheet without enemy AI or contact.
internal sealed class RoadAttackerDebris : Sprite, IX1MovingPoolEffect
{
    public int NativeSlot { get; private set; } = -1;

    internal static void Emit(BaseEngine engine, Vector origin, Direction direction, int phase)
    {
        int capacity = engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES;
        foreach (int piece in Group(phase))
        {
            if (engine.Entities.Count >= Consts.MAX_ENTITIES - 8 ||
                engine.FindFreeX1SmallEffectSlot(capacity) is not int slot)
                break;
            RoadAttackerDebris fragment = engine.Entities.Create<RoadAttackerDebris>();
            fragment.NativeSlot = slot;
            fragment.Launch(origin, direction, piece);
            engine.RetainX1SmallEffectPosition(fragment, slot);
            fragment.Spawn();
        }
    }

    // $81:DB56 walks the three lists at $86:C8F5 in reverse slot order.
    internal static ReadOnlySpan<int> Group(int phase) => phase switch
    {
        4 => [9, 8, 7, 6, 1, 0],
        6 => [13, 12, 11, 10, 3, 2],
        8 => [15, 14, 13, 16, 11, 10, 17, 8, 7, 18, 5, 4],
        _ => []
    };

    // $86:DC76, signed pixel offsets and 8.8 velocities (positive upward).
    private static readonly (int Selector, int X, int Y, int VX, int Up)[] Parts =
    [
        (18, 11, -19, 192, 1144), (19, -10, -12, -288, 574),
        (8, -15, -5, 0, 1536), (9, -22, 7, -512, 256),
        (10, 22, 4, 256, 768), (11, -3, 5, -256, 768),
        (12, 25, -12, 1008, 448), (13, 18, -16, 240, 768),
        (12, -2, -6, -464, 656), (13, 16, 0, 256, 640),
        (12, -26, 0, -640, 288), (13, -11, 2, 1024, 256),
        (12, 14, 2, 4032, 256), (13, -5, 6, 64, 1024),
        (12, 8, 2, -64, 1152), (13, 31, 1, 48, 512),
        (15, -15, -2, 0, 1280), (14, 8, 6, -768, 768),
        (20, 2, -8, 512, 640)
    ];

    private NativeSpriteAnimation animation = new();
    private int piece;
    private Direction facing;
    private Vector initialVelocity;
    private static Common.OriginalAnimationMetadata Art => RoadAttacker.Data.Art.OriginalAnimation;
    internal int Image => animation.Frame;
    internal int Remaining => animation.Remaining;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    [Precache]
    internal static void Precache() { }

    internal void Launch(Vector origin, Direction direction, int index)
    {
        facing = direction;
        piece = index;
        int sign = facing == Direction.RIGHT ? -1 : 1;
        var part = Parts[index];
        Origin = origin.RoundToFloor() + (sign * part.X, part.Y);
        initialVelocity = (FixedSingle.FromSubpixels(sign * part.VX), FixedSingle.FromSubpixels(-part.Up));
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = RoadAttacker.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        // $81:F35E initializes the image and returns before the display pass.
        Visible = false;
        Direction = facing;
        Velocity = initialVelocity;
        animation.Set(Art.Table, Parts[piece].Selector, Art.Read);
        Sync();
    }

    private void Sync()
    {
        SetCurrentAnimationByName("Original", Image);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        Velocity += (0, FixedSingle.FromSubpixels(64));
        Origin += Velocity;
        animation.Advance(Art.Table & 0xff0000, Art.Read);
        Sync();
        // $81:F3DB alternates the display pass by fragment parity.
        var clock = Engine.Player?.X1LogicPhase ?? Engine.FrameCounter;
        Visible = ((clock ^ piece) & 1) != 0;
        if (!Visible)
            return;
        var camera = Engine.Camera;
        int x = Origin.X.Floor() - camera.Left.Floor();
        int y = Origin.Y.Floor() - camera.Top.Floor();
        if (x < -32 || x >= camera.Width.Floor() + 32 || y < -16 || y >= camera.Height.Floor() + 16)
            Kill();
    }

    protected override void DoPhysics() { }
}
