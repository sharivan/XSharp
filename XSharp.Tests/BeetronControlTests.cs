using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(128)]
    [InlineData(144)]
    [InlineData(null)]
    public void BeetronOnlyEmitsItsCrashOnTerrainContactDuringTheCharge(int? wallX)
    {
        Prepare(typeof(Beetron));
        Floor();
        var player = Target();
        player.Origin = (123, 100);
        if (wallX is { } x)
        {
            for (int y = 64; y <= 128; y += 16)
                engine.World.ForegroundLayout.AddMap((x, y), CollisionData.SOLID);
        }

        var beetron = (Beetron) Spawn(typeof(Beetron));
        beetron.Origin = (68, 100);
        beetron.KillOnOffscreen = false;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var start = beetron.Origin;
        bool movedRight = false;
        bool rebounded = false;

        for (int frame = 0; frame < 165; frame++)
        {
            // Move X out of reach after the first crash so a second pass cannot begin.
            if (requests.Count > 0)
                player.Origin = (0, 100);
            var previous = beetron.Origin;
            beetron.PreThink();
            beetron.DoFrame();
            beetron.PostThink();
            if (frame <= 23)
                Assert.Equal(start, beetron.Origin);
            movedRight |= beetron.Origin.X > previous.X;
            rebounded |= beetron.Origin.X < previous.X;
            if (wallX is { } rightWall)
                Assert.True(beetron.CollisionBox.Right <= (FixedSingle) rightWall);
            Assert.Empty(engine.Entities.OfType<EnemyShot>());
        }

        Assert.True(movedRight);
        if (wallX == null)
        {
            Assert.Empty(requests);
            Assert.False(rebounded);
        }
        else
        {
            var cue = Assert.Single(requests);
            Assert.Equal(OriginalGame.X2, cue.Game);
            Assert.Equal(0x22, cue.Command);
            Assert.Equal("Beetron terrain impact", cue.Action);
            Assert.True(rebounded);
        }
    }

    [Fact]
    public void BeetronAlignsInHeightBeforeCommittingToTheCharge()
    {
        Prepare(typeof(Beetron));
        Floor();
        var player = Target();
        player.Origin = (160, 144);
        var beetron = (Beetron) Spawn(typeof(Beetron));
        var initial = beetron.Origin;
        for (int i = 0; i < 12; i++)
        {
            beetron.PreThink();
            beetron.DoFrame();
            beetron.PostThink();
        }
        Assert.Equal(initial.X, beetron.Origin.X);
        Assert.True(beetron.Origin.Y > initial.Y);
        Assert.Equal("Move", beetron.CurrentAnimationName);
    }
}
