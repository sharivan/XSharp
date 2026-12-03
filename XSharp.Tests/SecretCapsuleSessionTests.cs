using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class SecretCapsuleSessionTests
{
    private static LevelDefinition Level() => new("stage", () => new MemoryStream());
    [Fact]
    public void HadoukenOverlayAwardRecordsOwnershipWithoutEquippingOrRestartingTheArmUpgrade()
    {
        var level = Level(); var game = new LevelTestGameManager(level);
        var engine = new Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, game);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        Assert.True(engine.TryAcquireX1CapsuleReward(X1CapsuleReward.Hadouken));
        Assert.False(engine.TryAcquireX1CapsuleReward(X1CapsuleReward.Hadouken));
        Assert.True(engine.PlayerHasHadouken);
        Assert.True(game.OwnsArmorUpgrade(OriginalGame.X1, ArmorParts.Arms));
        Assert.Equal(OriginalGame.X3, engine.PlayerArmorEquipment.Arms!.Game);
        string saved = game.CaptureState();
        game.Context.Hadouken = false; game.RestoreState(saved);
        Assert.True(engine.PlayerHasHadouken);
    }

    [Fact]
    public void VisitsSurviveSessionReloadEvenWhenTheCapsuleIsRejectedAndOwnershipFreezesThem()
    {
        var level = Level();
        var game = new LevelTestGameManager(level);
        var engine = new Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, game);
        for (int i = 0; i < 7; i++)
            Assert.Equal(ArmorCapsuleAdmission.RequirementsNotMet, engine.RegisterHadoukenCapsuleVisit());
        Assert.Equal(5, game.Context.HadoukenCapsuleVisits);
        string saved = game.CaptureState();
        game.Context.HadoukenCapsuleVisits = 0;
        game.RestoreState(saved);
        Assert.Equal(5, game.Context.HadoukenCapsuleVisits);
        game.Context.HadoukenCapsuleVisits = 2;
        engine.PlayerHasHadouken = true;
        Assert.Equal(ArmorCapsuleAdmission.AlreadyAcquired, engine.RegisterHadoukenCapsuleVisit());
        Assert.Equal(2, game.Context.HadoukenCapsuleVisits);
        game.Context.HadoukenCapsuleVisits = 6;
        Assert.Throws<InvalidDataException>(() => game.RestoreState(game.CaptureState()));
    }

    [Fact]
    public void NativeBossCompletionUsesAllEightDistinctMavericksOfTheRequestedGame()
    {
        var level = Level();
        var game = new CampaignGameManager("native", [level], level.Id);
        for (int stage = 1; stage <= 8; stage++)
            Assert.True(game.RecordMaverickDefeat(OriginalGame.X2, stage));
        Assert.True(game.HasDefeatedAllMavericks(OriginalGame.X2));
        Assert.False(game.HasDefeatedAllMavericks(OriginalGame.X1));
        for (int stage = 1; stage <= 7; stage++)
            game.RecordMaverickDefeat(OriginalGame.X1, stage);
        Assert.False(game.HasDefeatedAllMavericks(OriginalGame.X1));
        Assert.False(game.RecordMaverickDefeat(OriginalGame.X1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => game.RecordMaverickDefeat(OriginalGame.X1, 9));
        game.RecordMaverickDefeat(OriginalGame.X1, 8);
        string saved = game.CaptureState();
        game.Context.DefeatedMavericks.Clear();
        game.RestoreState(saved);
        Assert.True(game.HasDefeatedAllMavericks(OriginalGame.X1));
        Assert.True(game.HasDefeatedAllMavericks(OriginalGame.X2));
        game.Context.DefeatedMavericks[OriginalGame.X1].Add(9);
        Assert.Throws<InvalidDataException>(() => game.RestoreState(game.CaptureState()));
    }
}
