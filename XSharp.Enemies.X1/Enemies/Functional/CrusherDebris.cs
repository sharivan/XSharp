using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Timing;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

// $81:F437. The small-effect dispatcher initializes the chips on the
// allocation tick. Neither invisibility nor camera departure frees them.
[XSharp.Serialization.Serializable]
internal sealed class CrusherDebrisMotion
{
    internal const byte Gravity = 64;
    internal int Timer { get; private set; } = 120;
    internal int Image { get; private set; }
    internal Vector Origin { get; private set; }
    internal Vector Velocity { get; private set; }
    internal bool Visible { get; private set; }

    internal CrusherDebrisMotion(Vector origin, int variant, int phase)
    {
        Origin = origin;
        Image = variant switch
        {
            0 or 4 => 17,
            1 or 5 => 18,
            2 or 3 => 19,
            _ => throw new ArgumentOutOfRangeException(nameof(variant))
        };
        // $86:DDE3 uses positive upward speed and a three-bit phase.
        ReadOnlySpan<(short X, short Up)> speeds =
        [
            (512, 1280), (768, 256), (-512, 768), (-256, 1152),
            (640, 1024), (-544, 512), (384, 1024), (-1056, 512)
        ];
        var speed = speeds[(phase + variant) & 7];
        Velocity = (FixedSingle.FromSubpixels(speed.X), FixedSingle.FromSubpixels(-speed.Up));
    }

    internal bool Advance(int cameraX, int cameraY)
    {
        Velocity += (0, FixedSingle.FromSubpixels(Gravity));
        Origin += Velocity;
        --Timer;
        Visible = (Timer & 1) != 0 && (uint)(Origin.X.Floor() - cameraX + 32) < 320 &&
            (uint)(Origin.Y.Floor() - cameraY + 16) < 256;
        return Timer > 0;
    }
}

internal sealed class CrusherDebris : Sprite, IX1GravityPoolEffect, IX1HighwayController
{
    public override byte? OriginalObjectPalette => 5;

    byte IX1GravityPoolEffect.StoredGravity => CrusherDebrisMotion.Gravity;

    void IX1HighwayController.Measure(ref X1HighwayMainWork work, int x)
    {
        work.Debris(Visible, FrameCounter == 0 ? NativeSlot : null);
        if (Visible)
            work.Submit(Crusher.Parts(Motion.Image), x);
    }

    public int NativeSlot { get; private set; }
    public override int ControllerPriority => 200 + NativeSlot;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    internal int Variant { get; private set; }
    internal CrusherDebrisMotion Motion { get; private set; } = null!;

    // $82:8AAC allocates each piece separately, retaining a partial burst
    // when the next slot is unavailable.
    internal static void Emit(Vector head)
    {
        for (int variant = 5; variant >= 0; --variant)
        {
            if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot)
                return;
            CrusherDebris debris = Engine.Entities.Create<CrusherDebris>();
            if (debris == null)
                return;
            debris.NativeSlot = slot;
            debris.Variant = variant;
            debris.Origin = head.RoundToFloor() + (0, 32);
            Engine.RetainX1SmallEffectPosition(debris, slot);
            debris.Spawn();
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = Crusher.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Visible = KillOnOffscreen = false;
        Motion = new(Origin, Variant, Engine.Player?.X1EightTickPhase ?? (int)Engine.FrameCounter);
        Velocity = Motion.Velocity;
        SetCurrentAnimationByName("Original", Motion.Image);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        var view = Engine.WorldCameraLeftTop;
        bool alive = Motion.Advance(view.X.Floor(), view.Y.Floor());
        PlaceWithoutCollision(Motion.Origin);
        Velocity = Motion.Velocity;
        Visible = Motion.Visible;
        if (!alive)
            Kill();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}
