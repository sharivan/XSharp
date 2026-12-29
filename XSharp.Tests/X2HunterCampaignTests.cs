using System.Text.Json.Nodes;
using XSharp.Engine.Games;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2HunterCampaignTests
{
    private static X2StageCampaign Selection()
    {
        var progress = X2SelectedStageTests.Select(X2SelectedStageTests.Progress());
        return progress.PrepareStage(X2SelectedStageTests.Level()).CreateCampaign("hunters");
    }

    [Fact]
    public void X2HunterAssignmentsSurviveCampaignSerializationAndPartsChangeOnlyTheirSignBits()
    {
        var campaign = Selection();
        var initial = campaign.Selection!.Handoff.Hunters;
        Assert.Equal(new X2HunterPositions(1, 4, 7), initial);
        Assert.Equal(initial, campaign.Hunters);
        Assert.Equal(X2ZeroParts.None, campaign.Context.ZeroParts);
        string saved = campaign.CaptureState();
        for (int mask = 0; mask < 8; mask++)
        {
            campaign.Context.ZeroParts = (X2ZeroParts)mask;
            campaign.RestoreState(campaign.CaptureState());
            var rooms = campaign.Context.X2HunterRooms;
            Assert.Equal(new X2HunterRooms(1, 4, 7), rooms);
            Assert.Equal(initial, campaign.Selection!.Handoff.Hunters);
            foreach (var hunter in Enum.GetValues<X2Hunter>())
            {
                byte stage = rooms[hunter];
                bool recovered = (mask & (1 << (int)hunter)) != 0;
                Assert.Equal(hunter, rooms.At(stage));
                Assert.Equal(!recovered, rooms.AdmitsDoor(stage, campaign.Context.ZeroParts));
                var live = campaign.Hunters;
                Assert.Equal(stage + (recovered ? 128 : 0), new[] { live.First, live.Second, live.Third }[(int)hunter]);
            }
        }
        campaign.RestoreState(saved);
        Assert.Equal(initial, campaign.Hunters);
        Assert.Equal(X2ZeroParts.None, campaign.Context.ZeroParts);
    }

    [Theory]
    [InlineData(0x21, 0x41, 0x01, X2ZeroParts.Head, X2Hunter.Agile, false)]
    [InlineData(0x21, 0x41, 0x01, X2ZeroParts.Body, X2Hunter.Agile, true)]
    [InlineData(0, 0x21, 1, X2ZeroParts.Body, X2Hunter.Serges, false)]
    [InlineData(0, 0, 0x41, X2ZeroParts.Head, X2Hunter.Violen, true)]
    [InlineData(0, 0, 0x41, X2ZeroParts.Legs, X2Hunter.Violen, false)]
    public void X2HunterDoorChecksTheFirstAssignmentBeforeRecovery(byte first, byte second, byte third,
        X2ZeroParts recovered, X2Hunter expected, bool available)
    {
        var rooms = new X2HunterRooms(first, second, third);
        Assert.Equal(expected, rooms.At(1));
        Assert.Equal(available, rooms.AdmitsDoor(1, recovered));
        foreach (int stage in new[] { -1, 0, 2, 8, 9, 12 })
        {
            Assert.Null(rooms.At(stage));
            Assert.False(rooms.AdmitsDoor(stage, recovered));
        }
    }

    [Fact]
    public void X2HunterLegacySavesHaveNoLiveAssignmentAndCannotSupplyInvalidStagesOrSignBits()
    {
        var campaign = Selection();
        campaign.Context.ZeroParts = X2ZeroParts.Body;
        var tree = JsonNode.Parse(campaign.CaptureState())!;
        var context = tree["Context"]!.AsObject();
        Assert.True(context.Remove("X2HunterRooms"));
        campaign.RestoreState(tree.ToJsonString());
        Assert.Equal(new X2HunterPositions(0, 128, 0), campaign.Hunters);
        Assert.False(JsonNode.Parse(campaign.CaptureState())!["Context"]!.AsObject().ContainsKey("X2HunterRooms"));
        foreach (int raw in new[] { 9, 0x2F, 0x80, 0x87 })
        {
            context["X2HunterRooms"] = new JsonObject { ["Violen"] = raw };
            Assert.Throws<InvalidDataException>(() => campaign.RestoreState(tree.ToJsonString()));
            Assert.Equal(new X2HunterPositions(0, 128, 0), campaign.Hunters);
        }
    }
}
