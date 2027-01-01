using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

public sealed class X3FrostTrail : SpriteEffect
{
    [Graphics.Precache] internal new static void Precache() { }

    private X3FrostTrailControl control = new();
    private EntityReference<X3FrostShieldWeapon> emitter;
    private long initializedFrame;
    public X3FrostShieldWeapon Emitter { get => emitter; set => emitter = Engine.Entities.GetReferenceTo(value); }
    public SnesObjectSlot NativeSlot { get; set; }
    public override bool InitializeInCurrentUpdate => true;
    internal const byte NativeQueue = 0;
    internal byte Remaining => control.Remaining;
    protected override byte? OriginalObjectQueue => NativeSlot.Address == 0 ? base.OriginalObjectQueue : NativeQueue;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(NativeSlot.Address);

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.FrostShieldSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        DefaultDirection = Direction.LEFT;
        Direction = Emitter.Direction;
        Layer = Emitter.Layer;
        CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        control.Begin(NativeSlot, Emitter.Origin);
        Sync();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }

    protected override void OnPostThink()
    {
        base.OnPostThink();
        if (Engine.FrameCounter == initializedFrame) return;
        // Sample after all weapon updates, even when a lower entity index was reused.
        control.Step(Emitter is { Alive: true } owner ? owner.Origin : Origin);
        Sync();
        if (!control.Alive) Kill();
    }

    private void Sync()
    {
        Origin = control.Origin;
        Visible = control.Visible;
        SetCurrentAnimationByName("Original", control.Image);
        Animating = false;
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
