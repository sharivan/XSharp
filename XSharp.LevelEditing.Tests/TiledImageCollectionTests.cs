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
        Check(layer.Cells[2], 0x12, (x, y) => x < 5 && y >= 9 ? Small(4 - x, y - 9) : 0u);
        Check(layer.Cells[3], 0x12, (x, y) => x < 5 && y >= 9 ? Small(x, 15 - y) : 0u);
        Check(layer.Cells[4], 0, Large);
        Assert.Equal(-1, layer.Cells[6]);

        // Tiled takes the display size from the placed tile before resolving its
        // animation frame. Both frames fill the owner's 16 × 16 rectangle.
        var clock = new MapAnimationPreview(reopened, name => new TilemapPreview(reopened.Assets, name));
        int first = layer.Cells[5];
        Check(first, 0x3B, (x, y) => Small((2 * y + 1) * 5 / 32, (31 - 2 * x) * 7 / 32));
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

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RectangularCollectionImageKeepsItsBottomLeftAnchorForAllEightTransforms(bool xml)
    {
        uint[] gids = Enumerable.Range(0, 8).Select(i => 0x10000009u | (uint)i << 29).ToArray();
        WriteMap(xml, gids);
        string path = Map;
        if (xml)
        {
            path = Path.ChangeExtension(Map, ".tmx");
            File.WriteAllText(path, $$"""
                <map orientation="orthogonal" width="8" height="1" tilewidth="16" tileheight="16">
                  <tileset firstgid="1" name="Sheet" tilewidth="16" tileheight="16"><image source="sheet.png"/></tileset>
                  <tileset firstgid="7" source="sets/pieces.tsx"/>
                  <layer width="8" height="1"><data encoding="csv">{{string.Join(",", gids)}}</data></layer>
                </map>
                """);
        }
        TiledMapImporter.Import(path, Project);
        var doc = MapDocument.Open(Project);
        var layer = Assert.Single(doc.Project.Layers);
        var preview = new TilemapPreview(doc.Assets, layer.Tilemap);
        for (int i = 0; i < gids.Length; i++)
        {
            var expected = new uint[256];
            bool swap = (i & 1) != 0;
            int w = swap ? 7 : 5, h = swap ? 5 : 7;
            for (int y = 0; y < 7; y++)
                for (int x = 0; x < 5; x++)
                {
                    int u = swap ? y : x, v = swap ? x : y;
                    if ((i & 4) != 0) u = w - 1 - u;
                    if ((i & 2) != 0) v = h - 1 - v;
                    expected[(16 - h + v) * 16 + u] = Small(x, y);
                }
            Assert.Equal(expected, preview.Pixels(layer.Cells[i]));
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GridSizedImagesUseTheActualSheetStrideAndCenterAspectFitInsideTheMapCell(bool xml)
    {
        WriteMap(xml, 1);
        string path = xml ? Path.ChangeExtension(Map, ".tmx") : Map;
        File.WriteAllText(path, xml ? """
            <map orientation="orthogonal" width="2" height="2" tilewidth="8" tileheight="8">
              <tileset firstgid="1" name="Sheet" tilewidth="16" tileheight="8" columns="1" tilecount="2" tilerendersize="grid">
                <image source="large/tile.png"/>
              </tileset>
              <tileset firstgid="7" name="Art" tilewidth="16" tileheight="16" tilerendersize="grid" fillmode="preserve-aspect-fit">
                <tile id="2"><image source="small/tile.png" width="5" height="7"/></tile>
                <tile id="8"><image source="large/tile.png" width="16" height="16"/></tile>
              </tileset>
              <layer width="2" height="2"><data encoding="csv">2,9,15,0</data></layer>
            </map>
            """ : """
            {"orientation":"orthogonal","width":2,"height":2,"tilewidth":8,"tileheight":8,
             "tilesets":[
               {"firstgid":1,"name":"Sheet","tilewidth":16,"tileheight":8,"columns":1,"tilecount":2,"tilerendersize":"grid","image":"large/tile.png"},
               {"firstgid":7,"name":"Art","tilewidth":16,"tileheight":16,"tilerendersize":"grid","fillmode":"preserve-aspect-fit",
                "tiles":[{"id":2,"image":"small/tile.png","imagewidth":5,"imageheight":7},
                         {"id":8,"image":"large/tile.png","imagewidth":16,"imageheight":16}]}],
             "layers":[{"type":"tilelayer","width":2,"height":2,"data":[2,9,15,0]}]}
            """);
        TiledMapImporter.Import(path, Project);
        var doc = MapDocument.Open(Project);
        var layer = Assert.Single(doc.Project.Layers);
        var expected = new uint[256];
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
            {
                expected[y * 16 + x] = Large(2 * x + 1, 8 + y);
                expected[(8 + y) * 16 + x] = Large(2 * x + 1, 2 * y + 1);
                if (x is >= 1 and <= 6)
                    expected[y * 16 + 8 + x] = Small((14 * x - 9) / 16, (2 * y + 1) * 7 / 16);
            }
        Assert.Equal(expected, new TilemapPreview(doc.Assets, layer.Tilemap).Pixels(Assert.Single(layer.Cells)));
    }

    [Theory]
    [InlineData("stretch", 0x3B)]
    [InlineData("preserve-aspect-fit", 0)]
    public void FullImageRectangleBecomesSolidOnlyWhenTheScaledImageFillsTheCell(string mode, int collision)
    {
        WriteMap(false, 1);
        File.WriteAllText(Map, $$$"""
            {"orientation":"orthogonal","width":1,"height":1,"tilewidth":16,"tileheight":16,
             "tilesets":[{"firstgid":1,"name":"Pieces","tilewidth":5,"tileheight":7,"tilerendersize":"grid","fillmode":"{{{mode}}}",
                "tiles":[{"id":0,"image":"small/tile.png","width":5,"height":7,
                          "objectgroup":{"objects":[{"x":0,"y":0,"width":5,"height":7}]}}]}],
             "layers":[{"type":"tilelayer","width":1,"height":1,"data":[1]}]}
            """);
        var result = TiledMapImporter.Import(Map, Project);
        var doc = MapDocument.Open(Project);
        var layer = Assert.Single(doc.Project.Layers);
        Assert.Equal(collision, new TilemapPreview(doc.Assets, layer.Tilemap).Collision(layer.Cells[0]));
        if (collision == 0) Assert.Contains(result.Warnings, w => w.Contains("Collision shapes"));
    }

    [Theory]
    [InlineData(false, 0, 0x3B)]
    [InlineData(true, 0, 0x3B)]
    [InlineData(false, 1, 0)]
    [InlineData(true, 1, 0)]
    public void DiagonalRectangleMustFillTheTransposedCell(bool collection, int trim, int expectedCollision)
    {
        // The source spans two native maps. A diagonal flip swaps its axes,
        // and mirroring both axes on the second copy reverses the two halves.
        (int width, int height) = collection ? (32, 16) : (16, 32);
        const uint first = 0xFF214080u, second = 0xFF83D55Bu;
        TiledTestPng.Write(Path.Combine(root, "piece.png"), width, height,
            (x, y) => x < 16 && y < 16 ? first : second);
        uint gid = collection ? 7u : 1u;
        string gids = $"{gid | 0x20000000u},{gid | 0xE0000000u}";
        string path = Path.Combine(root, collection ? "room.tmj" : "room.tmx");
        File.WriteAllText(path, collection ? $$$"""
            {"orientation":"orthogonal","infinite":true,"tilewidth":16,"tileheight":32,
             "tilesets":[{"firstgid":1,"tilewidth":32,"tileheight":16,"tilecount":1,"columns":0,
               "tiles":[{"id":6,"image":"piece.png","objectgroup":{"objects":[
                 {"x":0,"y":0,"width":{{{width - trim}}},"height":16}]}}]}],
             "layers":[{"type":"tilelayer","chunks":[{"x":-2,"y":-3,"width":2,"height":1,"data":[{{{gids}}}]}]}]}
            """ : $$"""
            <map orientation="orthogonal" infinite="1" tilewidth="32" tileheight="16">
              <tileset firstgid="1" tilewidth="16" tileheight="32">
                <image source="piece.png"/>
                <tile id="0"><objectgroup><object x="0" y="0" width="{{width - trim}}" height="32"/></objectgroup></tile>
              </tileset>
              <layer><data encoding="csv"><chunk x="-2" y="-3" width="2" height="1">{{gids}}</chunk></data></layer>
            </map>
            """);

        var result = TiledMapImporter.Import(path, Project);
        var document = MapDocument.Open(Project);
        var layer = Assert.Single(document.Project.Layers);
        var preview = new TilemapPreview(document.Assets, layer.Tilemap);
        Assert.Equal(-2 * height, document.Project.Metadata["tiled"]!["originX"]!.GetValue<int>());
        Assert.Equal(-3 * width, document.Project.Metadata["tiled"]!["originY"]!.GetValue<int>());
        uint[] expected = [first, second, second, first];
        Assert.Equal(expected.Length, layer.Cells.Length);
        for (int i = 0; i < layer.Cells.Length; i++)
        {
            Assert.All(preview.Pixels(layer.Cells[i]), pixel => Assert.Equal(expected[i], pixel));
            Assert.Equal(expectedCollision, preview.Collision(layer.Cells[i]));
        }
        Assert.Equal(trim != 0, result.Warnings.Any(w => w.Contains("Collision shapes")));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void TileObjectsCanReferenceLargeImagesButCannotActivateMissingCollectionIds(bool xml, bool missing)
    {
        WriteMap(xml, 0);
        string path = xml ? Path.ChangeExtension(Map, ".tmx") : Map;
        int grid = missing ? 16 : 8;
        // Valid local ID 8 has no authored class defaults. Local ID 3 is a gap.
        uint gid = missing ? 0xF0000004u : 0xF0000009u;
        File.WriteAllText(path, xml ? $$"""
            <map orientation="orthogonal" width="8" height="8" tilewidth="{{grid}}" tileheight="{{grid}}">
              <tileset firstgid="1" source="sets/pieces.tsx"/>
              <objectgroup><object id="11" type="logic_timer" x="24" y="18" gid="{{gid}}" width="16" height="16">
                <properties><property name="Parent" type="object" value="22"/></properties>
              </object></objectgroup>
              <objectgroup><object id="22" type="point_console" x="42" y="12"><point/></object></objectgroup>
            </map>
            """ : $$$"""
            {"orientation":"orthogonal","width":8,"height":8,"tilewidth":{{{grid}}},"tileheight":{{{grid}}},
             "tilesets":[{"firstgid":1,"source":"sets/pieces.tsj"}],
             "layers":[
               {"type":"objectgroup","objects":[{"id":11,"type":"logic_timer","x":24,"y":18,"gid":{{{gid}}},"width":16,"height":16,
                 "properties":[{"name":"Parent","type":"object","value":22}]}]},
               {"type":"objectgroup","objects":[{"id":22,"type":"point_console","x":42,"y":12,"point":true}]}]}
            """);
        if (missing)
        {
            Assert.Contains("GID", Reject(path).Message);
            return;
        }
        TiledMapImporter.Import(path, Project);
        var project = MapDocument.Open(Project).Project;
        var clock = project.Entities.Single(entity => entity.ClassName == "logic_timer");
        var parent = project.Entities.Single(entity => entity.ClassName == "point_console");
        Assert.Equal((24d, 18d), (clock.X, clock.Y));
        Assert.Equal(parent.Id.ToString(), clock.Properties["Parent"]!.GetValue<string>());
    }

    [Fact]
    public void AnUnboundedSheetCannotSupplyClassDefaultsForAnAdjacentCollection()
    {
        WriteMap(false, 9);
        var map = JsonNode.Parse(File.ReadAllText(Map))!;
        // No explicit tilecount. The sheet has only local ID 0, but 1 + 8 would alias collection GID 9.
        map["tilesets"]![0]!["tiles"] = JsonNode.Parse("""[{"id":8,"type":"logic_timer"}]""");
        map["layers"]!.AsArray().Add(JsonNode.Parse("""{"type":"objectgroup","objects":[{"id":1,"gid":9}]}"""));
        File.WriteAllText(Map, map.ToJsonString());
        Reject();
    }

    [Theory]
    [InlineData("tilerendersize", "strech")]
    [InlineData("fillmode", "fit")]
    public void InvalidRenderModesAreNotSilentlySubstituted(string key, string value)
    {
        WriteMap(false, 15);
        var set = JsonNode.Parse(Tsj)!;
        set[key] = value;
        File.WriteAllText(Set(false), set.ToJsonString());
        Reject();
    }

    [Fact]
    public void NativeSizedSheetAndCollectionShareTheSameBottomLeftAnchor()
    {
        WriteMap(false, 1, 9);
        // These values only describe a sheet. They are inert on image collections.
        var set = JsonNode.Parse(Tsj)!;
        set["spacing"] = 1;
        set["margin"] = 2;
        File.WriteAllText(Set(false), set.ToJsonString());
        var map = JsonNode.Parse(File.ReadAllText(Map))!;
        map["tilesets"]![0] = JsonNode.Parse("""
            {"firstgid":1,"name":"Icons","tilewidth":5,"tileheight":7,"image":"small/tile.png"}
            """);
        File.WriteAllText(Map, map.ToJsonString());
        TiledMapImporter.Import(Map, Project);
        var document = MapDocument.Open(Project);
        var layer = Assert.Single(document.Project.Layers);
        var preview = new TilemapPreview(document.Assets, layer.Tilemap);
        Assert.Equal(preview.Pixels(layer.Cells[1]), preview.Pixels(layer.Cells[0]));
        Assert.Equal(0, preview.Collision(layer.Cells[0]));
        Assert.Equal(0x12, preview.Collision(layer.Cells[1]));
    }

    [Theory]
    [InlineData("null")]
    [InlineData("0")]
    [InlineData("4294967296")]
    public void MalformedTileObjectDoesNotFallBackToAnOrdinaryPoint(string gid)
    {
        WriteMap(false, 1);
        var map = JsonNode.Parse(File.ReadAllText(Map))!;
        map["layers"]!.AsArray().Add(JsonNode.Parse($$$"""
            {"type":"objectgroup","objects":[{"id":1,"class":"logic_timer","gid":{{{gid}}}}]}
            """));
        File.WriteAllText(Map, map.ToJsonString());
        Reject();
    }

    [Fact]
    public void RepeatedJsonImageCannotHideAnAmbiguousCollectionReference()
    {
        WriteMap(false, 9);
        File.WriteAllText(Set(false), Tsj.Replace(
            "\"image\":\"../small/tile.png\"",
            "\"image\":\"../../other.png\",\"image\":\"../small/tile.png\""));
        Assert.Contains("Duplicate", Reject().Message);
    }

    [Theory]
    [InlineData("tiles", "[{\"id\":6,\"image\":\"../missing.png\"}]")]
    [InlineData("animation", "[{\"tileid\":1,\"duration\":50}]")]
    [InlineData("properties", "[{\"name\":\"solid\",\"value\":false}]")]
    [InlineData("duration", "0")]
    public void RepeatedTilesetFieldsCannotHideImagesFramesOrCollision(string field, string hidden)
    {
        WriteMap(false, 20);
        string key = $"\"{field}\":";
        File.WriteAllText(Set(false), Tsj.Replace(key, key + hidden + "," + key));
        var error = Reject();
        Assert.Contains("Duplicate", error.Message);
        Assert.Contains(field, error.Message);
    }

    [Theory]
    [InlineData(false, "\"image\":\"missing.png\"")]
    [InlineData(false, "\"tiles\":[{\"id\":2,\"image\":\"missing.png\"}]")]
    [InlineData(false, "\"properties\":[{\"name\":\"collision\",\"value\":4}]")]
    [InlineData(true, "<tileoffset x='3'/>")]
    [InlineData(true, "<image source='missing.png'/>")]
    [InlineData(true, "<tile id='2'><image source='missing.png'/></tile>")]
    public void ExternalTilesetCannotHideInlineImages(bool xml, string inline)
    {
        WriteMap(xml, 9);
        string path = Path.ChangeExtension(Map, xml ? ".tmx" : ".tmj");
        File.WriteAllText(path, xml ? $$"""
            <map orientation="orthogonal" width="1" height="1" tilewidth="16" tileheight="16">
              <tileset firstgid="7" source="sets/pieces.tsx">{{inline}}</tileset>
              <layer width="1" height="1"><data encoding="csv">9</data></layer>
            </map>
            """ : $$"""
            {"orientation":"orthogonal","width":1,"height":1,"tilewidth":16,"tileheight":16,
             "tilesets":[{"firstgid":7,"source":"sets/pieces.tsj",{{inline}}}],
             "layers":[{"type":"tilelayer","width":1,"height":1,"data":[9]}]}
            """);
        var error = Reject(path);
        Assert.Contains("sets/pieces.", error.Message);
        Assert.Contains("inline", error.Message);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ExternalTilesetCannotHideAnotherSource(bool xml)
    {
        WriteMap(xml, 9);
        File.WriteAllText(Set(xml), xml
            ? Tsx.Replace("<tileset ", "<tileset source='missing.tsx' ")
            : Tsj.Insert(1, "\"source\":\"missing.tsj\","));
        Assert.Contains("source", Reject().Message);
    }

    [Fact]
    public void BackgroundCollectionKeepsThePlacedImageAndWarnsAboutStaticPlayback()
    {
        WriteMap(false, 20);
        var map = JsonNode.Parse(File.ReadAllText(Map))!;
        map["layers"]![0]!["name"] = "Background";
        File.WriteAllText(Map, map.ToJsonString());

        var result = TiledMapImporter.Import(Map, Project);
        Assert.Contains(result.Warnings, w => w.Contains("BackgroundLayout") && w.Contains("static tile image"));
        Assert.DoesNotContain(result.Project.Entities, e => e.ClassName == "env_map_animation");
        var document = MapDocument.Open(Project);
        var layer = Assert.Single(document.Project.Layers, l => l.Name == "BackgroundLayout");
        var preview = new TilemapPreview(document.Assets, layer.Tilemap);
        Assert.All(preview.Pixels(layer.Cells[0]), pixel => Assert.Equal(0xFFCE45D7u, pixel));
    }

    [Fact]
    public void SmallerAnimationOwnerKeepsItsSizeAcrossAspectFittedFrames()
    {
        WriteMap(false, 20);
        var set = JsonNode.Parse(Tsj)!;
        set["fillmode"] = "preserve-aspect-fit";
        var owner = set["tiles"]![1]!;
        owner["image"] = "../small/tile.png";
        owner["imagewidth"] = 5;
        owner["imageheight"] = 7;
        File.WriteAllText(Set(false), set.ToJsonString());
        TiledMapImporter.Import(Map, Project);
        var doc = MapDocument.Open(Project);
        var layer = Assert.Single(doc.Project.Layers);
        var preview = new TilemapPreview(doc.Assets, layer.Tilemap);
        var clock = new MapAnimationPreview(doc, _ => preview);
        Assert.Equal(Enumerable.Range(0, 256).Select(i => Padded(i % 16, i / 16)).ToArray(), preview.Pixels(layer.Cells[0]));
        Assert.True(clock.Advance(3));
        // The square second frame is centered within a 5 × 7 placement. Both padding rows must clear.
        var expected = new uint[256];
        for (int y = 0; y < 5; y++)
            for (int x = 0; x < 5; x++)
                expected[(y + 10) * 16 + x] = Large((2 * x + 1) * 16 / 10, (2 * y + 1) * 16 / 10);
        Assert.Equal(expected, preview.Pixels(clock.Resolve(layer, 0)));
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

    private InvalidDataException Reject(string? path = null)
    {
        var error = Assert.Throws<InvalidDataException>(() => TiledMapImporter.Import(path ?? Map, Project));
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
