using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void MovieSceneX2WaterReportsOnlyTheLiveBandAndBreathWithoutMovingEither()
    {
        var player = PrepareX2BreathImport();
        engine.RestoreX2WaterEffects(X2BreathStart());
        var marker = Assert.Single(engine.Entities.OfType<X2WaterBand>());
        var bubble = Assert.Single(engine.Entities.OfType<X3WaterSplash>(), b => b.CameraEventSlotAddress == 0x1878);
        var view = new MovieSceneActors.Frame(engine);
        Assert.Equal(0x1838, Assert.Single(view.OwnedSlots(marker)));
        Assert.Equal(0x1878, Assert.Single(view.OwnedSlots(bubble)));
        var settings = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        for (int i = 0; i < 2; i++)
        {
            var band = JsonSerializer.SerializeToElement(view.State(marker), settings);
            Assert.Equal(0x20, band.GetProperty("dispatch").GetInt32());
            Assert.Equal(626, band.GetProperty("waterReference").GetInt32());
            var effect = JsonSerializer.SerializeToElement(view.State(bubble), settings);
            Assert.Equal(0x0C, effect.GetProperty("dispatch").GetInt32());
            Assert.Equal(3, effect.GetProperty("selector").GetInt32());
            Assert.Equal(16, effect.GetProperty("breathPhase").GetInt32());
        }
        Assert.Equal(FixedSingle.FromPixelsAndSubPixels(650, 64), bubble.Origin.Y);
        Assert.Equal(626, player.WaterReference);
        for (int i = 0; i < 5; i++)
            bubble.AdvanceSplash();
        Assert.Equal(1, JsonSerializer.SerializeToElement(view.State(bubble), settings)
            .GetProperty("breathPhase").GetInt32());
        Assert.Null(MovieSceneActors.Describe(OriginalGame.X2, new X3WaterSplash { Selector = 2 }));
        player.X2WaterActive = false;
        Assert.Null(view.State(marker));
    }
}
