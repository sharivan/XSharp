using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3ChargeParticleHostTests
{
    [BizHawkCaptureTheory("XSHARP_TEST_MOVIES")]
    [InlineData("Catfish Stage (climbing to body armor)", 1352, 1631, 3, 3, false)]
    [InlineData("Catfish Stage (heart tank)", 1542, 1375, 2, 18, true)]
    public void AChargedStartImportsTheOccupiedEffectAtItsExistingAge(string title, int x, int y,
        int family, int image, bool right)
    {
        var movie = Bk2MovieFile.Read(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!,
            title + ".bk2"));
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var engine = stage.Game;
        MovieSceneTrace.WaitForStand(engine, 1200);
        engine.Demo.StartPartialPlayback(movie);
        try
        {
            Assert.Equal(0, engine.Demo.Position);
            var effect = Assert.IsType<ChargingEffect>(engine.Player.ChargingEffect);
            Assert.Equal(0x0B48, effect.CameraEventSlotAddress);
            Assert.Equal(new Vector(x, y), effect.Origin);
            Assert.Equal(right, effect.Direction == Direction.RIGHT);
            Assert.Equal(family, effect.NativeParticleStage);
            Assert.Equal(image, effect.NativeParticleImage);
            Assert.Null(effect.Parent);
            var slots = SnesObjectPoolController.GetOrCreate(engine, 0x0B48, 32, 12);
            Assert.Equal(11, slots.Pool.FreeCount);
            Assert.True(slots.Pool.TryGetOwnedSlot(effect.Index, out var occupied));
            Assert.Equal(0x0B48, occupied.Address);
            engine.AdvanceMovieLogic();
            Assert.Same(effect, engine.Player.ChargingEffect);
            Assert.Equal((image + 1) % 22, effect.NativeParticleImage);
        }
        finally
        {
            engine.Demo.StopPlayback();
        }
    }
}
