using System.Text.Json.Nodes;

namespace XSharp.LevelEditing;

public enum TileResourceKind { Map, Tile, Palette }

/// <summary>
/// Detached indexed-art edits. Only map mode binds the tile and bank selectors to a quadrant.
/// The caller can apply all changed assets together as one document history entry.
/// </summary>
public sealed class TileResourceEditor
{
    public readonly record struct Position(int Map, int Quadrant, int Tile, int Bank, int Color);
    private sealed record Change(Position Before, Position After, Action Undo, Action Redo);
    private readonly Dictionary<string, byte[]> originals;
    private readonly List<Change> history = [];
    private int cursor;
    private Dictionary<int, (int Before, int After)> stroke = [];

    public TilemapPreview Preview { get; }
    public Position Selection { get; private set; }
    public bool EditingMap => Selection.Map >= 0;
    public int TileCount => Tiles.Count;
    public int BankCount => (Colors.Count + 15) / 16;
    public bool CanUndo => cursor > 0 || stroke.Count > 0;
    public bool CanRedo => cursor < history.Count && stroke.Count == 0;
    public bool Mirrored => EditingMap && (Cell["mirrored"]?.GetValue<bool>() ?? false);
    public bool Flipped => EditingMap && (Cell["flipped"]?.GetValue<bool>() ?? false);
    public bool Priority => EditingMap && (Cell["upLayer"]?.GetValue<bool>() ?? false);
    public bool HasColor => Selection.Bank * 16 + Selection.Color < Colors.Count;
    private JsonArray Tiles => Preview.Tileset["tiles"]!.AsArray();
    private JsonArray Colors => Preview.Palette["colors"]!.AsArray();
    private JsonNode Cell => Preview.Maps[Selection.Map]!["cells"]![Selection.Quadrant / 2]![Selection.Quadrant % 2]!;
    private JsonNode Data => Tiles[Selection.Tile]!["data"]!;

    public TileResourceEditor(IReadOnlyDictionary<string, byte[]> source, string tilemap, TileResourceKind kind, int selected)
    {
        Preview = new TilemapPreview(source, tilemap);
        originals = new(source);
        Selection = new(-1, 0, TileCount > 0 ? 0 : -1, 0, 1);
        if (kind == TileResourceKind.Map)
        {
            if (Preview.Count > 0) SelectMap(System.Math.Clamp(selected, 0, Preview.Count - 1), 0);
        }
        else if (kind == TileResourceKind.Tile && TileCount > 0)
            Selection = Selection with { Tile = System.Math.Clamp(selected, 0, TileCount - 1) };
        else if (kind == TileResourceKind.Palette)
        {
            // The first tile is often the blank one. Give a palette editor something to preview.
            int tile = Enumerable.Range(0, TileCount).FirstOrDefault(i => Tiles[i]!["data"]!.AsArray()
                .Any(row => row!.AsArray().Any(pixel => pixel!.GetValue<int>() != 0)), Selection.Tile);
            Selection = Selection with { Tile = tile, Bank = System.Math.Clamp(selected, 0, BankCount - 1) };
        }
    }

    public Dictionary<string, byte[]> Changes()
    {
        EndStroke();
        var changed = new Dictionary<string, byte[]>();
        if (history.Count == 0) return changed;
        void Include(string entry, JsonNode data)
        {
            if (!JsonNode.DeepEquals(ProjectStorage.ReadJsonAsset(originals[entry]), data))
                changed.Add(entry, ProjectCompiler.Bytes(data));
        }
        Include(Preview.Entry, Preview.Maps.Parent!);
        Include(Preview.TilesetEntry, Preview.Tileset);
        Include(Preview.PaletteEntry, Preview.Palette);
        if (Colors.Count % 16 != 0 && (changed.ContainsKey(Preview.Entry) || changed.ContainsKey(Preview.TilesetEntry)))
            ValidatePartialBank(changed.ContainsKey(Preview.TilesetEntry));
        return changed;
    }

    private void ValidatePartialBank(bool tilesChanged)
    {
        // LevelPackage allows a short final bank only when every referencing tile fits it.
        int bank = BankCount - 1;
        int available = Colors.Count % 16;
        var maxima = new Dictionary<int, int>();
        void Check(JsonArray maps, string entry)
        {
            foreach (var map in maps)
                foreach (var row in map!["cells"]!.AsArray())
                    foreach (var cell in row!.AsArray())
                    {
                        int tile = cell!["tile"]!.GetValue<int>();
                        if (tile < 0 || cell["palette"]!.GetValue<int>() != bank) continue;
                        if (!maxima.TryGetValue(tile, out int highest))
                        {
                            highest = Tiles[tile]!["data"]!.AsArray()
                                .Max(line => line!.AsArray().Max(pixel => pixel!.GetValue<int>()));
                            maxima.Add(tile, highest);
                        }
                        if (highest >= available)
                            throw new InvalidDataException($"Map {map!["id"]} in {entry} uses tile {tile}, which needs color {highest} in bank {bank}. Define that swatch or change the tile assignment before applying.");
                    }
        }
        Check(Preview.Maps, Preview.Entry);
        if (!tilesChanged) return;
        foreach (var (entry, bytes) in originals)
        {
            if (entry == Preview.Entry || !entry.StartsWith("tilemaps/", StringComparison.OrdinalIgnoreCase)) continue;
            var other = ProjectStorage.ReadJsonAsset(bytes);
            if (other["tileset"]?.ToString() == Preview.Tileset["name"]?.ToString())
                Check(other["maps"]!.AsArray(), entry);
        }
    }

    // Store only the affected cell, field or pixel run. The large atlas is never cloned per edit.
    private const int HistoryLimit = 200;
    private void Remember(Change change)
    {
        if (cursor < history.Count) history.RemoveRange(cursor, history.Count - cursor);
        if (history.Count == HistoryLimit) history.RemoveAt(0);
        history.Add(change);
        cursor = history.Count;
        Selection = change.After;
    }

    private void Edit(Action undo, Action redo, Position? after = null)
    {
        EndStroke();
        var change = new Change(Selection, after ?? Selection, undo, redo);
        redo();
        Remember(change);
    }

    public void Undo()
    {
        EndStroke();
        if (!CanUndo) return;
        var change = history[--cursor];
        change.Undo();
        Selection = change.Before;
    }

    public void Redo()
    {
        EndStroke();
        if (!CanRedo) return;
        var change = history[cursor++];
        change.Redo();
        Selection = change.After;
    }

    public void SelectMap(int map, int quadrant)
    {
        if ((uint)map >= Preview.Count || (uint)quadrant >= 4) throw new ArgumentOutOfRangeException();
        EndStroke();
        var cell = Preview.Maps[map]!["cells"]![quadrant / 2]![quadrant % 2]!;
        Selection = new(map, quadrant, cell["tile"]!.GetValue<int>(), cell["palette"]!.GetValue<int>(), Selection.Color);
    }

    public void SetCell(int tile, int bank, bool mirrored, bool flipped, bool priority)
    {
        if (tile < -1 || tile >= TileCount || (uint)bank >= BankCount) throw new ArgumentOutOfRangeException();
        EndStroke();
        var selection = Selection with { Tile = tile, Bank = bank };
        if (!EditingMap)
        {
            Selection = selection;
            return;
        }
        if (selection == Selection && mirrored == Mirrored && flipped == Flipped && priority == Priority) return;
        var row = Cell.Parent!.AsArray();
        int col = Selection.Quadrant % 2;
        var before = Cell;
        var after = before.DeepClone();
        after["tile"] = tile;
        after["palette"] = bank;
        after["mirrored"] = mirrored;
        after["flipped"] = flipped;
        after["upLayer"] = priority;
        Edit(() => row[col] = before, () => row[col] = after, selection);
    }

    public void SetCollision(int collision)
    {
        if (!EditingMap || collision == Preview.Collision(Selection.Map)) return;
        if ((uint)collision > 255) throw new ArgumentOutOfRangeException(nameof(collision));
        var map = Preview.Maps[Selection.Map]!;
        var before = map["collision"];
        Edit(() => map["collision"] = before, () => map["collision"] = collision);
    }

    public uint[] PalettePixels()
    {
        var pixels = new uint[16];
        int start = Selection.Bank * 16;
        for (int i = 1; i < 16 && start + i < Colors.Count; i++)
            pixels[i] = TilemapPreview.ToArgb(Colors[start + i]!);
        return pixels;
    }

    public uint[] TilePixels()
    {
        var pixels = new uint[64];
        if (Selection.Tile < 0) return pixels;
        var data = Data;
        var palette = PalettePixels();
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = palette[data[i / 8]![i % 8]!.GetValue<int>()];
        return pixels;
    }

    public void SelectColor(int color)
    {
        if ((uint)color >= 16) throw new ArgumentOutOfRangeException(nameof(color));
        EndStroke();
        Selection = Selection with { Color = color };
    }

    public void Sample(int x, int y)
    {
        if (Selection.Tile >= 0 && (uint)x < 8 && (uint)y < 8)
            SelectColor(Data[y]![x]!.GetValue<int>());
    }

    public void SetColor(uint argb)
    {
        if (Selection.Color == 0) return;
        int index = Selection.Bank * 16 + Selection.Color;
        int length = Colors.Count;
        if (index < length && TilemapPreview.ToArgb(Colors[index]!) == argb) return;
        var before = index < length ? Colors[index] : null;
        uint packed = (argb & 0xFF00FF00) | ((argb & 255) << 16) | ((argb >> 16) & 255);
        void Restore()
        {
            if (index < length) Colors[index] = before;
            else TrimColors(length);
        }
        void Write()
        {
            while (Colors.Count <= index) Colors.Add("#00000000");
            Colors[index] = "#" + packed.ToString("X8");
        }
        Edit(Restore, Write);
    }

    public void Paint(int x, int y, bool erase = false)
    {
        if (Selection.Tile < 0 || (uint)x >= 8 || (uint)y >= 8 || (!erase && !HasColor)) return;
        int color = erase ? 0 : Selection.Color;
        int index = y * 8 + x;
        var row = Data[y]!;
        int old = row[x]!.GetValue<int>();
        if (old == color) return;
        int initial = stroke.TryGetValue(index, out var previous) ? previous.Before : old;
        if (initial == color) stroke.Remove(index);
        else stroke[index] = (initial, color);
        row[x] = color;
    }

    public void EndStroke()
    {
        if (stroke.Count == 0) return;
        var pixels = stroke;
        var data = Data;
        stroke = [];
        void Write(bool undo)
        {
            foreach (var (i, pixel) in pixels)
                data[i / 8]![i % 8] = undo ? pixel.Before : pixel.After;
        }
        Remember(new(Selection, Selection, () => Write(true), () => Write(false)));
    }

    public bool AddTile(bool duplicate)
    {
        int tile = TileCount;
        if (tile >= 1024 || (duplicate && Selection.Tile < 0)) return false;
        var next = duplicate ? Tiles[Selection.Tile]!.DeepClone() : new JsonObject { ["data"] = BlankPixels() };
        next["id"] = tile;
        var cell = EditingMap ? Cell : null;
        int old = Selection.Tile;
        void Restore()
        {
            if (cell != null) cell["tile"] = old;
            Tiles.RemoveAt(tile);
        }
        void Add()
        {
            Tiles.Add(next);
            if (cell != null) cell["tile"] = tile;
        }
        Edit(Restore, Add, Selection with { Tile = tile });
        return true;
    }

    private static JsonArray BlankPixels()
    {
        var data = new JsonArray();
        for (int y = 0; y < 8; y++)
            data.Add(new JsonArray(Enumerable.Range(0, 8).Select(_ => JsonValue.Create(0)).ToArray()));
        return data;
    }

    public bool AddMap(bool duplicate)
    {
        int map = Preview.Count;
        if ((!EditingMap && (duplicate || map > 0)) || map >= 1024) return false;
        var next = duplicate ? Preview.Maps[Selection.Map]!.DeepClone() : BlankMap();
        next["id"] = map;
        var after = Selection with { Map = map };
        if (!duplicate) after = after with { Tile = -1, Bank = 0 };
        Edit(() => Preview.Maps.RemoveAt(map), () => Preview.Maps.Add(next), after);
        return true;
    }

    private static JsonObject BlankMap()
    {
        JsonObject Empty() => new()
        {
            ["tile"] = -1, ["palette"] = 0, ["mirrored"] = false, ["flipped"] = false, ["upLayer"] = false
        };
        return new JsonObject
        {
            ["collision"] = 0,
            ["cells"] = new JsonArray(new JsonArray(Empty(), Empty()), new JsonArray(Empty(), Empty()))
        };
    }

    private void TrimColors(int count)
    {
        while (Colors.Count > count) Colors.RemoveAt(Colors.Count - 1);
    }

    public bool AddBank(bool duplicate)
    {
        int length = Colors.Count;
        int bank = BankCount;
        if (EditingMap || bank >= 16) return false;
        int start = Selection.Bank * 16;
        void Append()
        {
            // A valid palette can end partway through a bank. Never shift its existing indices.
            while (Colors.Count < bank * 16) Colors.Add("#00000000");
            for (int i = 0; i < 16; i++)
                Colors.Add(duplicate ? Colors[start + i]!.DeepClone() : JsonValue.Create(i == 0 ? "#00000000" : "#FFFFFFFF"));
        }
        Edit(() => TrimColors(length), Append, Selection with { Bank = bank });
        return true;
    }
}
