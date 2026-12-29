using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(1, 0x80, 3832, 679, true, false, false)]
    [InlineData(2, 0x82, 2808, 1127, true, false, false)]
    [InlineData(4, 0x86, 2040, 1191, true, false, false)]
    [InlineData(5, 0x08, 5368, 1719, true, false, false)]
    [InlineData(5, 0x89, 5624, 1719, true, false, false)]
    [InlineData(6, 0x84, 1784, 551, true, false, false)]
    [InlineData(7, 0x83, 1272, 4791, true, false, false)]
    [InlineData(8, 0x85, 2808, 679, true, false, false)]
    [InlineData(1, 0x80, 3832, 679, false, false, false)]
    [InlineData(1, 0x80, 3832, 679, true, true, false)]
    [InlineData(1, 0x80, 3832, 679, true, false, true)]
    public void X2HunterDoorAcceptsAnUnrecoveredAssignmentAndBothClosedColumns(
        byte stage, byte parameter, int x, int y, bool matches, bool recovered, bool edited)
    {
        PrepareX2CameraPool(true);
        var level = new LevelDefinition("hunter", () => Stream.Null);
        var manager = new CampaignGameManager("hunter", [level], level.Id) { SourceGame = OriginalGame.X2 };
        manager.Context.X2HunterRooms = matches ? new(stage, stage, 0) : default;
        if (recovered) manager.Context.ZeroParts = X2ZeroParts.Head;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        // This fixture stops before body activation. A missing optional
        // module must never open a route into an empty room.
        var point = new Vector(x, y);
        X2EncounterTerrain(stage.ToString("00"), new Box(x - 24, y - 39, 80, 80));
        X2VerticalDoor.PlaceHunter(engine, point, parameter);
        Assert.Empty(engine.Entities.OfType<X2VerticalDoor>());
        engine.Content.Register(OriginalGame.X2, 0x36, (_, _, _) => null, typeof(BossDoorSprite));
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        actions[typeof(BossDoor).AssemblyQualifiedName!] = new(typeof(BossDoor)) { Called = true };
        PrepareFacingSprite<BossDoorSprite>("BoosDoor", "Closed", 1);
        var sheet = Get<List<SpriteSheet>>("spriteSheets").Last();
        foreach (string name in new[] { "Opening", "PlayerCrossing", "Closing" })
            sheet.AddFrameSquence(name).AddFrame(new Box(0, 0, 32, 48), new Box(-8, -23, 32, 48));

        X2VerticalDoor.PlaceHunter(engine, point, parameter);
        if (!X2HunterRoomData.TryPanels(stage, parameter, out var opening, out var closing))
        {
            Assert.False(File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")));
            Assert.Empty(engine.Entities.OfType<X2VerticalDoor>());
            return;
        }
        var marker = Assert.Single(engine.Entities.OfType<X2VerticalDoor>());
        var layout = engine.World.ForegroundLayout;
        Vector Cell(int i) => point + (i / 3 * 16, (i % 3 - 1) * 16);
        for (int i = 0; i < 6; i++)
            Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", closing[i]), layout.GetMapFrom(Cell(i)));
        if (edited) layout.SetMapLocal(Cell(5), engine.ResolveLevelMap("ForegroundTilemap", opening[5]));

        engine.Camera.Size = (256, 224);
        engine.Camera.SetOrigin(point, false);
        Assert.True(marker.TryReserve(point));
        marker.Spawn();
        FinishSpawn(marker);
        Assert.False(marker.AdmitsContact);
        var slots = X2VerticalDoor.StageObjects(engine).Pool;
        Assert.Equal(15, slots.FreeCount);
        VisitRematchActor(marker);
        bool available = matches && !recovered && !edited;
        Assert.Equal(available, marker.AdmitsContact);
        Assert.Equal(available ? 15 : 16, slots.FreeCount);
        if (!available)
        {
            Assert.True(marker.MarkedToRemove);
            Assert.Empty(engine.Entities.OfType<BossDoor>());
            for (int i = 0; i < 6; i++)
                Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", edited && i == 5 ? opening[i] : closing[i]),
                    layout.GetMapFrom(Cell(i)));
            return;
        }

        var door = Assert.Single(engine.Entities.OfType<BossDoor>());
        Assert.False(door.StartBossBattle);
        Assert.Equal((parameter & 128) != 0, marker.StartsBossBattle);
        Assert.Equal((parameter & 128) != 0, door.FinalSound);
        Assert.Equal(opening, door.OpeningMaps);
        Assert.Equal(closing, door.ClosingMaps);
        Assert.Null(engine.Boss);
        engine.CompleteGameplaySpawns();
        Assert.True(door.Alive);
        VisitRematchActor(marker);
        Assert.Single(engine.Entities.OfType<BossDoor>());
    }
}
