using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(0x00)]
    [InlineData(0x40)]
    [InlineData(0x80)]
    [InlineData(0xC0)]
    public void ZeroAndTheSaberAreIndependentSessionBits(byte flags)
    {
        var room = new LevelDefinition("room", () => Stream.Null);
        var manager = new CampaignGameManager("campaign", [room], room.Id)
        {
            SourceGame = OriginalGame.X3
        };
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        string legacy = manager.CaptureState();
        Assert.DoesNotContain(nameof(SessionContext.X3ZeroUnavailable), legacy);
        manager.Context.X3ZeroUnavailable = (flags & 64) != 0;
        manager.Context.ZSaber = (flags & 128) != 0;
        string saved = manager.CaptureState();
        manager.Context.X3ZeroUnavailable = !manager.Context.X3ZeroUnavailable;
        manager.Context.ZSaber = !manager.Context.ZSaber;
        manager.RestoreState(saved);
        Assert.Equal((flags & 64) != 0, engine.X3ZeroUnavailable);
        Assert.Equal((flags & 128) != 0, manager.Context.ZSaber);
        Assert.Equal(saved, manager.CaptureState());
        manager.RestoreState(legacy);
        Assert.False(engine.X3ZeroUnavailable);
        Assert.False(manager.Context.ZSaber);
    }
}
