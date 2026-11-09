using System.Globalization;
using XSharp.Exporter;

try
{
    string? rom = null, output = null;
    int? stage = null;
    bool all = false;
    for (int i = 0; i < args.Length; i++)
    {
        string Next() => ++i < args.Length ? args[i] : throw new ArgumentException("Missing option value.");
        switch (args[i])
        {
            case "--rom": rom = Next(); break;
            case "--output": output = Next(); break;
            case "--stage": stage = int.Parse(Next(), CultureInfo.InvariantCulture); break;
            case "--all": all = true; break;
            case "--help": Help(); return 0;
            default: throw new ArgumentException($"Unknown option '{args[i]}'.");
        }
    }
    if (rom == null || output == null || (all == stage.HasValue)) { Help(); return 2; }
    // Identify once through the import API; runtime hosts never open this file.
    var first = new LevelWriter(); first.Load(rom, stage ?? 0);
    int count = first.Game == "X3" ? 15 : 13;
    if (stage is < 0 || stage >= count) throw new ArgumentOutOfRangeException(nameof(stage));
    IEnumerable<int> stages = all ? Enumerable.Range(0, count) : new[] { stage!.Value };
    foreach (int index in stages)
    {
        var writer = index == (stage ?? 0) ? first : new LevelWriter();
        if (!ReferenceEquals(writer, first)) writer.Load(rom, index);
        string path = all ? Path.Combine(output, writer.Game, $"{index:D2}.xlevel") : output;
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        string pending = path + ".importing";
        try
        {
            writer.Save(pending);
            File.Move(pending, path, overwrite: true);
        }
        catch { if (File.Exists(pending)) File.Delete(pending); throw; }
        Console.WriteLine($"{writer.Game}/{index:D2}: {writer.CheckpointCount} checkpoints, {writer.RequiredResourceStates.Count()} resource states -> {path}");
    }
    return 0;
}
catch (Exception e) when (e is IOException or ArgumentException or InvalidOperationException or IndexOutOfRangeException)
{
    Console.Error.WriteLine("Level import failed: " + e.Message); return 1;
}
static void Help() => Console.WriteLine("""
    XSharp LevelImporter --rom <local.sfc> --stage <decimal> --output <level.xlevel>
    XSharp LevelImporter --rom <local.sfc> --all --output <Assets/Levels>
    Imports geometry, indexed graphics, palettes, checkpoints, native event IDs
    and checkpoint/trigger resource states. No ROM is needed by the resulting level.
    """);
