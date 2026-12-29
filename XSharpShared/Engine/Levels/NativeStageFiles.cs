using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;

namespace XSharp.Engine.Levels;

/// <summary>Catalog names for exported native levels and their editable projects.</summary>
public static class NativeStageFiles
{
    private static readonly Dictionary<string, string> Stems = Load();

    private static Dictionary<string, string> Load()
    {
        using var stream = typeof(NativeStageFiles).Assembly.GetManifestResourceStream("XSharp.Native.Levels.json")
            ?? throw new InvalidOperationException("Missing native stage names.");
        using var document = JsonDocument.Parse(stream);
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var names = document.RootElement.GetProperty("stageNames");
        foreach (var row in names.EnumerateObject())
            result.Add(row.Name, Format(row.Name, row.Value));
        // The raw importer also exposes event stream 14. The regenerated
        // Sandbox package carries this alternate route inside stage 11.
        result.Add("X3/14", Format("X3/14", names.GetProperty("X3/11").GetProperty("alternate")));
        return result;
    }

    private static string Format(string id, JsonElement row)
    {
        string? title = row.GetProperty("title").GetString();
        string? boss = row.TryGetProperty("boss", out var value) ? value.GetString() : null;
        if (string.IsNullOrWhiteSpace(title))
            throw new InvalidDataException($"Missing stage title for {id}.");
        string stem = id.Split('/')[1] + "_" + title + (string.IsNullOrWhiteSpace(boss) ? "" : $"_({boss})");
        foreach (char c in stem)
            if (char.IsControl(c) || "<>:\"/\\|?*".Contains(c))
                throw new InvalidDataException($"Invalid stage file name for {id}.");
        return stem.Replace(' ', '_');
    }

    public static string? Stem(string game, int stage) =>
        Stems.GetValueOrDefault(FormattableString.Invariant($"{game}/{stage:D2}"));

    /// <summary>Prefer the active naming convention when both files exist.
    /// Only the two known names are eligible, never arbitrary prefix matches.</summary>
    public static string Sibling(string directory, string game, int stage, bool preferTitle)
    {
        string numbered = Path.Combine(directory, stage.ToString("D2", CultureInfo.InvariantCulture) + ".xlevel");
        if (Stem(game, stage) is not { } stem) return numbered;
        string titled = Path.Combine(directory, stem + ".xlevel");
        var (first, second) = preferTitle ? (titled, numbered) : (numbered, titled);
        return !File.Exists(first) && File.Exists(second) ? second : first;
    }

    /// <summary>Map an absent catalog or save-state path to its other spelling.
    /// Existing files and custom names are always preserved.</summary>
    public static string Resolve(string path)
    {
        if (File.Exists(path) || !string.Equals(Path.GetExtension(path), ".xlevel", StringComparison.OrdinalIgnoreCase) ||
            Path.GetDirectoryName(path) is not { } directory)
            return path;
        string game = Path.GetFileName(directory);
        string name = Path.GetFileNameWithoutExtension(path);
        if (name.Length < 2 || !int.TryParse(name.AsSpan(0, 2), NumberStyles.None, CultureInfo.InvariantCulture, out int stage) ||
            Stem(game, stage) is not { } stem || name.Length != 2 && !name.Equals(stem, StringComparison.OrdinalIgnoreCase))
            return path;
        string other = Sibling(directory, game, stage, preferTitle: name.Length == 2);
        return File.Exists(other) ? other : path;
    }
}
