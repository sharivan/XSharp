using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(OriginalGame.X3, null, (byte)0)]
    [InlineData(null, OriginalGame.X3, (byte)0)]
    [InlineData(OriginalGame.X2, OriginalGame.X3, null)]
    [InlineData(null, null, null)]
    public void DopplerMenuHasAnInitialVileOutcomeOnlyInANativeX3Campaign(
        OriginalGame? source, OriginalGame? nativeExit, byte? expected)
    {
        var room = new LevelDefinition("room", () => Stream.Null);
        var manager = new CampaignGameManager("campaign", [room], room.Id)
        {
            SourceGame = source, NativeExitGame = nativeExit
        };
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        Assert.Equal(expected, engine.X3StoryProgress);
        manager.Context.VileDestroyed = false;
        Assert.Equal((byte)0x20, engine.X3StoryProgress);
        manager.Context.VileDestroyed = true;
        Assert.Equal((byte)0x30, engine.X3StoryProgress);
        var direct = new LevelTestGameManager(room);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, direct);
        Assert.Null(engine.X3StoryProgress);
    }
}
