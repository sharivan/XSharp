using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace XSharp.Tools.Audio;

public sealed record NativeSoundName(string Game, string Context, int Command, string Name, string Evidence);

/// <summary>Semantic names with native IDs and source evidence retained. Waveforms and hashes never change.</summary>
public static class NativeSoundNames
{
    public static NativeSoundName[] Definitions()
    {
        using var input = typeof(NativeSoundNames).Assembly.GetManifestResourceStream("XSharp.Tools.Audio.native-sound-names.json")!;
        return JsonSerializer.Deserialize<NativeSoundName[]>(input, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }

    public static int Apply(string root)
    {
        root = Path.GetFullPath(root);
        var definitions = Definitions();
        int renamed = 0;
        foreach (string game in new[] { "X1", "X2", "X3" })
        {
            string sfx = Path.Combine(root, game, "Sfx");
            if (!Directory.Exists(sfx))
                continue;
            var documents = Directory.EnumerateFiles(sfx, "manifest.json", SearchOption.AllDirectories)
                .Select(p => (Path: p, Json: JsonNode.Parse(File.ReadAllText(p))!)).ToArray();
            var moves = new Dictionary<string, (string Target, string Name)>(StringComparer.OrdinalIgnoreCase);
            foreach (var doc in documents)
            {
                string context = Path.GetFileName(Path.GetDirectoryName(doc.Path))!;
                foreach (var node in doc.Json["entries"]!.AsArray())
                {
                    if (node?["file"] == null)
                        continue;
                    int id = node["id"]!.GetValue<int>();
                    var definition = definitions.FirstOrDefault(d => d.Game.Equals(game, StringComparison.OrdinalIgnoreCase) &&
                        d.Context == context && d.Command == id);
                    if (definition == null)
                        continue;
                    node["displayName"] = definition.Name;
                    node["nameEvidence"] = definition.Evidence;
                    string source = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(doc.Path)!, node["file"]!.GetValue<string>()));
                    if (!source.StartsWith(Path.GetFullPath(sfx) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("Escaping SFX clip path.");
                    string slug = Regex.Replace(definition.Name.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
                    string target = Path.Combine(Path.GetDirectoryName(source)!, $"{game.ToLowerInvariant()}-{id:X2}-{slug}{Path.GetExtension(source)}");
                    // Several IDs can share one exact payload. Keep one physical name,
                    // but every semantic alias remains in its own manifest entry.
                    moves.TryAdd(source, (target, definition.Name));
                }
            }
            foreach (var (source, move) in moves)
            {
                if (source.Equals(move.Target, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (File.Exists(move.Target))
                    throw new IOException("Semantic audio name collision: " + move.Target);
                File.Move(source, move.Target);
                renamed++;
            }
            foreach (var doc in documents)
            {
                foreach (var node in doc.Json["entries"]!.AsArray())
                {
                    if (node?["file"] == null)
                        continue;
                    string source = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(doc.Path)!, node["file"]!.GetValue<string>()));
                    if (moves.TryGetValue(source, out var move))
                        node["file"] = Path.GetRelativePath(Path.GetDirectoryName(doc.Path)!, move.Target).Replace('\\', '/');
                }
                File.WriteAllText(doc.Path, doc.Json.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
            }
            // Individual manifests follow their audio filenames. A small index preserves
            // resumable lookup by the original encoding key. No duplicate manifests are retained.
            foreach (string sidecar in Directory.EnumerateFiles(sfx, "*.clip.json", SearchOption.AllDirectories).ToArray())
            {
                var node = JsonNode.Parse(File.ReadAllText(sidecar))!;
                string encoded = node["StoredFileName"] is { } stored
                    ? Path.Combine(Path.GetDirectoryName(sidecar)!, stored.GetValue<string>())
                    : sidecar[..^".clip.json".Length];
                if (!moves.TryGetValue(encoded, out var move))
                    continue;
                node["OriginalFileName"] ??= node["DeduplicationKey"]!.GetValue<string>() + Path.GetExtension(move.Target);
                node["OriginalManifestFileName"] ??= node["OriginalFileName"]!.GetValue<string>() + ".clip.json";
                node["StoredFileName"] = Path.GetFileName(move.Target);
                if (node["File"] != null)
                    node["File"] = "../Clips/" + Path.GetFileName(move.Target);
                string target = move.Target + ".clip.json";
                if (!sidecar.Equals(target, StringComparison.OrdinalIgnoreCase) && File.Exists(target))
                    throw new IOException("Semantic manifest name collision: " + target);
                File.WriteAllText(sidecar, node.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
                if (!sidecar.Equals(target, StringComparison.OrdinalIgnoreCase))
                    File.Move(sidecar, target);
            }
            string clips = Path.Combine(sfx, "Clips");
            if (Directory.Exists(clips))
            {
                var index = new SortedDictionary<string, string>(StringComparer.Ordinal);
                foreach (string path in Directory.EnumerateFiles(clips, "*.clip.json"))
                {
                    var node = JsonNode.Parse(File.ReadAllText(path))!;
                    if (node["OriginalFileName"] is { } original)
                        index.Add(original.GetValue<string>(), Path.GetFileName(path));
                }
                File.WriteAllText(Path.Combine(clips, ".clip-index.json"),
                    JsonSerializer.Serialize(index, new JsonSerializerOptions { WriteIndented = true }));
            }
        }
        return renamed;
    }
    /// <summary>Export the stable pre-naming cache filename and current semantic filename.
    /// The encoding key identifies the original file even after several naming passes.</summary>
    public static int WriteRenameMap(string root, string destination)
    {
        root = Path.GetFullPath(root);
        if (!Path.GetExtension(destination).Equals(".json", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("The rename map must use a .json filename.", nameof(destination));
        var records = new List<object>();
        var table = new StringBuilder();
        foreach (string game in new[] { "X1", "X2", "X3" })
        {
            string sfx = Path.Combine(root, game, "Sfx");
            if (!Directory.Exists(sfx))
                continue;
            foreach (string sidecar in Directory.EnumerateFiles(sfx, "*.clip.json", SearchOption.AllDirectories).Order())
            {
                var node = JsonNode.Parse(File.ReadAllText(sidecar))!;
                if (node["StoredFileName"] is not { } stored)
                    continue;
                string filename = stored.GetValue<string>();
                if (filename != Path.GetFileName(filename))
                    throw new InvalidDataException("Invalid named cache filename.");
                string originalName = node["OriginalFileName"]?.GetValue<string>()
                    ?? node["DeduplicationKey"]!.GetValue<string>() + Path.GetExtension(filename);
                string original = Path.Combine(Path.GetDirectoryName(sidecar)!, originalName);
                string renamed = Path.Combine(Path.GetDirectoryName(sidecar)!, filename);
                string expected = node["Sha256"]!.GetValue<string>();
                if (!File.Exists(renamed) || !AudioExport.Hash(renamed).Equals(expected, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Named clip differs from its extraction cache: " + renamed);
                table.AppendLine($"| {game} | `{Path.GetFileName(original)}` | `{filename}` |");
                records.Add(new
                {
                    game,
                    originalFile = Path.GetRelativePath(root, original).Replace('\\', '/'),
                    renamedFile = Path.GetRelativePath(root, renamed).Replace('\\', '/'),
                    originalManifest = Path.GetRelativePath(root, original + ".clip.json").Replace('\\', '/'),
                    renamedManifest = Path.GetRelativePath(root, sidecar).Replace('\\', '/'),
                    sha256 = expected,
                    pcmSha256 = node["PcmSha256"]!.GetValue<string>(),
                    deduplicationKey = node["DeduplicationKey"]!.GetValue<string>()
                });
            }
        }
        File.WriteAllText(destination, JsonSerializer.Serialize(new
        {
            schema = 1,
            scope = "Identified native effects; paths relative to the native audio root. Original filenames are the pre-naming extraction cache identities.",
            regenerate = "AudioExtractor --name-assets <native-root> --name-map <this-file>",
            rules = "AudioExtractor/Data/native-sound-names.json",
            entries = records
        }, new JsonSerializerOptions { WriteIndented = true }) + Environment.NewLine);
        string markdown = "# Native audio filename map\n\n" +
            $"[Machine-readable map]({Path.GetFileName(destination)}) with audio/individual manifest paths, encoded SHA256, PCM SHA256 and encoding keys.\n\n" +
            "Paths are relative to `XSharp/Assets/Sounds/Native`. Rules are versioned in `AudioExtractor/Data/native-sound-names.json`.\n" +
            "Regenerate names and both documentation files with `AudioExtractor --name-assets <native-root> --name-map <this-map.json>`.\n" +
            "`tools/Import-NativeAudio.ps1` updates this map automatically when importing into the native asset directory.\n\n" +
            "Individual manifests follow `<audio filename>.clip.json`; bank-level `manifest.json` files remain command indexes.\n" +
            "The JSON records the original/new manifest paths explicitly. A small `.clip-index.json` retains resumable lookup by the original encoding key; no duplicate hash-named manifests are retained.\n" +
            "Another format, encoder or quality may change original cache filenames; game/context/command rules still reproduce semantic names. Unknown sounds keep their filenames.\n\n" +
            "| Game | Original audio filename | Renamed audio filename |\n| --- | --- | --- |\n" + table +
            $"\nCurrent inventory: {records.Count} renamed audio files and {records.Count} renamed individual manifests.\n";
        File.WriteAllText(Path.ChangeExtension(destination, ".md"), markdown);
        return records.Count;
    }

}
