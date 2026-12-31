using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void InitializeSeaCanthllerParts(SeaCanthller body)
    {
        // Run the two distinct body visits even in these direct, unbounded
        // fixtures. The claim pass itself cannot integrate the first step.
        var start = body.Origin;
        for (int visit = 0; visit < 2; visit++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
            CompleteSpawns();
            Assert.Equal(start, body.Origin);
            Assert.Equal(visit * 8, engine.Entities.OfType<SeaCanthllerPart>().Count());
        }
    }

    [Fact]
    public void SeaCanthllerRetiresOnlySurvivingPartsAfterRestoringAVacatedSlot()
    {
        Prepare(typeof(SeaCanthller));
        var body = (SeaCanthller) Spawn(typeof(SeaCanthller));
        InitializeSeaCanthllerParts(body);

        var encounter = body.ActiveEncounter!;
        var parts = engine.Entities.OfType<SeaCanthllerPart>().ToArray();
        Assert.Equal(8, parts.Length);
        int freed = parts[0].Index;
        parts[0].Kill();
        engine.Entities.Remove(parts[0]);
        var replacement = engine.Entities.Create<LogicalTimer>().Target;
        Assert.Equal(freed, replacement.Index);

        // Replay the saved links without depending on a renderer or a particular map.
        var links = (List<EntityReference<SeaCanthllerPart>>) typeof(SeaCanthllerEncounter)
            .GetField("parts", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .GetValue(encounter)!;
        using var stream = new MemoryStream();
        using var serializer = new EngineBinarySerializer(stream);
        serializer.WriteList<EntityReference<SeaCanthllerPart>>(links);
        links.Clear();
        stream.Position = 0;
        serializer.ReadList<EntityReference<SeaCanthllerPart>>(links);
        Assert.Equal(8, links.Count);
        Assert.Single(links, link => link is null);

        body.Kill();
        Assert.True(encounter.MarkedToRemove);
        Assert.All(parts.Skip(1), part => Assert.True(part.MarkedToRemove));
        Assert.Same(replacement, engine.Entities.GetReferenceTo(freed).Target);
        Assert.False(replacement.MarkedToRemove);
    }

    [Fact]
    public void X2SeaCanthllerReviewStopsPartAttacksAndReleasesPartsBeforeRestoringGate()
    {
        Prepare(typeof(SeaCanthller));
        var body = (SeaCanthller) Spawn(typeof(SeaCanthller));
        InitializeSeaCanthllerParts(body);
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
