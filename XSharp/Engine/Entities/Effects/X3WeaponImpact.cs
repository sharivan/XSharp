using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;

namespace XSharp.Engine.Entities.Effects;

// X3 $01:F4DE, effect 09/01. Selector 1 advances on creation and
// retires with one tick left on the marker, displaying 4/2/1 ticks.
public sealed class X3WeaponImpact : SpriteEffect
{
    [Precache] internal new static void Precache() => Engine.PrecacheX3WeaponEffects();

    public SnesObjectSlot NativeSlot { get; set; }
    // $01:F4F5 uses the first list. Resolve ties in small-pool order.
    protected override byte? OriginalObjectQueue => Engine?.CurrentGame == Content.OriginalGame.X3
        ? (byte)0xFF : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(NativeSlot.Address);
    internal bool AfterCamera { get; set; }
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => AfterCamera;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.X3WeaponEffects;
        SetAnimationNames("Impact");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Origin = NativeSlot.ApplyFractions(Origin);
        // $02:D928 leaves +$12 for the next occupant. An uninitialized
        // reservation never reaches the write.
        if (NativeSlot.Address != 0 && OriginalObjectQueue is byte queue)
            SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.WriteRetainedByte(Index, 0x12, queue);
        CheckCollisionWithSolidSprites = KillOnOffscreen = false;
    }

    protected override void OnPostRender()
    {
        // A late spawn already carries the first visible tick. Count it
        // once before advancing the 4/2/1 sequence on subsequent updates.
        if (FrameCounter != 0) base.OnPostRender();
    }

    protected override void OnAnimationEnd(Animation animation)
    {
        base.OnAnimationEnd(animation);
        Kill();
    }

    protected override void OnDeath()
    {
        if (NativeSlot.Address != 0)
            SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        NativeSlot = default;
        base.OnDeath();
    }
}
