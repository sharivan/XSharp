using Moq;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void EnteringPauseStopsEffectStreamsAndDeviceTailsWithoutSuspendingTheMusic()
    {
        var (channels, streams) = MusicChannels();
        foreach (var stream in streams)
            stream.Setup(s => s.Stop()).Callback(() => stream.Object.Playing = false);
        engine.PauseMenu = PauseMenuProfile.Custom;
        engine.PauseGame();
        engine.PauseGame(); // An already-open pause must not interrupt menu sounds again.
        for (int i = 0; i < channels.Length; i++)
        {
            Assert.Equal(i == 3, streams[i].Object.Playing);
            channels[i].Verify(s => s.StopPlayer(), i == 3 ? Times.Never() : Times.Once());
        }
        engine.ContinueGame();
        Assert.False(engine.Paused);
        for (int i = 0; i < channels.Length; i++) Assert.Equal(i == 3, streams[i].Object.Playing);
        Assert.Equal(1024, streams[3].Object.Position);
        Assert.Equal(128, streams[3].Object.LoopPoint);
        Assert.Equal(0.37f, channels[3].Object.Volume);
    }
}
