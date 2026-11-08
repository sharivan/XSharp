using System.Globalization;
using System.Text.Json;
using XSharp.Tools.Enemies;

var roms = new List<string>();
string? output = null, source = null;
int[]? ids = null;
string? packets = null, recipe = null, transpile = null;
int limit = 2048, depth = 1;
bool allPalettes = false;
int? animationAssembly = null;
int animationCount = 0;
try
{
    for (int index = 0; index < args.Length; index++)
    {
        string Next() => ++index < args.Length ? args[index] : throw new ArgumentException("Missing option value.");
        switch (args[index])
        {
            case "--packets": packets = Next(); break;
            case "--recipe": recipe = Next(); break;
            case "--transpile": transpile = Next(); break;
            case "--animation-assembly": animationAssembly = int.Parse(Next(), NumberStyles.HexNumber, CultureInfo.InvariantCulture); break;
            case "--animation-count": animationCount = int.Parse(Next(), CultureInfo.InvariantCulture); break;
            case "--rom": roms.Add(Next()); break;
            case "--output": output = Next(); break;
            case "--source-root": source = Next(); break;
            case "--ids": ids = Next().Split(',').Select(value => int.Parse(value, NumberStyles.HexNumber, CultureInfo.InvariantCulture)).ToArray(); break;
            case "--instruction-limit": limit = int.Parse(Next(), CultureInfo.InvariantCulture); break;
            case "--call-depth": depth = int.Parse(Next(), CultureInfo.InvariantCulture); break;
            case "--all-palettes": allPalettes = true; break;
            case "--help" or "-h": Help(); return 0;
            default: throw new ArgumentException($"Unknown option {args[index]}.");
        }
    }
    if (animationAssembly.HasValue)
    {
        if (roms.Count != 1 || output == null || packets != null || recipe != null || transpile != null)
            throw new ArgumentException("Animation extraction needs one --rom, --animation-assembly <hex>, --animation-count <count> and --output <json>.");
        var metadata = NativeAnimationExtractor.Extract(RomImage.Load(roms[0]), animationAssembly.Value, animationCount);
        File.WriteAllText(output, JsonSerializer.Serialize(metadata, new JsonSerializerOptions { WriteIndented = true }), new System.Text.UTF8Encoding(false));
        Console.WriteLine($"Extracted {metadata.Entries.Length} original animation scripts.");
        return 0;
    }
    if (transpile != null)
    {
        if (roms.Count != 1 || output == null || packets != null || recipe != null)
            throw new ArgumentException("Controller translation needs one --rom, --transpile <reviewed.json> and --output <controller.cs>.");
        var controller = JsonSerializer.Deserialize<NativeControllerRecipe>(File.ReadAllText(transpile))
            ?? throw new InvalidDataException("Empty controller recipe.");
        string code = NativeControllerTranspiler.Generate(RomImage.Load(roms[0]), controller);
        File.WriteAllText(output, code, new System.Text.UTF8Encoding(false));
        Console.WriteLine("Generated reviewed native controller: " + Path.GetFileName(output));
        return 0;
    }
    if (packets != null || recipe != null)
    {
        if (packets == null || recipe == null || output == null || roms.Count > 1)
            throw new ArgumentException("Runtime art export needs --packets, --recipe and --output, with at most one contextual --rom.");
        Console.WriteLine($"Exported {RuntimeArtExporter.Export(packets, recipe, output, roms.Count == 1 ? RomImage.Load(roms[0]) : null)} reviewed enemy art resources.");
        return 0;
    }
    if (roms.Count == 0 || output == null) { Help(); return 2; }
    using var cancellation = new CancellationTokenSource();
    Console.CancelKeyPress += (_, e) => { e.Cancel = true; cancellation.Cancel(); };
    var result = new EnemyExtractorService().Extract(new(roms, output, ids, limit, depth, allPalettes, source), Console.Error.WriteLine, cancellation.Token);
    Console.WriteLine(JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower }));
    return 0;
}
catch (OperationCanceledException) { Console.Error.WriteLine("Extraction cancelled. Validate packet hashes before resuming conversion."); return 130; }
catch (Exception error) when (error is IOException or InvalidDataException or ArgumentException or InvalidOperationException or FormatException or OverflowException)
{
    Console.Error.WriteLine("Extraction failed: " + error.Message);
    return 1;
}

static void Help() => Console.WriteLine("""
    EnemyExtractor --rom <local.sfc> [--rom <second.sfc>] --output <directory>
      --ids 10,1D             Hex object IDs; default 01..6A
      --instruction-limit N   16..100000; default 2048
      --call-depth N          0..4; default 1
      --all-palettes          Export all recovered palette bindings
      --source-root <repo>    Optionally identify existing XSharp C# candidates
    EnemyExtractor --packets <directory> --recipe <reviewed.json> --output <Assets/Enemies>
      Validates packet checksums and selected frames before exporting runtime resources.
    EnemyExtractor --rom <local.sfc> --transpile <reviewed-controller.json> --output <controller.cs>
      Translates bounded procedures; rejects unsupported instructions and unreviewed calls.
    EnemyExtractor --rom <local.sfc> --animation-assembly <hex> --animation-count N --output <scripts.json>
      Extracts selected original animation scripts, loop words and source metadata without translating AI.
    Revision-pinned X1/X2/X3 USA extraction. No Python, rendering or audio dependency.
    """);
