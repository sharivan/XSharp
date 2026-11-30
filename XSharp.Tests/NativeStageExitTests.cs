using Moq;
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Menus;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class NativeStageExitTests
{
    [Fact]
    public void CampaignRoutesAuthoredStagesAndNativeOwnershipIndependentlyOfMenuFamily()
    {
        var stage = new LevelDefinition("stage", () => new MemoryStream());
        var select = new LevelDefinition("select", () => new MemoryStream());
        var engine = new Mock<BaseEngine>().Object;
        void Attach(GameManager manager) => typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelDefinition))!.SetValue(engine, stage);
        typeof(BaseEngine).GetField("currentLevel", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, (ushort) 8);
        var authored = new CampaignGameManager("authored", [stage, select], stage.Id) { StageSelectionLevelId = select.Id };
        Attach(authored);
        Assert.False(authored.CanExitLevel(engine));
        authored.CompleteStage(stage.Id);
        Assert.True(authored.CanExitLevel(engine));
        var native = new CampaignGameManager("native", [stage, select], stage.Id)
        {
            StageSelectionLevelId = select.Id,
            NativeExitGame = OriginalGame.X1
        };
        Attach(native);
        native.CompleteStage(stage.Id);
        Assert.False(native.CanExitLevel(engine));
        engine.RegisterSpecialWeapon(new("shotgun_ice", "Ice", 28, 1), _ => false);
        Assert.True(engine.TryUnlockWeapon("shotgun_ice"));
        native.Context.WeaponEnergy["shotgun_ice"] = 0;
        engine.PauseMenu = PauseMenuProfile.X3;
        Assert.True(native.CanExitLevel(engine)); // Ownership, not remaining energy or menu profile.
        engine.BindNativePauseMenuWeapon(8, "replacement"); // X3 slot cannot replace the X1 gate.
        Assert.True(native.CanExitLevel(engine));
        engine.PauseMenu = PauseMenuProfile.X1;
        Assert.False(native.CanExitLevel(engine));
        string saved = native.CaptureState();
        native.Context.NativeStageVariant = 4;
        native.RestoreState(saved);
        Assert.Equal(0, native.Context.NativeStageVariant);
        var noDestination = new CampaignGameManager("none", [stage], stage.Id);
        noDestination.CompleteStage(stage.Id);
        Attach(noDestination);
        Assert.False(noDestination.CanExitLevel(engine));
    }
    [Fact]
    public void LegacyPendingTeleportMigratesToNativeConfirmation()
    {
        var engine = new Mock<BaseEngine>().Object;
        var hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(BaseEngine).GetField("paused", hidden)!.SetValue(engine, true);
        string old = JsonSerializer.Serialize(new
        {
            Version = 5,
            Game = OriginalGame.X2,
            Name = "x2",
            Extensions = Array.Empty<PauseMenuExtensionPage>(),
            Cursor = JsonSerializer.Serialize(new X2PauseMenuController.State(15, 0)),
            Bindings = new Dictionary<int, string>(),
            Clock = new NativePauseMenuClock.State(NativePauseMenuPhase.Closing, 20),
            PendingExit = true
        });
        typeof(BaseEngine).GetMethod("RestoreNativePauseMenuSnapshot", hidden)!.Invoke(engine, [old]);
        Assert.Equal(NativePauseMenuPhase.Exiting, engine.NativePausePhase);
        var clock = (NativePauseMenuClock) typeof(BaseEngine).GetField("nativePauseClock", hidden)!.GetValue(engine)!;
        Assert.Equal(0, clock.Snapshot.Frame);
        Assert.Equal(15, clock.Brightness);
    }
    private static StreamReader Rows(string game, string kind)
    {
        return new(typeof(NativeStageExitTests).Assembly
        .GetManifestResourceStream($"Fixtures/{game.ToLowerInvariant()}-exit-{kind}.csv")!);
    }

    [Theory]
    [InlineData("X1", 300), InlineData("X2", 360), InlineData("X3", 330)]
    public void StageVariantAndIndividualWeaponGatesMatchOriginal(string game, int expectedRows)
    {
        using var reader = Rows(game, "eligibility");
        _ = reader.ReadLine();
        int count = 0;
        while (reader.ReadLine() is { } line)
        {
            int[] row = line.Split(',').Select(int.Parse).ToArray();
            int slot = NativeStageExitRules.RequiredWeaponSlot(game, row[0]);
            // Inventory 0: none; 1: all; 2..: only native slot (inventory - 2).
            bool owned = row[2] == 1 || slot > 0 && row[2] - 2 == slot - 1;
            Assert.Equal(row[3] != 0, NativeStageExitRules.CanExit(game, row[0], row[1], owned));
            count++;
        }
        Assert.Equal(expectedRows, count);
    }
    [Theory]
    [InlineData("X1", 185), InlineData("X2", 187), InlineData("X3", 202)]
    public void ConfirmationSlowFadeAndMappedInputMatchOriginal(string game, int readyAt)
    {
        var timing = game switch
        {
            "X1" => NativePauseMenuTiming.X1,
            "X2" => NativePauseMenuTiming.X2,
            _ => NativePauseMenuTiming.X3
        };
        var clock = new NativePauseMenuClock(timing);
        clock.Restore(new(NativePauseMenuPhase.Active, 0));
        clock.Close(true);
        using var reader = Rows(game, "timing");
        _ = reader.ReadLine();
        int held = 4096, previous = 0, pressed = 4096;
        while (reader.ReadLine() is { } line)
        {
            int[] row = line.Split(',').Select(int.Parse).ToArray();
            int frame = row[0];
            if (frame >= readyAt)
                break;
            if (frame != 0)
                clock.Advance();
            if (clock.SamplesMappedInput)
            {
                previous = held;
                held = 0;
                pressed = 0;
            }
            Assert.Equal(row[2] == 128 ? 0 : row[2], clock.Brightness);
            Assert.Equal(row[14], held);
            Assert.Equal(row[15], previous);
            Assert.Equal(row[16], pressed);
            Assert.False(clock.AcceptsMenuInput);
            var restored = new NativePauseMenuClock(timing);
            restored.Restore(clock.Snapshot);
            Assert.Equal(clock.Brightness, restored.Brightness);
        }
        clock.Advance();
        Assert.Equal(NativePauseMenuPhase.ExitReady, clock.Phase);
        Assert.Equal(0, clock.Brightness);
        Assert.False(clock.ShowsEquipment);
        for (int frame = 0; frame < 10; frame++)
            clock.Advance();
        Assert.Equal(new(NativePauseMenuPhase.ExitReady, 0), clock.Snapshot);
    }
}
