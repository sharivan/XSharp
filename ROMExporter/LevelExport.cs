using XSharp.LevelEditing;
using XSharp.Engine.Levels;

namespace XSharp.Exporter;

public enum LevelExportFormat
{
    Runtime, Editable, Both
}
public sealed record LevelExportResult(string RuntimeFile, string ProjectFile);

/// <summary>One extraction can produce an engine package, editable source project, or both without opening engine devices.</summary>
public static class LevelExport
{
    internal static string OutputPath(string output, string game, int stage)
    {
        if (!Directory.Exists(output) && !Path.EndsInDirectorySeparator(output)) return output;
        string stem = NativeStageFiles.Stem(game, stage)
            ?? throw new ArgumentException("A custom stage requires an explicit output file name.", nameof(output));
        return Path.Combine(output, stem + ".xlevel");
    }

    public static LevelExportResult Export(LevelWriter writer, string output, LevelExportFormat format = LevelExportFormat.Runtime)
    {
        using var package = new MemoryStream();
        writer.Save(package);
        package.Position = 0;
        return Convert(package, output, format);
    }
    public static LevelExportResult Convert(string packagePath, string output, LevelExportFormat format = LevelExportFormat.Editable)
    {
        using var input = File.OpenRead(packagePath);
        return Convert(input, output, format);
    }
    public static LevelExportResult Convert(Stream package, string output, LevelExportFormat format)
    {
        if (!Enum.IsDefined(format))
            throw new ArgumentOutOfRangeException(nameof(format));
        using var data = new MemoryStream();
        package.CopyTo(data);
        data.Position = 0;
        var level = XSharp.Engine.IO.LevelPackage.Read(data);
        level.ValidateForRuntime();
        output = OutputPath(output, level.Game.ToString(), level.Stage);
        data.Position = 0;
        string runtime = format == LevelExportFormat.Editable ? null : format == LevelExportFormat.Both ? Path.ChangeExtension(output, ".xlevel") : output;
        string project = format == LevelExportFormat.Runtime ? null : Path.ChangeExtension(output, LevelProject.Extension);
        // Build the editable side first so extraction errors cannot replace an existing runtime package.
        if (project != null)
            ProjectStorage.Import(data, project);
        if (runtime != null)
        {
            data.Position = 0;
            string path = Path.GetFullPath(runtime);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            string temporary = path + "." + Guid.NewGuid().ToString("N") + ".importing";
            try
            {
                using (var target = File.Create(temporary))
                    data.CopyTo(target);
                File.Move(temporary, path, true);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }
        return new(runtime, project);
    }
}
