using System.IO.Compression;
using System.Text.Json;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class TiledMapImporterTests : IDisposable
{
    private readonly string folder = Directory.CreateTempSubdirectory("XSharp-Tiled-").FullName;
    private string ProjectFile => Path.Combine(folder, "Imported.xproject");
    private string MapFile => Path.Combine(folder, "Map.tmj");
    private const string Tileset = """
        [{"firstgid":1,"name":"Colors","tilewidth":16,"tileheight":16,"image":"colors.png"}]
        """;

    public void Dispose() => Directory.Delete(folder, true);

    private TiledMapImportResult Import(string layer, string sets = "[]", bool infinite = false)
    {
        File.WriteAllText(MapFile, $$$"""
            {
              "orientation":"orthogonal","infinite":{{{JsonSerializer.Serialize(infinite)}}},
              "tilewidth":16,"tileheight":16,"width":2,"height":1,
              "layers":[{{{layer}}}],"tilesets":{{{sets}}}
            }
            """);
        return TiledMapImporter.Import(MapFile, ProjectFile);
    }

    private void Reject(string layer, string sets = "[]", bool infinite = false)
    {
        Assert.Throws<InvalidDataException>(() => Import(layer, sets, infinite));
        Assert.Equal(MapFile, Assert.Single(Directory.GetFileSystemEntries(folder)));
    }

    private static string Encode(string compression, byte[] data)
    {
        if (compression == "") return Convert.ToBase64String(data);
        using var bytes = new MemoryStream();
        using (Stream writer = compression == "gzip" ?
            new GZipStream(bytes, CompressionLevel.Fastest, true) : new ZLibStream(bytes, CompressionLevel.Fastest, true))
            writer.Write(data);
        return Convert.ToBase64String(bytes.ToArray());
    }

    [Theory]
    [InlineData("")]
    [InlineData("gzip")]
    [InlineData("zlib")]
    public void ReadsExactLittleEndianGidsIncludingFlipBits(string compression)
    {
        TiledTestPng.Write(Path.Combine(folder, "colors.png"), 16, 16, (x, _) => x == 0 ? 0xFFFF0000u : 0xFF00FF00u);
        string data = Encode(compression, [0, 0, 0, 0, 1, 0, 0, 128]);
        var result = Import($$"""
            {"type":"tilelayer","name":"Ground","width":2,"height":1,
             "encoding":"base64","compression":"{{compression}}","data":"{{data}}"}
            """, Tileset);
        var foreground = result.Project.Layers.Single(l => l.Name == "ForegroundLayout");
        Assert.Equal(-1, foreground.Cells[0]);
        Assert.True(foreground.Cells[1] >= 0);
        var assets = ProjectStorage.ReadAssets(result.Project, ProjectFile);
        var definitions = TileDefinitions.Read(assets.Single(a => a.Key.EndsWith(TileDefinitions.Extension)).Value);
        Assert.NotNull(definitions.SourceImage);
        Assert.Equal(File.ReadAllBytes(Path.Combine(folder, "colors.png")), assets[definitions.SourceImage!]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BackgroundTracksForegroundAtEveryCheckpointAndAfterCameraMovement(bool explicitSpawn)
    {
        TiledTestPng.Write(Path.Combine(folder, "colors.png"), 16, 16, (_, _) => 0xFF112233u);
        var cells = new int[32 * 24];
        cells[10 * 32 + 13] = 1;
        string data = JsonSerializer.Serialize(cells);
        string spawn = explicitSpawn ? """
            {"id":1,"class":"spawn","point":true,"x":128,"y":144,
             "properties":[{"name":"cameraX","type":"int","value":64},{"name":"cameraY","type":"int","value":32}]},
            """ : "";
        File.WriteAllText(MapFile, $$$"""
            {
              "orientation":"orthogonal","width":32,"height":24,"tilewidth":16,"tileheight":16,"tilesets":{{{Tileset}}},
              "layers":[
                {"name":"Background","type":"tilelayer","width":32,"height":24,"data":{{{data}}}},
                {"name":"Foreground","type":"tilelayer","width":32,"height":24,"data":{{{data}}}},
                {"type":"objectgroup","objects":[{{{spawn}}}
                  {"id":2,"class":"checkpoint","point":true,"x":160,"y":128,
                   "properties":[{"name":"cameraX","type":"int","value":32},{"name":"cameraY","type":"int","value":16}]}]}
              ]
            }
            """);
        TiledMapImporter.Import(MapFile, ProjectFile);
        var document = MapDocument.Open(ProjectFile);
        Assert.Equal(2, LevelSettingsEditor.AddCheckpoint(document));
        var project = document.Project;
        var camera = new CameraPreview();
        for (int id = 0; id < project.Checkpoints.Count; id++)
        {
            camera.Reset(project, id);
            Assert.Equal(camera.View, camera.BackgroundSource(project));
            camera.MoveTarget(project, 272, 196);
            Assert.Equal(new CameraRegion(144, 84, 256, 224), camera.View);
            Assert.Equal(camera.View, camera.BackgroundSource(project));
            Assert.False(camera.RepeatsBackground(project));
        }

        var entries = ProjectCompiler.Compile(project, document.Assets);
        using var checkpoints = JsonDocument.Parse(entries["checkpoints/checkpoints.json"]);
        Assert.All(checkpoints.RootElement.EnumerateArray(), point => Assert.Equal(2u, point.GetProperty("scroll").GetUInt32()));
    }

    [Fact]
    public void InfiniteChunkCanStartHalfACellBeforeASolidRegion()
    {
        TiledTestPng.Write(Path.Combine(folder, "colors.png"), 8, 8, (_, _) => 0xFF112233u);
        File.WriteAllText(MapFile, """
            {
              "orientation":"orthogonal","infinite":true,"tilewidth":8,"tileheight":8,"width":0,"height":0,
              "tilesets":[{"firstgid":1,"tilewidth":8,"tileheight":8,"image":"colors.png",
                "tiles":[{"id":0,"properties":[{"name":"solid","type":"bool","value":true}]}]}],
              "layers":[
                {"name":"Foreground","type":"tilelayer","offsetx":3,"offsety":5,"chunks":[
                  {"x":-4,"y":-4,"width":4,"height":4,"data":[0,0,0,0, 0,2147483649,1,0, 0,1,1,0, 0,0,0,0]}]},
                {"type":"objectgroup","objects":[{"id":1,"class":"spawn","point":true,"x":-14,"y":-12}]}
              ]
            }
            """);
        TiledMapImporter.Import(MapFile, ProjectFile);
        var document = MapDocument.Open(ProjectFile);
        var project = document.Project;
        Assert.Equal((3, 3), (project.Width, project.Height));
        Assert.Equal(-37, project.Metadata["tiled"]!["originX"]!.GetValue<int>());
        Assert.Equal(-35, project.Metadata["tiled"]!["originY"]!.GetValue<int>());
        Assert.Equal(23, LevelSettingsEditor.Number(project.Metadata["spawn"]!["x"]));
        Assert.Equal(23, LevelSettingsEditor.Number(project.Metadata["spawn"]!["y"]));
        var layer = Assert.Single(project.Layers);
        int solid = Assert.Single(layer.Cells, id => id >= 0);
        Assert.Equal(solid, layer.Cells[4]);
        Assert.Equal(0x3B, new TilemapPreview(document.Assets, layer.Tilemap).Collision(solid));
    }

    [Fact]
    public void InfiniteChunksKeepGapsAndNegativeOriginsAcrossGroupsAndLayers()
    {
        TiledTestPng.Write(Path.Combine(folder, "colors.png"), 16, 16, (_, _) => 0xFF112233u);
        var result = Import("""
            {"type":"group","offsetx":16,"opacity":0.5,"locked":true,"layers":[
              {"type":"tilelayer","name":"Foreground","opacity":0.75,"chunks":[
                {"x":1,"y":0,"width":1,"height":1,"data":[1]},
                {"x":-2,"y":-1,"width":1,"height":1,"data":[1]}]}]},
            {"type":"tilelayer","name":"Effects","visible":false,"x":1,"offsetx":-16,
             "chunks":[{"x":0,"y":0,"width":1,"height":1,"data":[1]}]}
            """, Tileset, true);
        var project = result.Project;
        Assert.Equal((4, 2), (project.Width, project.Height));
        var foreground = project.Layers.Single(l => l.Name == "ForegroundLayout");
        Assert.True(foreground.Locked);
        Assert.Equal(0.375f, foreground.Opacity);
        int id = foreground.Cells[0];
        Assert.True(id >= 0);
        Assert.Equal(new[] { id, -1, -1, -1, -1, -1, -1, id }, foreground.Cells);
        var effects = project.Layers.Single(l => l.Name == "Effects");
        Assert.False(effects.Visible);
        Assert.Equal(new[] { -1, -1, -1, -1, -1, id, -1, -1 }, effects.Cells);
        Assert.Equal(-16, project.Metadata["tiled"]!["originX"]!.GetValue<int>());
        Assert.Equal(-16, project.Metadata["tiled"]!["originY"]!.GetValue<int>());
    }

    [Fact]
    public void FiniteLayersExpandWithoutClippingAndReceiveUniqueEditableNames()
    {
        var result = Import("""
            {"type":"tilelayer","width":2,"height":1,"offsetx":-16,"data":[0,0]},
            {"type":"tilelayer","name":"Clouds","width":1,"height":1,"x":2,"data":[0]},
            {"type":"tilelayer","name":"Clouds","width":1,"height":1,"data":[0]}
            """);
        var project = ProjectStorage.Load(ProjectFile);
        Assert.Equal((4, 1), (project.Width, project.Height));
        Assert.Contains(project.Layers, l => l.Name == "Clouds");
        Assert.Contains(project.Layers, l => l.Name == "Clouds (2)");
        Assert.All(project.Layers, l => Assert.Equal(new[] { -1, -1, -1, -1 }, l.Cells));
        Assert.Contains(result.Warnings, w => w.Contains("Clouds (2)"));
    }

    [Theory]
    [InlineData("\"data\":[1,2],\"data\":[0,0]")]
    [InlineData("\"d\\u0061ta\":[1,2],\"data\":[0,0]")]
    [InlineData("\"data\":[0]")]
    [InlineData("\"data\":[0,0,0]")]
    [InlineData("\"data\":[0,-1]")]
    [InlineData("\"data\":[0,4294967296]")]
    [InlineData("\"data\":[0,0],\"offsetx\":0.5")]
    [InlineData("\"data\":[0,0],\"offsety\":70000")]
    [InlineData("\"data\":[0,0],\"opacity\":1.2")]
    [InlineData("\"data\":[0,0],\"compression\":\"gzip\"")]
    [InlineData("\"data\":\"AA==\",\"encoding\":\"base64\"")]
    [InlineData("\"data\":\"<invalid>\",\"encoding\":\"base64\"")]
    [InlineData("\"data\":\"AAAAAAAAAAA=\",\"encoding\":\"base64\",\"compression\":\"zstd\"")]
    public void InvalidLayerDoesNotPublishPartialProject(string fields)
    {
        Reject($$"""{"type":"tilelayer","width":2,"height":1,{{fields}}}""");
    }

    [Theory]
    [InlineData(7)]
    [InlineData(9)]
    [InlineData(65536)]
    public void CompressedLayerMustHaveExactBoundedDecodedLength(int size)
    {
        string encoded = Encode("gzip", new byte[size]);
        Reject($$"""
            {"type":"tilelayer","width":2,"height":1,"encoding":"base64","compression":"gzip","data":"{{encoded}}"}
            """);
    }

    [Fact]
    public void DuplicateLayerListsCannotEraseAnEarlierGroupChild()
    {
        Reject("""
            {"type":"group",
             "layers":[{"type":"objectgroup","objects":[{"id":1,"class":"spawn","x":4,"y":8}]}],
             "layers":[{"type":"tilelayer","width":2,"height":1,"data":[0,0]}]}
            """);
    }

    [Fact]
    public void NegativeArtworkOffsetKeepsExistingCollisionGridAligned()
    {
        TiledTestPng.Write(Path.Combine(folder, "colors.png"), 16, 16, (_, _) => 0xFF112233u);
        var project = Import("""
            {"type":"tilelayer","name":"ForegroundLayout","width":2,"height":1,"data":[1,0]},
            {"type":"tilelayer","name":"Mist","offsetx":-1,"width":1,"height":1,"data":[2]}
            """, """
            [{"firstgid":1,"name":"Terrain","tilewidth":16,"tileheight":16,"image":"colors.png",
              "tiles":[{"id":0,"objectgroup":{"objects":[{"x":0,"y":0,"width":16,"height":16}]}}]},
             {"firstgid":2,"name":"Overlay","tilewidth":16,"tileheight":16,"image":"colors.png"}]
            """).Project;
        var foreground = project.Layers.Single(l => l.Name == "ForegroundLayout");
        var mist = project.Layers.Single(l => l.Name == "Mist");
        var assets = ProjectStorage.ReadAssets(project, ProjectFile);
        var preview = new TilemapPreview(assets, foreground.Tilemap);
        Assert.Equal(3, project.Width);
        Assert.Equal(-16, project.Metadata["tiled"]!["originX"]!.GetValue<int>());
        Assert.Equal(-1, foreground.Cells[0]);
        Assert.Equal(0x3B, preview.Collision(foreground.Cells[1]));
        Assert.Equal(0, preview.Collision(mist.Cells[0]));
        Assert.Equal(0xFF112233u, preview.Pixels(mist.Cells[0])[15]);
        Assert.Equal(0u, preview.Pixels(mist.Cells[0])[14]);
        Assert.Equal(0xFF112233u, preview.Pixels(mist.Cells[1])[14]);
        Assert.Equal(0u, preview.Pixels(mist.Cells[1])[15]);
    }

    [Theory]
    [InlineData("\"capsule\":true", 0)]
    [InlineData("\"template\":\"shape.tx\"", 0)]
    [InlineData("\"rotation\":0", 0x3B)]
    public void OnlyAnExplicitRectangleCanBecomeFullTileCollision(string shape, int expected)
    {
        TiledTestPng.Write(Path.Combine(folder, "colors.png"), 16, 16, (_, _) => 0xFF112233u);
        string tileset = $$$"""
            [{"firstgid":1,"tilewidth":16,"tileheight":16,"image":"colors.png",
              "tiles":[{"id":0,"objectgroup":{"objects":[
                {"x":0,"y":0,"width":16,"height":16,{{{shape}}}}]}}]}]
            """;
        var result = Import("""{"type":"tilelayer","width":2,"height":1,"data":[1,0]}""", tileset);
        var layer = Assert.Single(result.Project.Layers);
        var preview = new TilemapPreview(ProjectStorage.ReadAssets(result.Project, ProjectFile), layer.Tilemap);
        Assert.Equal(expected, preview.Collision(layer.Cells[0]));
        if (expected == 0)
            Assert.Contains(result.Warnings, warning => warning.Contains("Collision shapes"));
    }

    [Fact]
    public void ExternalAtlasCanUseSiblingFolderWithinSelectedMapRoot()
    {
        Directory.CreateDirectory(Path.Combine(folder, "sets"));
        Directory.CreateDirectory(Path.Combine(folder, "images"));
        TiledTestPng.Write(Path.Combine(folder, "images", "tiles.png"), 16, 16, (_, _) => 0xFF123456u);
        File.WriteAllText(Path.Combine(folder, "sets", "tiles.json"), """
            {"name":"palette","tilewidth":16,"tileheight":16,"image":"../images/tiles.png"}
            """);
        var result = Import("""
            {"type":"tilelayer","name":"ForegroundLayout","width":2,"height":1,"data":[1,0]}
            """, """[{"firstgid":1,"source":"sets/tiles.json"}]""");
        Assert.Contains(result.Project.Assets, a => a.Entry.StartsWith("images/", StringComparison.Ordinal));
        Assert.All(result.Project.Assets, a => Assert.StartsWith("Imported.assets/", a.File));
    }

    [Fact]
    public void RejectsOverlappingChunksEvenWhenOneIsEmpty()
    {
        Reject("""
            {"type":"tilelayer","chunks":[
              {"x":0,"y":0,"width":1,"height":1,"data":[0]},
              {"x":0,"y":0,"width":1,"height":1,"data":[0]}]}
            """, infinite: true);
    }

    [Fact]
    public void RejectsSparseChunkSpanBeforeAllocation()
    {
        Reject("""
            {"type":"tilelayer","chunks":[
              {"x":-2147483648,"y":0,"width":1,"height":1,"data":[0]},
              {"x":2147483647,"y":0,"width":1,"height":1,"data":[0]}]}
            """, infinite: true);
    }

    [Theory]
    [InlineData("../escape.tsj")]
    [InlineData("outer/../../escape.tsx")]
    [InlineData("https://example.invalid/tiles.tsj")]
    [InlineData("C:\\external\\tiles.tsj")]
    [InlineData("\\\\server\\share\\tiles.tsj")]
    [InlineData("tiles.tsj:stream.tsj")]
    public void RejectsExternalResourcePathsOutsideTheMapFolder(string path)
    {
        Reject("""{"type":"tilelayer","width":2,"height":1,"data":[0,0]}""",
            JsonSerializer.Serialize(new[] { new { firstgid = 1, source = path } }));
    }

    [Fact]
    public void ExternalTilesetCannotEscapeViaItsImage()
    {
        Directory.CreateDirectory(Path.Combine(folder, "sets"));
        File.WriteAllText(Path.Combine(folder, "sets", "colors.tsj"), """
            {"name":"colors","tilewidth":16,"tileheight":16,"image":"../../other.png"}
            """);
        Assert.Throws<InvalidDataException>(() => Import("""
            {"type":"tilelayer","width":2,"height":1,"data":[1,0]}
            """, """[{"firstgid":1,"source":"sets/colors.tsj"}]"""));
        Assert.False(File.Exists(ProjectFile));
        Assert.False(Directory.Exists(Path.ChangeExtension(ProjectFile, ".assets")));
    }
}
