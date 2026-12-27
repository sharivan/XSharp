using System.Text.Json.Nodes;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class TileResourceEditorTests : IDisposable
{
    private const string Tilemap = "ForegroundTilemap";
    private readonly string root = Path.Combine(Path.GetTempPath(), "xsharp-tile-resource-" + Guid.NewGuid().ToString("N"));
    private readonly MapDocument document;

    public TileResourceEditorTests()
    {
        string path = Path.Combine(root, "test.xproject");
        ProjectTemplate.Create(path, "Resources", 32, 16);
        document = MapDocument.Open(path);
    }

    private TileResourceEditor Open(TileResourceKind kind, int id) => new(document.Assets, Tilemap, kind, id);
    private void Apply(TileResourceEditor editor)
    {
        foreach (var (entry, data) in editor.Changes())
            document.Assets[entry] = data;
        ProjectCompiler.Compile(document.Project, document.Assets);
    }

    [Theory]
    [InlineData(TileResourceKind.Tile)]
    [InlineData(TileResourceKind.Palette)]
    public void InspectingStandaloneTilesAndBanksNeverReassignsMapZero(TileResourceKind kind)
    {
        var palette = Open(TileResourceKind.Palette, 0);
        Assert.True(palette.AddBank(duplicate: true));
        Apply(palette);
        var editor = Open(kind, 1);
        editor.SetCell(3, 1, true, true, true);
        Assert.Equal(3, editor.Selection.Tile);
        Assert.Equal(1, editor.Selection.Bank);
        Assert.False(editor.CanUndo);
        Assert.Empty(editor.Changes());

        editor.SelectColor(4);
        editor.SetColor(0xFF123456);
        Assert.Equal("#FF563412", editor.Preview.Palette["colors"]![20]!.ToString());
        Assert.Equal(0xFF123456u, editor.TilePixels()[0]);
        Assert.Equal(editor.Preview.PaletteEntry, Assert.Single(editor.Changes()).Key);
        Assert.Equal(0, editor.Preview.Maps[0]!["cells"]![0]![0]!["tile"]!.GetValue<int>());
        Assert.NotEqual(0xFF123456u, Open(TileResourceKind.Palette, 1).PalettePixels()[4]);
        editor.SetCell(0, 0, false, false, false);
        editor.Undo();
        Assert.Equal(1, editor.Selection.Bank);
        Assert.Equal(4, editor.Selection.Color);
        Assert.Empty(editor.Changes());
        editor.Redo();
        Assert.Equal(0xFF123456u, editor.PalettePixels()[4]);
        Apply(editor);
    }

    [Fact]
    public void OneStrokeIsOneUndoStepAndANewEditDropsTheRedoBranch()
    {
        var editor = Open(TileResourceKind.Tile, 1);
        var before = editor.TilePixels();
        editor.SelectColor(3);
        editor.Paint(0, 0);
        editor.Paint(1, 0);
        editor.Paint(0, 0);
        editor.EndStroke();
        var painted = editor.TilePixels();
        Assert.Equal(editor.PalettePixels()[3], painted[0]);
        Assert.Equal(painted[0], painted[1]);
        Assert.Equal(editor.Preview.TilesetEntry, Assert.Single(editor.Changes()).Key);
        Assert.Equal(before, Open(TileResourceKind.Tile, 1).TilePixels());
        editor.SetCell(2, 0, false, false, false);
        editor.Undo();
        Assert.Equal(1, editor.Selection.Tile);
        Assert.Equal(before, editor.TilePixels());
        Assert.False(editor.CanUndo);
        Assert.Empty(editor.Changes());
        editor.Redo();
        Assert.Equal(painted, editor.TilePixels());
        editor.Undo();
        editor.Paint(0, 0, erase: true);
        editor.EndStroke();
        Assert.Equal(0u, editor.TilePixels()[0]);
        Assert.False(editor.CanRedo);
        Apply(editor);
    }

    [Fact]
    public void EmptyQuadrantNewTileAndMapCloneAreReversibleAsWholeCommands()
    {
        var editor = Open(TileResourceKind.Map, 1);
        int maps = editor.Preview.Count;
        int tiles = editor.TileCount;
        editor.SelectMap(1, 3);
        editor.SetCell(-1, 0, true, false, true);
        Assert.All(editor.TilePixels(), value => Assert.Equal(0u, value));
        editor.Paint(0, 0);
        editor.EndStroke();
        Assert.Equal(editor.Preview.Entry, Assert.Single(editor.Changes()).Key);
        Apply(editor);

        editor = Open(TileResourceKind.Map, 1);
        editor.SelectMap(1, 3);
        Assert.Equal(-1, editor.Selection.Tile);
        Assert.True(editor.AddTile(duplicate: false));
        Assert.Equal(tiles, editor.Selection.Tile);
        editor.SelectColor(2);
        editor.Paint(7, 0);
        editor.EndStroke();
        Assert.Equal(editor.PalettePixels()[2], editor.Preview.Pixels(1)[8 * 16 + 8]);
        editor.SetCollision(0x42);
        Assert.True(editor.AddMap(duplicate: true));
        Assert.Equal(maps, editor.Selection.Map);
        Assert.Equal(editor.Preview.Pixels(1), editor.Preview.Pixels(maps));
        editor.Undo();
        Assert.Equal(maps, editor.Preview.Count);
        Assert.Equal(1, editor.Selection.Map);
        editor.Undo();
        Assert.Equal(0x3B, editor.Preview.Collision(1));
        editor.Undo();
        editor.Undo();
        Assert.Equal(tiles, editor.TileCount);
        Assert.Equal(-1, editor.Selection.Tile);
        Assert.Equal(3, editor.Selection.Quadrant);
        Assert.True(editor.Mirrored);
        Assert.True(editor.Priority);
        Assert.Empty(editor.Changes());
        while (editor.CanRedo) editor.Redo();
        Assert.Equal(0x42, editor.Preview.Collision(maps));
        Assert.Equal(tiles + 1, editor.TileCount);
        Apply(editor);
    }

    [Fact]
    public void PartialBanksKeepTheirOffsetsAndTransparentSlotAcrossEditsAndDuplication()
    {
        var preview = new TilemapPreview(document.Assets, Tilemap);
        var colors = preview.Palette["colors"]!.AsArray();
        colors.Add("#00000000");
        colors.Add("#FF332211");
        document.Assets[preview.PaletteEntry] = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(preview.Palette);
        var editor = Open(TileResourceKind.Palette, 1);
        editor.SelectColor(0);
        editor.SetColor(0xFFFFFFFF);
        Assert.False(editor.CanUndo);
        editor.SelectColor(15);
        editor.SetColor(0xFFABCDEF);
        Assert.Equal(0xFFABCDEFu, editor.PalettePixels()[15]);
        editor.Undo();
        Assert.Empty(editor.Changes());
        Assert.True(editor.AddBank(duplicate: true));
        Assert.Equal(2, editor.Selection.Bank);
        Assert.Equal(48, editor.Preview.Palette["colors"]!.AsArray().Count);
        Assert.Equal(0xFF112233u, editor.PalettePixels()[1]);
        Assert.Equal(0u, editor.PalettePixels()[15]);
        editor.Undo();
        Assert.Equal(18, editor.Preview.Palette["colors"]!.AsArray().Count);
        editor.Redo();
        Apply(editor);
    }

    [Fact]
    public void NewResourcesAreBlankEvenWhenResourceZeroHasArtAndCollision()
    {
        var tile = Open(TileResourceKind.Tile, 0);
        tile.Paint(0, 0);
        tile.EndStroke();
        Assert.True(tile.AddTile(duplicate: false));
        Assert.All(tile.TilePixels(), value => Assert.Equal(0u, value));
        Assert.DoesNotContain(tile.Preview.Entry, tile.Changes().Keys);
        Apply(tile);
        var map = Open(TileResourceKind.Map, 0);
        map.SetCollision(0x3B);
        Assert.True(map.AddMap(duplicate: false));
        Assert.Equal(-1, map.Selection.Tile);
        Assert.Equal(0, map.Preview.Collision(map.Selection.Map));
        Assert.All(map.Preview.Pixels(map.Selection.Map), value => Assert.Equal(0u, value));
        Apply(map);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PartialBankRejectsMissingIndicesEvenWhenAnotherMapSharesTheTile(bool shared)
    {
        var preview = new TilemapPreview(document.Assets, Tilemap);
        preview.Palette["colors"]!.AsArray().Add("#00000000");
        document.Assets[preview.PaletteEntry] = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(preview.Palette);
        if (shared)
        {
            var alias = ProjectStorage.ReadJsonAsset(document.Assets[preview.Entry]);
            alias["name"] = "Shared";
            alias["maps"]![0]!["cells"]![0]![0]!["palette"] = 1;
            document.Assets["tilemaps/shared.json"] = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(alias);
        }
        var editor = Open(shared ? TileResourceKind.Tile : TileResourceKind.Map, 0);
        if (shared)
        {
            editor.SelectColor(2);
            editor.Paint(0, 0);
        }
        else editor.SetCell(1, 1, false, false, false);

        var error = Assert.Throws<InvalidDataException>(() => editor.Changes());
        Assert.Contains("bank 1", error.Message);
        editor.SetCell(editor.Selection.Tile, 1, false, false, false);
        editor.SelectColor(2);
        editor.SetColor(0xFF123456);
        Apply(editor);
    }

    [Fact]
    public void DuplicateIsolatesTheChosenQuadrantAndUndoRestoresItsSharedReference()
    {
        var editor = Open(TileResourceKind.Map, 1);
        int count = editor.TileCount;
        var original = editor.Preview.Pixels(1);
        editor.SelectMap(1, 2);
        Assert.True(editor.AddTile(duplicate: true));
        Assert.Equal(original, editor.Preview.Pixels(1));
        editor.SelectColor(3);
        editor.Paint(0, 0);
        editor.EndStroke();
        var pixels = editor.Preview.Pixels(1);
        Assert.NotEqual(original[128], pixels[128]);
        Assert.Equal(original[0], pixels[0]);
        Assert.Equal(original[136], pixels[136]);
        editor.Sample(0, 0);
        Assert.Equal(3, editor.Selection.Color);
        editor.Undo();
        editor.Undo();
        Assert.Equal(count, editor.TileCount);
        Assert.Equal(1, editor.Selection.Tile);
        Assert.Empty(editor.Changes());
        editor.Redo();
        editor.Redo();
        Assert.Equal(pixels, editor.Preview.Pixels(1));
        Apply(editor);
    }

    [Fact]
    public void HistoryEvictionAndBranchingDoNotHideOlderChanges()
    {
        var editor = Open(TileResourceKind.Map, 0);
        for (int i = 1; i <= 201; i++) editor.SetCollision(i);
        while (editor.CanUndo) editor.Undo();
        Assert.Equal(1, editor.Preview.Collision(0));
        editor.SetCollision(42);
        editor.Undo();
        Assert.Equal(editor.Preview.Entry, Assert.Single(editor.Changes()).Key);
        editor.SetCollision(0);
        Assert.Empty(editor.Changes());
        Assert.False(editor.CanRedo);
    }

    public void Dispose()
    {
        if (Directory.Exists(root)) Directory.Delete(root, true);
    }
}
