using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Crusher PrepareCrusher()
    {
        Prepare(typeof(Crusher));
        PrepareEnemyExplosion();
        Floor();
        Target().NoClip = true;
        for (int x = 0; x < 512; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 192), (CollisionData) 53);
        var carrier = (Crusher) Spawn(typeof(Crusher));
        carrier.KillOnOffscreen = false;
        CompleteSpawns();
        foreach (var head in engine.Entities.OfType<CrusherHead>())
            head.KillOnOffscreen = false;
        return carrier;
    }
    private void StepCrusher(int frame)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long) frame);
        foreach (var sprite in engine.Entities.OfType<Sprite>().Where(s => s.Alive && !s.MarkedToRemove).OrderBy(s => s.ControllerPriority).ToArray())
        {
            if (sprite is Player)
                continue;
            sprite.PreThink();
            sprite.DoFrame();
            sprite.PostThink();
        }
        CompleteSpawns();
    }
    [Fact]
    public void CrusherLiveCarrierCreatesOneIndependentHeadAndSevenSilentOwnFrameLinks()
    {
        var body = PrepareCrusher();
        var head = Assert.Single(engine.Entities.OfType<CrusherHead>());
        Assert.Same(body.Motion, head.Motion);
        Assert.True(head.ControllerPriority < body.ControllerPriority);
        Assert.Equal(4, body.Health.Floor());
        Assert.Equal(4, head.Health.Floor());
        for (int i = 1; i < 250 && !body.Motion.ChainsPresent; i++)
        {
            StepCrusher(i);
            Assert.Equal(body.Motion.BodyOrigin, body.Origin);
            Assert.Equal(body.Motion.HeadOrigin, head.Origin);
        }
        Assert.True(body.Motion.ChainsPresent);
        Assert.Equal(15, head.CurrentAnimation.CurrentFrame);
        var links = engine.Entities.OfType<CrusherChain>().Where(e => e.Alive && !e.MarkedToRemove).ToArray();
        Assert.Equal(7, links.Length);
        Assert.All(links, p => { Assert.Same(body.Motion, p.Motion); Assert.Equal(16, p.CurrentAnimation.CurrentFrame); Assert.Equal(Crusher.Data.Key, p.SpriteSheetName); });
        Assert.Empty(engine.Entities.OfType<XSharp.Enemies.Common.EnemyShot>());
        Assert.All(engine.Entities.OfType<CrusherBurst>(), p => Assert.InRange(p.CurrentAnimation.CurrentFrame, 12, 14));
    }
    [Fact]
    public void CrusherCarrierLethalHitDefersItsOwnDeathAndActivatesTheSurvivingHead()
    {
        var body = PrepareCrusher();
        var head = Assert.Single(engine.Entities.OfType<CrusherHead>());
        engine.Player.Hurt(body, 4);
        Assert.Equal(0, body.Health.Floor());
        Assert.False(body.MarkedToRemove);
        Assert.Equal(6, body.Motion.BodyPhase);
        Assert.Equal(8, head.Motion.HeadPhase);
        Assert.True(head.Alive);
        Assert.Equal(4, head.Health.Floor());
        for (int tick = 1; tick <= 100 && !head.MarkedToRemove; tick++)
            StepCrusher(tick);
        Assert.True(head.MarkedToRemove || !head.Alive);
        Assert.False(head.Motion.ChainsPresent);
    }
}
