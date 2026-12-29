using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3DopplerBackgroundTests
{
    [Fact]
    public void ACheckpointWithoutCrossingsStillInstallsItsOwnBackgroundMode()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(13, 0, levelTest: true);
        var engine = stage.Game;
        var checkpoint = engine.CurrentCheckpoint;
        Assert.Equal(new Vector(256, 3584), checkpoint.CameraPos);
        Assert.Equal(new Vector(-128, -3072), checkpoint.ForceBackground);
        Assert.Equal(new Vector(0, 512), checkpoint.BackgroundPos);
        stage.Tick();
        var follow = Assert.Single(engine.Entities.OfType<BackgroundFollow>());
        Assert.Equal(BackgroundFollowMode.HalfX, follow.Mode);
        Assert.Equal(checkpoint.ForceBackground, follow.Offset);
        Assert.Equal(checkpoint.BackgroundPos, follow.BackgroundCameraPosition);

        // $00:E0C6, $00:E1B6. Small steps exercise both axes without a
        // discontinuity that would take the independent tracking limiter.
        var background = follow.BackgroundCameraPosition;
        void Check(int x, int y)
        {
            background = BackgroundFollow.Advance(background, (x, y), follow.Offset, follow.Mode);
            Assert.Equal(new Vector((x >> 1) - 128, y - 3072), background);
        }
        for (int x = 256; x <= 1792; x += 16) Check(x, 3584);
        for (int y = 3582; y >= 2560; y -= 2) Check(1792, y);
        Assert.Equal(new Vector(768, -512), background);
    }
}
