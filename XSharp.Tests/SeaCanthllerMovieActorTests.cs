using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void MovieSceneSeaCanthllerReportsTheLivePartOwnerAndNeverAllocatesOnRead()
    {
        var dispatcher = StartSeaCanthllerPool(0);
        var body = (SeaCanthller) Spawn(typeof(SeaCanthller));
        var encounter = body.ActiveEncounter!;
        encounter.Advance(313, false);
        CompleteSpawns();
        var part = Assert.Single(engine.Entities.OfType<SeaCanthllerPart>(), p => p.Part == 1);
        int count = engine.Entities.Count;
        ushort seed = engine.RNG.Value;
        for (int read = 0; read < 2; read++)
        {
            var result = X2MovieActor(part, dispatcher);
            Assert.Equal("enemy", result.GetProperty("pool").GetString());
            Assert.Equal(0x2A, result.GetProperty("dispatch").GetInt32());
            Assert.Equal(0x0ED8, result.GetProperty("ownedSlots")[0].GetInt32());
            var state = result.GetProperty("controller");
            Assert.Equal(1, state.GetProperty("subtype").GetInt32());
            Assert.Equal(0x0D18, state.GetProperty("owner").GetInt32());
            Assert.True(state.GetProperty("initialized").GetBoolean());
            Assert.Equal(2, state.GetProperty("animationFrame").GetInt32());
            Assert.Equal(16, state.GetProperty("animationRemaining").GetInt32());
            Assert.Equal(0xCBF9, state.GetProperty("animationScript").GetInt32());
            Assert.Equal(JsonValueKind.Null, state.GetProperty("sweepPhase").ValueKind);
            var route = X2MovieActor(body, dispatcher).GetProperty("controller");
            Assert.Equal(0, route.GetProperty("attack").GetInt32());
            Assert.Equal(0, route.GetProperty("attackCooldown").GetInt32());
            Assert.Equal(0, route.GetProperty("cursor").GetInt32());
        }
        Assert.Equal(count, engine.Entities.Count);
        Assert.Equal(seed, engine.RNG.Value);
        Assert.Empty(engine.Entities.OfType<SeaCanthllerSearchlight>());
        dispatcher.ReleaseEnemySlot(body);
        var unbound = X2MovieActor(part, dispatcher).GetProperty("controller");
        Assert.Equal(JsonValueKind.Null, unbound.GetProperty("owner").ValueKind);
        dispatcher.ReleaseEnemySlot(part);
        Assert.Equal(JsonValueKind.Null, X2MovieActor(part, dispatcher).ValueKind);
    }

    [Fact]
    public void MovieSceneSeaCanthllerPreservesAnUninitializedReservationDuringTheGraphicsWait()
    {
        _ = ObserveX2Graphics(3);
        var dispatcher = StartSeaCanthllerPool(0);
        engine.NotifyX2ObjectGraphicsRequest(0);
        var body = (SeaCanthller) Spawn(typeof(SeaCanthller));
        body.ActiveEncounter!.Advance(313, false);
        CompleteSpawns();
        foreach (var part in engine.Entities.OfType<SeaCanthllerPart>())
        {
            var state = X2MovieActor(part, dispatcher).GetProperty("controller");
            Assert.False(state.GetProperty("initialized").GetBoolean());
            Assert.Equal(JsonValueKind.Null, state.GetProperty("animationScript").ValueKind);
            Assert.Equal(0x0D18, state.GetProperty("owner").GetInt32());
        }
        Assert.True(engine.X2ObjectGraphicsBusy);
    }
}
