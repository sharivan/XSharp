using Moq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class BackgroundEventProbe : MMXCoreLoader
    {
        public void SetEvent(byte game, byte family, byte id)
        {
            typeof(MMXCore).GetProperty(nameof(Type))!.SetValue(this, game);
            eventTable[255].Add(new EventInfo { type = family, eventId = id });
        }
    }

    [Theory]
    [InlineData(OriginalGame.X2, 1, 0x33, false, true)]
    [InlineData(OriginalGame.X2, 2, 0x0C, true, false)]
    [InlineData(OriginalGame.X2, 2, 0x0E, true, false)]
    [InlineData(OriginalGame.X2, 2, 0x0F, true, false)]
    [InlineData(OriginalGame.X2, 3, 0x0F, false, true)]
    [InlineData(OriginalGame.X1, 2, 0x0F, false, true)]
    [InlineData(OriginalGame.X3, 2, 0x0C, false, false)]
    public void X2CentipedeOpeningLegacyRespectsScriptedBackgroundsAndPerGameTracking(
        OriginalGame game, byte family, byte id, bool scripted, bool tracking)
    {
        using var source = new BackgroundEventProbe();
        source.SetEvent((byte)game, family, id);
        Assert.Equal(scripted, ((IRomLevelRuntime)source).HasBackgroundTransitions);

        // Keep tile decoding outside this synthetic checkpoint load.
        var runtime = new Mock<IRomLevelRuntime>();
        runtime.SetupGet(x => x.Type).Returns((byte)game);
        runtime.SetupGet(x => x.HasBackgroundTransitions).Returns(source.HasBackgroundTransitions);
        PrepareEventSpawning();
        Set("mmx", runtime.Object);
        Set("romLoaded", true);
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(Checkpoint), typeof(BackgroundFollow) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Set("loadingLevel", true);
        engine.CurrentCheckpoint = engine.AddCheckpoint(0, new Box(0, 0, 600, 400), (80, 120),
            (128, 160), (64, 80), (-32, 48), 0);
        Set("loadingLevel", false);
        engine.Camera.LeftTop = engine.CurrentCheckpoint.CameraPos;
        engine.CompleteGameplaySpawns();
        var follows = engine.Entities.OfType<BackgroundFollow>();
        if (!tracking)
        {
            Assert.Empty(follows);
            return;
        }
        var follow = Assert.Single(follows);
        Assert.Equal(new Vector(-32, 48), follow.Offset);
        Assert.Equal(game == OriginalGame.X2, follow.X2CheckpointTracking);
        if (game == OriginalGame.X2)
            AdvanceX2Background(follow, new());
        else
        {
            // X1 shares the displaced page follow after the camera pass.
            // Its READY visits must not advance the X2 tile queue.
            Assert.Equal(OriginalGame.X1, game);
            follow.AdvanceX2ReadyCamera();
            Assert.Equal(new Vector(64, 80), follow.BackgroundCameraPosition);
            follow.PreThink();
            engine.AdvanceAfterCameraControllers(false);
        }
        Assert.Equal(new Vector(48, 96), follow.BackgroundCameraPosition);
    }
}
