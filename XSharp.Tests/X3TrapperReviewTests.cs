using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X3TrapperKeepsBothTurnHoldsAndRearmsAfterAnEmptySweep()
    {
        Prepare(typeof(Trapper));
        Floor();
        var player = Target();
        var trapper = (Trapper) Spawn(typeof(Trapper));
        var origin = trapper.Origin;
        var velocity = trapper.Velocity;
        player.Origin = origin + (80, 16);

        // The angle changes after the detection check of each listed update.
        (int Update, int Before, int After)[] turns =
        [
            (41, 16, 17), (59, 17, 18), (148, 18, 17), (160, 17, 16),
            (178, 16, 15), (196, 15, 14), (285, 14, 15), (297, 15, 16)
        ];
        foreach (var (update, before, after) in turns)
        {
            AdvanceX3Trapper(trapper, update - 1 - trapper.ControllerAge);
            Assert.Equal(before, trapper.ScanAngle);
            AdvanceX3Trapper(trapper, 1);
            Assert.Equal(after, trapper.ScanAngle);
            Assert.False(trapper.AlarmTriggered);
        }

        AdvanceX3Trapper(trapper, 365 - trapper.ControllerAge);
        Assert.Equal("Move", trapper.CurrentAnimationName);
        AdvanceX3Trapper(trapper, 1);
        Assert.Equal("Idle", trapper.CurrentAnimationName);
        player.Origin = origin + (0, 48);
        AdvanceX3Trapper(trapper, 95);
        Assert.Equal("Idle", trapper.CurrentAnimationName);
        Assert.False(trapper.AlarmTriggered);
        AdvanceX3Trapper(trapper, 1);
        Assert.Equal("Move", trapper.CurrentAnimationName);
        Assert.False(trapper.AlarmTriggered);
        AdvanceX3Trapper(trapper, 1);
        Assert.True(trapper.AlarmTriggered);
        Assert.Equal(463, trapper.ControllerAge);
        Assert.Equal(origin, trapper.Origin);
        Assert.Equal(velocity, trapper.Velocity);
    }

    [Theory]
    [InlineData(0x00, 48, 8)]
    [InlineData(0x01, 48, 6)]
    [InlineData(0x02, 48, 4)]
    [InlineData(0x80, -48, 8)]
    [InlineData(0x81, -48, 6)]
    [InlineData(0x82, -48, 4)]
    public void X3TrapperWaitsForThePlacementAlarmAndRecoveryBeforeDetectingAgain(ushort subtype, int dy, int duration)
    {
        var definition = Prepare(typeof(Trapper));
        Floor();
        var player = Target();
        var trapper = Assert.IsType<Trapper>(ContentEnemyRegistration.Create(engine, definition, subtype, (128, 128)));
        trapper.Spawn();
        trapper.NotifySpawn();
        trapper.PostSpawn();
        player.Origin = trapper.Origin + (0, dy);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;

        AdvanceX3Trapper(trapper, 1);
        Assert.True(trapper.AlarmTriggered);
        Assert.Equal(0x2E, Assert.Single(cues).Command);
        AdvanceX3Trapper(trapper, duration - 1);
        Assert.Equal("Attack", trapper.CurrentAnimationName);
        AdvanceX3Trapper(trapper, 1);
        Assert.Equal("Idle", trapper.CurrentAnimationName);
        AdvanceX3Trapper(trapper, 149);
        Assert.Equal("Idle", trapper.CurrentAnimationName);
        Assert.True(trapper.AlarmTriggered);
        AdvanceX3Trapper(trapper, 1);
        Assert.Equal("Move", trapper.CurrentAnimationName);
        Assert.False(trapper.AlarmTriggered);
        Assert.Single(cues);

        AdvanceX3Trapper(trapper, 1);
        Assert.True(trapper.AlarmTriggered);
        Assert.Equal("Attack", trapper.CurrentAnimationName);
        Assert.Equal(2, cues.Count);
        Assert.Equal(0x2E, cues[1].Command);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    private static void AdvanceX3Trapper(Trapper trapper, int count)
    {
        for (int i = 0; i < count; i++)
        {
            trapper.PreThink();
            trapper.DoFrame();
            trapper.PostThink();
        }
    }
}
