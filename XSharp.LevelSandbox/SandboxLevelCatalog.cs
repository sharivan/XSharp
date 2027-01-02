using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;

namespace XSharp.LevelSandbox;

internal sealed record SandboxLevel(OriginalGame Game, ushort Stage, string Path, int ListedCheckpointCount, string Label, StageVariant Variant = StageVariant.Automatic)
{
    // $00:BFB8 returns to stage 05 for the last fortress visit. Only
    // its menu position follows 12. File and native stage IDs stay at 05.
    public int MenuNumber => Variant == StageVariant.X2Final ? 13 : Stage;

    internal Lazy<bool>? RematchHub { get; init; }
    public int CheckpointCount => RematchHub?.Value == true ? 2 : ListedCheckpointCount;

    // The two doors in Doppler I are one screen apart vertically. Keep the
    // original checkpoint IDs even when the list skips the lower corridor.
    public bool HasCheckpoint(int point) => point >= 0 && point < CheckpointCount &&
        (Game != OriginalGame.X3 || Stage != 10 || (Variant, point) is not
            ((StageVariant.Original, 3) or (StageVariant.BitAndByteDestroyed, 2)));

    public override string ToString()
    {
        return Label;
    }
}

internal sealed class SandboxLevelCatalog
{
    private readonly List<SandboxLevel> levels = [];
    public IReadOnlyList<SandboxLevel> Levels => levels;

    public SandboxLevelCatalog(string directory)
    {
        string root = Path.GetFullPath(directory);
        string catalogPath = Path.Combine(root, "catalog.json");
        if (!File.Exists(catalogPath))
            return;

        using var input = File.OpenRead(catalogPath);
        using var catalog = JsonDocument.Parse(input);
        if (catalog.RootElement.GetProperty("schema").GetInt32() != 1)
            throw new InvalidDataException("Unsupported level catalog schema.");
        SandboxLevel? finale = null;
        foreach (var entry in catalog.RootElement.GetProperty("levels").EnumerateArray())
        {
            var game = Enum.Parse<OriginalGame>(entry.GetProperty("game").GetString()!, ignoreCase: true);
            ushort stage = entry.GetProperty("stage").GetUInt16();
            string path = Path.GetFullPath(entry.GetProperty("asset").GetString()!, root);
            string relative = Path.GetRelativePath(root, path);
            if (Path.IsPathRooted(relative) || relative == ".." || relative.StartsWith($"..{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
                throw new InvalidDataException("Level catalog entry is outside the asset directory.");
            if (!Enum.IsDefined(game))
                throw new InvalidDataException("Unknown game in the level catalog.");
            int checkpoints = entry.GetProperty("checkpoints").GetInt32();
            if (checkpoints is < 0 or > ushort.MaxValue + 1)
                throw new InvalidDataException("Invalid checkpoint count in the level catalog.");
            path = NativeStageFiles.Resolve(path);
            if (!File.Exists(path) || Find(path) != null) continue;
            bool hasAlternate = entry.TryGetProperty("alternate", out var alternate);
            var level = new SandboxLevel(game, stage, path, System.Math.Max(1, checkpoints), DisplayName(entry, stage),
                hasAlternate ? StageVariant.Original : StageVariant.Automatic);
            // Old exports list one entrance, new ones include eight internal
            // destinations. Inspect the package only when the user selects it.
            if (game == OriginalGame.X2 && stage == 12)
                level = level with
                {
                    RematchHub = new(() => LevelPackage.Read(path).HasX2RematchHub,
                        System.Threading.LazyThreadSafetyMode.PublicationOnly)
                };
            if (!hasAlternate && game == OriginalGame.X2 && stage == 5 &&
                entry.TryGetProperty("id", out var id) && id.GetString() == "X2/05" && finale == null)
            {
                level = level with { Variant = StageVariant.Original };
                // The other three checkpoints belong to the corridor
                // beyond Chop Register. The final route opens the floor.
                finale = level with { Variant = StageVariant.X2Final, Label = "13: Final Stage (Sigma)", ListedCheckpointCount = 1 };
            }
            levels.Add(level);
            if (hasAlternate)
            {
                if (!Enum.TryParse<StageVariant>(alternate.GetProperty("variant").GetString(), out var variant) ||
                    !Enum.IsDefined(variant) || variant is StageVariant.Automatic or StageVariant.Original)
                    throw new InvalidDataException("Unknown alternate stage condition.");
                levels.Add(level with { Variant = variant, Label = DisplayName(entry, stage, alternate) });
            }
        }
        if (finale != null)
            levels.Insert(levels.FindLastIndex(l => l.Game == OriginalGame.X2 && l.Stage <= 12) + 1, finale);
    }

    private static string DisplayName(JsonElement entry, ushort stage, JsonElement? alternate = null)
    {
        // Older and third-party catalogs may only have the stage number.
        string? title = entry.TryGetProperty("title", out var name) ? name.GetString() : null;
        string? boss = entry.TryGetProperty("boss", out var opponent) ? opponent.GetString() : null;
        if (string.IsNullOrWhiteSpace(title)) return $"Stage {stage:D2}";
        if (alternate is { } condition)
        {
            if (condition.TryGetProperty("title", out var alternateTitle)) title = alternateTitle.GetString();
            title += " - " + condition.GetProperty("label").GetString();
            if (condition.TryGetProperty("boss", out var replacement)) boss = replacement.GetString();
        }
        return string.IsNullOrWhiteSpace(boss) ? $"{stage:D2}: {title}" : $"{stage:D2}: {title} ({boss})";
    }

    public SandboxLevel? Find(string path, StageVariant variant = StageVariant.Automatic)
    {
        return levels.Find(level =>
            string.Equals(level.Path, path, StringComparison.OrdinalIgnoreCase) &&
            (variant == StageVariant.Automatic || variant == level.Variant));
    }

    public SandboxLevel AddFile(string path)
    {
        path = Path.GetFullPath(path);
        if (Find(path) is { } known)
            return known;
        var package = LevelPackage.Read(path);
        int checkpoints = package.Entries.TryGetValue("checkpoints/checkpoints.json", out var entries)
            ? System.Math.Max(1, entries.GetArrayLength()) : 1;
        var level = new SandboxLevel(package.Game, package.Stage, path, package.HasX2RematchHub ? 2 : checkpoints,
            $"Stage {package.Stage:D2} - {Path.GetFileNameWithoutExtension(path)}");
        levels.Add(level);
        return level;
    }
}
