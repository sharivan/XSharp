using System.Text.Json;
using XSharp.Enemies.X1;
using XSharp.Engine.Demos;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void IntroPortraitMovieStateObservesTheWaitingOwnerAndTheFirstCue()
    {
        PrepareEventSpawning();
        PrepareSupport();
        engine.UseOriginalObjectSlots = true;
        var slots = RoadAttackerCarrier.EnemySlots(engine);
        var portrait = engine.Entities.Create<IntroDialoguePortrait>().Target;
        Assert.True(slots.TryReserveUntilDeath(portrait, out var slot));
        portrait.Begin(IntroSpeaker.Captor, slot);
        engine.spawnedEntities.Remove(portrait);
        FinishSpawn(portrait);

        JsonElement Observe()
        {
            var frame = new MovieSceneActors.Frame(engine);
            Assert.Equal(slot.Address, Assert.Single(frame.OwnedSlots(portrait)));
            return JsonSerializer.SerializeToElement(frame.State(portrait), JsonSerializerOptions.Web);
        }
        var waiting = Observe();
        Assert.Equal(1, waiting.GetProperty("speaker").GetInt32());
        Assert.Equal(0, waiting.GetProperty("phase").GetInt32());
        Assert.Equal(JsonValueKind.Null, waiting.GetProperty("script").ValueKind);
        Assert.False(portrait.Visible);

        portrait.Advance(1, true, true);
        var shown = Observe();
        Assert.Equal(1, shown.GetProperty("phase").GetInt32());
        var script = shown.GetProperty("script");
        Assert.Equal(4, script.GetProperty("image").GetInt32());
        Assert.Equal(8, script.GetProperty("remaining").GetInt32());
        Assert.Equal(0xD84D, script.GetProperty("cursor").GetInt32());
        Assert.Equal(128, script.GetProperty("flags").GetInt32());
        Assert.True(portrait.Visible);
        Assert.Equal(4, portrait.CurrentAnimation.CurrentFrame);
    }
}
