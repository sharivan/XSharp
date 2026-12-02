using System.Text.Json.Nodes;
using XSharp.Engine.Sound;

namespace XSharp.LevelEditing;

public sealed record AudioLibraryEntry(string RelativePath, string FullPath, string Kind, AudioAssetMetadata? Metadata)
{
    public string Name => Path.GetFileNameWithoutExtension(RelativePath);
    public string Folder => Path.GetDirectoryName(RelativePath)?.Replace('\\', '/') ?? "";
    public string Format => Path.GetExtension(RelativePath).TrimStart('.').ToUpperInvariant();
    public double? Seconds => Metadata == null ? null : (double) Metadata.AudioFrames / Metadata.SampleRate;
}
public sealed record AudioLibraryScan(IReadOnlyList<AudioLibraryEntry> Entries, IReadOnlyList<string> Warnings);

/// <summary>Device-free discovery. Each physical asset is listed once, including manifest aliases.</summary>
public static class AudioLibrary
{
    public static AudioLibraryScan Scan(string root, CancellationToken cancellationToken = default)
    {
        root = Path.GetFullPath(root);
        if (!Directory.Exists(root))
            throw new DirectoryNotFoundException("Sound assets folder was not found: " + root);
        var warnings = new List<string>();
        var metadata = new Dictionary<string, AudioAssetMetadata>(StringComparer.OrdinalIgnoreCase);
        var loaded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var entries = new List<AudioLibraryEntry>();
        var options = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true, AttributesToSkip = FileAttributes.ReparsePoint };
        foreach (string file in Directory.EnumerateFiles(root, "*", options))
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (Path.GetExtension(file).ToLowerInvariant() is not (".mp3" or ".wav" or ".flac"))
                continue;
            string folder = Path.GetDirectoryName(file)!;
            if (loaded.Add(folder) && File.Exists(Path.Combine(folder, "manifest.json")))
            {
                try
                {
                    foreach (var entry in AudioAssetManifest.Load(Path.Combine(folder, "manifest.json")).Entries.Values)
                        metadata.TryAdd(entry.FilePath, entry);
                }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidOperationException or KeyNotFoundException or ArgumentException or FormatException or OverflowException)
                {
                    warnings.Add(Path.GetRelativePath(root, folder).Replace('\\', '/') + ": " + error.Message);
                }
            }
            string relative = Path.GetRelativePath(root, file).Replace('\\', '/');
            string[] parts = relative.Split('/');
            string kind = parts.Any(p => p.Equals("Music", StringComparison.OrdinalIgnoreCase) || p.Equals("OST", StringComparison.OrdinalIgnoreCase)) ? "Music"
                : parts.Any(p => p.Equals("Sfx", StringComparison.OrdinalIgnoreCase)) ? "Effects" : "Other audio";
            entries.Add(new(relative, Path.GetFullPath(file), kind, metadata.GetValueOrDefault(Path.GetFullPath(file))));
        }
        return new(entries.OrderBy(e => e.RelativePath, StringComparer.OrdinalIgnoreCase).ToArray(), warnings);
    }
    public static void ApplyMusic(MapDocument document, AudioLibraryEntry entry)
    {
        LevelSettingsEditor.Edit(document, "Select level music", p =>
    {
        var music = p.Metadata["music"]?.DeepClone().AsObject() ?? new JsonObject();
        if (string.Equals(music["file"]?.GetValue<string>()?.Replace('\\', '/'), entry.RelativePath, StringComparison.OrdinalIgnoreCase))
            return;
        music["file"] = entry.RelativePath;
        music["name"] = "$level.music." + entry.RelativePath;
        // Switching tracks must not carry the previous song's explicit timing.
        // Negative values let the engine use the selected asset's native manifest.
        music["stopTime"] = -1;
        music["loopTime"] = -1;
        p.Metadata["music"] = music;
    });
    }
}
