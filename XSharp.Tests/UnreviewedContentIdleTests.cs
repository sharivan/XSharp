using System.Text.Json;
using XSharp.Enemies.Common;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    public static IEnumerable<object[]> UnreviewedActors => Actors.Where(row =>
        ((Type) row[0]).GetProperty(nameof(ContentEnemy.UsesGenericController))!.DeclaringType == typeof(ContentEnemy));

    [Fact]
    public void TheDocumentedIdleInventoryMatchesTheActualControllerPolicy()
    {
        using var policy = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "generic-idle-policy.json")));
        var names = policy.RootElement.GetProperty("idleActors").EnumerateArray().Select(n => n.GetString()).Order().ToArray();
        var validation = policy.RootElement.GetProperty("validation");
        Assert.Equal(names.Length, policy.RootElement.GetProperty("idleActorCount").GetInt32());
        Assert.Equal(names.Length, validation.GetProperty("idleActorCount").GetInt32());
        Assert.Equal(Actors.Count(), validation.GetProperty("runtimeActorVariants").GetInt32());
        Assert.Equal(names, UnreviewedActors.Select(r => ((Type) r[0]).FullName).Order());
    }

    [Theory, MemberData(nameof(UnreviewedActors))]
    public void UnreviewedExtractedActorsStayIdleWithNoMovementAttackGrowthOrCapture(Type type)
    {
        PrepareFamily(type, []);
        Floor();
        Target();
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var actor = Spawn(type);
        actor.KillOnOffscreen = false;
        Assert.True(actor.UsesGenericController);
        Vector origin = actor.Origin;
        actor.LaunchVelocity = (3, -4);
        actor.Velocity = (3, -4);
        for (int frame = 0; frame < 240; frame++)
        {
            engine.Player.Origin = origin + (frame < 120 ? 48 : -48, 0);
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
            CompleteSpawns();
            Assert.Equal(origin, actor.Origin);
            Assert.Equal(Vector.NULL_VECTOR, actor.Velocity);
            Assert.Equal("Idle", actor.CurrentAnimationName);
            Assert.False(engine.Player.InputLocked);
            Assert.Empty(engine.Entities.OfType<EnemyShot>());
            Assert.Single(engine.Entities.OfType<ContentEnemy>());
        }
        Assert.Empty(requests);
        Assert.Equal(240, actor.ControllerAge);
        Assert.False(actor.MarkedToRemove);
    }
}
