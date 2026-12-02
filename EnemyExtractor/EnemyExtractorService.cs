using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace XSharp.Tools.Enemies;

public sealed record ExtractionOptions(IReadOnlyList<string> RomPaths, string OutputDirectory,
    IReadOnlyList<int>? EventIds = null, int InstructionLimit = 2048, int CallDepth = 1,
    bool AllPalettes = false, string? SourceDirectory = null);
public sealed record GameExtractionSummary(string Game, string RomSha1, int Objects, int WithTiles, int WithSpriteFrames, int WithCode);
public sealed record ExtractionResult(string OutputDirectory, IReadOnlyList<GameExtractionSummary> Games);

/// <summary>Reusable extraction API. The console host is only an argument/progress adapter.</summary>
public sealed class EnemyExtractorService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
    private static void Json(string path, object value)
    {
        File.WriteAllText(path, JsonSerializer.Serialize(value, JsonOptions) + "\n");
    }

    private static string Hash(string path)
    {
        return Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
    }

    public ExtractionResult Extract(ExtractionOptions options, Action<string>? progress = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(options.RomPaths);
        ArgumentException.ThrowIfNullOrWhiteSpace(options.OutputDirectory);
        if (options.RomPaths.Count == 0)
            throw new ArgumentException("Select at least one ROM.");
        if (options.InstructionLimit is < 16 or > 100000 || options.CallDepth is < 0 or > 4)
            throw new ArgumentException("Use instruction limit 16..100000 and call depth 0..4.");
        int[] ids = (options.EventIds ?? Enumerable.Range(1, 106).ToArray()).Distinct().Order().ToArray();
        if (ids.Length == 0 || ids.Any(id => id is < 1 or > 106))
            throw new ArgumentException("Object IDs must be 01..6A.");
        // Validate the complete batch before creating any derived output.
        var roms = options.RomPaths.Select(RomImage.Load).ToArray();
        if (roms.Select(rom => rom.Profile.Game).Distinct().Count() != roms.Length)
            throw new ArgumentException("Choose one ROM per game in a batch.");
        using var stream = typeof(EnemyExtractorService).Assembly.GetManifestResourceStream("EnemyExtractor.catalog.json")!;
        using var catalog = JsonDocument.Parse(stream);
        var source = catalog.RootElement.GetProperty("source").Clone();
        var classes = SourceClasses(options.SourceDirectory);
        string output = Path.GetFullPath(options.OutputDirectory);
        // Never mix an interrupted/older export with a new packet's artifact inventory.
        foreach (var rom in roms)
        {
            string target = Path.Combine(output, rom.Profile.Game);
            if (File.Exists(target) || (Directory.Exists(target) && Directory.EnumerateFileSystemEntries(target).Any()))
                throw new IOException($"Output game directory must be empty: {target}");
        }
        var summaries = new List<GameExtractionSummary>();
        foreach (var rom in roms)
        {
            cancellationToken.ThrowIfCancellationRequested();
            progress?.Invoke($"Extracting {rom.Profile.Game}: {ids.Length} object IDs.");
            string directory = Path.Combine(output, rom.Profile.Game);
            Directory.CreateDirectory(directory);
            var contexts = SpriteExtractor.ResourceContexts(rom);
            JsonElement[] rows = catalog.RootElement.GetProperty("games").GetProperty(rom.Profile.Game).EnumerateArray().ToArray();
            JsonElement[] variants = catalog.RootElement.GetProperty("subtype_variants").GetProperty(rom.Profile.Game).EnumerateArray().ToArray();
            var entries = new List<Dictionary<string, object?>>();
            int withTiles = 0, withFrames = 0, withCode = 0;
            foreach (int id in ids)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var aliases = rows.Where(row => row.GetProperty("event_id").GetInt32() == id).ToArray();
                var subtypeVariants = variants.Where(row => row.GetProperty("event_id").GetInt32() == id).ToArray();
                var (record, packet) = Export(rom, id, aliases, subtypeVariants, contexts, directory, options);
                int tileCount = record.TryGetValue("tile_count", out var tileValue) ? (int) tileValue! : 0;
                int frameCount = record.TryGetValue("frame_count", out var frameValue) ? (int) frameValue! : 0;
                int sheetCount = record.TryGetValue("sprite_sheet_count", out var sheetValue) ? (int) sheetValue! : 0;
                object? code = record.GetValueOrDefault("code_entry");
                if (tileCount > 0)
                    withTiles++;
                if (sheetCount > 0)
                    withFrames++;
                if (code != null)
                    withCode++;
                var candidates = aliases.Select(alias => Regex.Replace(alias.GetProperty("name").GetString()!.ToLowerInvariant(), "[^a-z0-9]", ""))
                    .Where(classes.ContainsKey).Select(name => classes[name]).ToArray();
                entries.Add(new()
                {
                    ["event_id"] = id,
                    ["names"] = record["names"],
                    ["path"] = packet,
                    ["kind"] = record["kind"],
                    ["engine_candidates"] = candidates,
                    ["code_entry"] = code,
                    ["frame_count"] = frameCount,
                    ["sprite_sheet_count"] = sheetCount,
                    ["tile_count"] = tileCount,
                    ["diagnostics"] = record["diagnostics"]
                });
            }
            Json(Path.Combine(directory, "catalog.json"), new Dictionary<string, object?>
            {
                ["game"] = rom.Profile.Game,
                ["rom_sha1"] = rom.Sha1,
                ["copier_header_bytes"] = rom.CopierHeaderBytes,
                ["entries"] = entries,
                ["catalog_diagnostics"] = rows.Where(row => !row.GetProperty("valid_event_id").GetBoolean()).ToArray()
            });
            summaries.Add(new(rom.Profile.Game, rom.Sha1, ids.Length, withTiles, withFrames, withCode));
        }
        Json(Path.Combine(output, "batch.json"), new
        {
            Schema = 1,
            SourceCatalog = source,
            Games = summaries
        });
        return new(output, summaries);
    }

    private static (Dictionary<string, object?> Record, string Packet) Export(RomImage rom, int id, JsonElement[] aliases,
        JsonElement[] variants, IReadOnlyDictionary<int, List<ResourceContext>> contexts, string output, ExtractionOptions options)
    {
        string name = aliases.Length > 0 ? aliases[0].GetProperty("name").GetString()! : $"Object {id:X2}";
        string packet = $"{id:x2}-" + Regex.Replace(name.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
        string directory = Path.Combine(output, packet);
        Directory.CreateDirectory(directory);
        string[] kinds = aliases.Select(alias => alias.GetProperty("kind").GetString()!).ToArray();
        string kind = kinds.Contains("boss") ? "boss" : kinds.Contains("enemy") ? "enemy" : "unclassified";
        string module = $"XSharp.{(kind == "boss" ? "Bosses" : "Enemies")}.{rom.Profile.Game.ToUpperInvariant()}";
        var diagnostics = new List<string>();
        var record = new Dictionary<string, object?>
        {
            ["schema"] = 1,
            ["game"] = rom.Profile.Game,
            ["rom_sha1"] = rom.Sha1,
            ["event_type"] = 3,
            ["event_id"] = id,
            ["names"] = aliases.Select(alias => alias.GetProperty("name").GetString()).ToArray(),
            ["kind"] = kind,
            ["target_project"] = module,
            ["classification_requires_review"] = kind == "unclassified",
            ["subtype_variants"] = variants,
            ["diagnostics"] = diagnostics
        };
        try
        {
            var (trampoline, entry) = rom.LogicEntry(id);
            record["trampoline"] = trampoline;
            record["code_entry"] = entry;
            if (entry.HasValue)
            {
                var graph = Cpu65816.Recover(rom, entry.Value, options.InstructionLimit, options.CallDepth);
                Json(Path.Combine(directory, "logic.json"), graph);
                File.WriteAllText(Path.Combine(directory, "logic.asm"), Cpu65816.Assembly(graph));
                record["logic_instructions"] = graph.Instructions.Count;
                record["logic_coverage"] = graph.Coverage;
            }
            else
                record["logic_coverage"] = "immediate-return";
        }
        catch (InvalidDataException error) { diagnostics.Add("logic: " + error.Message); }
        try
        {
            int sprite = rom.Profile.Sprites + (id - 1) * (rom.Profile.Game == "x3" ? 5 : 2);
            int assemblyId = rom.Number(sprite), graphicsId = rom.Number(sprite + 1);
            record["sprite_record"] = sprite;
            record["assembly_id"] = assemblyId;
            record["graphics_id"] = graphicsId;
            if (rom.Profile.Game == "x3")
            {
                record["contact_damage"] = rom.Number(sprite + 2);
                record["health"] = rom.Number(sprite + 3);
                record["damage_table"] = rom.Number(sprite + 4);
            }
            int graphics = rom.Profile.Graphics + graphicsId * 5;
            int size = rom.Number(graphics + (rom.Profile.Game == "x1" ? 0 : 5), 2), compressed = rom.Number(graphics + 2, 3);
            var decoded = GraphicsDecoder.Decompress(rom.RawBytes, rom.Offset(compressed), size, rom.Profile.Game);
            byte[] raw = decoded.Bytes;
            File.WriteAllBytes(Path.Combine(directory, "tiles.4bpp"), raw);
            byte[][] tiles = GraphicsDecoder.Tiles4Bpp(raw[..(raw.Length / 32 * 32)]);
            record["graphics_address"] = compressed;
            record["graphics_file_offset"] = rom.Offset(compressed);
            record["graphics_uncompressed_bytes"] = size;
            record["graphics_compressed_bytes"] = decoded.ConsumedBytes;
            record["tile_count"] = tiles.Length;
            if (raw.Length % 32 != 0)
            {
                record["graphics_trailing_bytes"] = raw.Length % 32;
                diagnostics.Add("Original stream ends with a partial 4bpp tile; raw bytes are preserved and complete tiles are composed.");
            }
            List<ResourceContext> matches = contexts.TryGetValue(graphicsId, out var found) ? found : [];
            record["resource_contexts"] = matches;
            int[] indexes = matches.Where(row => row.PaletteBindingValid).Select(row => row.PaletteIndex).Distinct().Order().ToArray();
            record["palette_indexes"] = indexes;
            if (indexes.Length == 0)
                diagnostics.Add("No stage palette binding found; the atlas uses an explicitly marked diagnostic grayscale palette.");
            IReadOnlyList<SpriteFrame> frames = [];
            try
            {
                var (table, extracted) = SpriteExtractor.Frames(rom, assemblyId);
                frames = extracted;
                record["frame_table"] = table;
                record["frame_extent"] = "bounded-by-next-distinct-assembly-table-requires-review";
                record["frame_count"] = frames.Count;
                Json(Path.Combine(directory, "assembly.json"), frames);
                int[] selectors = frames.SelectMany(frame => frame.Parts).Select(part => (part.Flags >> 1) & 7).Distinct().Order().ToArray();
                record["part_palette_selectors"] = selectors;
                if (selectors.Any(value => value != 0))
                    diagnostics.Add("Composites use the selected base palette; nonzero per-part palette selectors require contextual review.");
            }
            catch (InvalidDataException error) { diagnostics.Add("sprite assembly: " + error.Message); }
            var palettes = new List<Dictionary<string, object?>>();
            record["palettes"] = palettes;
            record["sprite_sheet_count"] = 0;
            int?[] selected = indexes.Length == 0 ? [null] : (options.AllPalettes ? indexes : indexes[..1]).Select(index => (int?) index).ToArray();
            foreach (int? index in selected)
            {
                string tag = index?.ToString("x4") ?? "diagnostic-grayscale";
                Rgba[] colors;
                if (index.HasValue)
                {
                    var (address, bytes) = SpriteExtractor.ReadPalette(rom, index.Value);
                    colors = GraphicsDecoder.Palette(bytes);
                    File.WriteAllBytes(Path.Combine(directory, $"palette-{tag}.bgr555"), bytes);
                    palettes.Add(new()
                    {
                        ["index"] = index,
                        ["address"] = address,
                        ["diagnostic"] = false,
                        ["colors_bgr555"] = Enumerable.Range(0, 16).Select(i => bytes[i * 2] | (bytes[i * 2 + 1] << 8)).ToArray(),
                        ["colors_rgba"] = ColorArrays(colors)
                    });
                }
                else
                {
                    colors = Enumerable.Range(0, 16).Select(value => new Rgba((byte) (value * 16), (byte) (value * 16), (byte) (value * 16), value == 0 ? (byte) 0 : (byte) 255)).ToArray();
                    palettes.Add(new()
                    {
                        ["index"] = null,
                        ["diagnostic"] = true,
                        ["colors_rgba"] = ColorArrays(colors)
                    });
                }
                var atlas = SpriteExtractor.Atlas(tiles, colors);
                PngWriter.Write(Path.Combine(directory, $"tiles-{tag}.png"), atlas.Width, atlas.Height, atlas.Pixels);
                if (frames.Count == 0)
                    continue;
                int bias = rom.Profile.Game == "x3" && (assemblyId is 0x61 or 0x92) ? 0x20
                    : rom.Profile.Game == "x3" && (assemblyId is 0x68 or 0x79 or 0xAE) ? 0x40 : 0;
                var layout = SpriteExtractor.WriteSheet(Path.Combine(directory, $"sprites-{tag}.png"), frames, tiles, colors, bias);
                record["sprite_sheet_count"] = (int) record["sprite_sheet_count"]! + 1;
                Json(Path.Combine(directory, $"sprites-{tag}.json"), layout);
                if (layout.Any(frame => frame.MissingTiles.Length > 0))
                    diagnostics.Add($"Palette {tag}: sprite parts reference unloaded tiles; contextual graphics loads are required.");
            }
        }
        catch (InvalidDataException error) { diagnostics.Add("graphics: " + error.Message); }
        File.WriteAllText(Path.Combine(directory, "PORTING.md"), $"""
            # {name}: C# porting packet

            Target project: `{module}`. Game `{rom.Profile.Game}`, original type-3 object `{id:X2}`.
            ROM SHA-1: `{rom.Sha1}`. Preserve stage/subtype aliases in manifest.json.

            Review logic.asm/logic.json with original bytes and resolve all M/X, stack, bank and indirect-flow assumptions.
            Preserve fixed-point arithmetic, signed branches, tick ordering, RNG consumption, spawn limits and collision effects.
            Convert the original state machine into a deterministic C# motion model without graphics/audio dependencies.
            Adapt OnCreate/OnSpawn/OnThink/DoPhysics and damage/death hooks in the target content project.
            Register only validated event/subtype mappings through IGameContentModule. Keep bosses in boss projects.
            Use exported sheet rectangles/origins and source palette colors; get animation timing from original commands/code.
            Diagnostic grayscale or missing-tile composites require contextual resource analysis before becoming final assets.
            Add headless lifecycle/motion tests and compare original-game frame traces before reporting 1:1 behavior.

            This packet supplies extracted conversion material. It is not a completed enemy implementation.
            """ + "\n");
        record["artifacts_sha256"] = Directory.EnumerateFiles(directory).Where(path => Path.GetFileName(path) != "manifest.json")
            .Order(StringComparer.Ordinal).ToDictionary(path => Path.GetFileName(path), Hash);
        Json(Path.Combine(directory, "manifest.json"), record);
        return (record, packet);
    }

    private static int[][] ColorArrays(Rgba[] colors)
    {
        return colors.Select(color => new[] { (int) color.R, color.G, color.B, color.A }).ToArray();
    }

    private static Dictionary<string, object> SourceClasses(string? root)
    {
        var result = new Dictionary<string, object>(StringComparer.Ordinal);
        if (root == null)
            return result;
        root = Path.GetFullPath(root);
        var roots = new[] { Path.Combine(root, "XSharp", "Engine", "Entities") }
            .Concat(Directory.GetDirectories(root, "XSharp.Enemies.X*")).Concat(Directory.GetDirectories(root, "XSharp.Bosses.X*"));
        foreach (string directory in roots.Where(Directory.Exists))
            foreach (string file in Directory.EnumerateFiles(directory, "*.cs", SearchOption.AllDirectories))
            {
                string text = File.ReadAllText(file);
                foreach (Match match in Regex.Matches(text, @"public (?:sealed )?class (\w+)\s*:\s*([^\n{]+)\s*\{"))
                {
                    string name = match.Groups[1].Value;
                    result[name.ToLowerInvariant()] = new Dictionary<string, object>
                    {
                        ["class"] = name,
                        ["path"] = Path.GetRelativePath(root, file).Replace('\\', '/'),
                        ["status"] = Regex.IsMatch(text[(match.Index + match.Length)..], @"^\s*\}") ? "empty-class" : "implementation-requires-parity-review"
                    };
                }
            }
        return result;
    }
}
