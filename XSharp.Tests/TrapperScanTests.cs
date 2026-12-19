using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 0, 80, true)]
    [InlineData(1, 0, 95, true)]
    [InlineData(1, 0, 96, false)]
    [InlineData(2, 0, 63, true)]
    [InlineData(2, 0, 64, false)]
    [InlineData(0, 80, 16, false)]
    [InlineData(0x80, 0, -80, true)]
    [InlineData(0x80, 0, 80, false)]
    public void TrapperAlarmsOnlyInItsFacingSectorAndPlacementRange(int subtype, int dx, int dy, bool detects)
    {
        var definition = Prepare(typeof(Trapper));
        Floor();
        var player = Target();
        var trapper = Assert.IsType<Trapper>(ContentEnemyRegistration.Create(engine, definition, (ushort) subtype, (100, 100)));
        trapper.Spawn();
        trapper.NotifySpawn();
        trapper.PostSpawn();
        player.Origin = trapper.Origin + (dx, dy);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        for (int i = 0; i < 120; i++)
        {
            trapper.PreThink();
            trapper.DoFrame();
            trapper.PostThink();
        }

        Assert.Equal(detects, trapper.AlarmTriggered);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        if (!detects)
        {
            Assert.Empty(requests);
            return;
        }
        var cue = Assert.Single(requests);
        Assert.Equal(OriginalGame.X3, cue.Game);
        Assert.Equal(0x2E, cue.Command);
        Assert.Equal("Trapper alarm", cue.Action);
    }

    [Fact]
    public void TrapperCanDetectADiagonalTargetWhenTheSweepReachesItsSector()
    {
        Prepare(typeof(Trapper));
        Floor();
        var player = Target();
        var trapper = (Trapper) Spawn(typeof(Trapper));
        player.Origin = trapper.Origin + (20, 80); // Native selector returns 0F.

        for (int i = 0; i < 120 && trapper.ScanAngle != 15; i++)
        {
            trapper.PreThink();
            trapper.DoFrame();
            trapper.PostThink();
        }
        // The right sweep and center crossing take longer than 120 updates.
        Assert.False(trapper.AlarmTriggered);
        for (int i = 0; i < 75 && !trapper.AlarmTriggered; i++)
        {
            trapper.PreThink();
            trapper.DoFrame();
            trapper.PostThink();
        }
        Assert.True(trapper.AlarmTriggered);
        Assert.Equal(15, trapper.ScanAngle);
    }
}
