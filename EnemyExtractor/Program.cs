using System.Globalization;
using System.Text.Json;
using XSharp.Tools.Enemies;

var roms = new List<string>();
string? output = null, source = null;
int[]? ids = null;
int limit = 2048, depth = 1;
bool allPalettes = false;
try
{
    for (int index = 0; index < args.Length; index++)
    {
        string Next() => ++index < args.Length ? args[index] : throw new ArgumentException("Missing option value.");
        switch (args[index])
        {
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
    Revision-pinned X1/X2/X3 USA extraction. No Python, rendering or audio dependency.
    """);
