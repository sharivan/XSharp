using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>The type 16 dust cloud stays anchored to the lip of the floor.</summary>
internal sealed class PararoidS38Dust : Sprite
{
    private SnesObjectSlot slot;
    private int age;
    private bool large;
    private long start;
    internal ushort NativeSlotAddress => slot.Address;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32);
    protected override byte? OriginalObjectQueue => 0;
    protected override int? ObjectSubmissionIndex => slot.Address == 0 ? null : slot.Address;

    internal void Initialize(SnesObjectSlot nativeSlot, Vector origin, int choice)
    {
        slot = nativeSlot;
        Origin = slot.ApplyFractions(origin);
        large = choice is >= 2 and <= 5;
        start = Engine.FrameCounter;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = PararoidS38Part.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        DefaultDirection = Direction.LEFT;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false;
        Direction = Direction.LEFT;
        Sync();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (start == Engine.FrameCounter) return;
        if (++age >= (large ? 23 : 22))
        {
            Visible = false;
            Kill();
            return;
        }
        Sync();
    }

    private void Sync()
    {
        int pose = age < 7 ? 0 : age < (large ? 16 : 15) ? 1 : 2;
        SetCurrentAnimationByName("Original", (large ? 41 : 44) + pose);
        Animating = false;
        Visible = PararoidS38.RequestsDraw(Origin);
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
