using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X3BossIntroductionsUseIndependentHistoryAndSurviveSessionRestore(bool campaign)
    {
        var room = new LevelDefinition("room", () => Stream.Null);
        GameManager manager = campaign
            ? new CampaignGameManager("campaign", [room], room.Id) { SourceGame = OriginalGame.X3 }
            : new LevelTestGameManager(room);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManX3);
        string legacy = manager.CaptureState();
        const string field = nameof(SessionContext.X3BossIntroductions);
        Assert.DoesNotContain(field, legacy);

        var ram = new byte[8192];
        foreach (byte flags in new byte[] { 4, 8, 0x10, 0x0C, 0x14, 0x18, 0x1C, 0xFF, 0xE3, 0 })
        {
            ram[0x1FB2] = flags;
            player.RestoreX3Story(ram, false);
            string saved = manager.CaptureState();
            int history = flags & 0x1C;
            Assert.Equal((X3BossIntroduction)history, manager.Context.X3BossIntroductions);
            if (history == 0) Assert.DoesNotContain(field, saved);
            Assert.Equal((flags & 64) != 0, manager.Context.X3ZeroUnavailable);
            Assert.Equal((flags & 128) != 0, manager.Context.ZSaber);
            Assert.Null(manager.Context.BitEncounter);
            Assert.Null(manager.Context.ByteEncounter);
            Assert.Null(manager.Context.VileDestroyed);
            manager.RestoreState(legacy);
            Assert.DoesNotContain(field, manager.CaptureState());
            manager.RestoreState(saved);
            Assert.Equal(saved, manager.CaptureState());
            Assert.Equal((X3BossIntroduction)history, manager.Context.X3BossIntroductions);
            var invalid = JsonNode.Parse(saved)!;
            invalid["Context"]![field] = history | 0x20;
            Assert.Throws<InvalidDataException>(() => manager.RestoreState(invalid.ToJsonString()));
            Assert.Equal(saved, manager.CaptureState());
        }
    }
}
