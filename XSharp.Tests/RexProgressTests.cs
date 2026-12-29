using XSharp.Engine.Content;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(OriginalGame.X3, 0x40, 0x00, true)]
    [InlineData(OriginalGame.X3, 0xC0, 0x00, true)]
    [InlineData(OriginalGame.X3, 0x80, 0x40, false)]
    [InlineData(OriginalGame.X3, 0x3F, 0xFF, false)]
    [InlineData(OriginalGame.X2, 0x40, 0x00, false)]
    public void OnlyTheCurrentX3StoryFlagCanSkipTheRexPartner(OriginalGame game,
        byte status, byte progress, bool skip)
    {
        Assert.False(engine.X3ZeroUnavailable);
        var ram = new byte[8192];
        ram[0x1FB2] = status;
        ram[0x1FD8] = progress;
        var demo = BeginX3PauseReturn(ram, 10, game);
        Assert.Equal(skip, engine.X3ZeroUnavailable);
        demo.StopPlayback();
        Assert.False(engine.X3ZeroUnavailable);
    }
}
