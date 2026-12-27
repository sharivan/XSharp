using XSharp.Engine.Graphics;

namespace XSharp.Engine.Entities.Effects;

public sealed class X1LemonImpact : SpriteEffect, IX1SmallPoolEffect
{
    public int NativeSlot { get; set; } = -1;
    public override bool InitializeInCurrentUpdate => true;

    public ushort SourceShot { get; private set; }

    // $81:A2C4 calls $84:A524 before the shot slot is freed. The impact
    // inherits the small slot's fractions, not the contacting shot's.
    internal static void Emit(XSharp.Math.Fixed.Geometry.Vector contact, ushort source)
    {
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot)
            return;
        X1LemonImpact impact = Engine.Entities.Create<X1LemonImpact>();
        if (impact == null)
            return;
        impact.Origin = contact;
        impact.NativeSlot = slot;
        impact.SourceShot = source;
        Engine.RetainX1SmallEffectPosition(impact, slot);
        if (source != 0 && Engine.UseOriginalObjectSlots && Engine.CurrentGame == Content.OriginalGame.X1)
        {
            var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1928, 32, 31).Pool;
            pool.WriteRetainedWord(impact.Index, 0x1A, source);
            pool.WriteRetainedByte(impact.Index, 0x1E, 0x78); // $81:F01A, shared by the $09 variants.
        }
        impact.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT; // $81:F00C clears the flip for $09/01.
        SpriteSheetName = "X Weapons";
        SetAnimationNames(Engine.PlayerBuster.Sequence("LemonShotExplode"));
    }

    // $09 displays 0,0,0,0,1,1,2. Preserve the animation end callback
    // and the seventh update's removal request independently of presentation.
    protected override void RenderAnimation(IRenderTarget target, Animation animation)
        => animation.RenderFrame(target, (int)FrameCounter);

    protected override void OnAnimationEnd(Animation animation)
    {
        base.OnAnimationEnd(animation);
        KillOnNextFrame();
    }
}
