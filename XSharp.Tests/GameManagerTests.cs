using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using Xunit;

namespace XSharp.Tests;

public class GameManagerTests
{
    [Fact]
    public void RecoveredZeroPartsRoundTripWithoutChangingLegacyDefaultContext()
    {
        var manager = new CampaignGameManager("parts", [Level()], "stage");
        string legacy = manager.CaptureState();
        Assert.DoesNotContain("\"ZeroParts\"", legacy);
        manager.Context.ZeroParts = X2ZeroParts.Head | X2ZeroParts.Legs;
        string acquired = manager.CaptureState();
        manager.Context.ZeroParts = X2ZeroParts.None;
        manager.RestoreState(acquired);
        Assert.Equal(X2ZeroParts.Head | X2ZeroParts.Legs, manager.Context.ZeroParts);
        manager.RestoreState(legacy);
        Assert.Equal(X2ZeroParts.None, manager.Context.ZeroParts);
        manager.Context.ZeroParts = (X2ZeroParts) 8;
        Assert.Throws<InvalidDataException>(() => manager.RestoreState(manager.CaptureState()));
    }
    private static LevelDefinition Level(string id = "stage")
    {
        return new(id, () => new MemoryStream());
    }

    public sealed class ScoreContext : SessionContext
    {
        public int Score
        {
            get; set;
        }
    }
    private sealed class ScoreManager : GameManager
    {
        private ScoreContext context = new();
        public override ScoreContext Context => context;
        public BaseEngine? TeleportCompletedEngine
        {
            get; private set;
        }
        public ScoreManager() : base("custom-game", new[] { Level() }, "stage") { }
        public override void OnPlayerTeleportCompleted(BaseEngine engine)
        {
            TeleportCompletedEngine = engine;
        }

        protected override void RestoreContext(SessionContext restored)
        {
            context = (ScoreContext) restored;
        }
    }
    [Fact]
    public void CompletedExitTeleportDelegatesToTheCurrentGamePolicy()
    {
        var manager = new ScoreManager();
        var engine = new Moq.Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        typeof(BaseEngine).GetMethod("OnPlayerTeleportCompleted", System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)!.Invoke(engine, null);
        Assert.Same(engine, manager.TeleportCompletedEngine);
    }
    [Fact]
    public void CustomManagerContextsKeepTheirAdditionalDataOnRestore()
    {
        var manager = new ScoreManager();
        manager.Context.Score = 1234;
        manager.Context.Lives = 4;
        string snapshot = manager.CaptureState();
        manager.Context.Score = 0;
        manager.Context.Lives = 1;
        manager.RestoreState(snapshot);
        Assert.Equal(1234, manager.Context.Score);
        Assert.Equal(4, manager.Context.Lives);
    }
    [Fact]
    public void CampaignRoundTripPreservesLivesCollectiblesArmorStageFlagsAndTankEnergy()
    {
        var game = new CampaignGameManager("campaign", new[] { Level() }, "stage");
        game.Context.Lives = 5;
        game.Context.Armor = ArmorParts.Legs | ArmorParts.Arms;
        Assert.True(game.TryCollect(PersistentItemKind.HeartTank, "stage/heart"));
        Assert.True(game.TryCollect(PersistentItemKind.SubTank, "stage/tank"));
        game.Context.SubTankEnergy["stage/tank"] = 12;
        game.CompleteStage("stage");
        string saved = game.CaptureState();
        var restored = new CampaignGameManager("campaign", new[] { Level() }, "stage");
        restored.RestoreState(saved);
        Assert.Equal(5, restored.Context.Lives);
        Assert.Equal(game.Context.Armor, restored.Context.Armor);
        Assert.Contains("stage", restored.Context.CompletedStages);
        Assert.Contains("stage/heart", restored.Context.HeartTanks);
        Assert.Equal(12, restored.Context.SubTankEnergy["stage/tank"]);
        Assert.False(restored.TryCollect(PersistentItemKind.HeartTank, "stage/heart"));
        Assert.False(restored.TryCollect(PersistentItemKind.SubTank, "stage/tank"));
    }
    [Fact]
    public void DemoAndSandboxOwnTransientSessionsWithoutImplicitCampaignProgress()
    {
        var demo = new DemoGameManager("demo", Level());
        var sandbox = new LevelTestGameManager(Level());
        demo.Context.Lives = 4;
        demo.TryCollect(PersistentItemKind.HeartTank, "heart");
        demo.CompleteStage("stage");
        Assert.IsNotType<CampaignContext>(demo.Context);
        Assert.IsNotType<CampaignContext>(sandbox.Context);
        Assert.Equal(2, sandbox.Context.Lives);
        Assert.False(sandbox.WasCollected("heart"));
        string saved = demo.CaptureState();
        demo.Context.Lives = 1;
        demo.RestoreState(saved);
        Assert.Equal(4, demo.Context.Lives);
        Assert.True(demo.WasCollected("heart"));
    }
    [Fact]
    public void StateFromAnotherManagerCannotReplaceTheCurrentContext()
    {
        var demo = new DemoGameManager("demo", Level());
        var campaign = new CampaignGameManager("campaign", new[] { Level() }, "stage");
        var before = campaign.Context;
        Assert.Throws<InvalidDataException>(() => campaign.RestoreState(demo.CaptureState()));
        Assert.Same(before, campaign.Context);
    }
    [Fact]
    public void InvalidCampaignProgressIsRejectedBeforeReplacement()
    {
        var source = new CampaignGameManager("campaign", new[] { Level() }, "stage");
        source.Context.SubTankEnergy["missing"] = 5;
        var target = new CampaignGameManager("campaign", new[] { Level() }, "stage");
        var before = target.Context;
        Assert.Throws<InvalidDataException>(() => target.RestoreState(source.CaptureState()));
        Assert.Same(before, target.Context);
    }

    [Fact]
    public void LegacyCampaignKeepsTankOrderAndCapsFormerPlaceholderEnergy()
    {
        var game = new CampaignGameManager("campaign", new[] { Level() }, "stage");
        game.RestoreState("""
            {"Version":1,"ManagerId":"campaign","Campaign":true,"Context":{
              "CollectedItems":["c","a","b"],"SubTanks":["a","b","c"],"SubTankEnergy":{"c":32,"a":5}
            }}
            """);
        Assert.Equal(new[] { "c", "a", "b" }, game.Context.SubTankOrder);
        Assert.Equal(14, game.Context.SubTankEnergy["c"]);
        Assert.Equal(5, game.Context.SubTankEnergy["a"]);
        Assert.Equal(0, game.Context.SubTankEnergy["b"]);
        Assert.True(game.TryCollect(PersistentItemKind.SubTank, "new"));
        game.RestoreState(game.CaptureState());
        Assert.Equal(new[] { "c", "a", "b", "new" }, game.Context.SubTankOrder);
    }

    [Theory]
    [InlineData(OriginalGame.X1, 13, 13, 4, true)]
    [InlineData(OriginalGame.X2, 13, 27, 1, true)]
    [InlineData(OriginalGame.X3, 0, 1, 2, true)]
    [InlineData(OriginalGame.X3, 13, 28, 2, false)]
    [InlineData(OriginalGame.X3, 13, 27, 3, false)]
    [InlineData(OriginalGame.X1, 14, 29, 4, false)]
    public void CampaignRestoresOnlyConsistentActiveTransfers(OriginalGame originalGame, int units, int remaining,
        int ticks, bool valid)
    {
        var game = new CampaignGameManager("campaign", new[] { Level() }, "stage");
        game.TryCollect(PersistentItemKind.SubTank, "tank");
        game.Context.SubTankEnergy["tank"] = units;
        var transfer = new SubTankTransfer("tank", originalGame, true, remaining, ticks);
        game.Context.ActiveSubTank = transfer;
        string snapshot = game.CaptureState();
        game.Context.ActiveSubTank = null;
        if (valid)
        {
            game.RestoreState(snapshot);
            Assert.Equal(transfer, game.Context.ActiveSubTank);
        }
        else
        {
            Assert.Throws<InvalidDataException>(() => game.RestoreState(snapshot));
            Assert.Null(game.Context.ActiveSubTank);
        }
    }
    [Fact]
    public void StageCompletionAndCollectionAreIdempotentAndScopedByIdentity()
    {
        var game = new CampaignGameManager("campaign", new[] { Level("a"), Level("b") }, "a");
        game.CompleteStage("a");
        game.CompleteStage("a");
        Assert.Single(game.Context.CompletedStages);
        Assert.True(game.TryCollect(PersistentItemKind.HeartTank, "a/heart"));
        Assert.False(game.TryCollect(PersistentItemKind.HeartTank, "a/heart"));
        Assert.True(game.TryCollect(PersistentItemKind.HeartTank, "b/heart"));
        Assert.Equal(2, game.Context.HeartTanks.Count);
        Assert.Equal("b", game.ResolveLevel("b").Id);
    }
    [Fact]
    public void DefinitionsCanOpenIndependentStreamsWithoutARomOrAnEngine()
    {
        var level = new LevelDefinition("custom", () => LevelPackageTests.Archive(LevelPackageTests.Fixture()));
        using var a = level.OpenPackage();
        using var b = level.OpenPackage();
        Assert.NotSame(a, b);
        Assert.NotNull(Engine.IO.LevelPackage.Read(a));
        Assert.NotNull(Engine.IO.LevelPackage.Read(b));
    }
    [Fact]
    public void CustomArmorRulesApplyToAcquiredPartsAndPartsRestoreInTheSession()
    {
        var manager = new DemoGameManager("armor-demo", Level());
        var engine = new Moq.Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.PlayerArmor = new XSharp.Engine.Players.ArmorProfile
        {
            DashRequiresLegs = true,
            BodyDamagePercent = 50,
            BodyPaletteName = "my-armor"
        };
        Assert.False(engine.PlayerArmor.CanDash(engine.PlayerArmorParts));
        Assert.Equal(6, engine.PlayerArmor.DamageTaken(engine.PlayerArmorParts, 6));
        Assert.Equal("x1NormalPalette", engine.NormalPlayerPalette);
        Assert.True(engine.TryGrantArmor(ArmorParts.Body));
        Assert.True(engine.TryGrantArmor(ArmorParts.Legs));
        Assert.False(engine.TryGrantArmor(ArmorParts.Body));
        Assert.True(engine.PlayerArmor.CanDash(engine.PlayerArmorParts));
        Assert.Equal(3, engine.PlayerArmor.DamageTaken(engine.PlayerArmorParts, 6));
        Assert.Equal("my-armor", engine.NormalPlayerPalette);

        string snapshot = manager.CaptureState();
        manager.Context.Armor = ArmorParts.None;
        manager.RestoreState(snapshot);
        Assert.Equal(ArmorParts.Body | ArmorParts.Legs, engine.PlayerArmorParts);
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.TryGrantArmor(ArmorParts.None));
    }
    [Fact]
    public void SpecialWeaponOnlyConsumesEnergyOnAcceptedShotsAndRefillsThroughTheSelectedAudioProfile()
    {
        var manager = new DemoGameManager("weapon-demo", Level());
        var engine = new Moq.Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.CommonAudio = XSharp.Engine.Players.CommonAudioProfile.X3;
        bool accept = false;
        engine.RegisterSpecialWeapon(new("spark", "Spark", 5, 3), _ => accept);

        Assert.False(engine.TrySelectWeapon("spark"));
        Assert.True(engine.TryUnlockWeapon("spark"));
        Assert.False(engine.TryUnlockWeapon("spark"));
        engine.CycleSpecialWeapon(1);
        Assert.Equal("spark", engine.SelectedSpecialWeapon.Id);
        var player = new XSharp.Engine.Entities.Player();
        Assert.False(engine.TryFireSelectedWeapon(player));
        Assert.Equal(5, engine.GetWeaponEnergy("spark"));
        accept = true;
        Assert.True(engine.TryFireSelectedWeapon(player));
        Assert.Equal(2, engine.GetWeaponEnergy("spark"));
        Assert.False(engine.TryFireSelectedWeapon(player));

        var requests = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        engine.StartWeaponEnergyRecovery(12);
        while (engine.Freezing)
            engine.Unfreeze();
        Assert.Equal(5, engine.GetWeaponEnergy("spark"));
        Assert.Equal(3, requests.Count);
        Assert.All(requests, request =>
        {
            Assert.Equal(XSharp.Engine.Content.OriginalGame.X3, request.Game);
            Assert.Equal(0x15, request.Command);
            Assert.Equal(0, request.ChannelIndex);
        });
        engine.StartWeaponEnergyRecovery(1);
        Assert.False(engine.Freezing);

        string snapshot = manager.CaptureState();
        engine.CycleSpecialWeapon(-1);
        Assert.Null(engine.SelectedSpecialWeapon);
        manager.RestoreState(snapshot);
        Assert.Equal("spark", engine.SelectedSpecialWeapon.Id);
        Assert.Equal(5, engine.GetWeaponEnergy("spark"));
    }
}
