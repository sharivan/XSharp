using System.Text.Json;

namespace XSharp.Editor;

/// <summary>Small, atomic per-user MRU file, independent of project contents.</summary>
internal sealed class RecentProjectStore(string? file = null)
{
    internal const int Limit = 10;
    private readonly string file = file ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "XSharp", "LevelEditor", "recent-projects.json");
    internal IReadOnlyList<string> Read()
    {
        try
        {
            if (!File.Exists(file)) return [];
            return Normalize(JsonSerializer.Deserialize<string[]>(File.ReadAllText(file)) ?? []);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException) { return []; }
    }
    private static string[] Normalize(IEnumerable<string> paths)
    {
        var result = new List<string>();
        foreach (string path in paths)
        {
            if (string.IsNullOrWhiteSpace(path)) continue;
            try
            {
                string full = Path.GetFullPath(path);
                if (!result.Contains(full, StringComparer.OrdinalIgnoreCase)) result.Add(full);
            }
            catch (Exception e) when (e is ArgumentException or NotSupportedException or PathTooLongException) { }
            if (result.Count == Limit) break;
        }
        return result.ToArray();
    }
    internal void Record(string path) => Write(Normalize(new[] { path }.Concat(Read())));
    internal void Clear() => Write([]);
    private void Write(string[] paths)
    {
        string directory = Path.GetDirectoryName(Path.GetFullPath(file))!;
        Directory.CreateDirectory(directory);
        string temporary = Path.Combine(directory, ".recent-" + Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            File.WriteAllText(temporary, JsonSerializer.Serialize(paths, new JsonSerializerOptions { WriteIndented = true }) + "\n");
            File.Move(temporary, file, true);
        }
        finally { File.Delete(temporary); }
    }
}
