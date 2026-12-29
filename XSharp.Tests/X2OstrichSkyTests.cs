using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    public void X2OstrichSkyPreparesTheSharedPageBeforeAnyObjectTransfer(int selector)
    {
        using var graphics = new StageGraphics(engine);
        engine.Content.RegisterModule(new XSharp.Enemies.X2.X2EnemiesModule());
        var root = OstrichArrival.Value;
        var loader = LoadStageGraphics(root, new LevelResourceState(selector, 0, 6));
        var planes = Get<Dictionary<(string, bool), BaseEngine.ScenerySource>>("scenerySources");
        Assert.True(planes.ContainsKey(("Objects/X2/OstrichSand.bin", false)));
        Assert.True(planes.TryGetValue(("Objects/X2/StagScenery.bin", true), out var sky));
        Assert.Equal((256, 256), (sky.Width, sky.Height));
        Assert.Equal("7BEF92D2C9551BF86418913C260DF6A0E183C6B16F03EF33C74105398D72A09E",
            Convert.ToHexString(SHA256.HashData(sky.Indices)));

        typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, true);
        foreach (int destination in new[] { 11, 10, 11, 8, 9 })
        {
            loader.SelectGraphics(engine, new LevelResourceState(destination, 0, 6));
            Assert.Same(sky.Indices, planes[("Objects/X2/StagScenery.bin", true)].Indices);
        }
    }

    [Fact]
    public void X2OstrichSkyScrollContinuesThroughTransferAndOutlivesTheRocket()
    {
        PrepareEventSpawning();
        Set("cameraConstraints", new List<Vector>());
        using var graphics = new StageGraphics(engine);
        engine.Content.RegisterModule(new XSharp.Enemies.X2.X2EnemiesModule());
        var root = OstrichArrival.Value;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, root);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!.SetValue(engine, new FadingControl());
        var loader = LoadStageGraphics(root, new LevelResourceState(11, 0, 6));
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        foreach (var type in new[] { typeof(Checkpoint), typeof(OverdriveRocket), typeof(RocketClock) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new(type) { Called = true };
        for (ushort i = 0; i < 4; i++)
            engine.AddCheckpoint(i, new Box(0, 0, 7936, 5632), (48, 100), (0, 0), (0, 0), (0, 0), 0);
        engine.RecordRespawnCheckpoint(engine.Checkpoints[2].Target);

        var player = Target();
        player.Origin = (7784, 4972);
        engine.Camera.SetOrigin(7808, 4992, false);
        var clock = engine.Entities.Create<RocketClock>().Target;
        clock.LogicCounter = 1;
        clock.Alive = true;
        var rocket = engine.Entities.Create<OverdriveRocket>(new { Origin = new Vector(7424, 5040) }).Target;
        rocket.Spawn();
        engine.CompleteGameplaySpawns();

        // Supply the contact directly. The boarding tests exercise X's
        // surface probes and landing pose independently.
        var input = new OverdriveRocketControl.Input(7784, 4972, 7680, 1, OnLaunchPad: true);
        for (int i = 0; i < 35; i++)
        {
            var output = rocket.Control.Advance(input);
            engine.AdvanceOstrichSky(output.BeginCountdown, output.BackgroundDeltaY);
            if (i < 34) Assert.Null(player.X2OstrichSkyScroll);
        }
        Assert.Equal((ushort)0, player.X2OstrichSkyScroll);
        rocket.Origin = rocket.Control.Origin;
        void Step()
        {
            rocket.PreThink();
            rocket.DoFrame();
            rocket.PostThink();
        }
        for (int i = 0; i < 120; i++) Step();
        Assert.Equal((ushort)0, player.X2OstrichSkyScroll);
        for (int i = 1; i <= 511 + 64; i++)
        {
            Step();
            Assert.Equal(unchecked((ushort)(-8 * i)), player.X2OstrichSkyScroll);
        }
        Assert.Equal(OverdriveRocketControl.State.Falling, rocket.Control.Mode);
        Assert.Same(engine.Checkpoints[1].Target, engine.CurrentCheckpoint);
        Assert.Equal(new LevelResourceState(11, 0, 2), engine.CurrentResourceState);
        player.Origin = (6088, 767);
        Step();
        player.Origin = (6088, 768);
        Step();
        for (int i = 0; i < 31; i++) Step();
        Assert.Equal(OverdriveRocketControl.State.Removing, rocket.Control.Mode);
        var last = unchecked((ushort)(-8 * (511 + 64 + 2 + 31)));
        Assert.Equal(last, player.X2OstrichSkyScroll);
        Step();
        Assert.Equal(OverdriveRocketControl.State.Finished, rocket.Control.Mode);
        engine.ObjectTile = 0;
        engine.RecordRespawnCheckpoint(engine.Checkpoints[3].Target);
        Assert.Equal(last, player.X2OstrichSkyScroll);

        // A fresh player at the retry point has no boarding latch.
        var retry = Target();
        loader.SelectGraphics(engine, loader.ResourcesFor(3));
        Assert.Null(retry.X2OstrichSkyScroll);
    }

    [Theory]
    [InlineData(8)]
    [InlineData(9)]
    public void X2OstrichStormUploadsInvalidateAnEarlierSky(int storm)
    {
        using var graphics = new StageGraphics(engine);
        engine.Content.RegisterModule(new XSharp.Enemies.X2.X2EnemiesModule());
        var root = OstrichArrival.Value;
        LoadStageGraphics(root, new LevelResourceState(11, 0, 6));
        var player = Target();
        engine.AdvanceOstrichSky(true, 0);
        engine.AdvanceOstrichSky(false, -8);
        engine.AdvanceOstrichSky(true, 0); // $01:CB7B changes the enable mask alone.
        engine.ObjectTile = 10;
        Assert.Equal((ushort)65528, player.X2OstrichSkyScroll);
        engine.ObjectTile = storm;
        Assert.Null(player.X2OstrichSkyScroll);
        engine.AdvanceOstrichSky(true, 0);
        Assert.Null(player.X2OstrichSkyScroll);
        engine.ObjectTile = 11;
        Assert.Null(player.X2OstrichSkyScroll);
        engine.AdvanceOstrichSky(true, 0);
        Assert.Equal((ushort)0, player.X2OstrichSkyScroll);
    }
}
