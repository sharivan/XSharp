using System.Globalization;
using System.Text.Json;
using XSharp.Exporter;

try
{
    string? rom = null, output = null, package = null, projectSource = null;
    LevelExportFormat format = LevelExportFormat.Runtime;
    int? stage = null;
    bool all = false, formatSpecified = false, examples = false;
    for (int i = 0; i < args.Length; i++)
    {
        string Next() => ++i < args.Length ? args[i] : throw new ArgumentException("Missing option value.");
        switch (args[i])
        {
            case "--rom":
                rom = Next();
                break;
            case "--package":
                package = Next();
                break;
            case "--project":
                projectSource = Next();
                break;
            case "--format":
                formatSpecified = true;
                format = Next().ToLowerInvariant() switch
                {
                    "runtime" or "binary" => LevelExportFormat.Runtime,
                    "editable" or "project" => LevelExportFormat.Editable,
                    "both" => LevelExportFormat.Both,
                    _ => throw new ArgumentException("Expected runtime, editable or both.")
                };
                break;
            case "--output":
                output = Next();
                break;
            case "--stage":
                stage = int.Parse(Next(), CultureInfo.InvariantCulture);
                break;
            case "--all":
                all = true;
                break;
            case "--examples":
                examples = true;
                break;
            case "--help":
                Help();
                return 0;
            default:
                throw new ArgumentException($"Unknown option '{args[i]}'.");
        }
    }
    if (projectSource != null)
    {
        if (rom != null || package != null || output == null || all || stage.HasValue)
            throw new ArgumentException("Use --project <source.xproject> --output <level.xlevel>.");
        if (examples)
        {
            Console.WriteLine("Created practice project: " + XSharp.LevelEditing.ProjectExamples.CreatePenguinPractice(projectSource, Path.Combine(output, "SnowTraining.xproject")));
            return 0;
        }
        var document = XSharp.LevelEditing.MapDocument.Open(projectSource);
        if (Directory.Exists(output) || Path.EndsInDirectorySeparator(output))
        {
            var metadata = document.Project.Metadata;
            output = LevelExport.OutputPath(output, metadata["game"]?.GetValue<string>(), metadata["stageId"]?.GetValue<int>() ?? -1);
        }
        document.Build(output);
        Console.WriteLine("Built runtime level: " + output);
        return 0;
    }
    if (package != null)
    {
        if (rom != null || output == null || all || stage.HasValue)
            throw new ArgumentException("Use --package <level.xlevel> --format editable|both --output <source.xproject>.");
        if (examples)
        {
            var sample = XSharp.LevelEditing.ProjectExamples.CreatePenguin(package, output);
            Console.WriteLine($"Created examples: {sample.Full} {sample.Practice}");
            return 0;
        }
        // A package input defaults to editable unless the caller requested both.
        var converted = LevelExport.Convert(package, output, formatSpecified ? format : LevelExportFormat.Editable);
        Console.WriteLine($"Converted package -> {converted.ProjectFile} {converted.RuntimeFile}");
        return 0;
    }
    if (rom == null || output == null || (all == stage.HasValue))
    {
        Help();
        return 2;
    }
    // Identify once through the import API; runtime hosts never open this file.
    var first = new LevelWriter();
    first.Load(rom, stage ?? 0);
    int count = first.Game == "X3" ? 15 : 13;
    if (stage is < 0 || stage >= count)
        throw new ArgumentOutOfRangeException(nameof(stage));
    IEnumerable<int> stages = all ? Enumerable.Range(0, count) : new[] { stage!.Value };
    foreach (int index in stages)
    {
        var writer = index == (stage ?? 0) ? first : new LevelWriter();
        if (!ReferenceEquals(writer, first))
            writer.Load(rom, index);
        string path = all ? Path.Combine(output, writer.Game) + Path.DirectorySeparatorChar : output;
        var exported = LevelExport.Export(writer, path, format);
        Console.WriteLine($"{writer.Game}/{index:D2}: {writer.CheckpointCount} checkpoints, {writer.RequiredResourceStates.Count()} resource states -> {exported.RuntimeFile} {exported.ProjectFile}");
    }
    return 0;
}
catch (Exception e) when (e is IOException or ArgumentException or InvalidOperationException or IndexOutOfRangeException or JsonException)
{
    Console.Error.WriteLine("Level import failed: " + e.Message);
    return 1;
}
static void Help() => Console.WriteLine("""
    XSharp LevelImporter --rom <local.sfc> --stage <decimal> --output <level.xlevel>
    XSharp LevelImporter --rom <local.sfc> --all --output <Assets/Levels>
    XSharp LevelImporter --rom <local.sfc> --stage 8 --format both --output <folder>/
    XSharp LevelImporter --rom <local.sfc> --stage 8 --format editable --output <Penguin.xproject>
    XSharp LevelImporter --rom <local.sfc> --stage 8 --format binary --output <Penguin.xlevel>
    XSharp LevelImporter --rom <local.sfc> --stage 8 --format both --output <Penguin.xlevel>
    XSharp LevelImporter --package <level.xlevel> --format editable --output <level.xproject>
    XSharp LevelImporter --project <level.xproject> --output <level.xlevel>
    XSharp LevelImporter --package <Penguin.xlevel> --examples --output <Examples/ChillPenguin>
    An existing folder or trailing separator selects NN_Stage_Name_(Boss_Name).
    An explicit output filename takes precedence.
    Imports geometry, indexed graphics, palettes, checkpoints, native event IDs
    and checkpoint/trigger resource states. No ROM is needed by the resulting level.
    """);
