using XSharp.Enemies.X2;
using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X2SeaCanthllerReviewStopsPartAttacksAndReleasesPartsBeforeRestoringGate()
    {
        Prepare(typeof(SeaCanthller));
        var body = (SeaCanthller) Spawn(typeof(SeaCanthller));
        body.PreThink();
        body.DoFrame();
        body.PostThink();
        CompleteSpawns();
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();

        var turret = engine.Entities.OfType<SeaCanthllerPart>().Single(part => part.Part == 2);
        Assert.True(turret.AcceptShots);
        Assert.Equal(3, (int) turret.ContactDamage);
        var route = body.ActiveEncounter!.Route;
        route.Attack = 2;
        body.Health = 0;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        int pose = turret.CurrentAnimation.CurrentFrame;
        for (int tick = 1; tick <= 242; tick++)
        {
            clock.SetValue(engine, (long) tick);
            // Drive the real route without dispatching the unrelated exit effects.
            var update = route.Advance(0, tick, () => 0, broken: true);
            body.Origin = route.Origin;
            turret.PreThink();
            turret.DoFrame();
            turret.PostThink();

            Assert.True(turret.IgnoreShots);
            Assert.Equal(0, (int) turret.ContactDamage);
            Assert.Equal(2, route.Attack);
            Assert.Empty(engine.Entities.OfType<SeaCanthllerProjectile>());
            Assert.Equal(pose, turret.CurrentAnimation.CurrentFrame);
            Assert.Equal(tick == 242, turret.MarkedToRemove);
            Assert.Equal(tick == 242, update.Drops != null);
            if (tick < 242)
            {
                Assert.Equal(body.PixelOrigin, turret.Origin);
                Assert.Equal(tick > 1 && (tick & 1) != 0, turret.Visible);
            }
        }
        Assert.False(route.Removed);
    }
}
