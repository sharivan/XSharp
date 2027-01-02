using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;

using static XSharp.Engine.Entities.Enemies.Bosses.Boss;

namespace XSharp.Engine.Entities.Enemies.Bosses;

public class BossHealthHUD : HealthHUD
{
    public Boss Boss
    {
        get;
        internal set;
    }

    public BossHealthHUD()
    {
        Left = BOSS_HP_LEFT;
        Image = HUDImage.BOSS;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Image = Engine.CurrentGame == Content.OriginalGame.X1 && GetAnimationByName("X1Boss") is not null
            ? HUDImage.X1_BOSS : HUDImage.BOSS;
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (Image == HUDImage.X1_BOSS && animation == BottomAnimation && Engine.RenderX1BossCap(animation, target))
            return;
        base.RenderAnimation(target, animation);
    }

    protected override void OnPostThink()
    {
        Capacity = Boss.MaxHealth;
        Value = Boss.Health;

        base.OnPostThink();
    }
}