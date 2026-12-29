using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(2, true)]
    public void X2IntroOnlyTheRideSuppressesTheOpeningBanner(ushort checkpoint, bool draws)
    {
        using var graphics = new StageGraphics(engine);
        var (player, _) = PrepareIntroRide(checkpoint);
        var opening = engine.ReadyHUD;
        // The first 34 visits include the delay and the first visible
        // cell of an ordinary stage arrival. Camera control stays active.
        for (int i = 0; i < 35; i++)
        {
            AdvanceIntroClock();
            opening.PreThink();
            opening.DoFrame();
            opening.PostThink();
            AdvanceIntroActors();
            Assert.Equal(draws, opening.Visible);
            Assert.False(player.Alive);
        }
        Assert.Equal(checkpoint == 0 ? 136 : 0,
            engine.Camera.Left.Floor() - engine.CurrentCheckpoint.CameraPos.X.Floor());
    }

    [Fact]
    public void X2IntroRecoversTheStandardBannerIfTheRideOwnerExits()
    {
        using var graphics = new StageGraphics(engine);
        var (_, owner) = PrepareIntroRide(0);
        var opening = engine.ReadyHUD;
        Assert.False(opening.Visible);
        owner.Kill();
        opening.PreThink();
        opening.DoFrame();
        opening.PostThink();
        Assert.True(opening.Visible);
        Assert.True(opening.Animating);
        Assert.Null(opening.Arrival);
    }

    [Fact]
    public void X2IntroRiderCellsFaceRightUsingTheSamePivotsAsTheHardwareParts()
    {
        using var graphics = new StageGraphics(engine);
        PrepareIntroRide(0);
        var sheet = engine.GetSpriteSheetByName(X2IntroBike.RiderSheet);
        // The rider is attached to X, whose default direction differs
        // from that of the vehicle. H-flip includes each OBJ's width.
        int[] left = [-17, -18, -19, -11, -1, -10, -16];
        int[] top = [-29, -33, -36, -19, -25, -26, -24];
        for (int i = 0; i < left.Length; i++)
        {
            var bounds = sheet.GetFrame(i).BoundingBox;
            Assert.Equal((left[i], top[i]), (bounds.Left.Floor(), bounds.Top.Floor()));
        }
    }
}
