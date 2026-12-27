using System.Globalization;
using System.Text.Json.Nodes;
using XSharp.Engine.IO;
using XSharp.Graphics;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class TiledMapRoundTripTests : IDisposable
{
    private readonly string root = Directory.CreateTempSubdirectory("xsharp-tiled-").FullName;

    [Theory]
    [InlineData("tmj")]
    [InlineData("tmx")]
    public void ExternalAtlasMapCanBeEditedAndCompiledWithoutItsSourceTree(string extension)
    {
        string map = WriteMap(extension);
        string project = Path.Combine(root, "level.xproject");
        string runtime = Path.Combine(root, "level.xlevel");
        var imported = TiledMapImporter.Import(map, project, "X2");
        Assert.Equal((4, 2), (imported.Project.Width, imported.Project.Height));

        // Make both the map and the nested tileset/image paths unavailable before reopening.
        string offline = Path.Combine(root, "offline");
        Directory.Move(Path.GetDirectoryName(map)!, offline);
        var document = MapDocument.Open(project);
        var image = Assert.Single(document.Assets, asset => asset.Key.StartsWith("images/", StringComparison.Ordinal));
        Assert.Equal(File.ReadAllBytes(Path.Combine(offline, "sets", "art", "colors.png")), image.Value);
        AssertImportedTiles(document);

        var clock = document.Project.Entities.Single(entity => entity.ClassName == "logic_timer");
        Assert.Equal("clock", clock.TargetName);
        Assert.Equal((30.5, 12.25), (clock.X, clock.Y));
        Assert.Equal(37, clock.Properties["Interval"]!.GetValue<int>());
        var zone = document.Project.Entities.Single(entity => entity.ClassName == "trigger_once");
        Assert.Equal(new CameraRegion(37, 17, 12, 8), CameraPreview.TriggerBounds(zone));

        var floor = document.Project.Layers.Single(layer => layer.Name == "ForegroundLayout");
        document.Paint(floor.Name, 2, 0, floor.Cells[6]);
        document.UpdateEntity(clock.Id, entity => entity.Properties["Interval"] = 43);
        document.Save();

        var saved = MapDocument.Open(project);
        AssertImportedTiles(saved, painted: true);
        saved.Build(runtime);
        var package = LevelPackage.Read(runtime);
        package.ValidateForRuntime();
        Assert.Equal("X2", package.Game.ToString());
        Assert.Equal((ushort) 7, package.Stage);
        Assert.Equal("Lab & deck", package.Entries["level.json"].GetProperty("name").GetString());
        AssertRuntimeEntities(package);

        // Expand the compiled scene/block matrices. The native format pads the level to a full scene.
        var rebuilt = ProjectStorage.Import(runtime, Path.Combine(root, "rebuilt.xproject"));
        Assert.Equal((16, 16), (rebuilt.Width, rebuilt.Height));
        Assert.Equal(3, rebuilt.Layers.Count);
        foreach (var layer in saved.Project.Layers)
        {
            var actual = rebuilt.Layers.Single(candidate => candidate.Name == layer.Name);
            Assert.Equal(layer.Tilemap, actual.Tilemap);
            Assert.Equal(layer.ParentLayout, actual.ParentLayout);
            Assert.Equal(layer.AboveActors, actual.AboveActors);
            Assert.Equal(layer.Visible, actual.Visible);
            Assert.Equal(layer.Locked, actual.Locked);
            Assert.Equal(layer.Opacity, actual.Opacity);
            int[] expected = Enumerable.Repeat(-1, 256).ToArray();
            Array.Copy(layer.Cells, 0, expected, 0, 4);
            Array.Copy(layer.Cells, 4, expected, 16, 4);
            Assert.Equal(expected, actual.Cells);
        }
        AssertRuntimeAtlas(package, saved);
    }

    [Theory]
    [InlineData("tmx", -16)]
    [InlineData("tmj", -32)]
    public void TileObjectsInheritExternalTileDefaultsAtTheirTranslatedAnchors(string extension, int originX)
    {
        string map = WriteMap(extension);
        string source = Path.GetDirectoryName(map)!;
        bool xml = extension == "tmx";
        File.WriteAllText(Path.Combine(source, "sets", xml ? "actors.tsx" : "actors.tsj"), xml ? """
            <tileset name="Actors" tilewidth="16" tileheight="16" columns="2" tilecount="2" margin="1" spacing="1">
              <image source="art/colors.png" width="35" height="18"/>
              <tile id="0" type="spawn"/>
              <tile id="1" class="logic_timer"><properties>
                <property name="Interval" type="int" value="37"/>
                <property name="StartDisabled" type="bool" value="true"/>
                <property name="solid" type="bool" value="true"/>
              </properties></tile>
            </tileset>
            """ : """
            {"name":"Actors","tilewidth":16,"tileheight":16,"columns":2,"tilecount":2,"margin":1,"spacing":1,
             "image":"art/colors.png","tiles":[{"id":0,"type":"spawn"},{"id":1,"class":"logic_timer","properties":[
               {"name":"Interval","type":"int","value":37},{"name":"StartDisabled","type":"bool","value":true},
               {"name":"solid","type":"bool","value":true}]}]}
            """);
        // The same tile in the grid supplies pixels and collision only. The flipped GID
        // on the object still resolves to local tile 1 of the second tileset.
        File.WriteAllText(map, xml ? """
            <map orientation="orthogonal" width="2" height="2" tilewidth="16" tileheight="16">
              <tileset firstgid="1" source="sets/patterns.tsx"/><tileset firstgid="17" source="sets/actors.tsx"/>
              <layer width="2" height="2" offsetx="-16" offsety="-16"><data encoding="csv">1,18,17,0</data></layer>
              <group offsetx="4.25" offsety="-1.5"><objectgroup offsetx="0.75" offsety="-2.5">
                <object id="1" gid="17" x="-8" y="-3" width="16" height="16"/>
                <object id="2" gid="4026531858" name="clock" x="-12.5" y="-2" width="16" height="16">
                  <properties><property name="Interval" type="int" value="43"/></properties>
                </object>
                <object id="3" gid="18" x="-18" y="7" width="16" height="16"/>
                <object id="4" gid="17" type="checkpoint" x="-10" y="5"/>
                <object id="5" gid="17" visible="0"/>
              </objectgroup></group>
            </map>
            """ : """
            {"orientation":"orthogonal","infinite":true,"width":0,"height":0,"tilewidth":16,"tileheight":16,
             "tilesets":[{"firstgid":1,"source":"sets/patterns.tsj"},{"firstgid":17,"source":"sets/actors.tsj"}],
             "layers":[{"type":"tilelayer","startx":-2,"starty":-1,
               "chunks":[{"x":-2,"y":-1,"width":2,"height":2,"data":[1,18,17,0]}]},
              {"type":"group","offsetx":4.25,"offsety":-1.5,"layers":[
               {"type":"objectgroup","offsetx":0.75,"offsety":-2.5,"objects":[
                {"id":1,"gid":17,"x":-8,"y":-3,"width":16,"height":16},
                {"id":2,"gid":4026531858,"name":"clock","x":-12.5,"y":-2,"width":16,"height":16,
                 "properties":[{"name":"Interval","type":"int","value":43}]},
                {"id":3,"gid":18,"x":-18,"y":7,"width":16,"height":16},
                {"id":4,"gid":17,"type":"checkpoint","x":-10,"y":5},
                {"id":5,"gid":17,"visible":false}]}]}]}
            """);

        string project = Path.Combine(root, "actors.xproject");
        TiledMapImporter.Import(map, project);
        Directory.Move(source, Path.Combine(root, "offline"));
        var document = MapDocument.Open(project);
        string runtime = Path.Combine(root, "actors.xlevel");
        document.Build(runtime);
        var rebuilt = ProjectStorage.Import(runtime, Path.Combine(root, "rebuilt.xproject"));
        foreach (var level in new[] { document.Project, rebuilt })
        {
            Assert.Equal(originX, level.Metadata["tiled"]!["originX"]!.GetValue<int>());
            Assert.Equal(-16, level.Metadata["tiled"]!["originY"]!.GetValue<int>());
            Assert.Equal(2, level.Checkpoints.Count);
            Assert.True(JsonNode.DeepEquals(ProjectTemplate.Position(-3 - originX, 9), level.Metadata["spawn"]));
            Assert.True(JsonNode.DeepEquals(ProjectTemplate.Position(-5 - originX, 17), level.Checkpoints[1]!["spawn"]));
            Assert.Equal(2, level.Entities.Count);
            Assert.All(level.Entities, timer =>
            {
                Assert.Equal("logic_timer", timer.ClassName);
                Assert.True(timer.Properties["StartDisabled"]!.GetValue<bool>());
                Assert.False(timer.Properties.ContainsKey("solid"));
            });
            var clock = level.Entities.Single(timer => timer.TargetName == "clock");
            Assert.Equal((-7.5 - originX, 10d), (clock.X, clock.Y));
            Assert.Equal(43, clock.Properties["Interval"]!.GetValue<int>());
            Assert.Equal(37, level.Entities.Single(timer => timer != clock).Properties["Interval"]!.GetValue<int>());
            var layer = Assert.Single(level.Layers);
            Assert.Equal(0x3B, new TilemapPreview(document.Assets, layer.Tilemap).Collision(layer.Cells[1]));
            Assert.Equal("logic_timer", level.Metadata["tiledObjectTiles"]!["18"]!["class"]!.GetValue<string>());
            var original = level.Metadata["tiledObjectLayers"]![0]!["layer"]!["objects"]![1]!;
            Assert.Equal(4026531858u, original["gid"]!.GetValue<uint>());
            Assert.Single(original["properties"]!.AsArray());
        }
    }

    private static void AssertRuntimeEntities(LevelPackage package)
    {
        var start = package.Entries["level.json"].GetProperty("spawn");
        var checkpoint = package.Entries["checkpoints/checkpoints.json"][0].GetProperty("spawn");
        foreach (var spawn in new[] { start, checkpoint })
            Assert.Equal((9d, 10d), (spawn.GetProperty("x").GetDouble(), spawn.GetProperty("y").GetDouble()));

        var entities = package.Entries["entities/entities.json"];
        var timer = entities.EnumerateArray()
            .Single(entity => entity.GetProperty("ClassName").GetString() == "logic_timer").GetProperty("Properties");
        Assert.Equal("clock", timer.GetProperty("targetname").GetString());
        Assert.Equal(43, timer.GetProperty("Interval").GetInt32());
        Assert.True(timer.GetProperty("StartDisabled").GetBoolean());
        Assert.Equal(0.125, timer.GetProperty("RefireTime").GetDouble());
        var origin = timer.GetProperty("origin");
        Assert.Equal((30.5, 12.25), (origin.GetProperty("x").GetDouble(), origin.GetProperty("y").GetDouble()));

        var zone = entities.EnumerateArray().Single(entity => entity.GetProperty("ClassName").GetString() == "trigger_once");
        var hitbox = zone.GetProperty("Properties").GetProperty("Hitbox");
        Assert.Equal(new CameraRegion(37, 17, 12, 8), LevelSettingsEditor.Bounds(JsonNode.Parse(hitbox.GetRawText())));
    }

    private static void AssertImportedTiles(MapDocument document, bool painted = false)
    {
        var layers = document.Project.Layers;
        Assert.All(layers, layer => Assert.Equal((4, 2), document.Size(layer)));
        var floor = layers.Single(layer => layer.Name == "ForegroundLayout");
        var background = layers.Single(layer => layer.Name == "BackgroundLayout");
        var clouds = layers.Single(layer => layer.Name == "Clouds");
        Assert.True(clouds.Locked);
        Assert.False(clouds.Visible);
        Assert.True(clouds.AboveActors);
        Assert.Equal(0.375f, clouds.Opacity);
        Assert.Equal("ForegroundLayout", clouds.ParentLayout);
        Assert.Equal(background.Tilemap, floor.Tilemap);
        Assert.Equal(clouds.Tilemap, floor.Tilemap);

        var preview = new TilemapPreview(document.Assets, floor.Tilemap);
        int[] cells = floor.Cells;
        Assert.Equal(painted ? cells[6] : -1, cells[2]);
        Assert.Equal(-1, cells[4]);
        Assert.Equal(cells[0], cells[5]);
        Assert.Equal(new[] { -1, -1, -1, cells[3], -1, -1, -1, -1 }, background.Cells);
        Assert.Equal(new[] { -1, cells[0], -1, -1, -1, -1, -1, -1 }, clouds.Cells);

        void Check(int index, int collision, Func<int, int, uint> color)
        {
            int map = cells[index];
            Assert.InRange(map, 0, preview.Count - 1);
            Assert.Equal(collision, preview.Collision(map));
            var expected = Enumerable.Range(0, 256).Select(i => color(i % 16, i / 16)).ToArray();
            Assert.Equal(expected, preview.Pixels(map));
        }

        Check(0, 0x3B, Left);
        Check(1, 0x3B, (x, y) => Left(15 - x, y));
        Check(3, 0x12, Right);
        Check(6, 0x3B, (x, y) => Left(y, 15 - x)); // Diagonal then horizontal, 90 degrees clockwise.
        Check(7, 0x12, (x, y) => Right(x, 15 - y));
    }

    private static void AssertRuntimeAtlas(LevelPackage package, MapDocument saved)
    {
        var floor = saved.Project.Layers.Single(layer => layer.Name == "ForegroundLayout");
        var preview = new TilemapPreview(saved.Assets, floor.Tilemap);
        var atlas = new LevelAtlas(package, [floor.Tilemap]);
        var palette = package.Resources("palettes").Single(p => p.GetProperty("name").GetString() == atlas.PaletteName)
            .GetProperty("colors").EnumerateArray()
            .Select(c => Color.FromRgba(uint.Parse(c.GetString()!.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture)))
            .ToArray();
        var maps = package.Resources("tilemaps").Single(p => p.GetProperty("name").GetString() == floor.Tilemap).GetProperty("maps");
        foreach (int map in floor.Cells.Where(id => id >= 0).Distinct())
        {
            Assert.Equal(preview.Collision(map), maps[map].GetProperty("collision").GetInt32());
            int id = atlas.MapOffsets[floor.Tilemap] + map;
            int left = id % (LevelAtlas.Width / 16) * 16;
            int top = id / (LevelAtlas.Width / 16) * 16;
            var actual = new uint[256];
            for (int y = 0; y < 16; y++)
                for (int x = 0; x < 16; x++)
                    actual[y * 16 + x] = unchecked((uint) palette[atlas.Pixels[(top + y) * LevelAtlas.Width + left + x]].ToBgra());
            Assert.Equal(preview.Pixels(map), actual);
        }
    }

    [Theory]
    [InlineData("tmj")]
    [InlineData("tmx")]
    public void MissingAtlasCannotFallBackToAnUnrelatedImageBesideTheMap(string extension)
    {
        string map = WriteMap(extension);
        string source = Path.GetDirectoryName(map)!;
        string decoy = Directory.CreateDirectory(Path.Combine(source, "art")).FullName;
        File.Move(Path.Combine(source, "sets", "art", "colors.png"), Path.Combine(decoy, "colors.png"));
        string output = Directory.CreateDirectory(Path.Combine(root, "output")).FullName;
        var error = Assert.Throws<InvalidDataException>(() =>
            TiledMapImporter.Import(map, Path.Combine(output, "level.xproject")));
        Assert.Contains("colors.png", error.Message);
        Assert.Empty(Directory.EnumerateFiles(output, "*", SearchOption.AllDirectories));
    }

    [Theory]
    [InlineData("level.xproject")]
    [InlineData("level.assets/keep.txt")]
    public void ExistingProjectOrAssetsSurviveRejectedImport(string existing)
    {
        string map = WriteMap("tmj");
        string output = Path.Combine(root, "output");
        string sentinel = Path.GetFullPath(existing, output);
        Directory.CreateDirectory(Path.GetDirectoryName(sentinel)!);
        File.WriteAllText(sentinel, "keep me");
        Assert.Throws<IOException>(() => TiledMapImporter.Import(map, Path.Combine(output, "level.xproject")));
        Assert.Equal(sentinel, Assert.Single(Directory.EnumerateFiles(output, "*", SearchOption.AllDirectories)));
        Assert.Equal("keep me", File.ReadAllText(sentinel));
    }

    private static uint Left(int x, int y) => (x, y) switch
    {
        (< 4, _) => 0xFF123456u,
        (_, < 3) => 0xFF891726u,
        (7, 10) => 0xFFFFA914u,
        _ => 0
    };

    private static uint Right(int x, int y) => x + 2 * y < 22 ? 0xFF6C10CDu : 0xFFCD6F2Cu;

    private string WriteMap(string extension)
    {
        bool xml = extension == "tmx";
        string source = Path.Combine(root, "source");
        string sets = Path.Combine(source, "sets");
        string art = Directory.CreateDirectory(Path.Combine(sets, "art")).FullName;
        TiledTestPng.Write(Path.Combine(art, "colors.png"), 35, 18, (x, y) =>
            y is 0 or 17 || x is 0 or 17 or 34 ? 0xFFFF00FFu : x < 17 ? Left(x - 1, y - 1) : Right(x - 18, y - 1));
        File.WriteAllText(Path.Combine(sets, xml ? "patterns.tsx" : "patterns.tsj"), xml ? Tsx : Tsj);
        string map = Path.Combine(source, "room." + extension);
        File.WriteAllText(map, xml ? Tmx : Tmj);
        return map;
    }

    public void Dispose()
    {
        Directory.Delete(root, recursive: true);
    }

    private const string Tsj = """
        {
          "type":"tileset", "name":"Patterns", "tilewidth":16, "tileheight":16,
          "columns":2, "tilecount":2, "margin":1, "spacing":1,
          "image":"art/colors.png", "imagewidth":35, "imageheight":18,
          "tiles":[
            {"id":0,"properties":[{"name":"solid","type":"bool","value":true}]},
            {"id":1,"properties":[{"name":"collision","type":"int","value":18}]}
          ]
        }
        """;

    private const string Tsx = """
        <tileset name="Patterns" tilewidth="16" tileheight="16" columns="2" tilecount="2" margin="1" spacing="1">
          <image source="art/colors.png" width="35" height="18"/>
          <tile id="0"><properties><property name="solid" type="bool" value="true"/></properties></tile>
          <tile id="1"><properties><property name="collision" type="int" value="18"/></properties></tile>
        </tileset>
        """;

    private const string Tmj = """
        {
          "type":"map", "orientation":"orthogonal", "renderorder":"right-down", "infinite":false,
          "width":4, "height":2, "tilewidth":16, "tileheight":16,
          "properties":[{"name":"stageId","type":"int","value":7},{"name":"name","type":"string","value":"Lab & deck"}],
          "tilesets":[{"firstgid":1,"source":"sets/patterns.tsj"}],
          "layers":[
            {"id":1,"type":"tilelayer","name":"BackgroundLayout","width":4,"height":2,"data":[0,0,0,2,0,0,0,0]},
            {"id":2,"type":"tilelayer","name":"ForegroundLayout","width":4,"height":2,
             "data":[1,2147483649,0,2,0,1,2684354561,1073741826]},
            {"id":3,"type":"group","name":"Details","locked":true,"visible":false,"opacity":0.5,"layers":[
              {"id":4,"type":"tilelayer","name":"Clouds","width":4,"height":2,"opacity":0.75,
               "properties":[{"name":"aboveActors","type":"bool","value":true}],"data":[0,1,0,0,0,0,0,0]}
            ]},
            {"id":5,"type":"group","name":"Logic","offsetx":4,"offsety":2,"layers":[
              {"id":6,"type":"objectgroup","name":"Actors","offsetx":1,"offsety":2,"objects":[
                {"id":1,"class":"spawn","x":4,"y":6,"point":true},
                {"id":2,"class":"logic_timer","name":"clock","x":25.5,"y":8.25,"point":true,"properties":[
                  {"name":"Interval","type":"int","value":37},
                  {"name":"StartDisabled","type":"bool","value":true},
                  {"name":"RefireTime","type":"float","value":0.125}
                ]},
                {"id":3,"type":"trigger_once","name":"entry","x":32,"y":13,"width":12,"height":8}
              ]}
            ]}
          ]
        }
        """;

    private const string Tmx = """
        <map orientation="orthogonal" renderorder="right-down" infinite="0" width="4" height="2" tilewidth="16" tileheight="16">
          <properties>
            <property name="stageId" type="int" value="7"/>
            <property name="name" value="Lab &amp; deck"/>
          </properties>
          <tileset firstgid="1" source="sets/patterns.tsx"/>
          <layer id="1" name="BackgroundLayout" width="4" height="2">
            <data encoding="csv">0,0,0,2,0,0,0,0</data>
          </layer>
          <layer id="2" name="ForegroundLayout" width="4" height="2">
            <data encoding="csv">
              1,2147483649,0,2,
              0,1,2684354561,1073741826
            </data>
          </layer>
          <group id="3" name="Details" locked="1" visible="0" opacity="0.5">
            <layer id="4" name="Clouds" width="4" height="2" opacity="0.75">
              <properties><property name="aboveActors" type="bool" value="true"/></properties>
              <data encoding="csv">0,1,0,0,0,0,0,0</data>
            </layer>
          </group>
          <group id="5" name="Logic" offsetx="4" offsety="2">
            <objectgroup id="6" name="Actors" offsetx="1" offsety="2">
              <object id="1" class="spawn" x="4" y="6"><point/></object>
              <object id="2" class="logic_timer" name="clock" x="25.5" y="8.25">
                <properties>
                  <property name="Interval" type="int" value="37"/>
                  <property name="StartDisabled" type="bool" value="true"/>
                  <property name="RefireTime" type="float" value="0.125"/>
                </properties>
                <point/>
              </object>
              <object id="3" type="trigger_once" name="entry" x="32" y="13" width="12" height="8"/>
            </objectgroup>
          </group>
        </map>
        """;
}
