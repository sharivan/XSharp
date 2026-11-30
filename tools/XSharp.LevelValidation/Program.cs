using XSharp.Engine.IO;

if (args.Length == 0) { Console.Error.WriteLine("Usage: XSharp.LevelValidation <level.xlevel|directory> [...]"); return 2; }
int levels = 0, states = 0;
foreach (string path in args.SelectMany(a => Directory.Exists(a) ? Directory.EnumerateFiles(a, "*.xlevel", SearchOption.AllDirectories) : new[] { a }))
{
    var level = LevelPackage.Read(path);
    var resourceStates = level.AvailableResourceStates.ToArray();
    var checkedSnapshots = new HashSet<LevelPackage>(ReferenceEqualityComparer.Instance);
    foreach (var state in resourceStates)
    {
        var snapshot = level.ForResources(state);
        if (checkedSnapshots.Add(snapshot))
            snapshot.ValidateForRuntime();
        states++;
    }
    levels++;
    Console.WriteLine($"Validated {level.Game}/{level.Stage:D2}: {resourceStates.Length} resource states - {path}");
}
Console.WriteLine($"Validated {levels} standalone levels / {states} graphics states without ROMs, rendering or audio.");
return 0;
