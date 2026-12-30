using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;

namespace XSharp.Engine.IO;

/// <summary>A validated, graphics-independent snapshot of the JSON level archive.</summary>
public sealed partial class LevelPackage
{
    private const long MaxEntryBytes = 64 * 1024 * 1024;
    private const long MaxArchiveBytes = 256 * 1024 * 1024;
    public IReadOnlyDictionary<string, JsonElement> Entries
    {
        get;
    }
    public IReadOnlyDictionary<string, string> ScriptSources
    {
        get;
    }
    public IReadOnlyDictionary<string, string> DialogueSources { get; }
    public IReadOnlyDictionary<string, byte[]> DialogueImages { get; }
    // A merged graphics view inherits checkpoint selectors, but the package
    // that selected the view owns the resource index and its sibling states.
    private LevelPackage ResourceRoot { get; init; }
    private readonly Dictionary<string, byte[]> snapshots;
    private readonly Dictionary<string, LevelPackage> loadedSnapshots = [];

    // Shared XLEVEL snapshots often repeat both map and tile JSON unchanged.
    // Retain their source bytes only while loading this package's snapshots.
    // Comparing the bytes preserves numeric spellings and all validation rules.
    private Dictionary<string, byte[]> graphicsSources;
    private int graphicsSnapshotCount;
    private readonly Dictionary<LevelResourceState, string> resourceIndex = [];
    public Content.OriginalGame Game => Entries.TryGetValue("level.json", out var level) && level.TryGetProperty("game", out var game)
        ? Enum.Parse<Content.OriginalGame>(game.GetString(), ignoreCase: true) : Content.OriginalGame.X1;
    public ushort Stage => Entries.TryGetValue("level.json", out var level) && level.TryGetProperty("stageId", out var stage) ? stage.GetUInt16() : (ushort) 0;
    public LevelResourceState DefaultResources => Entries.TryGetValue("level.json", out var level) ? LevelResourceState.Read(level) : default;
    public bool NativeControllersEnabled => !Entries.TryGetValue("level.json", out var metadata) || !metadata.TryGetProperty("nativeControllers", out var enabled) || enabled.GetBoolean();
    public IEnumerable<LevelResourceState> AvailableResourceStates => resourceIndex.Keys.Prepend(DefaultResources).Distinct();

    internal void ValidateDynamicSelectors(Entities.Triggers.DynamicProperty property, int forward, int? backward = null)
    {
        // A merged graphics snapshot inherits its route's resource index.
        // A custom map can be sparse or have no resource selectors at all.
        var root = ResourceRoot ?? this;
        if (root.resourceIndex.Count == 0 && !root.Entries.ContainsKey("resources/index.json"))
            return;

        int Select(LevelResourceState state) => property switch
        {
            Entities.Triggers.DynamicProperty.OBJECT_TILE => state.ObjectTile,
            Entities.Triggers.DynamicProperty.BACKGROUND_TILE => state.BackgroundTile,
            Entities.Triggers.DynamicProperty.PALETTE => state.Palette,
            _ => throw new InvalidDataException($"Unknown dynamic level property '{property}'.")
        };

        var initial = Select(root.DefaultResources);
        bool HasValue(int value) => value == initial || root.resourceIndex.Keys.Any(state => Select(state) == value);
        Require(HasValue(forward), $"Missing forward resource selector {property}={forward}.");
        if (backward is int reverse)
            Require(HasValue(reverse), $"Missing backward resource selector {property}={reverse}.");
    }
    /// <summary>Preflights entities, checkpoints and CPU map atlases for every playable event stream.
    /// Does not create an engine, open a ROM or allocate render/audio resources.</summary>
    public void ValidateForRuntime()
    {
        new JsonLevelLoader(this).ValidateForRuntime(ResourceRoot ?? this);
        // Only a shared stage has a second event stream. Older single-route
        // packages and ordinary layout variants return the original package.
        var alternate = ForStageVariant(Levels.StageVariant.VileAlive, null);
        if (alternate != this)
            new JsonLevelLoader(alternate).ValidateForRuntime(alternate);
    }

    /// <summary>Checks authored entities independently for editing diagnostics. No prepared action is executed.</summary>
    public IReadOnlyList<(Guid? EntityId, string ClassName, string Message)> InspectEntities()
    {
        var diagnostics = new List<(Guid?, string, string)>();
        if (!Entries.TryGetValue("entities/entities.json", out var entities)) return diagnostics;
        foreach (var entity in entities.EnumerateArray())
        {
            Guid? id = entity.TryGetProperty("EditorId", out var value) && Guid.TryParse(value.GetString(), out var parsed) ? parsed : null;
            string name = entity.TryGetProperty("EditorClassName", out value) ? value.GetString() : entity.GetProperty("ClassName").GetString();
            try
            {
                var subset = Entries.ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);
                subset["entities/entities.json"] = JsonSerializer.SerializeToElement(new[] { entity });
                var isolated = new LevelPackage(subset, snapshots, ScriptSources.ToDictionary(p => p.Key, p => p.Value),
                    DialogueSources.ToDictionary(p => p.Key, p => p.Value), DialogueImages.ToDictionary(p => p.Key, p => p.Value))
                { AnimationAssets = AnimationAssets };
                _ = LevelEntityLoader.Prepare(isolated);
            }
            catch (Exception error) when (error is System.IO.InvalidDataException or System.IO.IOException or JsonException or ArgumentException or InvalidOperationException or KeyNotFoundException or FormatException or OverflowException)
            { diagnostics.Add((id, name, error.Message)); }
        }
        return diagnostics;
    }

    public static void ValidateMusicDefinition(JsonElement definition) => _ = LevelSoundDefinition.Read(definition);

    // $00:C4E9 chooses an event stream before $00:BE98 resolves the layout.
    // Build a fresh view so reloading either route cannot mutate its source.
    internal LevelPackage ForStageVariant(Levels.StageVariant variant, byte? progress, ushort? restoredStage = null)
    {
        if (Game != Content.OriginalGame.X3 || Stage != 11 ||
            !Entries.TryGetValue("events/vile-alive.json", out var source))
            return this;

        // Both routes share a package path. During snapshot load the active
        // session still belongs to the previous map. Use the recorded event
        // stream without converting Automatic into a permanent override.
        bool vileAlive = restoredStage switch
        {
            14 => true,
            11 => false,
            _ => progress.HasValue && (progress.Value & 0x10) == 0
        };
        if (variant != Levels.StageVariant.VileAlive && !(variant == Levels.StageVariant.Automatic && vileAlive))
            return this;

        Require(source.GetProperty("stageId").GetInt32() == 14 &&
            Entries["layouts/variants.json"].EnumerateArray().Any(v =>
                v.TryGetProperty("condition", out var gate) && gate.GetString() == "VileAlive" &&
                v.GetProperty("directory").GetInt32() == 16), "Missing Doppler II source directory.");
        var level = Entries["level.json"].EnumerateObject().ToDictionary(p => p.Name, p => p.Value);
        level["stageId"] = source.GetProperty("stageId");
        level["id"] = JsonSerializer.SerializeToElement("X3/14");
        var entries = new Dictionary<string, JsonElement>(Entries, StringComparer.Ordinal)
        {
            ["level.json"] = JsonSerializer.SerializeToElement(level),
            ["checkpoints/checkpoints.json"] = source.GetProperty("checkpoints"),
            ["events/native.json"] = source.GetProperty("events"),
            ["entities/entities.json"] = source.GetProperty("entities"),
            ["resources/index.json"] = source.GetProperty("resources")
        };
        foreach (var program in source.GetProperty("animations").EnumerateObject())
        {
            Require(program.Name.StartsWith("animations/", StringComparison.Ordinal) &&
                !program.Name.Contains(".."), "Invalid route animation path.");
            entries[program.Name] = program.Value;
        }
        return new LevelPackage(entries, [], new(ScriptSources), new(DialogueSources), new(DialogueImages)) { AnimationAssets = AnimationAssets };
    }

    public LevelPackage ForResources(LevelResourceState state)
    {
        if (state == DefaultResources)
            return this;
        if (!resourceIndex.TryGetValue(state, out string path))
            throw new InvalidDataException($"Unknown level resource state {state.Key}.");
        if (path == null)
            return x2MapRow != null && state.Palette == 1 ? X2RoomPalette(state) : this;
        if (loadedSnapshots.TryGetValue(path, out var ready))
            return ready;
        if (!snapshots.TryGetValue(path, out var bytes))
            throw new InvalidDataException($"The imported level does not contain resource state {state.Key}.");
        using var input = new MemoryStream(bytes, writable: false);
        using var archive = new ZipArchive(input, ZipArchiveMode.Read);
        if (archive.Entries.Any(e => e.FullName.EndsWith(".xlevel", StringComparison.OrdinalIgnoreCase)))
            throw new InvalidDataException("Nested resource snapshots cannot contain further snapshots.");
        var selected = ReadArchive(archive, this);
        if (selected.Game != Game || selected.Stage != Stage)
            throw new InvalidDataException("Resource snapshot belongs to another level.");
        loadedSnapshots.Add(path, selected);
        if (loadedSnapshots.Count == graphicsSnapshotCount)
            graphicsSources = null;
        return selected;
    }

    private LevelPackage(Dictionary<string, JsonElement> entries, Dictionary<string, byte[]> resources, Dictionary<string, string> scripts,
        Dictionary<string, string> dialogues, Dictionary<string, byte[]> dialogueImages, LevelPackage basis = null)
    {
        Entries = new ReadOnlyDictionary<string, JsonElement>(entries);
        ScriptSources = new ReadOnlyDictionary<string, string>(scripts);
        DialogueSources = new ReadOnlyDictionary<string, string>(dialogues);
        DialogueImages = new ReadOnlyDictionary<string, byte[]>(dialogueImages);
        snapshots = resources;
        Validate(basis);
        if (entries.TryGetValue("resources/index.json", out var index))
            foreach (var entry in index.EnumerateArray())
            {
                var state = LevelResourceState.Read(entry);
                string path = entry.GetProperty("path").GetString();
                Require(state.ObjectTile is >= 0 and <= 255 && state.BackgroundTile is >= 0 and <= 255 && state.Palette is >= 0 and <= 255,
                    "Invalid level resource selectors.");
                Require(path == null || resources.ContainsKey(path), "Missing shared graphics snapshot.");
                Require(resourceIndex.TryAdd(state, path), "Duplicate level resource state.");
            }
        else
            foreach (string name in resources.Keys)
            {
                var values = name[10..^7].Split('-');
                if (values.Length != 3 || !values.All(value => byte.TryParse(value, out _)))
                    throw new InvalidDataException("Invalid legacy resource state path.");
                resourceIndex.Add(new(int.Parse(values[0]), int.Parse(values[1]), int.Parse(values[2])), name);
            }

        // Early X1/00 exports omitted the carrier's controller-only OBJ 8.
        // The archive stores map graphics here. The actor module supplies
        // OBJ art separately. Bind only the known arrival map when both
        // adjacent sets share its snapshot, never replacing an authored set.
        if (resourceIndex.TryGetValue(new(7, 1, 3), out var arrivalMap) &&
            resourceIndex.TryGetValue(new(9, 1, 3), out var after) && arrivalMap == after &&
            !resourceIndex.Keys.Any(state => state.ObjectTile == 8) &&
            JsonLevelLoader.HasLegacyIntroCarrier(this))
            resourceIndex.Add(new(8, 1, 3), arrivalMap);

        // The same exporter missed X1/05 boarding's OBJ 7. A fresh export
        // shares this map across OBJ 6, 7 and 8 for the arrival palette.
        if (resourceIndex.TryGetValue(new(6, 0, 1), out var airportMap) &&
            resourceIndex.TryGetValue(new(8, 0, 1), out var next) && airportMap == next &&
            !resourceIndex.Keys.Any(state => state.ObjectTile == 7) &&
            JsonLevelLoader.HasLegacyAirportBoarding(this))
            resourceIndex.Add(new(7, 0, 1), airportMap);

        BindX2RematchRooms();

        // X2/07's arena selects OBJ 0. The original stage export includes
        // the same palette-2 map at the entry and pre-launch OBJ selectors.
        if (resourceIndex.TryGetValue(new(1, 0, 2), out var arenaMap) &&
            resourceIndex.TryGetValue(new(9, 0, 2), out var launchMap) && arenaMap == launchMap &&
            !resourceIndex.Keys.Any(state => state.ObjectTile == 0) &&
            JsonLevelLoader.HasLegacyOstrichArena(this))
            resourceIndex.Add(new(0, 0, 2), arenaMap);

        // X3/12 room 7 uses OBJ 16. The map resource is shared across
        // the exported OBJ selectors at the same background and palette.
        if (resourceIndex.TryGetValue(new(2, 0, 2), out var dopplerMap) &&
            resourceIndex.TryGetValue(new(3, 0, 2), out var alternate) && dopplerMap == alternate &&
            !resourceIndex.Keys.Any(state => state.ObjectTile == 16) &&
            JsonLevelLoader.HasLegacyDopplerRooms(this))
            resourceIndex.Add(new(16, 0, 2), dopplerMap);
    }

    public static LevelPackage Read(string path)
    {
        using var stream = File.OpenRead(path);
        return Read(stream);
    }

    public static LevelPackage Read(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
        return ReadArchive(archive);
    }

    internal static LevelPackage ReadArchive(ZipArchive archive, LevelPackage basis = null)
    {
        if (archive.Entries.Count > 4096)
            throw new InvalidDataException("The level archive has too many entries.");

        var entries = basis == null ? new Dictionary<string, JsonElement>(StringComparer.Ordinal) : new Dictionary<string, JsonElement>(basis.Entries, StringComparer.Ordinal);
        if (basis != null)
            entries.Remove("resources/index.json");
        Dictionary<string, byte[]> graphics = basis == null &&
            archive.Entries.Any(e => e.FullName.StartsWith("resources/", StringComparison.Ordinal) &&
                e.FullName.EndsWith(".xlevel", StringComparison.Ordinal))
            ? new(StringComparer.Ordinal) : null;
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var dialoguePaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var scripts = basis == null ? new Dictionary<string, string>(StringComparer.Ordinal) : new Dictionary<string, string>(basis.ScriptSources, StringComparer.Ordinal);
        var resources = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        var dialogues = basis == null ? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) : new(basis.DialogueSources, StringComparer.OrdinalIgnoreCase);
        var dialogueImages = basis == null ? new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase) : new(basis.DialogueImages, StringComparer.OrdinalIgnoreCase);
        long total = 0;
        foreach (var entry in archive.Entries)
        {
            total = checked(total + entry.Length);
            if (entry.Length > MaxEntryBytes || total > MaxArchiveBytes)
                throw new InvalidDataException("The level archive exceeds the supported size.");
            if (entry.FullName.StartsWith("Dialogs/", StringComparison.OrdinalIgnoreCase) &&
                !entry.FullName.EndsWith("/", StringComparison.Ordinal))
            {
                string normalized = XSharp.Assets.AssemblyAssetPackage.Normalize(entry.FullName);
                if (normalized != entry.FullName || !seen.Add(normalized) || !dialoguePaths.Add(normalized))
                    throw new InvalidDataException("Invalid or duplicate dialogue asset path.");
                using var source = entry.Open();
                if (normalized.EndsWith(".md", StringComparison.OrdinalIgnoreCase) || normalized.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                {
                    if (entry.Length > 262144) throw new InvalidDataException("Dialogue source is too large.");
                    using var reader = new StreamReader(source, new System.Text.UTF8Encoding(false, true), detectEncodingFromByteOrderMarks: true);
                    string text = reader.ReadToEnd(); _ = XSharp.Dialogs.LocalizedDialogue.Parse(text);
                    dialogues[normalized] = text;
                }
                else if (normalized.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                { using var buffer = new MemoryStream(); source.CopyTo(buffer); dialogueImages[normalized] = buffer.ToArray(); }
                else throw new InvalidDataException("Unsupported dialogue asset: " + normalized);
                continue;
            }
            if (entry.FullName.StartsWith("scripts/", StringComparison.Ordinal) && !entry.FullName.EndsWith("/", StringComparison.Ordinal)
                && !entry.FullName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            {
                if (entry.FullName.Contains('\\') || entry.FullName.Contains(':') || entry.FullName.Split('/').Any(p => p is "" or "." or "..")
                    || !seen.Add(entry.FullName))
                    throw new InvalidDataException("Invalid or duplicate script source path.");
                using var source = entry.Open();
                try
                {
                    scripts[entry.FullName] = XSharp.Scripting.ScriptSourceFile.Read(source, 262144);
                }
                catch (Exception ex) when (ex is XSharp.Scripting.ScriptException or System.Text.DecoderFallbackException)
                {
                    throw new InvalidDataException($"Invalid script source '{entry.FullName}'.", ex);
                }
                continue;
            }
            if (entry.FullName.StartsWith("resources/", StringComparison.Ordinal) && entry.FullName.EndsWith(".xlevel", StringComparison.Ordinal))
            {
                using var source = entry.Open();
                using var buffer = new MemoryStream();
                source.CopyTo(buffer);
                if (!resources.TryAdd(entry.FullName, buffer.ToArray()))
                    throw new InvalidDataException("Duplicate resource snapshot.");
                continue;
            }
            if (!entry.FullName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                continue;
            if (!seen.Add(entry.FullName))
                throw new InvalidDataException($"Duplicate level entry '{entry.FullName}'.");

            try
            {
                if (basis?.graphicsSources != null &&
                    basis.graphicsSources.TryGetValue(entry.FullName, out var original) && Matches(entry, original))
                    continue; // The validated JsonElement is already present in entries.
                using var input = OpenJson(entry, graphics);
                using var document = JsonDocument.Parse(input);
                entries[entry.FullName] = document.RootElement.Clone();
            }
            catch (JsonException exception)
            {
                throw new InvalidDataException($"Invalid JSON in '{entry.FullName}'.", exception);
            }
        }

        try
        {
            var package = new LevelPackage(entries, resources, scripts, dialogues, dialogueImages, basis)
            {
                ResourceRoot = basis,
                AnimationAssets = ReadSpriteAnimations(archive, basis)
            };
            if (graphics?.Count > 0)
            {
                // Several selectors may share a path and some resources
                // may be unused by this route. Count only reachable paths.
                var initial = package.DefaultResources;
                package.graphicsSnapshotCount = package.resourceIndex
                    .Where(pair => pair.Key != initial && pair.Value != null)
                    .Select(pair => pair.Value).Distinct(StringComparer.Ordinal).Count();
                if (package.graphicsSnapshotCount > 0)
                    package.graphicsSources = graphics;
            }
            return package;
        }
        catch (Exception exception) when (exception is KeyNotFoundException or InvalidOperationException or FormatException or OverflowException)
        {
            throw new InvalidDataException("The level archive contains invalid or missing data.", exception);
        }
    }

    private static Stream OpenJson(ZipArchiveEntry entry, Dictionary<string, byte[]> graphics)
    {
        if (graphics == null || !(entry.FullName.StartsWith("tilesets/", StringComparison.Ordinal) ||
            entry.FullName.StartsWith("tilemaps/", StringComparison.Ordinal)))
            return entry.Open();

        using var input = entry.Open();
        var bytes = new byte[checked((int)entry.Length)];
        input.ReadExactly(bytes);
        if (input.ReadByte() != -1)
            throw new InvalidDataException("Invalid graphics entry size.");
        graphics.Add(entry.FullName, bytes);
        return new MemoryStream(bytes, writable: false);
    }

    private static bool Matches(ZipArchiveEntry entry, ReadOnlySpan<byte> expected)
    {
        if (entry.Length != expected.Length)
            return false;
        using var input = entry.Open();
        Span<byte> buffer = stackalloc byte[8192];
        while (!expected.IsEmpty)
        {
            int count = input.Read(buffer);
            if (count == 0 || count > expected.Length || !buffer[..count].SequenceEqual(expected[..count]))
                return false;
            expected = expected[count..];
        }
        return input.ReadByte() == -1;
    }

    /// <summary>Read-only JSON resource definitions for authoring tools and other device-free consumers.</summary>
    public IEnumerable<JsonElement> Resources(string directory)
    {
        return Entries
        .Where(entry => entry.Key.StartsWith(directory + "/", StringComparison.Ordinal))
        .Select(entry => entry.Value);
    }

    private Dictionary<string, JsonElement> NamedResources(string directory)
    {
        var result = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        foreach (var resource in Resources(directory))
        {
            string name = resource.GetProperty("name").GetString();
            Require(!string.IsNullOrWhiteSpace(name) && !name.Contains('/') && !name.Contains('\\'), "Invalid resource name.");
            Require(result.TryAdd(name, resource), $"Duplicate resource '{name}'.");
        }
        return result;
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidDataException(message);
    }

    private static JsonElement[] IdArray(JsonElement array)
    {
        var items = array.EnumerateArray().ToArray();
        for (int index = 0; index < items.Length; index++)
            Require(items[index].GetProperty("id").GetInt32() == index, "Resource IDs must be consecutive and ordered from zero.");
        return items;
    }

    internal static IEnumerable<JsonElement> Matrix(JsonElement value, int rows, int columns)
    {
        Require(value.GetArrayLength() == rows, "Invalid matrix row count.");
        foreach (var row in value.EnumerateArray())
        {
            Require(row.GetArrayLength() == columns, "Invalid matrix column count.");
            foreach (var cell in row.EnumerateArray())
                yield return cell;
        }
    }

    private static void References(JsonElement matrix, int rows, int columns, int count)
    {
        foreach (var cell in Matrix(matrix, rows, columns))
        {
            int id = cell.GetInt32();
            if (id < -1 || id >= count)
                throw new InvalidDataException($"Invalid resource reference {id}.");
        }
    }

    // JsonElement equality here is document and element identity. Any
    // changed or added definition takes the full validation path.
    internal bool SharesTileData(LevelPackage other)
    {
        static bool Graphics(KeyValuePair<string, JsonElement> item) =>
            item.Key.StartsWith("tilesets/", StringComparison.Ordinal) ||
            item.Key.StartsWith("tilemaps/", StringComparison.Ordinal);
        return Entries.Where(Graphics).SequenceEqual(other.Entries.Where(Graphics));
    }

    private bool CanReuseTileValidation(LevelPackage basis, Dictionary<string, JsonElement> palettes)
    {
        // Pixel indices and references are unchanged, but the palette
        // can be shorter or have a different name in an overlay.
        return SharesTileData(basis) && basis.Resources("palettes").All(source =>
            palettes.TryGetValue(source.GetProperty("name").GetString(), out var current) &&
            current.GetProperty("colors").GetArrayLength() >= source.GetProperty("colors").GetArrayLength());
    }

    private static void ValidateTileReferences(Dictionary<string, JsonElement> tilesets,
        Dictionary<string, JsonElement> tilemaps, Dictionary<string, JsonElement> palettes)
    {
        // A partial final bank is valid when every referenced pixel fits.
        // Cache the peak index while validating each tile, once per tileset.
        var highestIndices = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (var (name, tileset) in tilesets)
        {
            Require(palettes.ContainsKey(tileset.GetProperty("palette").GetString()), "Tileset references an unknown palette.");
            var tiles = IdArray(tileset.GetProperty("tiles"));
            var indices = new byte[tiles.Length];
            for (int tile = 0; tile < tiles.Length; tile++)
                foreach (var pixel in Matrix(tiles[tile].GetProperty("data"), Consts.TILE_SIZE, Consts.TILE_SIZE))
                {
                    Require(pixel.TryGetByte(out byte index) && index < 16, "Tiles must contain 4-bit indexed pixels.");
                    if (index > indices[tile]) indices[tile] = index;
                }
            highestIndices.Add(name, indices);
        }

        foreach (var tilemap in tilemaps.Values)
        {
            string tilesetName = tilemap.GetProperty("tileset").GetString();
            Require(tilesets.TryGetValue(tilesetName, out var tileset), "Tilemap references an unknown tileset.");
            var indices = highestIndices[tilesetName];
            int paletteSize = palettes[tileset.GetProperty("palette").GetString()].GetProperty("colors").GetArrayLength();
            foreach (var map in IdArray(tilemap.GetProperty("maps")))
            {
                Require(map.GetProperty("collision").TryGetByte(out _), "Invalid collision value.");
                if (map.TryGetProperty("breaksTo", out var broken))
                    Require(broken.ValueKind == JsonValueKind.Number && broken.TryGetInt32(out int replacement) && replacement >= -1 && replacement < tilemap.GetProperty("maps").GetArrayLength(), "Invalid broken-map replacement.");
                foreach (var cell in Matrix(map.GetProperty("cells"), Consts.SIDE_TILES_PER_MAP, Consts.SIDE_TILES_PER_MAP))
                {
                    int tile = cell.GetProperty("tile").GetInt32();
                    int palette = cell.GetProperty("palette").GetInt32();
                    Require(tile >= -1 && tile < indices.Length, "Invalid tile reference.");
                    Require(palette is >= 0 and < 16 && palette * 16 + (tile < 0 ? 0 : indices[tile]) < paletteSize,
                        "Invalid palette bank.");
                    cell.GetProperty("flipped").GetBoolean();
                    cell.GetProperty("mirrored").GetBoolean();
                    cell.GetProperty("upLayer").GetBoolean();
                }
            }
        }
    }

    private void Validate(LevelPackage basis)
    {
        if (Entries.TryGetValue("level.json", out var metadata))
        {
            if (metadata.TryGetProperty("game", out var game))
                Require(Enum.TryParse<Content.OriginalGame>(game.GetString(), true, out var parsed) && Enum.IsDefined(parsed), "Invalid original game identity.");
            _ = Stage;
            _ = NativeControllersEnabled;
            ReadSpriteLayers(metadata);
            Require(metadata.GetProperty("version").GetInt32() == 1, "Unsupported level format version.");
            foreach (string key in new[] { "spawn", "camera" })
                if (metadata.TryGetProperty(key, out var position))
                {
                    var vector = JsonLevelLoader.Position(position);
                    Require(double.IsFinite((double) vector.X) && double.IsFinite((double) vector.Y), "Invalid level position.");
                }
        }
        var palettes = NamedResources("palettes");
        var tilesets = NamedResources("tilesets");
        var tilemaps = NamedResources("tilemaps");
        foreach (var palette in palettes.Values)
        {
            var colors = palette.GetProperty("colors");
            Require(colors.GetArrayLength() is > 0 and <= 256, "Invalid palette size.");
            foreach (var color in colors.EnumerateArray())
            {
                string text = color.GetString();
                Require(text != null && text.Length == 9 && text[0] == '#' && uint.TryParse(text.AsSpan(1), System.Globalization.NumberStyles.HexNumber, null, out _), "Expected a packed #AABBGGRR color.");
            }
        }

        if (basis == null || !CanReuseTileValidation(basis, palettes))
            ValidateTileReferences(tilesets, tilemaps, palettes);

        var blocks = IdArray(Entries["blocks/blocks.json"]);
        foreach (var block in blocks)
        {
            Require(tilemaps.TryGetValue(block.GetProperty("tilemap").GetString(), out var tilemap), "Block references an unknown tilemap.");
            References(block.GetProperty("maps"), Consts.SIDE_MAPS_PER_BLOCK, Consts.SIDE_MAPS_PER_BLOCK, tilemap.GetProperty("maps").GetArrayLength());
        }
        var scenes = IdArray(Entries["scenes/scenes.json"]);
        foreach (var scene in scenes)
            References(scene.GetProperty("blocks"), Consts.SIDE_BLOCKS_PER_SCENE, Consts.SIDE_BLOCKS_PER_SCENE, blocks.Length);

        var layouts = Entries["layouts/layouts.json"].EnumerateArray().ToArray();
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var layout in layouts)
        {
            string name = layout.GetProperty("name").GetString();
            Require(!string.IsNullOrWhiteSpace(name) && names.Add(name), "Invalid or duplicate layout.");
            if (name is not ("ForegroundLayout" or "BackgroundLayout"))
                Require(layout.TryGetProperty("parentLayout", out var parent) && parent.GetString() is "ForegroundLayout" or "BackgroundLayout", "Additional tile grids require a foreground/background parent.");
            if (name is "ForegroundLayout" or "BackgroundLayout" && layout.TryGetProperty("parentLayout", out var ownParent))
                Require(ownParent.GetString() == name, "A base layout must own its native priority planes.");
            foreach (string flag in new[] { "aboveActors", "visible", "downLayerVisible", "upLayerVisible" })
                if (layout.TryGetProperty(flag, out var value)) Require(value.ValueKind is JsonValueKind.True or JsonValueKind.False, "Invalid layer flag: " + flag);
            if (layout.TryGetProperty("opacity", out var opacity)) Require(opacity.GetSingle() is >= 0 and <= 1, "Invalid layer opacity.");
            int width = layout.GetProperty("width").GetInt32();
            int height = layout.GetProperty("height").GetInt32();
            Require(width is > 0 and <= 256 && height is > 0 and <= 256, "Invalid layout dimensions.");
            References(layout.GetProperty("scenes"), height, width, scenes.Length);
        }
        Require(names.Contains("ForegroundLayout"), "A foreground layout is required.");
        foreach (var layout in layouts)
            if (layout.TryGetProperty("parentLayout", out var parent)) Require(names.Contains(parent.GetString()), "Missing parent layout.");
        if (Entries.TryGetValue("entities/entities.json", out var entities))
        {
            Require(entities.GetArrayLength() <= Consts.MAX_ENTITIES - 260, "The package contains too many entities.");
            foreach (var entity in entities.EnumerateArray())
            {
                Require(!string.IsNullOrWhiteSpace(entity.GetProperty("ClassName").GetString()), "Invalid entity class.");
                Require(entity.GetProperty("Properties").ValueKind == JsonValueKind.Object, "Invalid entity properties.");
            }
        }
        if (Entries.TryGetValue("checkpoints/checkpoints.json", out var checkpoints))
            Require(checkpoints.GetArrayLength() <= 256, "The package contains too many checkpoints.");
    }
}
