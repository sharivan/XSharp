using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

// The surface, sparks and fragments use different small-object controllers
// but reference the same assembly ($7D) as their parent.
internal abstract class FlamePillarEffect : Sprite, IX1SmallPoolEffect
{
    public int NativeSlot { get; private set; }
    public override int ControllerPriority => 200 + NativeSlot;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;

    private static T? Allocate<T>() where T : FlamePillarEffect, new()
    {
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot ||
            !Engine.Entities.TryCreate<T>(out var reference))
            return null;
        T effect = reference;
        effect.NativeSlot = slot;
        return effect;
    }

    protected void Start(Vector position)
    {
        Origin = position.RoundToFloor();
        Engine.RetainX1SmallEffectPosition(this, NativeSlot);
        Spawn();
    }

    internal static void Warn(Vector origin, byte selector)
    {
        if (selector == 8)
        {
            Allocate<FlamePillarSurface>()?.Start(origin + (0, 57));
            return;
        }
        for (int i = 0; i < 2; i++)
        {
            if (Allocate<FlamePillarSpark>() is not { } spark)
                continue;
            spark.Selector = selector;
            spark.Reflected = i == 1;
            spark.Start(origin + (16 * i, 52 + 12 * i));
        }
    }

    internal static void BreakFloor(Vector pillar)
    {
        for (int i = 0; i < 5; i++)
        {
            if (Allocate<FlamePillarFragment>() is not { } piece)
                break;
            var emission = X1TerrainDebrisControl.EmitPillar(i, pillar, Engine.RNG.NextValue);
            piece.Start(emission.Origin);
            piece.Control.InitializePillar(emission.Variant, piece.NativeSlot, piece.Origin, emission.Vx, emission.Vy);
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = FlamePillar.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Visible = KillOnOffscreen = false;
        DefaultDirection = Direction = Direction.RIGHT;
    }

    protected void ShowImage(int image)
    {
        SetCurrentAnimationByName("Original", image);
        Animating = false;
    }

    protected bool InView()
    {
        var view = Engine.WorldCameraLeftTop;
        return (uint)(Origin.X.Floor() - view.X.Floor() + 32) < Engine.Camera.Width.Floor() + 64 &&
            (uint)(Origin.Y.Floor() - view.Y.Floor() + 16) < Engine.Camera.Height.Floor() + 32;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}

internal sealed class FlamePillarSurface : FlamePillarEffect
{
    protected override void OnSpawn()
    {
        base.OnSpawn();
        ShowImage(10);
    }

    protected override void OnThink()
    {
        base.OnThink();
        int age = (int)FrameCounter + 1;
        if (age >= 140)
        {
            Kill();
            return;
        }
        // $87:F463 advances selector 8 before the first draw.
        ShowImage(10 + age / 4 % 3);
        Visible = InView();
    }
}

internal sealed class FlamePillarSpark : FlamePillarEffect, IX1GravityPoolEffect
{
    public byte StoredGravity => 0x20;
    internal bool Reflected { get; set; }
    internal byte Selector { get; set; }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (Reflected) Direction = Direction.LEFT;
        Velocity = (Selector == 6 ? 0 : Reflected ? -1 : 1, -2);
        Advance();
    }

    protected override void OnThink()
    {
        base.OnThink();
        Advance();
    }

    private void Advance()
    {
        // $86:E3A0 checks the previous vertical speed, then accelerates and moves.
        if (Velocity.Y > 0 && Selector is 4 or 6)
            Selector++;
        ShowImage(Selector + 2);
        Velocity += (0, FixedSingle.FromSubpixels(StoredGravity));
        PlaceWithoutCollision(Origin + Velocity);
        Visible = InView();
        if (!Visible) Kill();
    }
}

internal sealed class FlamePillarFragment : FlamePillarEffect, IX1GravityPoolEffect
{
    public byte StoredGravity => 0x40;
    internal X1TerrainDebrisControl Control { get; private set; } = new();

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Velocity = Control.Velocity;
        ShowImage(Control.Image);
    }

    protected override void OnThink()
    {
        base.OnThink();
        var view = Engine.WorldCameraLeftTop;
        Control.Advance(view.X.Floor(), view.Y.Floor());
        PlaceWithoutCollision(Control.Origin);
        Velocity = Control.Velocity;
        Visible = Control.Visible;
        if (!Control.Alive) Kill();
    }
}
