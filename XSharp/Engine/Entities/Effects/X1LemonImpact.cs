using XSharp.Engine.Graphics;

namespace XSharp.Engine.Entities.Effects;

internal sealed class X1LemonImpact : SpriteEffect, IX1SmallPoolEffect
{
    public int NativeSlot { get; set; } = -1;
    public override bool InitializeInCurrentUpdate => true;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X Weapons";
        SetAnimationNames(Engine.PlayerBuster.Sequence("LemonShotExplode"));
    }

    protected override void OnAnimationEnd(Animation animation)
    {
        base.OnAnimationEnd(animation);
        KillOnNextFrame();
    }
}
