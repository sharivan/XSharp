using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Consts;

namespace XSharp.Engine.IO;

internal sealed partial class JsonLevelLoader
{
    private readonly LevelPackage package;
    internal bool NativeWaterControllersEnabled => package.NativeControllersEnabled;
    internal bool HasStagScenery => Game == Content.OriginalGame.X2 && Stage == 4 && NativeBackdrop.HasValue;
    internal bool HasWaterDisplay { get; }
    internal List<WaterMarker> X2WaterMarkers { get; } = [];
    internal List<WaterMarker> X3WaterMarkers { get; } = [];
    internal bool HasWaterFollower { get; }
    internal bool HasWaterDescent { get; }
    private readonly LevelSoundDefinition music;
    private readonly byte? nativeMusic;
    private readonly byte? customTimedTrack;
    private bool HasFinalRouteMusic => Game == Content.OriginalGame.X2 && Stage == 5 && nativeMusic == 0x13;

    internal void PlayMusic(BaseEngine engine)
    {
        if (nativeMusic is byte command)
        {
            // X2 $00:9833 reuses the computer stage for the final route.
            if (HasFinalRouteMusic && engine.X2FinalStage)
                command = 0x2B;
            engine.PlayNativeMusic(Game, command);
        }
        else music?.PlayMusic(engine);
    }

    private readonly List<Action<BaseEngine>> checkpoints = [];
    internal int CheckpointCount => checkpoints.Count;
    internal Content.OriginalGame Game => package.Game;
    internal Dictionary<Vector, Demos.X1PlacementState.Placement> ConsumedX1Enemies(Demos.BizHawkStart start) =>
        Demos.X1PlacementState.ConsumedEnemies(package, start.LowRam.Span, start.X1EventTable.Span);
    internal ushort Stage => package.Stage;
    internal Color? NativeBackdrop { get; private set; }
    private readonly StagePaletteWrites paletteWrites;
    internal bool NativePaletteWrites => paletteWrites.Enabled;

    // A tile's zero index is transparent. The PPU also uses CGRAM[0] as
    // the opaque backdrop, a separate value missing from exported tile palettes.
    internal static Color? ReadNativeBackdrop(LevelPackage root)
    {
        var level = root.Entries["level.json"];
        int stage = root.Stage;
        if (root.Game == Content.OriginalGame.X2)
        {
            var writes = StagePaletteWrites.Read(level, root.Entries.ContainsKey("events/native.json"));
            if (!writes.Enabled || root.AvailableResourceStates.Any(state =>
                X2StageBackdropData.CgramZero(stage, state.Palette) < 0)) return null;
            return BackdropColor(X2StageBackdropData.CgramZero(stage, root.DefaultResources.Palette));
        }
        if (root.Game != Content.OriginalGame.X1 || !root.NativeControllersEnabled ||
            stage >= X1StageBackdropData.CgramZero.Length || !root.Entries.ContainsKey("events/native.json") ||
            !level.TryGetProperty("sourceSha1", out var source) || source.ValueKind != JsonValueKind.String ||
            source.GetString() != X1StageBackdropData.SourceSha1 ||
            !level.TryGetProperty("id", out var id) || id.ValueKind != JsonValueKind.String || id.GetString() != $"X1/{stage:00}")
            return null;

        int last = X1StageBackdropData.LastSelector[stage];
        if (root.AvailableResourceStates.Any(state => (uint)state.Palette > last)) return null;
        return BackdropColor(X1StageBackdropData.CgramZero[stage]);
    }

    private static Color BackdropColor(int raw) =>
        new((raw & 31) << 3, (raw >> 5 & 31) << 3, (raw >> 10 & 31) << 3);

    private void SelectBackdrop(int selector)
    {
        if (Game == Content.OriginalGame.X2 && NativeBackdrop.HasValue)
            NativeBackdrop = BackdropColor(X2StageBackdropData.CgramZero(Stage, selector));
    }

    internal Map ResolveMap(BaseEngine engine, string tilemap, int mapId, bool background)
    {
        string layoutName = background ? "BackgroundLayout" : "ForegroundLayout";
        if (mapId < 0 || !atlases.TryGetValue(layoutName, out var atlas) || !atlas.MapOffsets.TryGetValue(tilemap, out int offset))
            throw new ArgumentOutOfRangeException(nameof(mapId), "Unknown tilemap or map ID.");
        var definitions = tilemaps[tilemap].GetProperty("maps");
        if (mapId >= definitions.GetArrayLength())
            throw new ArgumentOutOfRangeException(nameof(mapId));
        return (background ? (Layout) engine.World.BackgroundLayout : engine.World.ForegroundLayout).GetMapByID(offset + mapId);
    }
    private readonly List<LevelResourceState> checkpointResources = [];
    internal LevelResourceState ResourcesFor(ushort checkpoint)
    {
        return checkpointResources.Count > checkpoint
        ? checkpointResources[checkpoint] : package.DefaultResources;
    }

    internal void ValidateCheckpoint(ushort point)
    {
        if (point >= System.Math.Max(1, CheckpointCount))
            throw new ArgumentOutOfRangeException(nameof(point));
    }
    private readonly IReadOnlyList<Action<BaseEngine>> entities;
    private readonly Dictionary<string, JsonElement> tilemaps;
    private readonly Dictionary<string, JsonElement> tilesets;
    private sealed record PreparedLayer(string Name, LevelAtlas Atlas, Palette Palette);
    private sealed class PaletteSource(Color[] colors, int count, bool reused)
    {
        private bool bound = reused;

        internal void Bind(Palette palette)
        {
            if (bound)
                palette.RestoreLevelColors(colors, count);
            bound = true;
        }

        internal void WriteRows(Palette previous, Palette target, byte rows)
        {
            // The selected snapshot supplies the final value for each written row,
            // including the second write to row two in X2 stage $0B, group two.
            if (previous == target)
            {
                // One texture lock per contiguous span, including the seven-row
                // replacement at Hornet's first checkpoint. Avoid a GPU readback.
                for (int row = 0; row < 8;)
                {
                    int first = row++;
                    if ((rows & (1 << first)) == 0) continue;
                    while (row < 8 && (rows & (1 << row)) != 0) row++;
                    target.SetColors(16 * first, colors.AsSpan(16 * first, 16 * (row - first)));
                }
                return;
            }
            Span<Color> live = stackalloc Color[256];
            previous.CopyColors(live);
            for (int row = 0; row < 8; row++)
                if ((rows & (1 << row)) != 0)
                    colors.AsSpan(16 * row, 16).CopyTo(live[(16 * row)..]);
            target.SetColors(0, live);
        }
    }

    private readonly Dictionary<Palette, PaletteSource> paletteSources = [];
    private readonly Dictionary<LevelResourceState, PreparedLayer[]> graphics = [];
    private readonly Dictionary<PreparedLayer[], PreparedLayer[]> alternateGraphics = [];
    private readonly string paletteWeapon, alternateForeground, alternateBackground;
    private PreparedLayer[] activeGraphics;
    private readonly Dictionary<string, LevelAtlas> atlases = [];

    private readonly LevelPackage resourceRoot;

    internal JsonLevelLoader(LevelPackage package, LevelPackage resourceRoot = null)
    {
        this.resourceRoot = resourceRoot;
        this.package = package;
        var root = resourceRoot ?? package;
        NativeBackdrop = ReadNativeBackdrop(root);
        paletteWrites = StagePaletteWrites.Read(root.Entries["level.json"], root.Entries.ContainsKey("events/native.json"));
        if (package.Entries.TryGetValue("layouts/palette-variant.json", out var variant))
        {
            paletteWeapon = variant.GetProperty("weapon").GetString();
            alternateForeground = variant.GetProperty("foreground").GetString();
            alternateBackground = variant.GetProperty("background").GetString();
            if (string.IsNullOrWhiteSpace(paletteWeapon) || string.IsNullOrWhiteSpace(alternateForeground) ||
                string.IsNullOrWhiteSpace(alternateBackground))
                throw new System.IO.InvalidDataException("Invalid inventory palette binding.");
        }
        if (package.Entries["level.json"].TryGetProperty("music", out var musicValue))
        {
            music = LevelSoundDefinition.Read(musicValue);
            if (music.StopTime >= 0 || music.LoopTime >= 0 || musicValue.TryGetProperty("name", out _))
                customTimedTrack = music.NativeMusicCommand(Game);
            else
                nativeMusic = music.NativeMusicCommand(Game);
        }
        if (package.Entries.TryGetValue("checkpoints/checkpoints.json", out var definitions))
            foreach (var checkpoint in definitions.EnumerateArray())
            {
                ushort point = checkpoint.GetProperty("id").GetUInt16();
                if (point != checkpoints.Count)
                    throw new System.IO.InvalidDataException("Checkpoint IDs must be consecutive from zero.");
                var bounds = Bounds(checkpoint.GetProperty("boundingBox"));
                var spawn = Position(checkpoint.GetProperty("spawn"));
                var camera = Position(checkpoint.GetProperty("camera"));
                var background = checkpoint.TryGetProperty("background", out var value) ? Position(value) : Vector.NULL_VECTOR;
                var force = checkpoint.TryGetProperty("forceBackground", out value) ? Position(value) : Vector.NULL_VECTOR;
                uint scroll = checkpoint.TryGetProperty("scroll", out value) ? value.GetUInt32() : 0;
                byte delay = ReadTeleportCollisionDelay(Game, package.Entries["level.json"], checkpoint);
                bool facesLeft = ReadCheckpointFacesLeft(Game, package.Entries["level.json"], checkpoint);
                checkpoints.Add(engine => engine.AddCheckpoint(point, bounds, spawn, camera, background, force, scroll, delay, facesLeft));
                checkpointResources.Add(LevelResourceState.Read(checkpoint));
            }
        // Earlier X1 exports enumerated ordinary markers and missed the
        // controller-selected record. Keep explicit package points authoritative.
        if (checkpoints.Count == 2 && HasLegacyIntroCarrier(root))
        {
            // $86:A82C, identical on both USA revisions. The fourth record is
            // for a separate mode. See docs/parity/x1-intro/checkpoint-restart.md.
            checkpoints.Add(engine => engine.AddCheckpoint(2, new Box(0, 256, 7168, 224),
                (6767, 256), (6639, 256), (3319, 0), (0, -128), 0, 10));
            checkpointResources.Add(IntroCarrierResources);
        }
        else if (checkpoints.Count == 2 && HasLegacyAirportBoarding(root) &&
            root.AvailableResourceStates.Contains(AirportBoardingResources))
        {
            // At $87:C0E3 the boarding platform selects the physical record at $86:A9FC.
            checkpoints.Add(engine => engine.AddCheckpoint(2, new Box(6656, 0, 768, 271),
                (6800, 0), (6672, 0), (768, 0), (0, 0), 16, 18));
            checkpointResources.Add(AirportBoardingResources);
        }
        else if (checkpoints.Count == 1 && root.X2RematchRooms != null)
        {
            foreach (var room in root.X2RematchRooms)
            {
                checkpoints.Add(engine => room.Apply(engine));
                checkpointResources.Add(room.Resources);
            }
        }
        else if (checkpoints.Count == 3 && HasLegacyOstrichArena(root) &&
            root.AvailableResourceStates.Contains(OstrichArenaResources))
        {
            // $08:E74E..E77C selects $06:AA16 only after room admission.
            // The following record belongs to a separate bank $00 sequence.
            checkpoints.Add(engine => engine.AddCheckpoint(3, new Box(6056, 792, 1880, 224),
                (6120, 792), (6056, 792), (0, 256), (0, 0), 0x10, 8));
            checkpointResources.Add(OstrichArenaResources);
        }
        else if (checkpoints.Count == 3 && HasLegacyDopplerRooms(root) &&
            root.AvailableResourceStates.Contains(DopplerRematchResources) &&
            root.AvailableResourceStates.Contains(DopplerStoryResources))
            AddDopplerRooms();
        entities = LevelEntityLoader.Prepare(package);
        _ = Spawn;
        _ = Camera;
        tilemaps = package.Resources("tilemaps").ToDictionary(value => value.GetProperty("name").GetString());
        tilesets = package.Resources("tilesets").ToDictionary(value => value.GetProperty("name").GetString());
        // Keep native IDs as O(1) array lookups while walking the layout.
        var blocks = package.Entries["blocks/blocks.json"].EnumerateArray().ToArray();
        var scenes = package.Entries["scenes/scenes.json"].EnumerateArray().ToArray();
        foreach (var layout in package.Entries["layouts/layouts.json"].EnumerateArray())
        {
            var usedMaps = new HashSet<string>();
            foreach (var sceneId in LevelPackage.Matrix(layout.GetProperty("scenes"), layout.GetProperty("height").GetInt32(), layout.GetProperty("width").GetInt32()))
            {
                if (sceneId.GetInt32() < 0)
                    continue;
                foreach (var blockId in LevelPackage.Matrix(scenes[sceneId.GetInt32()].GetProperty("blocks"), SIDE_BLOCKS_PER_SCENE, SIDE_BLOCKS_PER_SCENE))
                    if (blockId.GetInt32() >= 0)
                        usedMaps.Add(blocks[blockId.GetInt32()].GetProperty("tilemap").GetString());
            }
            atlases.Add(layout.GetProperty("name").GetString(), new LevelAtlas(package, usedMaps.OrderBy(name => name, StringComparer.Ordinal)));
        }
        // These are display and controller permissions, independent of the
        // live collision material a custom level uses for player interaction.
        if (package.NativeControllersEnabled && package.Entries.TryGetValue("events/native.json", out var nativeEvents))
        {
            foreach (var record in nativeEvents.EnumerateArray())
            {
                if (!record.TryGetProperty("type", out var family) || !record.TryGetProperty("id", out var id)) continue;
                switch (Game, Stage, family.GetInt32(), id.GetInt32())
                {
                    case (Content.OriginalGame.X1, 1, 1, 0x19):
                        HasWaterDisplay = true;
                        break;
                    case (Content.OriginalGame.X2, 3 or 10 or 12, 1, 0x20):
                        X2WaterMarkers.Add(new(0, record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32()));
                        HasWaterDisplay = true;
                        break;
                    case (Content.OriginalGame.X3, 4 or 11, 2, 8) when
                        record.TryGetProperty("subtype", out var parameter) && parameter.GetInt32() is >= 0 and <= 2:
                        X3WaterMarkers.Add(new(parameter.GetInt32(), record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32()));
                        HasWaterDisplay = true;
                        break;
                    case (Content.OriginalGame.X1, 1 or 2, 1, 0x18):
                        HasWaterFollower = true;
                        break;
                    case (Content.OriginalGame.X2, 3, 0, 0x10):
                        HasWaterDescent = true;
                        break;
                }
            }
        }
        if (package.Entries.TryGetValue("layouts/variants.json", out var variants))
            ReadForegroundVariants(variants);
    }

    private readonly List<(string Weapon, string Condition, string Tilemap, ForegroundVariant Source)> foregroundVariants = [];

    private void ReadForegroundVariants(JsonElement variants)
    {
        var layout = package.Entries["layouts/layouts.json"].EnumerateArray()
            .Single(item => item.GetProperty("name").GetString() == "ForegroundLayout");
        int columns = layout.GetProperty("width").GetInt32() * (SCENE_SIZE / MAP_SIZE);
        int rows = layout.GetProperty("height").GetInt32() * (SCENE_SIZE / MAP_SIZE);
        foreach (var variant in variants.EnumerateArray())
        {
            string condition = variant.TryGetProperty("condition", out var gate) ? gate.GetString() : null;
            string weapon = variant.TryGetProperty("weapon", out var key) ? key.GetString() : null;
            string tilemap = variant.GetProperty("tilemap").GetString();
            if ((condition == null ? string.IsNullOrWhiteSpace(weapon) :
                weapon != null || condition is not ("VileUnavailable" or "BitAndByteDestroyed" or "VileAlive")) ||
                string.IsNullOrWhiteSpace(tilemap) ||
                !atlases["ForegroundLayout"].MapOffsets.ContainsKey(tilemap))
                throw new System.IO.InvalidDataException("Invalid foreground variant weapon or tilemap.");
            int count = tilemaps[tilemap].GetProperty("maps").GetArrayLength();
            foregroundVariants.Add((weapon, condition, tilemap, new ForegroundVariant(variant, columns, rows, count)));
        }
    }

    internal void ApplyForegroundVariants(BaseEngine engine, bool importedX3Weapons = false)
    {
        foreach (var variant in foregroundVariants)
        {
            bool reversible = Game == Content.OriginalGame.X3 && (Stage, variant.Weapon) is
                (2, BaseEngine.TriadThunderWeaponId) or (3, BaseEngine.ParasiticBombWeaponId);
            if (importedX3Weapons && !reversible) continue;
            bool active = variant.Condition switch
            {
                "VileAlive" => Game == Content.OriginalGame.X3 && Stage == 14,
                "VileUnavailable" => !engine.VileStageAccessible(),
                "BitAndByteDestroyed" => engine.BitAndByteDestroyed,
                _ => engine.HasStageWeapon(variant.Weapon)
            };
            if (!active && !importedX3Weapons)
                continue;
            var layout = engine.World.ForegroundLayout;
            foreach (var change in variant.Source.Changes())
            {
                Vector position = new(change.Col * MAP_SIZE, change.Row * MAP_SIZE);
                var original = ResolveMap(engine, variant.Tilemap, change.From, false);
                if (reversible)
                    layout.SelectWeaponVariant(position, original, ResolveMap(engine, variant.Tilemap, change.To, false), active);
                else if (ReferenceEquals(layout.GetUnderlyingMap(position), original))
                    layout.SetMapLocal(position, ResolveMap(engine, variant.Tilemap, change.To, false));
            }
        }
    }

    internal Vector Spawn => ReadPosition("spawn", new Vector(SCREEN_WIDTH / 2, 0));

    // $00:E66B (X2) and $00:E5DC (X3) load player +$69 from the
    // checkpoint. The following X3 byte is a separate selector.
    internal static bool ReadCheckpointFacesLeft(Content.OriginalGame game, JsonElement level, JsonElement checkpoint)
    {
        if (game is not (Content.OriginalGame.X2 or Content.OriginalGame.X3) ||
            !level.TryGetProperty("sourceSha1", out var source) || source.ValueKind != JsonValueKind.String ||
            !StagePaletteWriteMasks.IsSupported(game, source.GetString()) ||
            !checkpoint.TryGetProperty("nativeRecord", out var value) || value.ValueKind != JsonValueKind.String)
            return false;

        string record = value.GetString();
        int bytes = game == Content.OriginalGame.X2 ? 31 : 32;
        return record?.Length == bytes * 2 && record.All(Uri.IsHexDigit) &&
            (Convert.FromHexString(record)[0x1E] & 0x40) == 0;
    }

    /// <summary>Older pinned X3 imports retained the complete native record but
    /// wrote zero for the reviewed +64 timer. Read it without requiring a ROM or
    /// reimporting graphics. New imports mark authored timer fields authoritative.</summary>
    internal static byte ReadTeleportCollisionDelay(Content.OriginalGame game, JsonElement level, JsonElement checkpoint)
    {
        byte delay = checkpoint.TryGetProperty("teleportCollisionDelay", out var value) ? value.GetByte() : (byte) 0;
        if (delay != 0 || game != Content.OriginalGame.X3 ||
            level.TryGetProperty("checkpointTeleportTimers", out value) && value.GetBoolean() ||
            !level.TryGetProperty("sourceSha1", out value) || value.GetString() != "B226F7EC59283B05C1E276E2F433893F45027CAC" ||
            !checkpoint.TryGetProperty("nativeRecord", out value))
            return delay;
        string record = value.GetString();
        if (record?.Length != 64 || record.Any(c => !Uri.IsHexDigit(c)))
            return delay;
        return Convert.FromHexString(record)[29];
    }

    internal static int? ReadBrokenMapID(Content.OriginalGame game, JsonElement level, JsonElement map, int count)
    {
        if (map.TryGetProperty("breaksTo", out var value))
            return value.GetInt32();
        // Migration for older imported packages only. Authored/custom maps keep
        // their explicit semantics and are never guessed from a neighboring ID.
        int id = map.GetProperty("id").GetInt32();
        return game == Content.OriginalGame.X1 && map.GetProperty("collision").GetByte() == 0x3C && id + 1 < count &&
            level.TryGetProperty("sourceSha1", out value) && value.GetString() == "449A00631208FBCC8D58209E66D0D488674B7FB1"
                ? id + 1 : null;
    }
    internal Vector Camera => ReadPosition("camera", Vector.NULL_VECTOR);

    private Vector ReadPosition(string name, Vector fallback)
    {
        return package.Entries.TryGetValue("level.json", out var level) && level.TryGetProperty(name, out var value)
            ? Position(value) : fallback;
    }

    internal static Box Bounds(JsonElement value)
    {
        var origin = Position(value.GetProperty("origin"));
        var mins = Position(value.GetProperty("mins"));
        var maxs = Position(value.GetProperty("maxs"));
        if (maxs.X <= mins.X || maxs.Y <= mins.Y)
            throw new System.IO.InvalidDataException("Level bounds must have positive dimensions.");
        return new Box(origin, mins, maxs);
    }

    internal static Vector Position(JsonElement value)
    {
        return new(Number(value.GetProperty("x")), Number(value.GetProperty("y")));
    }

    private static double Number(JsonElement value)
    {
        double number = value.ValueKind == JsonValueKind.String
            ? double.Parse(value.GetString(), CultureInfo.InvariantCulture) : value.GetDouble();
        if (!double.IsFinite(number) || System.Math.Abs(number) > 65536)
            throw new System.IO.InvalidDataException("Invalid level position.");
        return number;
    }

    private static readonly LevelResourceState OstrichArenaResources = new(0, 0, 2);

    internal static bool HasLegacyOstrichArena(LevelPackage root) =>
        root.Game == Content.OriginalGame.X2 && root.Stage == 7 && root.NativeControllersEnabled &&
        root.Entries.TryGetValue("level.json", out var level) &&
        level.TryGetProperty("id", out var id) && id.ValueKind == JsonValueKind.String && id.GetString() == "X2/07" &&
        level.TryGetProperty("sourceSha1", out var sha) && sha.ValueKind == JsonValueKind.String &&
        StagePaletteWriteMasks.IsSupported(root.Game, sha.GetString()) &&
        root.Entries.TryGetValue("checkpoints/checkpoints.json", out var points) && points.GetArrayLength() == 3 &&
        root.Entries.TryGetValue("resources/index.json", out var states) &&
        !states.EnumerateArray().Any(state => NumberIs(state, "objectTile", 0)) &&
        HasPlacedBody(root, 0x35);

    private static readonly LevelResourceState AirportBoardingResources = new(7, 0, 1);

    internal static bool HasLegacyAirportBoarding(LevelPackage root)
    {
        if (root.Game != Content.OriginalGame.X1 || root.Stage != 5 || !root.NativeControllersEnabled ||
            !root.Entries.TryGetValue("level.json", out var level) ||
            !level.TryGetProperty("id", out var id) || id.ValueKind != JsonValueKind.String || id.GetString() != "X1/05" ||
            !level.TryGetProperty("sourceSha1", out var sha) || sha.ValueKind != JsonValueKind.String ||
            sha.GetString() != X1StageBackdropData.SourceSha1 ||
            !root.Entries.TryGetValue("checkpoints/checkpoints.json", out var points) || points.GetArrayLength() != 2 ||
            !root.Entries.TryGetValue("resources/index.json", out var states) ||
            states.EnumerateArray().Any(state => NumberIs(state, "objectTile", 7)))
            return false;

        return HasPlacedBody(root, 0x48);
    }

    private static bool NumberIs(JsonElement item, string name, int value) =>
        item.TryGetProperty(name, out var field) && field.ValueKind == JsonValueKind.Number &&
        field.TryGetInt32(out var actual) && actual == value;

    private static bool HasPlacedBody(LevelPackage root, int id)
    {
        if (!root.Entries.TryGetValue("events/native.json", out var events) ||
            !root.Entries.TryGetValue("entities/entities.json", out var entities))
            return false;

        return entities.EnumerateArray().Any(e => e.GetProperty("ClassName").GetString() == "original_object" &&
            e.TryGetProperty("Properties", out var props) && NumberIs(props, "id", id) && NumberIs(props, "subid", 0) &&
            props.TryGetProperty("origin", out var origin) &&
            events.EnumerateArray().Any(m => NumberIs(m, "type", 3) && NumberIs(m, "id", id) && NumberIs(m, "subtype", 0) &&
                m.TryGetProperty("x", out var x) && x.ValueKind == JsonValueKind.Number && x.TryGetInt32(out int left) &&
                m.TryGetProperty("y", out var y) && y.ValueKind == JsonValueKind.Number && y.TryGetInt32(out int top) &&
                Position(origin) == new Vector(left, top)));
    }

    private static readonly LevelResourceState IntroCarrierResources = new(7, 1, 3);

    internal static bool HasLegacyIntroCarrier(LevelPackage root)
    {
        if (!root.Entries.TryGetValue("level.json", out var level) ||
            root.Game != Content.OriginalGame.X1 || root.Stage != 0 || !root.NativeControllersEnabled ||
            !level.TryGetProperty("id", out var id) || id.ValueKind != JsonValueKind.String || id.GetString() != "X1/00" ||
            !level.TryGetProperty("sourceSha1", out var sha) || sha.ValueKind != JsonValueKind.String ||
            sha.GetString() is not (X1StageBackdropData.SourceSha1 or "C65216760BA99178100A10D98457CF11496C2097") ||
            !root.AvailableResourceStates.Contains(IntroCarrierResources) ||
            !root.Entries.TryGetValue("events/native.json", out var events) ||
            !root.Entries.TryGetValue("entities/entities.json", out var entities))
            return false;

        static bool NumberIs(JsonElement item, string name, int expected) =>
            item.TryGetProperty(name, out var field) && field.ValueKind == JsonValueKind.Number &&
            field.TryGetInt32(out int actual) && actual == expected;

        return events.EnumerateArray().Any(e => NumberIs(e, "type", 2) && NumberIs(e, "id", 0x0E) &&
            NumberIs(e, "x", 6848) && NumberIs(e, "y", 384)) &&
            entities.EnumerateArray().Any(e => e.GetProperty("ClassName").GetString() == "logic_road_attacker_carrier" &&
                e.GetProperty("Properties").TryGetProperty("origin", out var origin) &&
                Position(origin) == new Vector(6848, 384));
    }

    internal void ApplyCheckpoints(BaseEngine engine)
    {
        foreach (var create in checkpoints)
            create(engine);
    }

    internal void ApplyEntities(BaseEngine engine)
    {
        if (nativeMusic is byte command)
        {
            if (HasFinalRouteMusic)
                engine.PrecacheNativeMusic(Game, command, 0x2B);
            else engine.PrecacheNativeMusic(Game, command);
        }
        else if (customTimedTrack is byte track)
            engine.PrecacheSoundFromManifest(music.Name, $"Native/{Game}/Music/manifest.json", track);
        else music?.Precache(engine);
        ApplyCheckpoints(engine);
        foreach (var create in entities)
            create(engine);
        X1StageSlotMarker.PlaceNative(engine, package);
        if (HasStagScenery) X2Bg3ScrollSlot.PlaceNative(engine, package);
        if (Game == Content.OriginalGame.X2 && Stage == 7 && NativeBackdrop.HasValue)
            X2OstrichBands.PlaceNative(engine, package);
    }

    internal void Apply(BaseEngine engine)
    {
        ApplyGeometry(engine);
        ApplyGraphics(engine);
    }

    private Dictionary<LevelPackage, Dictionary<string, LevelAtlas>> snapshotAtlases;

    internal void ValidateForRuntime(LevelPackage checkpointSource)
    {
        // A graphics snapshot can inherit checkpoints that select a sibling.
        foreach (var state in checkpointResources)
            _ = checkpointSource.ForResources(state);

        PrepareSnapshotAtlases();
    }

    // Scene geometry is built once. The visible state of map zero can change
    // with a palette or tile replacement, but its geometry ID must never move.
    internal void PrepareSnapshotAtlases()
    {
        if (snapshotAtlases != null)
            return;

        var root = resourceRoot ?? package;
        var sets = new Dictionary<LevelPackage, Dictionary<string, LevelAtlas>> { [package] = atlases };
        foreach (var snapshot in root.AvailableResourceStates.Select(root.ForResources).Distinct())
            if (snapshot != package)
            {
                bool sameTiles = snapshot.SharesTileData(package);
                sets.Add(snapshot, atlases.ToDictionary(pair => pair.Key,
                    pair => pair.Value.ForSnapshot(snapshot, sameTiles)));
            }

        foreach (var name in atlases.Keys.ToArray())
        {
            if (sets.Values.Any(set => set[name].ReservesEmptyMap))
                foreach (var (snapshot, set) in sets)
                    if (!set[name].ReservesEmptyMap)
                        set[name] = new LevelAtlas(snapshot, set[name].MapOffsets.Keys, true);

            var geometry = atlases[name];
            foreach (var set in sets.Values)
                if (set[name].MapCount != geometry.MapCount || !set[name].MapOffsets.SequenceEqual(geometry.MapOffsets))
                    throw new System.IO.InvalidDataException($"Resource snapshot changes tilemap ranges in {name}.");
        }
        if (paletteWeapon != null)
            foreach (var (snapshot, layers) in sets)
            {
                var sizes = snapshot.Resources("palettes").ToDictionary(p => p.GetProperty("name").GetString(),
                    p => p.GetProperty("colors").GetArrayLength(), StringComparer.Ordinal);
                ValidateInventoryPalette(layers, "ForegroundLayout", alternateForeground, sizes);
                ValidateInventoryPalette(layers, "BackgroundLayout", alternateBackground, sizes);
            }
        snapshotAtlases = sets;
    }

    private static void ValidateInventoryPalette(Dictionary<string, LevelAtlas> layers, string layout, string palette,
        Dictionary<string, int> sizes)
    {
        if (!sizes.TryGetValue(palette, out int count))
            throw new System.IO.InvalidDataException("Missing inventory palette in resource snapshot.");
        // Switching palettes preserves the indices already baked into this layer.
        if (count < 256 && layers.TryGetValue(layout, out var atlas) &&
            atlas.Pixels.AsSpan().ContainsAnyInRange((byte) count, byte.MaxValue))
            throw new System.IO.InvalidDataException($"Inventory palette '{palette}' lacks colors required by {layout}.");
    }

    // Level selection can change while the current terrain is still live.
    // Keep only references to the affected foreground maps. Both variants
    // use the same IDs, so restoring placed cells cannot recover collision.
    internal const string TerrainVariantExtension = "xsharp-terrain-variant:v1";
    private readonly List<Map> lavaMaps = [];

    internal string TerrainVariant => lavaMaps.Count == 0 ? null :
        lavaMaps[0].CollisionData == CollisionData.SOLID ? "frozen-lava" : "lava";

    internal void RestoreTerrainVariant(BaseEngine engine, string variant)
    {
        if (lavaMaps.Count == 0 && variant == null)
            return;
        var collision = variant switch
        {
            // Older saves have only the restored session inventory.
            null => engine.HasStageWeapon(BaseEngine.ShotgunIceWeaponId) ? CollisionData.SOLID : CollisionData.LAVA,
            "frozen-lava" when lavaMaps.Count != 0 => CollisionData.SOLID,
            "lava" when lavaMaps.Count != 0 => CollisionData.LAVA,
            _ => throw new System.IO.InvalidDataException("Invalid terrain variant for the loaded level.")
        };
        foreach (var map in lavaMaps)
            map.CollisionData = collision;
    }

    internal void ApplyGeometry(BaseEngine engine)
    {
        PrepareSnapshotAtlases();
        lavaMaps.Clear();
        engine.World.ClearDecorativeLayers();
        foreach (var definition in package.Entries["layouts/layouts.json"].EnumerateArray())
        {
            string name = definition.GetProperty("name").GetString();
            bool background = name == "BackgroundLayout";
            // X1 $84:9430, $84:9581 and $84:98A1 route frozen lava to the solid handlers.
            bool hasLavaVariant = name == "ForegroundLayout" && Game == Content.OriginalGame.X1 && Stage == 4;
            Layout layout;
            if (name == "ForegroundLayout") layout = engine.World.ForegroundLayout;
            else if (background) layout = engine.World.BackgroundLayout;
            else
            {
                var extra = new DecorativeLayout(name, definition.GetProperty("parentLayout").GetString() == "BackgroundLayout", definition.TryGetProperty("aboveActors", out var above) && above.GetBoolean());
                engine.World.DecorativeLayers.Add(extra); layout = extra;
            }
            layout.Visible = !definition.TryGetProperty("visible", out var visible) || visible.GetBoolean();
            layout.DownLayerVisible = !definition.TryGetProperty("downLayerVisible", out var down) || down.GetBoolean();
            layout.UpLayerVisible = !definition.TryGetProperty("upLayerVisible", out var up) || up.GetBoolean();
            float opacity = definition.TryGetProperty("opacity", out var alpha) ? alpha.GetSingle() : 1;
            layout.FadingControl.Flags = FadingFlags.ALPHA;
            layout.FadingControl.FadingColor = Color.Transparent;
            layout.FadingControl.FadingLevel = new XSharp.Math.Geometry.Vector4(0, 0, 0, 1 - opacity);
            var atlas = atlases[name];
            layout.Clear();
            layout.Resize(definition.GetProperty("height").GetInt32(), definition.GetProperty("width").GetInt32());
            var maps = new Dictionary<(string, int), Map>();
            if (atlas.ReservesEmptyMap)
                layout.AddMap(); // Reserve transparent geometry when the package's first map is visible.
            foreach (var offset in atlas.MapOffsets)
            {
                var tilemap = tilemaps[offset.Key];
                var tiles = tilesets[tilemap.GetProperty("tileset").GetString()].GetProperty("tiles");
                var tileDefinitions = new Tile[tiles.GetArrayLength()];
                foreach (var tile in tiles.EnumerateArray())
                    tileDefinitions[tile.GetProperty("id").GetInt32()] = layout.AddTile(LevelPackage.Matrix(tile.GetProperty("data"), TILE_SIZE, TILE_SIZE).Select(pixel => pixel.GetByte()).ToArray());

                foreach (var source in tilemap.GetProperty("maps").EnumerateArray())
                {
                    var collision = (CollisionData) source.GetProperty("collision").GetByte();
                    var map = layout.AddMap(collision);
                    if (hasLavaVariant && collision == CollisionData.LAVA)
                        lavaMaps.Add(map);
                    var cells = source.GetProperty("cells");
                    for (int row = 0; row < SIDE_TILES_PER_MAP; row++)
                        for (int col = 0; col < SIDE_TILES_PER_MAP; col++)
                        {
                            var cell = cells[row][col];
                            int tile = cell.GetProperty("tile").GetInt32();
                            if (tile >= 0)
                                map.SetTile(new Vector(col * TILE_SIZE, row * TILE_SIZE), tileDefinitions[tile], cell.GetProperty("palette").GetInt32(), cell.GetProperty("flipped").GetBoolean(), cell.GetProperty("mirrored").GetBoolean(), cell.GetProperty("upLayer").GetBoolean());
                        }
                    maps.Add((offset.Key, source.GetProperty("id").GetInt32()), map);
                }
                var definitions = tilemap.GetProperty("maps");
                foreach (var source in definitions.EnumerateArray())
                    if (ReadBrokenMapID(Game, package.Entries["level.json"], source, definitions.GetArrayLength()) is { } replacement)
                        maps[(offset.Key, source.GetProperty("id").GetInt32())].BrokenReplacement = replacement < 0 ? null : maps[(offset.Key, replacement)];
            }

            var blockSources = package.Entries["blocks/blocks.json"].EnumerateArray().ToArray();
            var sceneSources = package.Entries["scenes/scenes.json"].EnumerateArray().ToArray();
            var blockCache = new Dictionary<int, Block>();
            var sceneCache = new Dictionary<int, Scene>();
            var sceneGrid = definition.GetProperty("scenes");
            for (int row = 0; row < layout.SceneRowCount; row++)
                for (int col = 0; col < layout.SceneColCount; col++)
                {
                    int sceneId = sceneGrid[row][col].GetInt32();
                    if (sceneId < 0)
                        continue;
                    if (!sceneCache.TryGetValue(sceneId, out var scene))
                    {
                        scene = layout.AddScene();
                        sceneCache.Add(sceneId, scene);
                        var grid = sceneSources[sceneId].GetProperty("blocks");
                        for (int blockRow = 0; blockRow < SIDE_BLOCKS_PER_SCENE; blockRow++)
                            for (int blockCol = 0; blockCol < SIDE_BLOCKS_PER_SCENE; blockCol++)
                            {
                                int blockId = grid[blockRow][blockCol].GetInt32();
                                if (blockId < 0)
                                    continue;
                                if (!blockCache.TryGetValue(blockId, out var block))
                                {
                                    block = layout.AddBlock();
                                    blockCache.Add(blockId, block);
                                    var source = blockSources[blockId];
                                    var mapGrid = source.GetProperty("maps");
                                    for (int mapRow = 0; mapRow < SIDE_MAPS_PER_BLOCK; mapRow++)
                                        for (int mapCol = 0; mapCol < SIDE_MAPS_PER_BLOCK; mapCol++)
                                        {
                                            int mapId = mapGrid[mapRow][mapCol].GetInt32();
                                            if (mapId >= 0)
                                                block.SetMap(new Vector(mapCol * MAP_SIZE, mapRow * MAP_SIZE), maps[(source.GetProperty("tilemap").GetString(), mapId)]);
                                        }
                                }
                                scene.SetBlock(new Vector(blockCol * BLOCK_SIZE, blockRow * BLOCK_SIZE), block);
                            }
                    }
                    layout.SetScene(new Vector(col * SCENE_SIZE, row * SCENE_SIZE), scene);
                }
        }
        RestoreTerrainVariant(engine, null);
    }

    // Prepare once per distinct snapshot, even when dozens of selector triples alias it.
    // Device resets rebuild the palette bindings and upload the currently selected state.
    internal void ApplyGraphics(BaseEngine engine)
    {
        PrepareSnapshotAtlases();
        graphics.Clear();
        alternateGraphics.Clear();
        paletteSources.Clear();
        activeGraphics = null;
        var root = resourceRoot ?? package;
        var prepared = new Dictionary<LevelPackage, PreparedLayer[]>();
        foreach (var state in root.AvailableResourceStates)
        {
            var snapshot = root.ForResources(state);
            if (!prepared.TryGetValue(snapshot, out var layers))
            {
                var colors = snapshot.Resources("palettes").ToDictionary(value => value.GetProperty("name").GetString());
                layers = snapshotAtlases[snapshot].Select(item =>
                {
                    var atlas = item.Value;
                    var palette = atlas.PaletteName == null ? null : PreparePalette(engine, colors[atlas.PaletteName]);
                    return new PreparedLayer(item.Key, atlas, palette);
                }).ToArray();
                if (paletteWeapon != null)
                {
                    var front = colors[alternateForeground];
                    var back = colors[alternateBackground];
                    alternateGraphics.Add(layers, layers.Select(layer => layer.Name switch
                    {
                        "ForegroundLayout" => layer with { Palette = PreparePalette(engine, front) },
                        "BackgroundLayout" => layer with { Palette = PreparePalette(engine, back) },
                        _ => layer
                    }).ToArray());
                }
                prepared.Add(snapshot, layers);
            }
            graphics.Add(state, layers);
        }
        PrepareMacCharacters(engine);
        SelectGraphics(engine, resourceRoot == null ? package.DefaultResources : engine.CurrentResourceState);
        if (HasStagScenery)
        {
            engine.PrepareStagScenery();
            PrepareVolcanoTransfers(engine);
        }
        PreparePropellerTransfers(engine);
        if (Game == Content.OriginalGame.X2 && Stage == 2 && NativeBackdrop.HasValue && package.NativeControllersEnabled)
            engine.PrepareStormRain();
        if (Game == Content.OriginalGame.X2 && Stage == 7 && NativeBackdrop.HasValue)
        {
            if (graphics.Keys.Any(state => state.ObjectTile == 11))
                engine.PrepareOstrichSky();
            PrepareWindTransfer(engine);
            engine.PrepareOstrichSand();
            engine.PrepareOstrichBands();
        }
        if (Game == Content.OriginalGame.X2 && Stage is 8 or 12 && NativeBackdrop.HasValue)
            engine.PrepareGatorOil();
    }

    private Palette PreparePalette(BaseEngine engine, JsonElement source)
    {
        var colors = source.GetProperty("colors").EnumerateArray().Select(value =>
            Color.FromRgba(uint.Parse(value.GetString().AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture))).ToArray();
        string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(source.GetRawText())));
        string name = "$level." + hash;
        var cached = engine.GetPaletteByName(name);
        var palette = cached ?? engine.PrecachePalette(name, colors);
        if (!paletteSources.ContainsKey(palette))
        {
            // Animations can write into any of the 256 slots, including unused banks.
            int count = colors.Length;
            Array.Resize(ref colors, palette.Capacity);
            paletteSources.Add(palette, new PaletteSource(colors, count, cached != null));
        }
        return palette;
    }

    internal void RefreshInventoryPalette(BaseEngine engine)
    {
        if (paletteWeapon != null && activeGraphics != null)
            SelectGraphics(engine, engine.CurrentResourceState);
    }

    internal void SelectGraphics(BaseEngine engine, LevelResourceState state, DynamicProperty? request = null,
        bool reloadMapPalette = false)
    {
        if (!graphics.TryGetValue(state, out var layers))
            throw new System.IO.InvalidDataException($"Unknown level resource state {state.Key}.");
        if (Game == Content.OriginalGame.X2 && Stage == 7 && NativeBackdrop.HasValue)
            engine.SelectOstrichSky(state.ObjectTile);
        bool alternate = paletteWeapon != null && engine.HasStageWeapon(paletteWeapon);
        if (alternate)
            layers = alternateGraphics[layers];

        // A direct load, retry or restore binds the prepared snapshot. Only a running
        // stage carries its map colors through dynamic graphics changes.
        var front = engine.ForegroundPalette;
        var back = engine.BackgroundPalette;
        if (request == null || !NativePaletteWrites || activeGraphics == null ||
            front?.Capacity != 256 || back?.Capacity != 256 ||
            !paletteWrites.TryGetRows(state.Palette, alternate, out byte rows))
        {
            BindGraphics(engine, layers);
            if (request == null) RestoreCrabMapRows(engine, state);
            if (request == null || request == DynamicProperty.PALETTE) SelectBackdrop(state.Palette);
            return;
        }

        // X1 $80:B4F3, X2 $00:B1A8 and X3 $00:B67A copy 16 words per list entry.
        // Tile changes do not call the palette service. Its input is live WRAM,
        // including colors left by earlier animations and opposite-side crossings.
        if (request != DynamicProperty.PALETTE) rows = 0;
        // Some room transitions first restore the eight map rows and
        // then issue the ordinary selector. The prepared snapshot already
        // contains the result of those writes, excluding live OBJ colors.
        else if (reloadMapPalette) rows = byte.MaxValue;
        if (rows != 0) engine.PreserveDisplayedMapColors(front, back);
        BindGraphics(engine, layers);
        var nextFront = engine.ForegroundPalette;
        var nextBack = engine.BackgroundPalette;
        paletteSources[nextFront].WriteRows(front, nextFront, rows);
        if (nextBack != nextFront)
            paletteSources[nextBack].WriteRows(back, nextBack, rows);
        if (reloadMapPalette && request == DynamicProperty.PALETTE) RestoreCrabMapRows(engine, state);
        if ((rows & 1) != 0) SelectBackdrop(state.Palette);

        // A new cached bank represents the same live buffer. A held animation must
        // wait for its next actual frame before it can overwrite a later writer.
        if (engine.Entities == null || front == nextFront && back == nextBack) return;
        foreach (var animation in engine.Entities.OfType<PaletteAnimation>())
        {
            if (animation.IsPaletteCurrent(front, false))
                animation.BindRestoredPalette(nextFront, false);
            if (animation.IsPaletteCurrent(back, true))
                animation.BindRestoredPalette(nextBack, true);
        }
    }

    internal void RestoreInventoryPalette(BaseEngine engine, LevelPaletteSnapshot snapshot)
    {
        // A grant or removal can precede the next graphics selection. Rebind
        // only a complete pair belonging to this same resource state.
        if (paletteWeapon == null || !graphics.TryGetValue(engine.CurrentResourceState, out var primary))
            return;
        foreach (var layers in new[] { primary, alternateGraphics[primary] })
        {
            var foreground = layers.FirstOrDefault(layer => layer.Name == "ForegroundLayout")?.Palette;
            var background = layers.FirstOrDefault(layer => layer.Name == "BackgroundLayout")?.Palette;
            if (!snapshot.Matches(foreground, background)) continue;

            snapshot.Check(engine, foreground, background);
            BindGraphics(engine, layers);
            return;
        }
    }

    private static bool UsesPalette(ReadOnlySpan<PreparedLayer> layers, Palette palette)
    {
        foreach (var layer in layers)
            if (layer.Palette == palette)
                return true;
        return false;
    }

    // The old Crab export walked groups 0..9 cumulatively. Group 6
    // belongs to the dry room and erased water colors that $00:9F2A
    // never writes on a group-9 restart. Groups 0 and 9 replace the
    // same four rows, so the other rows in the root are the map's own.
    private void RestoreCrabMapRows(BaseEngine engine, LevelResourceState state)
    {
        if (Game != Content.OriginalGame.X2 || Stage != 3 || state.Palette != 9 ||
            !paletteWrites.TryGetRows(state.Palette, false, out byte written) ||
            !paletteWrites.TryGetRows(0, false, out byte initial) || initial != written ||
            (resourceRoot ?? package).DefaultResources is not { Palette: 0 } map)
            return;

        foreach (var layer in graphics[map])
        {
            var target = layer.Name switch
            {
                "ForegroundLayout" => engine.ForegroundPalette,
                "BackgroundLayout" when engine.BackgroundPalette != engine.ForegroundPalette => engine.BackgroundPalette,
                _ => null
            };
            if (target?.Capacity == 256 && layer.Palette?.Capacity == 256)
                paletteSources[layer.Palette].WriteRows(target, target, (byte)~written);
        }
    }

    private void BindGraphics(BaseEngine engine, PreparedLayer[] layers)
    {
        if (layers == activeGraphics)
            return;

        for (int i = 0; i < layers.Length; i++)
        {
            var (name, atlas, palette) = layers[i];
            // A layer can switch to a bank another layer is still animating.
            // Restore source colors only once per bank that actually re-enters use.
            if (palette != null && !UsesPalette(activeGraphics, palette) && !UsesPalette(layers.AsSpan(0, i), palette))
                paletteSources[palette].Bind(palette);
            var extra = name is "ForegroundLayout" or "BackgroundLayout" ? null
                : engine.World.DecorativeLayers.Single(l => l.Name == name);
            var texture = activeGraphics == null ? null : name switch
            {
                "ForegroundLayout" => engine.ForegroundTilemap,
                "BackgroundLayout" => engine.BackgroundTilemap,
                _ => extra.PreparedTexture
            };
            bool allocate = texture == null;
            if (allocate)
                texture = engine.CreateEmptyTexture(LevelAtlas.Width, LevelAtlas.Height);
            try
            {
                if (allocate || !atlas.Pixels.AsSpan().SequenceEqual(activeGraphics[i].Atlas.Pixels))
                    Upload(texture, atlas.Pixels);
            }
            catch
            {
                if (allocate)
                    texture.Dispose();
                throw;
            }

            if (extra != null)
            {
                if (allocate)
                    extra.ReleaseGraphics();
                extra.PreparedTexture = texture;
                extra.PreparedPalette = palette;
            }
            else if (name == "BackgroundLayout")
            {
                engine.BackgroundTilemap = texture;
                engine.BackgroundPalette = palette;
            }
            else
            {
                engine.ForegroundTilemap = texture;
                engine.ForegroundPalette = palette;
            }
        }
        // A foreground-only level must not retain the previous level's
        // background in a device-reset snapshot. Only the texture is owned
        // by this binding. The foreground may share the cached palette.
        if (activeGraphics == null && !Array.Exists(layers, layer => layer.Name == "BackgroundLayout"))
        {
            engine.BackgroundTilemap = null;
            engine.BackgroundPalette = null;
        }
        activeGraphics = layers;
        // A resource selection can replace an atlas while a timed page
        // is live. Reapply just the two independent character ranges.
        UploadTransfer(engine, windTiles);
        UploadTransfer(engine, surfaceTiles);
        UploadTransfer(engine, magneticTiles);
        UploadTransfer(engine, risingTiles);
        UploadTransfer(engine, propellerTiles);
        UploadTransfer(engine, dopplerFloorTiles);
        UploadTransfer(engine, dopplerBackgroundTiles);
    }

    private static void Upload(ITexture texture, byte[] pixels)
    {
        var rectangle = texture.LockRectangle();
        try
        {
            for (int row = 0; row < LevelAtlas.Height; row++)
                Marshal.Copy(pixels, row * LevelAtlas.Width, rectangle.DataPointer + row * rectangle.Pitch, LevelAtlas.Width);
        }
        finally
        {
            texture.UnlockRectangle();
        }
    }
}
