using System.Text.Json;
using System.Text.Json.Nodes;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class TiledImageCollectionTests : IDisposable
{
    private readonly string root = Directory.CreateTempSubdirectory("XSharp-Tiled-Collection-").FullName;
    private string Source => Path.Combine(root, "source");
    private string Map => Path.Combine(Source, "room.tmj");
    private string Project => Path.Combine(root, "room.xproject");
    private string Set(bool xml) => Path.Combine(Source, "sets", xml ? "pieces.tsx" : "pieces.tsj");

    public void Dispose() => Directory.Delete(root, true);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SparseCollectionKeepsPaddedFlipsCollisionAndAnimationAcrossBuild(bool xml)
    {
        // Sheet GID 1 and collection firstgid 7. The three local IDs are 2, 8 and 13.
        WriteMap(xml, 1, 9, 0x80000009, 0x40000009, 15, 0xA0000014, 0);
        byte[] small = File.ReadAllBytes(Path.Combine(Source, "small", "tile.png"));
        byte[] large = File.ReadAllBytes(Path.Combine(Source, "large", "tile.png"));
        byte[] owner = File.ReadAllBytes(Path.Combine(Source, "owner.png"));
        TiledMapImporter.Import(Map, Project);
        Directory.Move(Source, Path.Combine(root, "offline"));

        var document = MapDocument.Open(Project);
        CheckSources(document);
        string runtime = Path.Combine(root, "room.xlevel");
        document.Build(runtime);
        string rebuilt = Path.Combine(root, "rebuilt.xproject");
        ProjectStorage.Import(runtime, rebuilt);
        var reopened = MapDocument.Open(rebuilt);
        CheckSources(reopened);

        var layer = Assert.Single(reopened.Project.Layers);
        var atlas = new TilemapPreview(reopened.Assets, layer.Tilemap);
        Check(layer.Cells[0], 0, (_, _) => 0xFF13579Bu);
        Check(layer.Cells[1], 0x12, Padded);
        Check(layer.Cells[2], 0x12, (x, y) => Padded(15 - x, y));
        Check(layer.Cells[3], 0x12, (x, y) => Padded(x, 15 - y));
        Check(layer.Cells[4], 0, Large);
        Assert.Equal(-1, layer.Cells[6]);

        // Undo horizontal then diagonal for sampling. Each frame uses its own
        // image dimensions, but the placed tile supplies collision for both.
        var clock = new MapAnimationPreview(reopened, name => new TilemapPreview(reopened.Assets, name));
        int first = layer.Cells[5];
        Check(first, 0x3B, (x, y) => Padded(y, 15 - x));
        Assert.False(clock.Advance(2));
        Assert.Equal(first, clock.Resolve(layer, 5));
        Assert.True(clock.Advance(1)); // 50 ms
        Check(clock.Resolve(layer, 5), 0x3B, (x, y) => Large(y, 15 - x));
        Assert.False(clock.Advance(5));
        Assert.True(clock.Advance(1)); // 150 ms
        Assert.Equal(first, clock.Resolve(layer, 5));
        Assert.Equal(first, layer.Cells[5]);

        void Check(int id, int collision, Func<int, int, uint> pixel)
        {
            Assert.InRange(id, 0, atlas.Count - 1);
            Assert.Equal(collision, atlas.Collision(id));
            Assert.Equal(Enumerable.Range(0, 256).Select(i => pixel(i % 16, i / 16)).ToArray(), atlas.Pixels(id));
        }

        void CheckSources(MapDocument doc)
        {
            Assert.Equal(small, doc.Assets["images/tiled-0007-0002.png"]);
            Assert.Equal(large, doc.Assets["images/tiled-0007-0008.png"]);
            Assert.Equal(owner, doc.Assets["images/tiled-0007-0013.png"]);
        }
    }

    [Fact]
    public void StandaloneCollectionKeepsSeparateCollisionForIdsSharingOneImage()
    {
        WriteMap(false, 3, 9);
        var map = JsonNode.Parse(File.ReadAllText(Map))!;
        map["tilesets"]!.AsArray().RemoveAt(0);
        map["tilesets"]![0]!["firstgid"] = 1;
        File.WriteAllText(Map, map.ToJsonString());

        var tileset = JsonNode.Parse(Tsj)!;
        var tile = tileset["tiles"]![2]!;
        tile["image"] = "../large/tile.png";
        tile["imagewidth"] = 16;
        tile["imageheight"] = 16;
        File.WriteAllText(Set(false), tileset.ToJsonString());

        TiledMapImporter.Import(Map, Project);
        var doc = MapDocument.Open(Project);
        byte[] png = File.ReadAllBytes(Path.Combine(Source, "large", "tile.png"));
        Assert.Equal(png, doc.Assets["images/tiled-0001-0002.png"]);
        Assert.Equal(png, doc.Assets["images/tiled-0001-0008.png"]);
        var layer = Assert.Single(doc.Project.Layers);
        var atlas = new TilemapPreview(doc.Assets, layer.Tilemap);
        Assert.Equal(0x12, atlas.Collision(layer.Cells[0]));
        Assert.Equal(0, atlas.Collision(layer.Cells[1]));
        Assert.Equal(atlas.Pixels(layer.Cells[0]), atlas.Pixels(layer.Cells[1]));
    }

    [Theory]
    [InlineData(7)]  // Local ID 0 is absent.
    [InlineData(10)] // Local ID 3 lies between two existing images.
    public void AGapInTheCollectionCannotResolveToABlankMapOrAdjacentImage(int gid)
    {
        WriteMap(false, (uint)gid);
        Reject();
    }

    [Fact]
    public void UnplacedAnimationStillRejectsAMissingFrameBelowItsHighestId()
    {
        WriteMap(false, 9);
        var tileset = JsonNode.Parse(Tsj)!;
        // Neither the owner (13) nor the last frame (8) changes. A max-ID check alone misses this.
        tileset["tiles"]![1]!["animation"]![0]!["tileid"] = 1;
        File.WriteAllText(Set(false), tileset.ToJsonString());
        Reject();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EvenUnusedImagesMustStayInsideTheSelectedMapFolder(bool xml)
    {
        WriteMap(xml, 1);
        string outside = Path.Combine(root, "outside.png");
        File.Move(Path.Combine(Source, "small", "tile.png"), outside);
        string set = Set(xml);
        File.WriteAllText(set, File.ReadAllText(set).Replace("../small/tile.png", "../../outside.png"));
        var error = Reject();
        Assert.Contains("outside.png", error.Message);
        Assert.Contains("outside the map folder", error.Message);
    }

    [Theory]
    [InlineData("room.xproject")]
    [InlineData("room.assets/images/tiled-0007-0002.png")]
    public void ImportNeverOverwritesAnExistingDestination(string path)
    {
        WriteMap(false, 9);
        string sentinel = Path.GetFullPath(path, root);
        Directory.CreateDirectory(Path.GetDirectoryName(sentinel)!);
        File.WriteAllText(sentinel, "existing file");
        Assert.Throws<IOException>(() => TiledMapImporter.Import(Map, Project));
        Assert.Equal("existing file", File.ReadAllText(sentinel));
        if (sentinel == Project)
            Assert.False(Directory.Exists(Path.ChangeExtension(Project, ".assets")));
        else
        {
            Assert.False(File.Exists(Project));
            Assert.Equal(sentinel, Assert.Single(Directory.EnumerateFiles(
                Path.ChangeExtension(Project, ".assets"), "*", SearchOption.AllDirectories)));
        }
    }

    [Theory]
    [InlineData("imagewidth", 4)] // Does not match the 5x7 PNG.
    [InlineData("width", 4)]      // A sub-image rectangle.
    [InlineData("x", 1)]
    public void ADeclaredImageMustDescribeItsWholePng(string key, int value)
    {
        WriteMap(false, 9);
        var tileset = JsonNode.Parse(Tsj)!;
        tileset["tiles"]![2]![key] = value;
        File.WriteAllText(Set(false), tileset.ToJsonString());
        Reject();
    }

    [Fact]
    public void ACollectionCannotDrawOutsideTheGrid()
    {
        WriteMap(false, 9);
        TiledTestPng.Write(Path.Combine(Source, "small", "tile.png"), 17, 7, Small);
        var tileset = JsonNode.Parse(Tsj)!;
        tileset["tiles"]![2]!["imagewidth"] = 17;
        File.WriteAllText(Set(false), tileset.ToJsonString());
        Reject();
    }

    [Fact]
    public void CollectionDrawingOffsetsCannotBeSilentlyDiscarded()
    {
        WriteMap(true, 9);
        File.WriteAllText(Set(true), Tsx.Replace("<tile id=\"8\">", """<tileoffset x="0" y="-2"/><tile id="8">"""));
        Reject();
    }

    private InvalidDataException Reject()
    {
        var error = Assert.Throws<InvalidDataException>(() => TiledMapImporter.Import(Map, Project));
        Assert.False(File.Exists(Project));
        Assert.False(Directory.Exists(Path.ChangeExtension(Project, ".assets")));
        return error;
    }

    private static uint Small(int x, int y) => x == 0 ? 0xFFCC591Du : x == y ? 0u : 0xFF13A45Bu;
    private static uint Padded(int x, int y) => x < 5 && y >= 9 ? Small(x, y - 9) : 0u;
    private static uint Large(int x, int y) => x + y * 2 < 20 ? 0xFF31BB87u : 0xFF0374C9u;

    private void WriteMap(bool xml, params uint[] gids)
    {
        foreach (string folder in new[] { "sets", "small", "large" })
            Directory.CreateDirectory(Path.Combine(Source, folder));
        TiledTestPng.Write(Path.Combine(Source, "small", "tile.png"), 5, 7, Small);
        TiledTestPng.Write(Path.Combine(Source, "large", "tile.png"), 16, 16, Large);
        TiledTestPng.Write(Path.Combine(Source, "owner.png"), 16, 16, (_, _) => 0xFFCE45D7u);
        TiledTestPng.Write(Path.Combine(Source, "sheet.png"), 16, 16, (_, _) => 0xFF13579Bu);
        File.WriteAllText(Set(xml), xml ? Tsx : Tsj);
        File.WriteAllText(Map, JsonSerializer.Serialize(new
        {
            orientation = "orthogonal", width = gids.Length, height = 1, tilewidth = 16, tileheight = 16,
            tilesets = new object[]
            {
                new { firstgid = 1, name = "Sheet", tilewidth = 16, tileheight = 16, image = "sheet.png" },
                new { firstgid = 7, source = "sets/" + Path.GetFileName(Set(xml)) }
            },
            layers = new[] { new { type = "tilelayer", name = "Foreground", width = gids.Length, height = 1, data = gids } }
        }));
    }

    private const string Tsj = """
        {"name":"Pieces","type":"tileset","tilewidth":16,"tileheight":16,"columns":0,"tilecount":3,
         "tiles":[
           {"id":8,"image":"../large/tile.png","imagewidth":16,"imageheight":16},
           {"id":13,"image":"../owner.png","imagewidth":16,"imageheight":16,
            "properties":[{"name":"solid","type":"bool","value":true}],
            "animation":[{"tileid":2,"duration":50},{"tileid":8,"duration":100}]},
           {"id":2,"image":"../small/tile.png","imagewidth":5,"imageheight":7,
            "properties":[{"name":"collision","type":"int","value":18}]}
         ]}
        """;

    private const string Tsx = """
        <tileset name="Pieces" tilewidth="16" tileheight="16" columns="0" tilecount="3">
          <tile id="8"><image source="../large/tile.png" width="16" height="16"/></tile>
          <tile id="13">
            <properties><property name="solid" type="bool" value="true"/></properties>
            <image source="../owner.png" width="16" height="16"/>
            <animation><frame tileid="2" duration="50"/><frame tileid="8" duration="100"/></animation>
          </tile>
          <tile id="2">
            <properties><property name="collision" type="int" value="18"/></properties>
            <image source="../small/tile.png" width="5" height="7"/>
          </tile>
        </tileset>
        """;
}
