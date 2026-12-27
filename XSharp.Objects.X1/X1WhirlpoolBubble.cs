using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>X1 $82:F196. Only parameter $80 follows the four-column controller.</summary>
public sealed class X1WhirlpoolBubble : SpriteEffect, IX1GravityPoolEffect
{
    private long initialized;
    private int elapsed, timer;
    private bool adding, retiring;
    private int speed, acceleration;

    public int NativeSlot { get; internal set; }
    public byte StoredGravity => 0;
    public EntityReference<X1WhirlpoolController> Controller { get; internal set; }
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + NativeSlot;
    public override bool InitializeInCurrentUpdate => true;
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    [Precache]
    internal static void Precache() => WaterBubbleArt.Precache(Engine);

    internal static bool InRange(Camera camera, int x, int y, int margin)
    {
        if (camera == null) return false;
        int left = camera.Left.Floor(), top = camera.Top.Floor();
        return x >= left - margin && x < left + camera.Width.Floor() + margin &&
            y >= top - margin && y < top + camera.Height.Floor() + margin;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false;
        if (Engine.GetSpriteSheetByName(WaterBubbleArt.Sheet)?.GetFrameSequence("Bubble") != null)
        {
            SpriteSheetName = WaterBubbleArt.Sheet;
            SetAnimationNames("Bubble");
            InitialAnimationName = "Bubble";
        }
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithSolidSprites = Animating = Visible = false;
        initialized = Engine.FrameCounter;
        if (Controller?.Target is { } parent && NativeSlot > parent.NativeSlot) Advance(parent);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (initialized == Engine.FrameCounter) return;
        if (retiring || Controller?.Target is not { Alive: true, MarkedToRemove: false } parent)
        {
            Kill();
            return;
        }
        Advance(parent);
    }

    private void Advance(X1WhirlpoolController parent)
    {
        if (elapsed == 0)
        {
            speed = 0x47D;
            timer = 15;
            acceleration = 0x50;
        }

        // $82:F1E6 reads the live parent before choosing each oscillation.
        bool active = parent.Phase != 0;
        if (!active && parent.Remaining >= 238)
        {
            speed = 0;
            acceleration = 8;
        }
        bool add = adding;
        if (--timer == 0)
        {
            timer = active ? 15 : 57;
            adding = !adding;
            int rate = active ? 0x47D : 0x1C0;
            speed = adding ? -rate : rate;
        }
        speed += add ? acceleration : -acceleration;
        Velocity = (FixedSingle.FromSubpixels(speed), -1);
        Origin += Velocity;
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        // $82:F221 and $82:F232 select release on the next visit. Keep
        // this visit's final animation and submission.
        retiring = Engine.World.ForegroundLayout.GetMapFrom(Origin + Consts.WORLD_OFFSET)?.CollisionData ==
            CollisionData.WATER_SURFACE || !InRange(Engine.Camera, x, y, 64);
        int frame = WaterBubbleArt.FrameAt(++elapsed);
        if (CurrentAnimation != null) SetCurrentAnimationByName("Bubble", frame);
        Animating = false;
        Visible = CurrentAnimation != null && InRange(Engine.Camera, x, y, 32);
    }
}
