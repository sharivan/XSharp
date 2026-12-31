using System.Reflection;
using System.Runtime.CompilerServices;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareX2RematchText()
    {
        var data = FortressText();
        X2CapsuleDialoguePresentation.AddRematchProgram(data);
        if (X2CapsuleDialoguePresentation.HasRematchProgram)
        {
            Assert.Equal(244, data.Programs[0x30].Length);
            Assert.Equal(6, data.Programs.Count);
        }
        else
        {
            Assert.Equal(5, data.Programs.Count);
            Assert.False(data.Programs.ContainsKey(0x30));
        }
        var prepared = typeof(X2CapsuleDialoguePresentation).GetField("prepared",
            BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null);
        Assert.IsType<ConditionalWeakTable<BaseEngine, X2CapsuleDialoguePresentation.Data>>(prepared).Add(engine, data);
        PrepareFacingSprite<X2CapsuleDialogueHUD>(X2CapsuleDialoguePresentation.Key, "Dialogue", 1);
    }

    [Theory]
    [InlineData(0xFE, 0)]
    [InlineData(0x7F, 39)]
    [InlineData(0xEF, 40)]
    public void X2FortressExitWaitsForTheFloorAllBitsAndTheGlobalWindow(byte incomplete, int taken)
    {
        PrepareX2RematchEncounter(typeof(BubbleCrab));
        var player = PrepareX2Captive();
        player.EnableVehicleCollisions();
        var stage = new LevelDefinition("fortress", () => Stream.Null);
        var manager = new CampaignGameManager("fortress", [stage], stage.Id) { SourceGame = OriginalGame.X2 };
        manager.Context.NativeStageVariant = 3;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelDefinition))!.SetValue(engine, stage);
        PrepareX2RematchText();

        // This test steps just the gate and the HUD, leaving no service
        // for ambient effects. Hold the independent burst clock on an odd tick.
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(RocketClock).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(RocketClock)) { Called = true };
        var clock = engine.Entities.Create<RocketClock>().Target;
        clock.LogicCounter = 1;
        clock.Alive = true;
        var type = typeof(X2RematchExit);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        var exit = engine.Entities.Create<X2RematchExit>().Target;
        Assert.True(exit.CanReserveCameraEvent());
        Assert.Equal(0x1518, exit.CameraEventSlotAddress);
        exit.Spawn();
        FinishSpawn(exit);
        var small = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < taken; i++) Assert.True(small.TryAllocate(5000 + i, out _));

        engine.X2RematchMask = 0xFF;
        VisitRematchActor(exit);
        Assert.Equal(X2RematchExit.Phase.Waiting, exit.Step);
        typeof(Player).GetField("solidContactSides", BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(player, Direction.DOWN);
        engine.X2RematchMask = incomplete;
        VisitRematchActor(exit);
        Assert.Equal(X2RematchExit.Phase.Waiting, exit.Step);
        Assert.False(player.EncounterHeld);
        Assert.Empty(manager.Context.CompletedStages);

        engine.X2RematchMask = 0xFF;
        engine.RecordRespawnCheckpoint(engine.Checkpoints[2].Target);
        VisitRematchActor(exit);
        Assert.Equal(X2RematchExit.Phase.Waiting, exit.Step);
        engine.RecordRespawnCheckpoint(engine.Checkpoints[1].Target);
        VisitRematchActor(exit);
        Assert.Equal(X2RematchExit.Phase.Message, exit.Step);
        Assert.True(player.IsEncounterHeldBy(exit));
        Assert.False(player.X2VictoryActive);
        Assert.Equal(3, manager.Context.NativeStageVariant);
        Assert.Empty(manager.Context.CompletedStages);
        Assert.Null(Get<IRoomTransferSource>("pendingTransport"));

        X2CapsuleDialogueHUD? hud = null;
        if (taken < 40 && X2CapsuleDialoguePresentation.HasRematchProgram)
        {
            hud = Assert.Single(engine.Entities.OfType<X2CapsuleDialogueHUD>());
            Assert.Equal(0x30, hud.InitialMessageId);
            Assert.Equal(39 - taken, small.FreeCount);
            hud.InputOverride = Keys.START;
            engine.CompleteGameplaySpawns();
            int visits = 0;
            while (hud.DialogueSignals.Printing && visits < 900)
            {
                VisitRematchActor(exit);
                Assert.Equal(X2RematchExit.Phase.Message, exit.Step);
                Assert.False(player.X2VictoryActive);
                StepCrystalRoom(hud);
                visits++;
            }
            Assert.InRange(visits, 140, 899);
            Assert.Equal(X3CapsuleDialogueWindowControl.Phase.Cleanup, hud.WindowState!.Value.Phase);
        }
        else
        {
            Assert.Empty(engine.Entities.OfType<X2CapsuleDialogueHUD>());
            Assert.Equal(40 - taken, small.FreeCount);
        }

        VisitRematchActor(exit);
        Assert.Equal(X2RematchExit.Phase.Complete, exit.Step);
        Assert.True(player.X2VictoryActive);
        Assert.False(player.EncounterHeld);
        Assert.Equal(4, manager.Context.NativeStageVariant);
        Assert.Equal(stage.Id, Assert.Single(manager.Context.CompletedStages));
        Assert.Empty(manager.Context.DefeatedMavericks);
        Assert.Equal(1, engine.CurrentCheckpoint!.Point);
        Assert.Equal(0xFF, engine.X2RematchMask);
        Assert.Null(Get<IRoomTransferSource>("pendingTransport"));
        VisitRematchActor(exit);
        Assert.Equal(X2RematchExit.Phase.Complete, exit.Step);
        if (hud != null)
        {
            StepCrystalRoom(hud);
            Assert.Equal(40 - taken, small.FreeCount);
        }
    }
}
