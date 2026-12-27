using System.Text.Json;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class TiledMapAnimationTests : IDisposable
{
    private readonly string folder = Directory.CreateTempSubdirectory("XSharp-Tiled-Animation-").FullName;
    private string ProjectPath => Path.Combine(folder, "Level.xproject");
    private string Sheet => Path.Combine(folder, "tiles.png");

    public void Dispose() => Directory.Delete(folder, true);

    private static uint Pixel(int x, int y) => (x / 16) switch
    {
        0 => 0xFF227711,
        1 => x % 16 == 0 && y == 1 ? 0xFFFF7B10u : 0xFF1177DDu,
        _ => x % 16 < 6 && y > 3 ? 0u : 0xFFAD70B9u
    };

    private static ushort[] Pairs(ProjectEntity entity, string name) =>
        entity.Properties[name]!.Deserialize<ushort[]>()!;

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ImportsExternalTimelineWithTransformsOffsetsAndOriginalCollision(bool xml)
    {
        TiledTestPng.Write(Sheet, 48, 16, Pixel);
        string map = Path.Combine(folder, xml ? "room.tmx" : "room.tmj");
        string tileset = Path.Combine(folder, xml ? "tiles.tsx" : "tiles.tsj");
        File.WriteAllText(tileset, xml ? """
            <tileset name="Signal" tilewidth="16" tileheight="16" tilecount="3" columns="3">
              <image source="tiles.png" width="48" height="16"/>
              <tile id="0">
                <properties><property name="solid" type="bool" value="true"/></properties>
                <animation>
                  <frame tileid="1" duration="83"/><frame tileid="2" duration="117"/><frame tileid="1" duration="251"/>
                </animation>
              </tile>
              <tile id="1"><properties><property name="collision" type="int" value="18"/></properties></tile>
            </tileset>
            """ : """
            {"name":"Signal","tilewidth":16,"tileheight":16,"tilecount":3,"columns":3,"image":"tiles.png","tiles":[
              {"id":0,"properties":[{"name":"solid","type":"bool","value":true}],
               "animation":[{"tileid":1,"duration":83},{"tileid":2,"duration":117},{"tileid":1,"duration":251}]},
              {"id":1,"properties":[{"name":"collision","type":"int","value":18}]}]}
            """);
        File.WriteAllText(map, xml ? """
            <map orientation="orthogonal" width="5" height="4" tilewidth="16" tileheight="16">
              <tileset firstgid="7" source="tiles.tsx"/>
              <layer name="Background" width="1" height="1"><data encoding="csv">7</data></layer>
              <group offsetx="8" offsety="16">
                <layer name="Foreground" width="3" height="2" offsetx="8">
                  <data encoding="csv">7,2147483655,7,536870919,2147483655,0</data>
                </layer>
              </group>
            </map>
            """ : """
            {"orientation":"orthogonal","width":5,"height":4,"tilewidth":16,"tileheight":16,
             "tilesets":[{"firstgid":7,"source":"tiles.tsj"}],
             "layers":[{"type":"tilelayer","name":"Background","width":1,"height":1,"data":[7]},
               {"type":"group","offsetx":8,"offsety":16,"layers":[
                 {"type":"tilelayer","name":"Foreground","width":3,"height":2,"offsetx":8,
                  "data":[7,2147483655,7,536870919,2147483655,0]}]}]}
            """);

        var result = TiledMapImporter.Import(map, ProjectPath);
        var project = result.Project;
        var foreground = project.Layers.Single(l => l.Name == "ForegroundLayout");
        var background = project.Layers.Single(l => l.Name == "BackgroundLayout");
        var preview = new TilemapPreview(ProjectStorage.ReadAssets(project, ProjectPath), foreground.Tilemap);
        Assert.Contains(result.Warnings, w => w.Contains("Background") && w.Contains("static"));
        Assert.All(preview.Pixels(background.Cells[0]), pixel => Assert.Equal(Pixel(0, 0), pixel));
        Assert.Equal(3, project.Entities.Count);
        Check(16, 16, [0, 0, 32, 0], (x, y) => (x, y));
        Check(32, 16, [0, 0, 0, 16], (x, y) => (15 - x, y));
        Check(16, 32, [0, 0], (x, y) => (y, x));
        Assert.Equal(-1, foreground.Cells[13]);

        void Check(int x, int y, ushort[] cells, Func<int, int, (int X, int Y)> transform)
        {
            var track = project.Entities.Single(e => e.X == x && e.Y == y);
            Assert.Equal("env_map_animation", track.ClassName);
            Assert.Equal(foreground.Tilemap, track.Properties["ReplacementTilemap"]!.GetValue<string>());
            Assert.Equal(cells, Pairs(track, "Cells"));
            var frames = Pairs(track, "Frames");
            Assert.Equal(6, frames.Length);
            Assert.Equal(new ushort[] { 83, 117, 251 }, new[] { frames[1], frames[3], frames[5] });
            Assert.Equal(frames[0], frames[4]);
            var clock = new MapAnimationSequence(frames);
            foreach (long tick in new long[] { 0, 4, 5, 11, 12, 27, 28, 32, 33, 66, 451, 10_000_000 })
            {
                long phase = tick * 1000 % (451 * 60);
                int expected = phase >= 83 * 60 && phase < 200 * 60 ? frames[2] : frames[0];
                Assert.Equal(expected, clock.MapAtTick(tick));
            }
            for (int i = 0; i < cells.Length; i += 2)
                Assert.Equal((int)frames[0], foreground.Cells[(y + cells[i + 1]) / 16 * project.Width + (x + cells[i]) / 16]);
            for (int frame = 0; frame < 2; frame++)
            {
                int id = frames[frame * 2];
                Assert.Equal(0x3B, preview.Collision(id));
                var pixels = preview.Pixels(id);
                for (int j = 0; j < pixels.Length; j++)
                {
                    var position = transform(j % 16, j / 16);
                    Assert.Equal(Pixel((frame + 1) * 16 + position.X, position.Y), pixels[j]);
                }
            }
        }

        var second = TiledMapImporter.Import(map, Path.Combine(folder, "Other.xproject")).Project;
        Assert.Equal(project.Entities.Select(e => e.Id), second.Entities.Select(e => e.Id));
        File.Delete(Sheet);
        File.Delete(tileset);
        File.Delete(map);
        string archive = Path.Combine(folder, "built.xlevel");
        MapDocument.Open(ProjectPath).Build(archive);
        LevelPackage.Read(archive).ValidateForRuntime();
        var reloaded = ProjectStorage.Import(archive, Path.Combine(folder, "Reopened.xproject"));
        foreach (var original in project.Entities)
        {
            var saved = reloaded.Entities.Single(e => e.Id == original.Id);
            Assert.Equal((original.X, original.Y), (saved.X, saved.Y));
            Assert.Equal(Pairs(original, "Frames"), Pairs(saved, "Frames"));
            Assert.Equal(Pairs(original, "Cells"), Pairs(saved, "Cells"));
        }
    }

    [Fact]
    public void InfiniteLargeTileKeepsItsConstantHalfAndAnimatesTheOtherThroughTransparency()
    {
        TiledTestPng.Write(Sheet, 64, 16, (x, _) =>
            x % 32 < 16 ? 0xFF668899u : x < 32 ? 0u : 0xFFDDEEFFu);
        string map = Path.Combine(folder, "chunk.json");
        File.WriteAllText(map, """
            {"orientation":"orthogonal","infinite":true,"tilewidth":32,"tileheight":16,
             "tilesets":[{"firstgid":1,"image":"tiles.png","tilewidth":32,"tileheight":16,
               "tiles":[{"id":0,"animation":[{"tileid":0,"duration":17},{"tileid":1,"duration":43}]}]}],
             "layers":[{"type":"tilelayer","name":"ForegroundLayout","offsetx":4,"chunks":[
               {"x":-2,"y":-3,"width":1,"height":1,"data":[1]}]},
               {"type":"tilelayer","name":"Details","chunks":[{"x":-2,"y":-3,"width":1,"height":1,"data":[0]}]}]}
            """);
        var project = TiledMapImporter.Import(map, ProjectPath).Project;
        var track = Assert.Single(project.Entities);
        Assert.Equal(-76, project.Metadata["tiled"]!["originX"]!.GetValue<int>());
        Assert.Equal((32d, 0d), (track.X, track.Y));
        var cells = project.Layers.Single(l => l.Name == "ForegroundLayout").Cells;
        Assert.True(cells[1] > 0);
        Assert.Equal(0, cells[2]);
        var frames = Pairs(track, "Frames");
        Assert.Equal(new ushort[] { 0, 17, frames[2], 43 }, frames);
        Assert.NotEqual((ushort)0, frames[2]);
    }

    private LevelProject ImportSimple(string frames, int width = 1, int height = 1, int offset = 0)
    {
        TiledTestPng.Write(Sheet, 48, 16, Pixel);
        string map = Path.Combine(folder, "simple.tmj");
        File.WriteAllText(map, $$$"""
            {"orientation":"orthogonal","width":{{{width}}},"height":{{{height}}},"tilewidth":16,"tileheight":16,
             "tilesets":[{"firstgid":1,"tilewidth":16,"tileheight":16,"image":"tiles.png",
                "tiles":[{"id":0,"animation":{{{frames}}}}]},
                {"firstgid":4,"tilewidth":16,"tileheight":16,"image":"tiles.png"}],
             "layers":[{"type":"tilelayer","width":{{{width}}},"height":{{{height}}},"offsetx":{{{offset}}},
                "data":[{{{string.Join(",", Enumerable.Repeat("1", width * height))}}}]}]}
            """);
        var result = TiledMapImporter.Import(map, ProjectPath);
        if (offset != 0) Assert.Contains(result.Warnings, w => w.Contains("static") && w.Contains("16"));
        return result.Project;
    }

    [Fact]
    public void RepeatedCellsAndLongDurationsSplitAtTheNativePairBounds()
    {
        var project = ImportSimple("""[{"tileid":0,"duration":65536},{"tileid":2,"duration":9}]""", 683, 3);
        Assert.Equal(2, project.Entities.Count);
        Assert.Equal(4096, Pairs(project.Entities[0], "Cells").Length);
        Assert.Equal(new ushort[] { 0, 0 }, Pairs(project.Entities[1], "Cells"));
        Assert.Equal((682 * 16d, 32d), (project.Entities[1].X, project.Entities[1].Y));
        foreach (var track in project.Entities)
        {
            var frames = Pairs(track, "Frames");
            Assert.Equal(new ushort[] { frames[0], 65535, frames[0], 1, frames[4], 9 }, frames);
        }
    }

    [Theory]
    [InlineData(2049, 1)]
    [InlineData(1, 2049)]
    public void RejectsAnimationTargetsBeyondSignedPixelCoordinates(int width, int height)
    {
        var error = Assert.Throws<InvalidDataException>(() =>
            ImportSimple("""[{"tileid":1,"duration":50},{"tileid":2,"duration":50}]""", width, height));
        Assert.Contains("32752", error.Message);
        Assert.False(File.Exists(ProjectPath));
    }

    [Fact]
    public void UnalignedTileDoesNotReplaceAdjacentForegroundPixels()
    {
        var project = ImportSimple("""[{"tileid":1,"duration":80},{"tileid":2,"duration":90}]""", offset: 1);
        Assert.Empty(project.Entities);
        var grid = project.Layers.Single();
        var preview = new TilemapPreview(ProjectStorage.ReadAssets(project, ProjectPath), grid.Tilemap);
        Assert.Equal(0u, preview.Pixels(grid.Cells[0])[0]);
        Assert.Equal(Pixel(0, 0), preview.Pixels(grid.Cells[0])[1]);
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("[{\"tileid\":1,\"duration\":0}]")]
    [InlineData("[{\"tileid\":-1,\"duration\":30}]")]
    [InlineData("[{\"tileid\":3,\"duration\":10}]")]
    [InlineData("[{\"tileid\":0,\"duration\":2147483647}]")]
    public void InvalidFramesAndLocalIdsCrossingIntoTheNextSheetCannotPublish(string frames)
    {
        Assert.Throws<InvalidDataException>(() => ImportSimple(frames));
        Assert.False(File.Exists(ProjectPath));
        Assert.False(Directory.Exists(Path.ChangeExtension(ProjectPath, ".assets")));
    }
}
