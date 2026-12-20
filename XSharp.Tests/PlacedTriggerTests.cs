using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (Player player, T field) PlaceTrigger<T>(string className, object options) where T : BaseTrigger
    {
        PrepareEventSpawning();
        var player = Target();
        player.CheckTouchingEntities = true;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(T).AssemblyQualifiedName!] = new(typeof(T)) { Called = true };
        var fixture = LevelPackageTests.Fixture();
        var props = JsonSerializer.SerializeToNode(options)!.AsObject();
        props["origin"] = JsonSerializer.SerializeToNode(new { x = 192, y = 128 });
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new { ClassName = className, Properties = props }));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        var field = Assert.Single(engine.Entities.OfType<T>());
        FinishSpawn(field);
        return (player, field);
    }

    [Theory]
    [InlineData("trigger_splitter", false)]
    [InlineData("trigger_splitter", true)]
    [InlineData("trigger_checkpoint_splitter", false)]
    [InlineData("trigger_checkpoint_splitter", true)]
    public void PlacedSplitterUsesEditorLineAndReseedsAfterLeaving(string className, bool horizontal)
    {
        var (player, field) = PlaceTrigger<SplitterTrigger>(className, new { Orientation = horizontal ? "HORIZONTAL" : "VERTICAL" });
        Assert.Equal(new Vector(64, 16), field.Hitbox.LeftTop);
        Assert.Equal(new Vector(320, 240), field.Hitbox.RightBottom);
        var directions = new List<SplitterTriggerDirection>();
        field.SplitterTriggerEvent += (_, actor, direction) =>
        {
            Assert.Same(player, actor);
            directions.Add(direction);
        };
        void Move(int distance, int across = 0)
        {
            player.Origin = field.Origin + (horizontal ? new Vector(across, distance) : new Vector(distance, across));
            player.UpdatePartition(true);
            field.PreThink();
            field.DoFrame();
        }
        int half = horizontal ? 128 : 112;
        Move(-6, -half);
        Move(0, -half);
        Move(5);
        Move(-7);
        Move(-7, half);
        Move(5, half);
        Move(5);
        Move(-1);
        Assert.Equal(new[] { SplitterTriggerDirection.FORWARD, SplitterTriggerDirection.BACKWARD,
            SplitterTriggerDirection.BACKWARD }, directions);
    }

    [Theory]
    [InlineData("trigger")]
    [InlineData("trigger_multiple")]
    [InlineData("trigger_once")]
    [InlineData("trigger_teleport")]
    [InlineData("trigger_teleport_relative")]
    [InlineData("trigger_push")]
    [InlineData("trigger_hurt")]
    [InlineData("trigger_checkpoint_once")]
    public void PlacedContactVolumeHasSelectableAreaAtOrigin(string name)
    {
        var (_, field) = PlaceTrigger<BaseTrigger>(name, new { });
        Assert.Equal(new Vector(176, 112), field.Hitbox.LeftTop);
        Assert.Equal(new Vector(208, 144), field.Hitbox.RightBottom);
    }

    [Fact]
    public void PlacedTriggerHonorsExplicitBoundsAndFiresOnSingleFrameEntry()
    {
        var (player, field) = LoadVolume<Trigger>("trigger", new { Once = true });
        int fired = 0;
        field.Activated += (_, actor) => { Assert.Same(player, actor); fired++; };
        StepVolume(field, player, 190);
        Assert.Equal(0, fired);
        StepVolume(field, player);
        Assert.Equal(1, fired);
        StepVolume(field, player, 190);
        StepVolume(field, player);
        Assert.Equal(1, fired);
    }
}
