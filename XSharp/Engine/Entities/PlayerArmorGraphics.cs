using XSharp.Engine.Graphics;

namespace XSharp.Engine.Entities;

public partial class Player
{
    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (!Engine.RenderPlayerArmor(animation,target)) base.RenderAnimation(target,animation);
    }
}
