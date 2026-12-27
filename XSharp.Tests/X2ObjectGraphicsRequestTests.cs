using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData("X2", true, true, true)]
    [InlineData("X2", true, false, false)]
    [InlineData("X2", false, true, false)]
    [InlineData("X3", true, true, false)]
    public void X2ObjectGraphicsRequestFollowsEachActualStreamedCrossingEvenForTheSameSelector(
        string game, bool originalMotion, bool earlyMotion, bool observe)
    {
        PrepareCameraLocks(rows: [], game: game);
        var player = Target();
        engine.PlayerPhysics = originalMotion ? PlayerPhysicsProfile.MegaManX2 : PlayerPhysicsProfile.Legacy;
        engine.UpdatePlayerPhysicsBeforeActors = earlyMotion;
        var loader = new X2ObjectGraphicsLoader();
        var requests = new List<(int Stage, int Selector)>();
        engine.X2ObjectGraphicsRequested += loader.Request;
        engine.X2ObjectGraphicsRequested += (stage, selector) => requests.Add((stage, selector));

        engine.ObjectTile = 0; // Initial load or state import bypasses the event handler.
        var line = engine.AddChangeDynamicPropertyTrigger((100, 100), DynamicProperty.OBJECT_TILE,
            0, 0, SplitterTriggerOrientation.VERTICAL, true).Target;
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        FinishSpawn(line);
        void Observe(int x)
        {
            player.Origin = (x, 100);
            line.PreThink();
            line.DoFrame();
        }
        Observe(99);
        Assert.Empty(requests);
        Assert.Equal(X2ObjectGraphicsPhase.Inactive, loader.Phase);
        Observe(100);
        Observe(101);
        Observe(99);
        Assert.Equal(observe ? 2 : 0, requests.Count);
        Assert.All(requests, request => Assert.Equal(((int) engine.CurrentStage, 0), request));
        Assert.Equal(observe ? X2ObjectGraphicsPhase.Requested : X2ObjectGraphicsPhase.Inactive, loader.Phase);
        Assert.False(loader.DecoderBusy);
    }

    [Theory]
    [InlineData("X2", true)]
    [InlineData("X3", false)]
    public void X2StagePaletteRequestPostsForRepeatedStreamedCommandsOnly(string game, bool observe)
    {
        PrepareCameraLocks(rows: [], game: game);
        var player = Target();
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX2;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var queue = new X2GraphicsTransferQueue();
        int count = 0;
        engine.X2StagePaletteRequested += (stage, selector) =>
        {
            Assert.Equal((int) engine.CurrentStage, stage);
            Assert.Equal(0, selector);
            queue.RequestPalette();
            count++;
        };

        engine.Palette = 0;
        var line = engine.AddChangeDynamicPropertyTrigger((100, 100), DynamicProperty.PALETTE,
            0, 0, SplitterTriggerOrientation.VERTICAL, true).Target;
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        FinishSpawn(line);
        foreach (int x in new[] { 99, 100, 101, 99 })
        {
            player.Origin = (x, 100);
            line.PreThink();
            line.DoFrame();
        }
        Assert.Equal(observe ? 2 : 0, count);
        Assert.Equal(observe, queue.PalettePending);
    }
}
