using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;

namespace XSharp.Engine.Entities.Effects;

// X3 $01:F4DE, effect 09/01. Selector 1 advances on creation and
// retires with one tick left on the marker, displaying 4/2/1 ticks.
public sealed class X3WeaponImpact : SpriteEffect
{
    [Precache] internal new static void Precache() => Engine.PrecacheX3WeaponEffects();

    public SnesObjectSlot NativeSlot { get; set; }
    public override bool InitializeInCurrentUpdate => true;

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
        CheckCollisionWithSolidSprites = KillOnOffscreen = false;
    }

    protected override void OnAnimationEnd(Animation animation)
    {
        base.OnAnimationEnd(animation);
        KillOnNextFrame();
    }

    protected override void OnDeath()
    {
        if (NativeSlot.Address != 0)
            SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        NativeSlot = default;
        base.OnDeath();
    }
}
