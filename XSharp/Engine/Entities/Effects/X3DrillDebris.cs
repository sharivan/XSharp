using XSharp.Engine.Content;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

// X3 $01:ABDC/$01:C046 allocate effect $10, selector $0B on sheet $13.
public sealed class X3DrillDebris : SpriteEffect
{
    [Graphics.Precache] internal new static void Precache() => Engine.PrecacheTornadoFangArt();

    private X3WeaponAnimation script = new();
    private long initializedFrame;
    public SnesObjectSlot NativeSlot { get; set; }
    public Direction InitialDirection { get; set; }
    public override bool InitializeInCurrentUpdate => true;
    protected override byte? OriginalObjectQueue => Engine?.CurrentGame == OriginalGame.X3
        ? (byte)0 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(NativeSlot.Address);

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.TornadoFangSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        DefaultDirection = Direction.LEFT;
        Direction = InitialDirection;
        CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        Origin = NativeSlot.ApplyFractions(Origin);
        initializedFrame = Engine.FrameCounter;
        script.Set(0x13, 11);
        Sync();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // The reservation has a script cell before its first submission.
        if (NativeSlot.Address != 0 && Engine.CurrentGame == OriginalGame.X3) Visible = false;
        Sync();
    }

    private void Sync()
    {
        PaletteName = BaseEngine.TornadoFangSheet;
        SetCurrentAnimationByName("Original", script.Frame);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter) return;
        if (NativeSlot.Address != 0 && Engine.CurrentGame == OriginalGame.X3) Visible = true;
        script.Advance();
        if (script.Marker && script.Remaining == 1)
        {
            Visible = false;
            Kill();
            return;
        }
        Sync();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void OnDeath()
    {
        if (NativeSlot.Address != 0)
            SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        NativeSlot = default;
        base.OnDeath();
    }
}
