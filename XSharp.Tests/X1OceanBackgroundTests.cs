using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private BackgroundFollow LaunchBackground(int point)
    {
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        foreach (var type in new[] { typeof(Checkpoint), typeof(BackgroundFollow), typeof(X1WhirlpoolController), typeof(X1WhirlpoolBubble) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var package = ocean.Value;
        var loader = new JsonLevelLoader(package);
        loader.ApplyCheckpoints(engine);
        var initial = loader.ResourcesFor((ushort)point);
        Assert.NotNull(package.ForResources(initial));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!.SetValue(engine, initial);
        engine.CurrentCheckpoint = engine.Checkpoints[point].Target;
        var owner = Assert.Single(package.Entries["entities/entities.json"].EnumerateArray(),
            e => e.GetProperty("ClassName").GetString() == "env_background_follow");
        var modes = owner.GetProperty("Properties").GetProperty("CheckpointModes").GetString();
        var follow = engine.Entities.Create<BackgroundFollow>(new { CheckpointModes = modes }).Target;
        follow.Spawn();
        engine.CompleteGameplaySpawns();
        Assert.Equal(BackgroundFollowMode.HalfX, follow.Mode);
        Assert.Equal(new Vector(0, 304), follow.Offset);
        Assert.Equal(engine.CurrentCheckpoint.BackgroundPos, follow.BackgroundCameraPosition);
        return follow;
    }

    private void CrossOceanResourceLine(int index, DynamicProperty property)
    {
        var row = ocean.Value.Entries["events/native.json"][index];
        Assert.Equal(2, row.GetProperty("type").GetInt32());
        Assert.Equal(property == DynamicProperty.PALETTE ? 0x17 : 0x16, row.GetProperty("id").GetInt32());
        int selector = row.GetProperty("subtype").GetInt32();
        int x = row.GetProperty("x").GetInt32(), y = row.GetProperty("y").GetInt32();
        var type = typeof(ChangeDynamicPropertyTrigger);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var line = engine.AddChangeDynamicPropertyTrigger((x, y), property, selector & 15, selector >> 4,
            SplitterTriggerOrientation.VERTICAL, true).Target;
        line.Spawn();
        FinishSpawn(line);
        var player = engine.Player;
        var position = player.Origin;
        player.Origin = (x - 1, y);
        TickRecoveryActor(line);
        player.Origin = (x, y);
        TickRecoveryActor(line);
        Assert.Equal(selector & 15, property == DynamicProperty.PALETTE ? engine.Palette : engine.BackgroundTile);
        player.Origin = position;
    }

    [Fact]
    public void FirstOceanPaletteLineReplacesTheReefRow()
    {
        SpawnShipMarker(true);
        LaunchBackground(0);
        using var graphics = new StageGraphics(engine);
        LoadStageGraphics(ocean.Value, engine.CurrentResourceState);
        Assert.Equal(176, engine.BackgroundPalette.GetColor(85).R);
        CrossOceanResourceLine(23, DynamicProperty.PALETTE);
        Assert.Equal(40, engine.BackgroundPalette.GetColor(85).R);
    }

    private void CheckOceanWaterColor()
    {
        var sample = engine.ForegroundPalette.GetColor(116);
        int source = (sample.R >> 3) | ((sample.G >> 3) << 5) | ((sample.B >> 3) << 10);
        Assert.Equal(0x5985, source);
        var water = new XSharp.Graphics.Snes.SnesWaterColor(BaseEngine.LaunchWaterColor);
        var result = water.Apply(sample);
        Assert.Equal(0x5565, (result.R >> 3) | ((result.G >> 3) << 5) | ((result.B >> 3) << 10));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1ShipTwoPageUploadsHandBackTheCrossingToHalfX(bool nativeSlots)
    {
        var controller = SpawnShipMarker(nativeSlots);
        var follow = LaunchBackground(1);
        Assert.Equal(new Vector(2016, 591), follow.BackgroundCameraPosition);
        using var graphics = nativeSlots ? new StageGraphics(engine) : null;
        if (nativeSlots)
        {
            LoadStageGraphics(ocean.Value, engine.CurrentResourceState);
            CrossOceanResourceLine(36, DynamicProperty.PALETTE);
        }
        var marker = ocean.Value.Entries["events/native.json"][35];
        var position = new Vector(marker.GetProperty("x").GetInt32(), marker.GetProperty("y").GetInt32());
        var water = X1WhirlpoolController.Create(engine, position, marker.GetProperty("subtype").GetUInt16());
        Assert.NotNull(water);
        engine.CompleteGameplaySpawns();
        engine.Player.Origin = (4444, 512);
        engine.Camera.LeftTop = (4990, 511);
        for (int t = 0; t < 113; t++)
        {
            TickRecoveryActor(follow);
            TickRecoveryActor(water);
        }
        Assert.Equal(new Vector(2495, 815), follow.BackgroundCameraPosition);

        // Same two live placements and camera inputs as test_x1_launch_departure.
        for (int t = 0; t <= 232; t++)
        {
            int x = t < 2 ? 5118 + t : 5120 + (t - 2) * 4;
            engine.Player.Origin = (x, 654);
            engine.Camera.LeftTop = (x - 128, 511);
            TickRecoveryActor(controller);
            if (t != 0)
                TickRecoveryActor(controller.Ship);
            TickRecoveryActor(follow);
            TickRecoveryActor(water);
            if (nativeSlots && x is 5176 or 5984)
            {
                CrossOceanResourceLine(x == 5176 ? 39 : 45, DynamicProperty.BACKGROUND_TILE);
                CheckOceanWaterColor();
            }
            engine.CompleteGameplaySpawns();

            var scroll = BackgroundLayout.FindScroll();
            Assert.Same(t is >= 2 and < 216 ? (object)controller : follow, scroll);
            Assert.Equal(t is < 2 or >= 39 and < 198 or >= 216, scroll.BackgroundVisible);
            if (t is >= 2 and < 198)
                Assert.Equal(BackgroundFollowMode.Hold, follow.Mode);
            else
                Assert.Equal(BackgroundFollowMode.HalfX, follow.Mode);
            Vector? sample = t switch
            {
                2 or 19 or 37 => (2445, 152),
                3 => (2445, 408),
                20 => (2701, 408),
                36 => (2701, 152),
                38 => (2589, 158),
                39 => (2593, 158),
                197 => (3225, 159),
                198 => (3144, 559),
                199 => (3128, 575),
                214 => (2920, 815),
                215 => (2922, 815),
                216 => (2924, 815),
                232 => (2956, 815),
                _ => null
            };
            if (sample.HasValue)
                Assert.Equal(sample.Value, scroll.BackgroundCameraPosition);
        }
        Assert.Equal(4, water.Phase);
        if (nativeSlots)
        {
            Assert.Equal((5, 2, 2), (engine.ObjectTile, engine.BackgroundTile, engine.Palette));
            CheckOceanWaterColor();
        }
        Assert.Equal(new Vector(5912, 511), engine.Camera.LeftTop);
        foreach (var (x, y) in new[] { (5968, 672), (6096, 704) })
        {
            ColumnMap(x, y, 647);
            ColumnMap(x + 16, y, 648);
        }
        ColumnMap(6040, 576, 330);
    }

    [Theory]
    [InlineData(0, 5, 5119, true)]
    [InlineData(1, 22, 5904, true)]
    [InlineData(0, 5, 5119, false)]
    [InlineData(1, 22, 5904, false)]
    public void X1ShipExitCancelsEitherIncompletePageAndAllowsReentry(int point, int duration, int exitX, bool tracking)
    {
        var controller = SpawnShipMarker(false);
        var follow = tracking ? LaunchBackground(point) : null;
        TickRecoveryActor(controller);
        engine.CompleteGameplaySpawns();
        engine.Camera.LeftTop = (4992, 511);
        void Visit(int x)
        {
            engine.Player.Origin = (x, 654);
            TickRecoveryActor(controller);
            if (tracking)
                TickRecoveryActor(follow);
        }
        for (int t = 0; t < duration; t++)
            Visit(5120);
        Assert.True(controller.ControlsBackground);
        if (tracking)
            Assert.True(follow.Rising);
        for (int t = 0; t < 19; t++)
        {
            Visit(exitX);
            Assert.Equal(t < 18, controller.ControlsBackground);
            Assert.Equal(t == 18, controller.BackgroundVisible);
            if (tracking)
            {
                Assert.False(follow.Rising);
                Assert.Equal(BackgroundFollowMode.HalfX, follow.Mode);
                Assert.Equal(t == 18, BackgroundLayout.FindScroll().BackgroundVisible);
            }
        }
        if (tracking)
            Assert.Equal(new Vector(2496, 815), follow.BackgroundCameraPosition);
        Visit(5120);
        if (tracking)
            Assert.Equal(BackgroundFollowMode.Hold, follow.Mode);
        Assert.False(controller.BackgroundVisible);
        Visit(5120);
        Assert.True(controller.ControlsBackground);
        if (tracking)
            Assert.True(follow.Rising);
    }
}
