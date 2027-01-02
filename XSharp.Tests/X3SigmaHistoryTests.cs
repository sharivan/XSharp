using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void StageDialogueSurvivesRetriesButDoesNotConsumeCapsulesOrAnotherRun()
    {
        var room = new LevelDefinition("fusion", () => Stream.Null);
        var manager = new LevelTestGameManager(room);
        manager.OnLevelLoaded(engine, room);
        manager.CompleteX3Dialogue(engine, 0x4C);
        manager.CompleteX3Dialogue(engine, 0x0B);
        manager.RestoreState(manager.CaptureState());
        manager.OnLevelLoaded(engine, room);
        Assert.True(manager.HasSeenX3Dialogue(engine, 0x4C));
        Assert.False(manager.HasSeenX3Dialogue(engine, 0x0B));
        Assert.False(manager.HasSeenX3Dialogue(engine, 0x4A));
        manager.CompleteStage(room.Id);
        manager.OnLevelLoaded(engine, room);
        Assert.False(manager.HasSeenX3Dialogue(engine, 0x4C));
    }

    [Fact]
    public void SandboxHistorySurvivesReloadAndExpiresWithACompletedRunOrAStageChange()
    {
        var room = new LevelDefinition("final", () => Stream.Null);
        var manager = new LevelTestGameManager(room);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        manager.OnLevelLoaded(engine, room);
        var fresh = manager.CaptureState();
        manager.CompleteX3SigmaOpening(engine, kaiser: false);
        var retry = manager.CaptureState();
        manager.RestoreState(fresh);
        Assert.False(manager.HasSeenX3SigmaOpening(engine, kaiser: false));
        manager.RestoreState(retry);
        manager.OnLevelLoaded(engine, room);
        Assert.True(manager.HasSeenX3SigmaOpening(engine, kaiser: false));
        Assert.False(manager.HasSeenX3SigmaOpening(engine, kaiser: true));

        manager.CompleteX3SigmaOpening(engine, kaiser: true);
        manager.CompleteStage(room.Id);
        manager.RestoreState(manager.CaptureState());
        manager.OnLevelLoaded(engine, room);
        Assert.False(manager.HasSeenX3SigmaOpening(engine, kaiser: false));
        Assert.False(manager.HasSeenX3SigmaOpening(engine, kaiser: true));

        manager.CompleteX3SigmaOpening(engine, kaiser: false);
        manager.OnLevelLoaded(engine, new LevelDefinition("intro", () => Stream.Null));
        Assert.False(manager.HasSeenX3SigmaOpening(engine, kaiser: false));
    }

    [Fact]
    public void SigmaHistorySurvivesTheLastReserveAndLeavesNativeDialogueUnchanged()
    {
        var room = new LevelDefinition("final", () => Stream.Null);
        var campaign = new CampaignGameManager("campaign", [room], room.Id) { SourceGame = OriginalGame.X3 };
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, campaign);
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManX3);
        var native = X3BossIntroduction.All;
        campaign.Context.X3BossIntroductions = native;
        player.Lives = 1;
        string original = campaign.CaptureState();
        Assert.DoesNotContain(nameof(CampaignContext.X3SigmaIntroduced), original);
        Assert.DoesNotContain(nameof(CampaignContext.X3KaiserIntroduced), original);

        campaign.CompleteX3SigmaOpening(engine, kaiser: false);
        campaign.OnPlayerDeath(engine, player);
        Assert.Equal(0, player.Lives);
        Assert.True(campaign.HasSeenX3SigmaOpening(engine, kaiser: false));
        Assert.False(campaign.HasSeenX3SigmaOpening(engine, kaiser: true));
        string saved = campaign.CaptureState();

        // Install the same private-start marker that a partial BK2 uses.
        var movie = DemoMovieTests.SavedMovie(13, "|..|............|", new byte[8192]);
        var property = typeof(DemoController).GetProperty("ImportedStart", BindingFlags.Instance | BindingFlags.NonPublic)!;
        property.SetValue(engine.Demo, Assert.IsType<BizHawkStart>(movie.BizHawk));
        Assert.False(campaign.HasSeenX3SigmaOpening(engine, kaiser: false));
        campaign.CompleteX3SigmaOpening(engine, kaiser: true);
        campaign.OnPlayerDeath(engine, player);
        Assert.Equal(saved, campaign.CaptureState());
        property.SetValue(engine.Demo, null);

        campaign.CompleteX3SigmaOpening(engine, kaiser: true);
        Assert.True(campaign.HasSeenX3SigmaOpening(engine, kaiser: true));
        string both = campaign.CaptureState();
        campaign.RestoreState(original);
        Assert.False(campaign.HasSeenX3SigmaOpening(engine, kaiser: false));
        campaign.RestoreState(both);
        Assert.True(campaign.HasSeenX3SigmaOpening(engine, kaiser: false));
        Assert.True(campaign.HasSeenX3SigmaOpening(engine, kaiser: true));
        campaign.OnPlayerDeath(engine, player);
        Assert.False(campaign.HasSeenX3SigmaOpening(engine, kaiser: false));
        Assert.False(campaign.HasSeenX3SigmaOpening(engine, kaiser: true));
        Assert.Equal(native, campaign.Context.X3BossIntroductions);
    }
}
