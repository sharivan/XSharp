using System.IO.Compression;
using System.Text;
using System.Text.Json;
using XSharp.Exporter.JSON;
using XSharp.Exporter.Map;
using XSharp.Exporter.MegaEDX;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Exporter;

public partial class LevelWriter
{
    private MMXCoreLoader loader;
    private string sourceRom;
    private object metadata;
    private object[] foregroundVariants = [];
    private readonly Dictionary<string, XSharp.Engine.Levels.PaletteAnimationData> palettePrograms = [];
    private readonly Dictionary<string, TileProperties> uniqueTiles = [];
    private readonly List<object> checkpoints = [];
    private readonly List<object> originalEvents = [];
    private readonly HashSet<int> objects = [], backgrounds = [], paletteIds = [];
    private (int Obj, int Tile, int Pal) defaultResources;
    public int CheckpointCount => checkpoints.Count;
    public string Game => "X" + (loader.Type + 1);
    public ushort Stage => loader.Level;
    public IEnumerable<(int Obj, int Tile, int Pal)> RequiredResourceStates =>
        from obj in objects.Order() from tile in backgrounds.Order() from pal in paletteIds.Order() select (obj, tile, pal);

    private List<PaletteProperties> palettes;
    private Dictionary<string, PaletteProperties> palettesByName;
    private List<TilesetProperties> tilesets;
    private Dictionary<string, TilesetProperties> tilesetsByName;
    private List<TilemapProperties> tilemaps;
    private Dictionary<string, TilemapProperties> tilemapsByName;
    private List<BlockProperties> blocks;
    private List<SceneProperties> scenes;
    private List<LayoutProperties> layouts;
    private List<EntityProperties> entities;

    public LevelWriter()
    {
        loader = new MMXCoreLoader(this);
        palettes = [];
        palettesByName = [];
        tilesets = [];
        tilesetsByName = [];
        tilemaps = [];
        tilemapsByName = [];
        blocks = [];
        scenes = [];
        layouts = [];
        entities = [];
    }

    internal PaletteProperties AddPalette(string name, Color[] colors)
    {
        var palette = new PaletteProperties(this, name, colors);
        palettes.Add(palette);
        palettesByName.Add(name, palette);
        return palette;
    }

    internal TilesetProperties AddTileset(string name, string paletteName)
    {
        var tileset = new TilesetProperties(this, name, paletteName);
        tilesets.Add(tileset);
        tilesetsByName.Add(name, tileset);
        return tileset;
    }

    internal TileProperties AddTile(string tilesetName, byte[] data)
    {
        var tileset = GetTilesetByName(tilesetName);
        tileset ??= AddTileset(tilesetName, tilesetName == "BackgroundTileset" ? "BackgroundPalette" : "ForegroundPalette");

        string key = tilesetName + ":" + Convert.ToHexString(data);
        if (uniqueTiles.TryGetValue(key, out var cached))
            return cached;
        var added = tileset.AddTile(data);
        uniqueTiles.Add(key, added);
        return added;
    }

    internal TilemapProperties AddTilemap(string name, string tilesetName)
    {
        var tileset = GetTilesetByName(tilesetName);
        if (tileset == null)
            AddTileset(tilesetName, tilesetName == "BackgroundTileset" ? "BackgroundPalette" : "ForegroundPalette");

        var tilemap = new TilemapProperties(this, name, tilesetName);
        tilemaps.Add(tilemap);
        tilemapsByName.Add(name, tilemap);
        return tilemap;
    }

    internal BlockProperties AddBlock(string tilemapName)
    {
        int id = blocks.Count;
        var result = new BlockProperties(this, id, tilemapName);
        blocks.Add(result);

        return result;
    }

    internal SceneProperties AddScene(string name = null)
    {
        int id = scenes.Count;
        var result = new SceneProperties(this, id, name);
        scenes.Add(result);

        return result;
    }

    internal LayoutProperties AddLayout(string layoutName, int width, int height)
    {
        var layout = new LayoutProperties(this, layoutName, width, height);
        layouts.Add(layout);
        return layout;
    }

    internal EntityProperties AddEntity(string entityClass, dynamic properties)
    {
        if (entityClass == "trigger_change_dynamic_property")
        {
            var values = (IDictionary<string, object>) properties;
            var set = (string) values["prop"] == "objectTile" ? objects : (string) values["prop"] == "backgroundTile" ? backgrounds : paletteIds;
            set.Add(Convert.ToInt32(values["forward"]));
            set.Add(Convert.ToInt32(values["backward"]));
        }
        //82:FC7E creates a palette splitter (native type2/id17, subtype01).
        // Retain its indirect resource dependency before snapshot enumeration.
        if(entityClass == "logic_sea_attacker_spawner")
        {
            paletteIds.Add(0);paletteIds.Add(1);
        }
        var entity = new EntityProperties(entityClass, properties);
        entities.Add(entity);
        return entity;
    }

    internal void AddOriginalEvent(byte type, byte id, byte subtype, ushort x, ushort y, byte match, byte flags)
    {
        // $88:9614 selects the passenger's OBJ set at alignment, outside
        // the checkpoint and dynamic-property event streams.
        if (loader.Type == 0 && Stage == 0 && type == 2 && id == 0x0E)
            objects.Add(8);
        // X1 $88:EBDD requests set 10 inside the fortress encounter.
        // None of this level's splitters or checkpoints select it.
        if (loader.Type == 0 && Stage == 9 && type == 2 && id == 0x0C)
            objects.Add(10);
        // X3 $3C:A026 requests the encounter set after the room splitter
        // has selected set 10. No checkpoint or splitter names set 9.
        if (loader.Type == 2 && Stage == 7 && type == 3 && id == 0x30)
            objects.Add(9);
        originalEvents.Add(new
        {
            index = originalEvents.Count,
            type,
            id,
            subtype,
            x,
            y,
            match,
            flags
        });
    }

    internal void AddCheckpoint(ushort point, Box bounds, Vector spawn, Vector camera, Vector background,
        Vector forceBackground, byte scroll, byte teleportCollisionDelay, int objectTile, int backgroundTile, int palette, string nativeRecord)
    {
        checkpoints.Add(new
        {
            id = point,
            boundingBox = bounds,
            spawn,
            camera,
            background,
            forceBackground,
            scroll,
            teleportCollisionDelay,
            objectTile,
            backgroundTile,
            palette,
            nativeRecord
        });
        objects.Add(objectTile);
        backgrounds.Add(backgroundTile);
        paletteIds.Add(palette);
    }

    internal PaletteProperties GetPaletteByID(int id)
    {
        return palettes[id];
    }

    internal PaletteProperties GetPaletteByName(string name)
    {
        return palettesByName.TryGetValue(name, out var palette) ? palette : null;
    }

    internal TilesetProperties GetTilesetByID(int id)
    {
        return tilesets[id];
    }

    internal TilesetProperties GetTilesetByName(string name)
    {
        return tilesetsByName.TryGetValue(name, out var tileset) ? tileset : null;
    }

    internal TileProperties GetTile(string tilesetName, int tileID)
    {
        var tileset = GetTilesetByName(tilesetName);
        if (tileset == null)
            return null;

        return tileset[tileID];
    }

    internal TilemapProperties GetTilemapByID(int id)
    {
        return tilemaps[id];
    }

    internal TilemapProperties GetTilemapByName(string name)
    {
        return tilemapsByName.TryGetValue(name, out var tilemap) ? tilemap : null;
    }

    internal MapProperties GetMap(string tilemapName, int mapID)
    {
        var tilemap = GetTilemapByName(tilemapName);
        if (tilemap == null)
            return null;

        return tilemap[mapID];
    }

    internal BlockProperties GetBlock(int blockID)
    {
        return blocks[blockID];
    }

    internal SceneProperties GetScene(int sceneID)
    {
        return scenes[sceneID];
    }

    private void Clear()
    {
        palettes.Clear();
        palettesByName.Clear();
        tilesets.Clear();
        tilesetsByName.Clear();
        tilemaps.Clear();
        tilemapsByName.Clear();
        blocks.Clear();
        scenes.Clear();
        layouts.Clear();
        entities.Clear();
        uniqueTiles.Clear();
        checkpoints.Clear();
        originalEvents.Clear();
        palettePrograms.Clear();
        objects.Clear();
        backgrounds.Clear();
        paletteIds.Clear();
    }

    public void Load(string romFilePath, int level, ushort checkpoint = 0, int objectTile = -1, int backgroundTile = -1, int palette = -1)
    {
        Clear();
        sourceRom = Path.GetFullPath(romFilePath);
        loader.LoadNewRom(sourceRom);
        loader.Init();

        if (loader.CheckROM() == 0)
            throw new IOException($"The format of rom \"filePath\" is not a valid Mega Man X, X2 or X3 rom.");

        loader.LoadFont();
        loader.LoadProperties();

        loader.SetLevel((ushort) level, checkpoint, objectTile, backgroundTile, palette);

        loader.LoadLevel();
        if (checkpoint >= loader.CheckpointCount)
            throw new ArgumentOutOfRangeException(nameof(checkpoint));
        defaultResources = (loader.ObjLoad, loader.TileLoad, loader.PalLoad);
        byte[] romBytes = File.ReadAllBytes(sourceRom);
        int header = romBytes.Length % 0x8000 == 512 ? 512 : 0;
        metadata = new
        {
            version = 1,
            id = $"{Game}/{level:D2}",
            game = Game,
            stageId = level,
            checkpointTeleportTimers = true,
            spawn = loader.CharacterPos,
            camera = loader.CameraPos,
            objectTile = loader.ObjLoad,
            backgroundTile = loader.TileLoad,
            palette = loader.PalLoad,
            sourceSha1 = Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(romBytes.AsSpan(header)))
        };
        loader.LoadEventsToEngine();
        LoadPaletteAnimations(romBytes);
        loader.LoadToWorld(false);
        foregroundVariants = loader.ForegroundVariants();

        loader.LoadBackground();
        loader.LoadToWorld(true);

        loader.UpdateVRAMCache();
    }

    private void SavePalette(ZipArchive archive, PaletteProperties palette)
    {
        var entry = archive.CreateEntry("palettes/" + palette.Name + ".json");
        using var stream = entry.Open();
        using var writter = new StreamWriter(stream, Encoding.UTF8, leaveOpen: false);

        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        options.Converters.Add(new ColorConverter());
        options.Converters.Add(new FixedSingleConverter());
        options.Converters.Add(new VectorConverter());
        options.Converters.Add(new BoxConverter());
        var jsonString = JsonSerializer.Serialize(palette, options);

        writter.Write(jsonString);
    }

    private void SaveTileset(ZipArchive archive, TilesetProperties tileset)
    {
        var entry = archive.CreateEntry("tilesets/" + tileset.Name + ".json");
        using var stream = entry.Open();
        using var writter = new StreamWriter(stream, Encoding.UTF8, leaveOpen: false);

        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        options.Converters.Add(new ColorConverter());
        options.Converters.Add(new FixedSingleConverter());
        options.Converters.Add(new VectorConverter());
        options.Converters.Add(new BoxConverter());
        var jsonString = JsonSerializer.Serialize(tileset, options);

        writter.Write(jsonString);
    }

    private void SaveTilemap(ZipArchive archive, TilemapProperties tilemap)
    {
        var entry = archive.CreateEntry("tilemaps/" + tilemap.Name + ".json");
        using var stream = entry.Open();
        using var writter = new StreamWriter(stream, Encoding.UTF8, leaveOpen: false);

        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        options.Converters.Add(new ColorConverter());
        options.Converters.Add(new FixedSingleConverter());
        options.Converters.Add(new VectorConverter());
        options.Converters.Add(new BoxConverter());
        var jsonString = JsonSerializer.Serialize(tilemap, options);

        writter.Write(jsonString);
    }

    private void SaveBlocks(ZipArchive archive)
    {
        var entry = archive.CreateEntry("blocks/blocks.json");
        using var stream = entry.Open();
        using var writter = new StreamWriter(stream, Encoding.UTF8, leaveOpen: false);

        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        options.Converters.Add(new ColorConverter());
        options.Converters.Add(new FixedSingleConverter());
        options.Converters.Add(new VectorConverter());
        options.Converters.Add(new BoxConverter());
        var jsonString = JsonSerializer.Serialize(blocks.ToArray(), options);

        writter.Write(jsonString);
    }

    private void SaveScenes(ZipArchive archive)
    {
        var entry = archive.CreateEntry("scenes/scenes.json");
        using var stream = entry.Open();
        using var writter = new StreamWriter(stream, Encoding.UTF8, leaveOpen: false);

        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        options.Converters.Add(new ColorConverter());
        options.Converters.Add(new FixedSingleConverter());
        options.Converters.Add(new VectorConverter());
        options.Converters.Add(new BoxConverter());
        var jsonString = JsonSerializer.Serialize(scenes.ToArray(), options);

        writter.Write(jsonString);
    }

    private void SaveLayouts(ZipArchive archive)
    {
        var entry = archive.CreateEntry("layouts/layouts.json");
        using var stream = entry.Open();
        using var writter = new StreamWriter(stream, Encoding.UTF8, leaveOpen: false);

        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        options.Converters.Add(new ColorConverter());
        options.Converters.Add(new FixedSingleConverter());
        options.Converters.Add(new VectorConverter());
        options.Converters.Add(new BoxConverter());
        var jsonString = JsonSerializer.Serialize(layouts.ToArray(), options);

        writter.Write(jsonString);
    }

    private void SaveEntities(ZipArchive archive)
    {
        var entry = archive.CreateEntry("entities/entities.json");
        using var stream = entry.Open();
        using var writter = new StreamWriter(stream, Encoding.UTF8, leaveOpen: false);

        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        options.Converters.Add(new ColorConverter());
        options.Converters.Add(new FixedSingleConverter());
        options.Converters.Add(new VectorConverter());
        options.Converters.Add(new BoxConverter());
        var jsonString = JsonSerializer.Serialize(entities.ToArray(), options);

        writter.Write(jsonString);
    }

    public void Save(string path)
    {
        using var stream = File.Open(path, FileMode.Create);
        Save(stream);
    }

    public void Save(Stream stream)
    {
        Save(stream, includeResourceStates: true);
    }

    public void Save(Stream stream, bool includeResourceStates)
    {
        var states = RequiredResourceStates.ToArray();
        if (includeResourceStates && states.Length > 256)
            throw new InvalidDataException("The level requires more than 256 resource combinations; review its checkpoint/trigger selectors.");
        using var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true);
        foreach (var palette in palettes)
            SavePalette(archive, palette);
        foreach (var tileset in tilesets)
            SaveTileset(archive, tileset);
        foreach (var tilemap in tilemaps)
            SaveTilemap(archive, tilemap);
        SaveBlocks(archive);
        SaveScenes(archive);
        SaveLayouts(archive);
        if (loader.PaletteWeapon is string weapon)
            WriteJson(archive, "layouts/palette-variant.json", new
            {
                weapon,
                foreground = "ForegroundPaletteAlternate",
                background = "BackgroundPaletteAlternate"
            });
        if (foregroundVariants.Length != 0)
            WriteJson(archive, "layouts/variants.json", foregroundVariants);
        if (loader.UnresolvedMapWords.Count != 0)
            WriteJson(archive, "layouts/unresolved-map-words.json", loader.UnresolvedMapWords.Select(item => new
            {
                background = item.Background,
                x = item.X,
                y = item.Y,
                word = item.Word,
                scene = item.Scene,
                cell = item.Cell,
                address = item.Address
            }));
        if (loader.Type == 2 && loader.Level == 11)
        {
            // X3 $00:C4E9 selects event stream 14. Only event-specific data is
            // extra. Both routes use stage 11's tile definitions and collisions.
            var source = new LevelWriter();
            source.Load(sourceRom, 14);
            WriteJson(archive, "events/vile-alive.json", new
            {
                stageId = source.Stage,
                checkpoints = source.checkpoints,
                events = source.originalEvents,
                entities = source.entities,
                animations = source.palettePrograms,
                resources = source.RequiredResourceStates.Select(s => new
                {
                    objectTile = s.Obj, backgroundTile = s.Tile, palette = s.Pal, path = (string)null
                }).ToArray()
            });
        }
        SaveEntities(archive);
        foreach (var program in palettePrograms) WriteJson(archive, program.Key, program.Value);
        if (loader.Type == 2 && loader.Level is 0 or 2 or 3)
            WriteJson(archive, "animations/scenery.json", loader.ReadSceneryPlane());
        WriteJson(archive, "level.json", metadata);
        WriteJson(archive, "checkpoints/checkpoints.json", checkpoints);
        WriteJson(archive, "events/native.json", originalEvents);
        if (!includeResourceStates)
            return;
        var sharedGraphics = new Dictionary<string, string> { [GraphicsSignature()] = null };
        var stateIndex = new List<object>();
        foreach (var state in states)
        {
            if (state == defaultResources)
            {
                stateIndex.Add(new
                {
                    objectTile = state.Obj,
                    backgroundTile = state.Tile,
                    palette = state.Pal,
                    path = (string) null
                });
                continue;
            }
            var snapshot = new LevelWriter();
            snapshot.Load(sourceRom, loader.Level, 0, state.Obj, state.Tile, state.Pal);
            string signature = snapshot.GraphicsSignature();
            if (!sharedGraphics.TryGetValue(signature, out string path))
            {
                path = "resources/snapshots/" + signature + ".xlevel";
                sharedGraphics.Add(signature, path);
                using var target = archive.CreateEntry(path, CompressionLevel.NoCompression).Open();
                snapshot.SaveGraphicsSnapshot(target);
            }
            stateIndex.Add(new
            {
                objectTile = state.Obj,
                backgroundTile = state.Tile,
                palette = state.Pal,
                path
            });
        }
        WriteJson(archive, "resources/index.json", stateIndex);
    }
    private void SaveGraphicsSnapshot(Stream stream)
    {
        using var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true);
        foreach (var palette in palettes)
            SavePalette(archive, palette);
        foreach (var tileset in tilesets)
            SaveTileset(archive, tileset);
        foreach (var tilemap in tilemaps)
            SaveTilemap(archive, tilemap);
    }
    private string GraphicsSignature()
    {
        var options = new JsonSerializerOptions();
        options.Converters.Add(new ColorConverter());
        options.Converters.Add(new FixedSingleConverter());
        options.Converters.Add(new VectorConverter());
        options.Converters.Add(new BoxConverter());
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
        {
            palettes,
            tilesets,
            tilemaps
        }, options)));
    }
    private static void WriteJson(ZipArchive archive, string name, object value)
    {
        var options = new JsonSerializerOptions();
        options.Converters.Add(new ColorConverter());
        options.Converters.Add(new FixedSingleConverter());
        options.Converters.Add(new VectorConverter());
        options.Converters.Add(new BoxConverter());
        using var output = archive.CreateEntry(name).Open();
        JsonSerializer.Serialize(output, value, options);
    }
}
