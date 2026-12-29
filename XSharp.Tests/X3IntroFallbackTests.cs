using XSharp.Enemies.X3;
using XSharp.Engine.Entities.Logical;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3IntroFallbackTests
{
    [Fact]
    public void AuthoredCameraSettingsAndMissingArrivalKeepTheExistingPan()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(0, 0);
        var engine = stage.Game;
        stage.Tick();
        var scene = Assert.Single(engine.Entities.OfType<X3IntroScene>());
        var pan = Assert.Single(engine.Entities.OfType<CameraIntro>());
        Assert.True(scene.Alive);
        Assert.True(pan.Alive);
        Assert.Null(scene.Flight);

        pan.PixelsPerFrame = 3;
        Assert.True(pan.TryBegin());
        Assert.True(pan.Playing);
        Assert.Null(scene.Flight);
        pan.PixelsPerFrame = 2;
        pan.AllowSkip = false;
        Assert.True(pan.TryBegin());
        Assert.Null(scene.Flight);

        // A removed provider is absent from arbitration, just as in a
        // host without the optional X3 module.
        scene.Kill();
        pan.AllowSkip = true;
        Assert.True(pan.TryBegin());
        Assert.True(pan.Playing);
        Assert.Null(scene.Flight);
    }
}
