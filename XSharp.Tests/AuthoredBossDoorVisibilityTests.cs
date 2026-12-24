using System.Text.Json.Nodes;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(null, false, false)]
    [InlineData(false, false, false)]
    [InlineData(true, true, false)]
    [InlineData(null, false, true)]
    [InlineData(true, true, true)]
    public void AuthoredBossDoorVisibilityKeepsOneLivePanelThroughOpening(bool? authored, bool visibleWhenClosed, bool horizontal)
    {
        PrepareEventSpawning();
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(BossDoor).AssemblyQualifiedName!] =
            new(typeof(BossDoor)) { Called = true };
        PrepareFacingSprite<BossDoorSprite>("BoosDoor", "Closed", 1);
        var sheet = Get<List<SpriteSheet>>("spriteSheets").Last();
        foreach (string name in new[] { "Opening", "PlayerCrossing", "Closing" })
            sheet.AddFrameSquence(name).AddFrame(new Box(0, 0, 32, 48), new Box(-8, -23, 32, 48));

        // No ClosingMaps here. The panel alone represents the closed door.
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X1";
        var properties = new JsonObject
        {
            ["origin"] = new JsonObject { ["x"] = 128, ["y"] = 128 },
            ["secondDoor"] = false,
            ["AutoCross"] = false
        };
        if (horizontal)
            properties[nameof(BossDoor.Orientation)] = nameof(BossDoorOrientation.HORIZONTAL);
        if (authored.HasValue)
            properties[nameof(BossDoor.AwaysVisible)] = authored.Value;
        fixture["entities/entities.json"].AsArray().Add(new JsonObject
        {
            ["ClassName"] = "boss_door",
            ["Properties"] = properties
        });
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var apply in LevelEntityLoader.Prepare(LevelPackage.Read(archive)))
            apply(engine);

        var door = Assert.Single(engine.Entities.OfType<BossDoor>());
        var panel = Assert.Single(engine.Entities.OfType<BossDoorSprite>());
        int spawns = 0;
        panel.SpawnEvent += _ => spawns++;
        engine.CompleteGameplaySpawns();
        Assert.True(door.Alive);
        Assert.Equal(visibleWhenClosed, door.AwaysVisible);
        Assert.Equal(1, spawns);
        Assert.True(panel.Alive);
        Assert.Same(door, panel.Door);
        Assert.Equal(BossDoorState.READY, door.State);
        Assert.Equal(horizontal ? NinetyRotation.ANGLE_90 : NinetyRotation.ANGLE_0, panel.Rotation);
        Assert.Equal(visibleWhenClosed, panel.Visible);
        Assert.Same(panel, Assert.Single(engine.GetSprites(panel.Layer).OfType<BossDoorSprite>()));

        door.Open();
        Assert.Equal(BossDoorState.OPENING, door.State);
        Assert.True(panel.Visible);
        Assert.Equal("Opening", panel.CurrentAnimation.Name);
        TickRecoveryActor(panel);
        Assert.Equal(BossDoorState.OPEN, door.State);
        Assert.Equal("PlayerCrossing", panel.CurrentAnimation.Name);
        Assert.True(panel.Visible);
        Assert.Equal(1, spawns);
        Assert.Same(panel, Assert.Single(engine.Entities.OfType<BossDoorSprite>()));
    }
}
