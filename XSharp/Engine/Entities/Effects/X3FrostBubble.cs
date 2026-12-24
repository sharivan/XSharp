using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

public sealed class X3FrostBubble : SpriteEffect
{
    [Graphics.Precache] internal new static void Precache() => Engine.PrecacheX3WeaponEffects();

    public SnesObjectSlot NativeSlot { get; set; }
    public int LaunchIndex { get; set; }
    // $01:F64B selects a constant upward speed for 0C/22 (Acid Burst).
    public bool RiseVertically { get; set; }
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    private long initializedFrame;
    private int vx, vy, drag;
    private int lift = 16;

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false; // $01:F63B replaces the incoming attributes with the loaded palette.
        SpriteSheetName = BaseEngine.FrostBubbleSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        var origin = NativeSlot.Address == 0 ? Origin : NativeSlot.ApplyFractions(Origin);
        bool right = Direction == Direction.RIGHT;
        base.OnSpawn();
        CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        initializedFrame = Engine.FrameCounter;
        Origin = origin;
        lift = RiseVertically ? 0 : 16;
        (vx, vy, drag) = RiseVertically ? (0, 512, 0) : Launch(right, LaunchIndex);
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

    private void Advance()
    {
        Origin += X3Water.StepBubble(ref vx, ref vy, ref drag, ref lift);
        Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
        if (!X3Water.CanSubmitBubble(Engine, Origin)) Kill();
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
