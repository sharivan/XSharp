using XSharp.Engine.Collision;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

public sealed class X3FrostBubble : SpriteEffect
{
    [Graphics.Precache] internal new static void Precache() => Engine.PrecacheX3WeaponEffects();

    public SnesObjectSlot NativeSlot { get; set; }
    public int LaunchIndex { get; set; }
    public override bool InitializeInCurrentUpdate => true;
    private long initializedFrame;
    private int vx, vy, drag;

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false; // $01:F63B replaces the incoming attributes with the loaded palette.
        SpriteSheetName = BaseEngine.FrostBubbleSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        var origin = NativeSlot.ApplyFractions(Origin);
        bool right = Direction == Direction.RIGHT;
        base.OnSpawn();
        CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        initializedFrame = Engine.FrameCounter;
        Origin = origin;
        (vx, vy, drag) = Launch(right, LaunchIndex);
        Advance();
    }

    // $01:A9A4, indices 7..10 or 23..26 into $06:E18E and $06:E110.
    internal static (int X, int Y, int Drag) Launch(bool right, int index)
    {
        int sign = right ? -1 : 1;
        int speed = index switch { 0 or 2 => 992, 1 => 1024, 3 => 914,
            _ => throw new System.ArgumentOutOfRangeException(nameof(index)) };
        int vertical = index switch { 0 => 93, 1 => 0, 2 => -93, _ => -171 };
        return (sign * speed, sign * vertical, sign * 16);
    }

    internal static Vector Step(ref int vx, ref int vy, ref int drag)
    {
        // $01:F695 integrates before limiting stored speeds. The native
        // horizontal stop tests the upper twelve bits, not absolute speed.
        vx -= drag;
        vy += 16;
        var delta = new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
        if (vy >= 512) vy = 512;
        if ((vx & 0xFFF0) == 0) vx = drag = 0;
        return delta;
    }

    private void Advance()
    {
        Origin += Step(ref vx, ref vy, ref drag);
        Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
        var layout = Engine.World.ForegroundLayout;
        var probe = Origin.RoundToFloor() + (0, -3) + Consts.WORLD_OFFSET;
        var camera = Engine.Camera;
        if (probe.X < 0 || probe.Y < 0 || probe.X >= layout.Width || probe.Y >= layout.Height ||
            layout.GetMapFrom(probe)?.CollisionData is not (CollisionData.WATER or CollisionData.WATER_SURFACE) ||
            Origin.X < camera.Left - 32 || Origin.X >= camera.Right + 32 ||
            Origin.Y < camera.Top - 32 || Origin.Y >= camera.Bottom + 32)
            Kill();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initializedFrame) Advance();
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void OnDeath()
    {
        if (NativeSlot.Address != 0)
            SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        NativeSlot = default;
        base.OnDeath();
    }
}
