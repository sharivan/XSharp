using System.Text.Json;
using XSharp.Enemies.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void CroakerCameraTraceReportsTheCompanionOnlyWhileItOwnsANativeSlot()
    {
        var body = AdmitCroaker();
        TickCroaker(body, 2);
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        var child = Assert.Single(engine.Entities.OfType<CroakerHopperCompanion>());
        FinishSpawn(child);
        var before = (body.Origin, child.Origin, body.Action, engine.RNG.Value);
        var actor = X2MovieActor(child, dispatcher);
        Assert.Equal(0x0D58, actor.GetProperty("ownedSlots")[0].GetInt32());
        Assert.Equal("enemy", actor.GetProperty("pool").GetString());
        Assert.Equal(0x18, actor.GetProperty("dispatch").GetInt32());
        Assert.Equal(before, (body.Origin, child.Origin, body.Action, engine.RNG.Value));

        child.Kill();
        Assert.Equal(JsonValueKind.Null, X2MovieActor(child, dispatcher).ValueKind);
    }
}
