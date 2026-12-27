using System.Buffers.Binary;
using System.Text.Json.Nodes;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SelectedStageTests
{
    private const int Origin = X2StageProgress.Address;

    // The external continuation service owns progression. These are explicit
    // inputs to the selector, independent of a ROM, movie, or saved scene.
    internal static byte[] Progress()
    {
        byte[] bytes = new byte[X2StageProgress.ByteCount];
        bytes[0x1FB3 - Origin] = 2;
        bytes[0x1FB6 - Origin] = 0x80;
        bytes[0x1FBB - Origin] = 0x40;
        bytes[0x1FC5 - Origin] = 0x40;
        bytes[0x1FD0 - Origin] = 0x42;
        bytes[0x1FD1 - Origin] = 18;
        bytes[0x1FD2 - Origin] = 0x40;
        bytes[0x1FD3 - Origin] = 0x80;
        return bytes;
    }

    internal static X2StageProgress Select(byte[] bytes, bool moveLeft = true)
    {
        var progress = X2StageProgress.Read(bytes);
        var selector = progress.Selector;
        bool moved = !moveLeft;
        for (int i = 0; i < 1200 && selector.Handoff == null; i++)
        {
            if (selector.PendingWork is { } work)
                selector.CompleteWork(work);
            else if (selector.Phase == 10)
            {
                selector.Advance(moved ? Keys.SHOT : Keys.LEFT);
                moved = true;
            }
            else
                selector.Advance(Keys.NONE);
        }
        Assert.NotNull(selector.Handoff);
        return progress;
    }

    internal static LevelDefinition Level(int stage = 5, string game = "X2", JsonArray? events = null)
    {
        var data = LevelPackageTests.Fixture();
        data["level.json"]["game"] = game;
        data["level.json"]["stageId"] = stage;
        if (events != null)
            data["events/native.json"] = events;
        return new LevelDefinition("stage", () => LevelPackageTests.Archive(data));
    }

    internal static string LevelDirectory([System.Runtime.CompilerServices.CallerFilePath] string source = "")
    {
        foreach (string start in new[] { AppContext.BaseDirectory, Path.GetDirectoryName(source)! })
        {
            for (var folder = new DirectoryInfo(start); folder != null; folder = folder.Parent)
            {
                string directory = Path.Combine(folder.FullName, "XSharp.LevelSandbox", "Assets", "Levels", "X2");
                if (File.Exists(Path.Combine(directory, "05.xlevel")))
                    return directory;
            }
        }
        throw new DirectoryNotFoundException("Cannot find the X2 level package fixtures.");
    }

    [Fact]
    public void ASelectionMustFinishAllRequestsBeforeOpeningOnlyTheMatchingLevel()
    {
        var progress = X2StageProgress.Read(Progress());
        var unopened = new LevelDefinition("closed", () => throw new InvalidDataException("Unexpected package read."));
        Assert.Throws<InvalidOperationException>(() => progress.PrepareStage(unopened));
        var finished = Select(Progress());
        Assert.Throws<InvalidDataException>(() => finished.PrepareStage(Level(4)));
        Assert.Throws<InvalidDataException>(() => finished.PrepareStage(Level(5, "X3")));
        var overrideBytes = Progress();
        overrideBytes[0x1FB2 - Origin] = 1;
        Assert.Throws<InvalidDataException>(() => Select(overrideBytes).PrepareStage(Level()));
    }

    [Fact]
    public void InitialStageAndInventoryAreAvailableBeforeTheFirstPlayerOrScene()
    {
        var progress = Select(Progress());
        var selected = progress.PrepareStage(Level());
        var campaign = selected.CreateCampaign("sample");
        Assert.Same(selected.Level, campaign.InitialLevel);
        Assert.Equal(0, campaign.InitialCheckpoint);
        Assert.Equal(OriginalGame.X2, campaign.SourceGame);
        Assert.Equal(OriginalGame.X2, campaign.NativeExitGame);
        var context = campaign.Context;
        Assert.Equal(2, context.Lives);
        Assert.Equal(0, context.PlayerMaxHealthOverride);
        Assert.Single(context.HeartTanks);
        Assert.Equal(0, context.GetSubTankEnergy(Assert.Single(context.SubTankOrder)));
        Assert.Equal(ArmorParts.Arms, context.Armor);
        Assert.True(campaign.OwnsArmorUpgrade(OriginalGame.X2, ArmorParts.Arms));
        Assert.False(campaign.OwnsArmorUpgrade(OriginalGame.X2, ArmorParts.Body));
        Assert.Equal(OriginalGame.X2, context.ArmorEquipment.Arms.Game);
        Assert.Equal(new[] { 2, 6 }, context.DefeatedMavericks[OriginalGame.X2].Order());
        Assert.Equal(2, context.WeaponEnergy.Count);
        Assert.Equal(28 * 256, context.WeaponEnergy[BaseEngine.CrystalHunterWeaponId]);
        Assert.Equal(28 * 256, context.WeaponEnergy[BaseEngine.StrikeChainWeaponId]);
        Assert.Null(context.SelectedWeaponId);
        Assert.Empty(context.CompletedStages);
        Assert.Equal(new X2HunterPositions(1, 4, 7), selected.Handoff.Hunters);
        Assert.Equal(5, selected.Handoff.Stage);
        Assert.Equal(0x24, selected.Handoff.SavedCursor);
        Assert.Equal(0x4000, progress.Weapon(0));
        Assert.Equal(0xDC00, BinaryPrimitives.ReadUInt16LittleEndian(selected.Progress[(0x1FBA - Origin)..]));
        campaign.RestoreState(campaign.CaptureState());
        Assert.Equal(ArmorParts.Arms, campaign.Context.Armor);
        Assert.Equal(2, campaign.Context.WeaponEnergy.Count);
        Assert.Single(campaign.Context.HeartTanks);
    }

    [Fact]
    public void CampaignsDoNotShareEditsAndAnIntermediateHealthCapacityRemainsExact()
    {
        var bytes = Progress();
        bytes[0x1FD1 - Origin] = 17;
        var selected = Select(bytes).PrepareStage(Level());
        var first = selected.CreateCampaign("first");
        first.Context.Lives = 1;
        first.Context.WeaponEnergy.Clear();
        first.Context.SubTanks.Clear();
        var second = selected.CreateCampaign("second");
        Assert.Equal(2, second.Context.Lives);
        Assert.Equal(17, second.Context.PlayerMaxHealthOverride);
        Assert.Equal(2, second.Context.WeaponEnergy.Count);
        Assert.Single(second.Context.SubTanks);
        Assert.Equal(2, selected.Progress[0x1FB3 - Origin]);
    }

    [Fact]
    public void SeparateSlotsPreserveGigaFractionsReserveOrderVariantAndRecoveredParts()
    {
        var bytes = Progress();
        bytes[0x1FAE - Origin] = 3;
        bytes[0x1FB1 - Origin] = 0x80;
        bytes[0x1FB3 - Origin] = 6;
        bytes[0x1FB6 - Origin] = 0x8E;
        bytes[0x1FB7 - Origin] = 0x81;
        bytes[0x1FCA - Origin] = 0x80;
        bytes[0x1FCB - Origin] = 0x45;
        bytes[0x1FCD - Origin] = 0xFF;
        bytes[0x1FD0 - Origin] = 0x9D;
        bytes[0x1FD6 - Origin] = 0x82;
        bytes[0x1FD8 - Origin] = 0x87;
        var context = Select(bytes).PrepareStage(Level()).CreateCampaign("parts").Context;
        Assert.Equal(6, context.Lives);
        Assert.Equal(3, context.NativeStageVariant);
        Assert.Equal(X2ZeroParts.Head | X2ZeroParts.Legs, context.ZeroParts);
        Assert.True(context.Shoryuken);
        Assert.Equal(ArmorParts.Helmet | ArmorParts.Body | ArmorParts.Legs, context.Armor);
        Assert.Equal(0x580, context.WeaponEnergy[BaseEngine.GigaCrushWeaponId]);
        Assert.Equal(1, context.WeaponEnergy[BaseEngine.ItemTracerWeaponId]);
        Assert.Equal(new[] { 14, 1 }, context.SubTankOrder.Select(context.GetSubTankEnergy));
    }

    [Theory]
    [InlineData(0x1FB3, 10)]
    [InlineData(0x1FB6, 0x8F)]
    [InlineData(0x1FB8, 0x80)]
    [InlineData(0x1FD1, 0)]
    [InlineData(0x1FD1, 33)]
    public void ImpossibleInventoryNeverBecomesACampaign(int address, byte value)
    {
        var bytes = Progress();
        bytes[address - Origin] = value;
        Assert.Throws<InvalidDataException>(() => Select(bytes).PrepareStage(Level()).CreateCampaign("invalid"));
    }

    [Fact]
    public void AClosedGateDropsPreviousEquipmentAndNeverLoadsTheOldStage()
    {
        var bytes = Progress();
        bytes[0] = 7;
        bytes[0x1FD2 - Origin] = 0;
        var progress = Select(bytes);
        var selected = progress.PrepareStage(Level(0));
        Assert.Equal(0x42, progress.Armor);
        Assert.Equal(0, selected.Progress[0x1FD0 - Origin]);
        Assert.Equal(0, selected.Handoff.Stage);
        Assert.True(selected.Handoff.BypassPresentation);
        Assert.Equal(ArmorParts.None, selected.CreateCampaign("intro").Context.Armor);
    }

    [Theory]
    [InlineData(1, 10)]
    [InlineData(4, 5)]
    public void FullyEquippedRoutesKeepTheNativeVariantAndTheEightStageGate(byte variant, byte stage)
    {
        var bytes = Progress();
        bytes[0x1FAE - Origin] = variant;
        for (int i = 0; i < 8; i++)
            bytes[0x1FBB - Origin + i * 2] = 0x40;
        var selected = Select(bytes, moveLeft: false).PrepareStage(LevelDirectory());
        var campaign = selected.CreateCampaign("fortress");
        Assert.Equal(stage, selected.Handoff.Stage);
        Assert.Equal($"{stage:D2}.xlevel", Path.GetFileName(selected.Level.FilePath));
        Assert.True(campaign.HasDefeatedAllMavericks(OriginalGame.X2));
        Assert.False(campaign.HasDefeatedAllMavericks(OriginalGame.X1));
        Assert.Equal(variant, campaign.Context.NativeStageVariant);
        Assert.Equal(8, campaign.Context.WeaponEnergy.Count);
        Assert.All(campaign.Context.WeaponEnergy.Values, value => Assert.Equal(28 * 256, value));
        Assert.Empty(campaign.Context.CompletedStages);
    }

    [Fact]
    public void AnEarlyPackageFailureRetainsTheInstalledCampaignAndItsPendingSelection()
    {
        var levelData = Level();
        bool opened = false;
        var level = new LevelDefinition("stage", () =>
        {
            if (opened)
                throw new IOException("Missing level when the engine opens its own stream.");
            opened = true;
            return levelData.OpenPackage();
        });
        var selected = Select(Progress()).PrepareStage(level);
        var manager = new X2StageCampaign("dedicated", [level], level.Id);
        var initial = manager.Context;
        initial.Lives = 7;
        var engine = new Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        Assert.Throws<IOException>(() => manager.LoadSelectedStage(engine, selected));
        Assert.Same(initial, manager.Context);
        Assert.Equal(7, manager.Context.Lives);
        Assert.Null(manager.Selection);
        Assert.Empty(manager.Context.WeaponEnergy);
    }

    [Fact]
    public void LoadingCannotReplaceAnUnrelatedCampaign()
    {
        var selected = Select(Progress()).PrepareStage(Level());
        var stageCampaign = selected.CreateCampaign("selection");
        var unrelated = new CampaignGameManager("other", [selected.Level], selected.Level.Id);
        unrelated.Context.Lives = 4;
        var engine = new Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, unrelated);
        Assert.Throws<InvalidOperationException>(() => stageCampaign.LoadSelectedStage(engine, selected));
        Assert.Equal(4, unrelated.Context.Lives);
        Assert.Empty(unrelated.Context.WeaponEnergy);
    }
}
