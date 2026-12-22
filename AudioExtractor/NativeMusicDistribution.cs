using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace XSharp.Tools.Audio;

/// <summary>Regenerable MP3 overlay. Canonical lossless captures and ordinary SFX are never rewritten.</summary>
public static class NativeMusicDistribution
{
    private const string Marker = ".native-music-cache.json";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    // ConvertedFiles counts the MP3s in the whole package, including cache hits.
    public sealed record Result(bool Reused, int ConvertedFiles, long SourceBytes, long Mp3Bytes, int Overrides)
    {
        public int EncodedFiles { get; init; }
    }

    private sealed record Track(string SourceHash, string Settings, string? Sidecar, ExportedAudio Audio);
    private sealed record Cache(string Fingerprint, Result Result, Dictionary<string, string> Outputs,
        Dictionary<string, Track>? Tracks);

    private static string DistributionCode()
    {
        var assembly = typeof(NativeMusicDistribution).Assembly;
        return assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .SingleOrDefault(a => a.Key == "DistributionCode")?.Value ?? AudioExport.Hash(assembly.Location);
    }

    private static string Digest(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

    private static string? Sidecar(string root, string source)
    {
        string path = Path.ChangeExtension(source, ".clip.json");
        if (!File.Exists(path)) path = source + ".clip.json";
        if (!File.Exists(path)) return null;
        CheckPath(root, path);
        return Relative(root, path);
    }

    private static bool SourceMatches(string root, string relative, Track track)
    {
        string source = Safe(root, relative);
        return File.Exists(source) && AudioExport.Hash(source) == track.SourceHash && Sidecar(root, source) == track.Sidecar;
    }

    public static Result Prepare(string sourceRoot, string outputRoot, IEnumerable<string> games,
        bool includeStageMusic, string? ffmpeg = null, int quality = 2)
    {
        sourceRoot = Path.GetFullPath(sourceRoot);
        outputRoot = Path.GetFullPath(outputRoot);
        if (quality is < 0 or > 9) throw new ArgumentOutOfRangeException(nameof(quality));
        if (Inside(sourceRoot, outputRoot) || Inside(outputRoot, sourceRoot))
            throw new ArgumentException("Distribution cache must not overlap canonical assets.");
        string[] selected = games.Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.Ordinal).ToArray();
        if (selected.Length == 0 || selected.Any(g => g is not ("X1" or "X2" or "X3")))
            throw new ArgumentException("Select X1, X2 or X3.", nameof(games));
        var manifests = new List<(string Path, bool Stage, string Game)>();
        foreach (string game in selected)
        {
            string music = Path.Combine(sourceRoot, game, "Music", "manifest.json");
            if (includeStageMusic && File.Exists(music)) manifests.Add((music, true, game));
            string sfx = Path.Combine(sourceRoot, game, "Sfx");
            if (!Directory.Exists(sfx)) continue;
            RejectLink(sfx);
            foreach (string context in Directory.EnumerateDirectories(sfx).Order(StringComparer.Ordinal))
            {
                RejectLink(context);
                string path = Path.Combine(context, "manifest.json");
                if (File.Exists(path)) manifests.Add((path, false, game));
            }
        }
        // Check only approved source paths; no recursive link traversal.
        foreach (var row in manifests) CheckPath(sourceRoot, row.Path);
        string? encoder = null;
        bool needsEncoder = manifests.Any(row => Entries(Read(row.Path)).Any(e => Musical(e, row.Stage, row.Game) &&
            e["file"] is JsonValue file && !Path.GetExtension(file.GetValue<string>()).Equals(".mp3", StringComparison.OrdinalIgnoreCase)));
        if (needsEncoder) encoder = FindEncoder(ffmpeg);
        string encoderHash = encoder == null ? "" : AudioExport.EncoderHash(encoder);
        string conversion = Digest($"mp3-overlay-v2|{DistributionCode()}|{quality}|{encoderHash}");
        string fingerprint = Digest(conversion + "|" + sourceRoot + "|" + string.Join('|',
            manifests.Select(m => Relative(sourceRoot, m.Path) + ":" + AudioExport.Hash(m.Path))));
        Directory.CreateDirectory(Path.GetDirectoryName(outputRoot)!);
        CheckPath(Path.GetDirectoryName(outputRoot)!, outputRoot);
        using var gate = Lock(outputRoot + ".lock");
        Cache? cached = null;
        if (Directory.Exists(outputRoot))
        {
            RejectLink(outputRoot);
            string marker = Path.Combine(outputRoot, Marker);
            if (!File.Exists(marker)) throw new IOException("Refusing to replace an unowned distribution directory.");
            cached = JsonSerializer.Deserialize<Cache>(File.ReadAllText(marker), Json);
            if (cached?.Fingerprint == fingerprint && cached.Tracks is { } inputs &&
                inputs.Count == cached.Result.ConvertedFiles &&
                inputs.All(p => SourceMatches(sourceRoot, p.Key, p.Value)) && cached.Outputs.All(p =>
                File.Exists(Safe(outputRoot, p.Key)) && AudioExport.Hash(Safe(outputRoot, p.Key)) == p.Value))
            {
                ValidateOverrides(sourceRoot, outputRoot, selected);
                return cached.Result with { Reused = true, EncodedFiles = 0 };
            }
        }
        string staging = outputRoot + ".preparing-" + Guid.NewGuid().ToString("N");
        Directory.CreateDirectory(staging);
        var tracks = new Dictionary<string, Track>(StringComparer.OrdinalIgnoreCase);
        int encodedFiles = 0;
        var retainedLengths = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
        var overrides = new SortedSet<string>(StringComparer.Ordinal);
        long sourceBytes = 0, targetBytes = 0;
        try
        {
            foreach (var row in manifests)
            {
                var manifest = Read(row.Path);
                if (manifest["schema"]?.GetValue<int>() != 3 || !string.Equals(manifest["game"]?.GetValue<string>(), row.Game, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Unsupported native manifest: " + row.Path);
                bool changed = false;
                foreach (var entry in Entries(manifest).Where(e => Musical(e, row.Stage, row.Game) && e["file"] != null))
                {
                    int originalRate = entry["sampleRate"]!.GetValue<int>();
                    long originalFrames = entry["audioFrames"]!.GetValue<long>();
                    AudioLoop? originalLoop = entry["loop"]?.Deserialize<AudioLoop>(Json);
                    if (originalRate <= 0 || originalFrames <= 0 || originalLoop is { } l &&
                        (l.StartFrame < 0 || l.EndFrameExclusive <= l.StartFrame || l.EndFrameExclusive > originalFrames))
                        throw new InvalidDataException("Invalid source audio/loop coordinates.");
                    long retainedFrames = originalLoop?.EndFrameExclusive ?? originalFrames;
                    string source = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(row.Path)!, entry["file"]!.GetValue<string>()));
                    CheckPath(Path.Combine(sourceRoot, row.Game), source);
                    if (Path.GetExtension(source).Equals(".mp3", StringComparison.OrdinalIgnoreCase)) continue;
                    string relative = Relative(sourceRoot, source);
                    string targetRelative = Path.ChangeExtension(relative, ".mp3").Replace('\\', '/');
                    string target = Safe(staging, targetRelative);
                    if (!tracks.TryGetValue(relative, out var track))
                    {
                        string sourceHash = AudioExport.Hash(source);
                        if (entry["lossless"]?.GetValue<bool>() != true || sourceHash != entry["sha256"]?.GetValue<string>())
                            throw new InvalidDataException("Distribution requires the verified lossless source: " + source);
                        string pcmHash = entry["pcmSha256"]?.GetValue<string>()
                            ?? throw new InvalidDataException("Missing canonical PCM hash: " + source);
                        string settings = Digest($"{conversion}|{pcmHash}|{originalRate}|{originalFrames}|{JsonSerializer.Serialize(originalLoop, Json)}");
                        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                        ExportedAudio audio;
                        string previousFile = Safe(outputRoot, targetRelative);
                        // Always stage a complete replacement. A bad track cannot affect
                        // its siblings or leave the last good distribution half updated.
                        if (cached?.Tracks?.GetValueOrDefault(relative) is { } old &&
                            old.SourceHash == sourceHash && old.Settings == settings &&
                            cached.Outputs.GetValueOrDefault(targetRelative) == old.Audio.Sha256 &&
                            File.Exists(previousFile) && AudioExport.Hash(previousFile) == old.Audio.Sha256)
                        {
                            File.Copy(previousFile, target);
                            audio = old.Audio;
                        }
                        else
                        {
                            short[] pcm = Decode(encoder!, source, originalRate);
                            if (pcm.LongLength / 2 != originalFrames ||
                                Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(pcm.AsSpan()))) != pcmHash)
                                throw new InvalidDataException("Canonical PCM differs: " + source);
                            if (retainedFrames < originalFrames) pcm = pcm.AsSpan(0, checked((int)(retainedFrames * 2))).ToArray();
                            audio = AudioExport.Write(Path.GetDirectoryName(target)!, Path.GetFileNameWithoutExtension(target), pcm,
                                originalRate, "mp3", encoder, quality, originalLoop);
                            encodedFiles++;
                        }
                        track = new(sourceHash, settings, Sidecar(sourceRoot, source), audio);
                        tracks.Add(relative, track);
                        retainedLengths.Add(source, retainedFrames);
                        sourceBytes += new FileInfo(source).Length;
                        targetBytes += new FileInfo(target).Length;
                        overrides.Add(relative);
                        if (track.Sidecar is { } sidecar)
                        {
                            var metadata = JsonSerializer.SerializeToNode(track.Audio, Json)!.AsObject();
                            metadata["storedFileName"] = Path.GetFileName(target);
                            Write(Safe(staging, Path.ChangeExtension(targetRelative, ".clip.json")), metadata);
                            overrides.Add(sidecar);
                        }
                    }
                    var encoded = track.Audio;
                    var distributedLoop = Rescale(originalLoop, retainedFrames, originalRate, encoded);
                    if (retainedLengths[source] != retainedFrames ||
                        distributedLoop?.StartFrame != encoded.Loop?.StartFrame ||
                        distributedLoop?.EndFrameExclusive != encoded.Loop?.EndFrameExclusive)
                        throw new InvalidDataException("Shared source file has incompatible loop endpoints.");
                    entry["file"] = Path.GetRelativePath(Path.GetDirectoryName(row.Path)!, Safe(sourceRoot, targetRelative)).Replace('\\', '/');
                    entry["sha256"] = encoded.Sha256;
                    entry["audioFrames"] = encoded.AudioFrames;
                    entry["sampleRate"] = encoded.SampleRate;
                    entry["lossless"] = false;
                    entry["sourcePcmSha256"] = entry["pcmSha256"]?.DeepClone();
                    entry["pcmSha256"] = encoded.PcmSha256;
                    entry["sourceAudioFrames"] = retainedFrames;
                    entry["distributionTrimmedSourceFrames"] = originalFrames - retainedFrames;
                    entry["loop"] = JsonSerializer.SerializeToNode(distributedLoop, Json);
                    entry["deduplicationKey"] = encoded.DeduplicationKey;
                    changed = true;
                }
                if (!changed) continue;
                if (row.Stage) manifest["format"] = "mp3";
                manifest["distributionMusicFormat"] = "mp3";
                manifest["mp3Quality"] = quality;
                manifest["distributionEncoderSha256"] = encoderHash;
                manifest["sourceManifestSha256"] = AudioExport.Hash(row.Path);
                string relativeManifest = Relative(sourceRoot, row.Path);
                Write(Safe(staging, relativeManifest), manifest);
                overrides.Add(relativeManifest);
            }
            File.WriteAllLines(Path.Combine(staging, ".source-overrides.txt"), overrides, new UTF8Encoding(false));
            ValidateOverrides(sourceRoot, staging, selected);
            var result = new Result(false, tracks.Count, sourceBytes, targetBytes, overrides.Count) { EncodedFiles = encodedFiles };
            var outputs = Directory.EnumerateFiles(staging, "*", SearchOption.AllDirectories).ToDictionary(p => Relative(staging, p), AudioExport.Hash);
            File.WriteAllText(Path.Combine(staging, Marker), JsonSerializer.Serialize(new Cache(fingerprint, result, outputs, tracks), Json));
            string? previous = null;
            if (Directory.Exists(outputRoot)) { previous = outputRoot + ".previous-" + Guid.NewGuid().ToString("N"); Directory.Move(outputRoot, previous); }
            try { Directory.Move(staging, outputRoot); }
            catch { if (previous != null) Directory.Move(previous, outputRoot); throw; }
            if (previous != null) RemoveOwned(previous, outputRoot + ".previous-");
            return result;
        }
        finally { if (Directory.Exists(staging)) RemoveOwned(staging, outputRoot + ".preparing-", false); }
    }

    private static AudioLoop? Rescale(AudioLoop? loop, long sourceFrames, int rate, ExportedAudio encoded)
    {
        if (loop == null) return null;
        if (rate <= 0) throw new InvalidDataException("Missing source loop sample rate.");
        return loop with
        {
            StartFrame = (long)Math.Round(loop.StartFrame * (double)encoded.SampleRate / rate),
            EndFrameExclusive = loop.EndFrameExclusive == sourceFrames ? encoded.AudioFrames : (long)Math.Round(loop.EndFrameExclusive * (double)encoded.SampleRate / rate),
            PrecisionFrames = (int)Math.Ceiling(loop.PrecisionFrames * (double)encoded.SampleRate / rate)
        };
    }
    private static bool Musical(JsonObject entry, bool stage, string game) => stage ||
        entry["sequence"] is JsonObject && MusicSequence.IsMusicEffect(game.ToLowerInvariant(), checked((byte)entry["id"]!.GetValue<int>()));
    private static IEnumerable<JsonObject> Entries(JsonObject node) => node["entries"]!.AsArray().Select(e => e!.AsObject());
    private static JsonObject Read(string path) => JsonNode.Parse(File.ReadAllText(path))!.AsObject();
    private static void Write(string path, JsonObject node) { Directory.CreateDirectory(Path.GetDirectoryName(path)!); File.WriteAllText(path, node.ToJsonString(Json)); }
    private static string Relative(string root, string path) => Path.GetRelativePath(root, path).Replace('\\', '/');
    private static void ValidateOverrides(string sourceRoot, string cacheRoot, string[] selected)
    {
        foreach (string relative in File.ReadAllLines(Path.Combine(cacheRoot, ".source-overrides.txt")))
        {
            string[] parts = relative.Replace('\\', '/').Split('/');
            if (parts.Length < 2 || parts.Any(p => p is "" or "." or "..") || !selected.Contains(parts[0]) ||
                !File.Exists(Safe(sourceRoot, relative)))
                throw new InvalidDataException("Invalid source override in distribution cache.");
        }
    }
    private static bool Inside(string root, string path) => path.Equals(root, StringComparison.OrdinalIgnoreCase) || path.StartsWith(root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
    private static string Safe(string root, string relative)
    {
        if (Path.IsPathRooted(relative) || relative.Contains('\n') || relative.Contains('\r')) throw new InvalidDataException("Invalid distribution-relative path.");
        string full = Path.GetFullPath(Path.Combine(root, relative)); CheckPath(root, full); return full;
    }
    private static void CheckPath(string root, string path)
    {
        if (!Inside(Path.GetFullPath(root), Path.GetFullPath(path))) throw new InvalidDataException("Asset path escapes its approved root.");
        for (string? p = path; p != null && Inside(root, p); p = Path.GetDirectoryName(p)) if (Path.Exists(p)) RejectLink(p);
    }
    private static void RejectLink(string path) { if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException("Distribution paths must not traverse links."); }
    private static FileStream Lock(string path)
    {
        var watch = Stopwatch.StartNew();
        while (true) { try { return new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None); } catch (IOException) when (watch.Elapsed < TimeSpan.FromSeconds(60)) { Thread.Sleep(100); } }
    }
    private static void RemoveOwned(string path, string prefix, bool marker = true)
    {
        if (!Path.GetFullPath(path).StartsWith(Path.GetFullPath(prefix), StringComparison.OrdinalIgnoreCase) ||
            marker && !File.Exists(Path.Combine(path, Marker))) throw new IOException("Unowned cache deletion rejected.");
        RejectLink(path);
        var stack = new Stack<string>(); stack.Push(path);
        while (stack.Count != 0)
            foreach (string item in Directory.EnumerateFileSystemEntries(stack.Pop()))
            { RejectLink(item); if (Directory.Exists(item)) stack.Push(item); }
        Directory.Delete(path, true);
    }
    private static short[] Decode(string ffmpeg, string path, int rate)
    {
        var start = new ProcessStartInfo(ffmpeg) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (string arg in new[] { "-v", "error", "-nostdin", "-i", path, "-f", "s16le", "-ac", "2", "-ar", rate.ToString(System.Globalization.CultureInfo.InvariantCulture), "-" }) start.ArgumentList.Add(arg);
        using var process = Process.Start(start)!; var error = process.StandardError.ReadToEndAsync();
        using var data = new MemoryStream(); process.StandardOutput.BaseStream.CopyTo(data); process.WaitForExit();
        if (process.ExitCode != 0 || data.Length % 4 != 0) throw new InvalidDataException("Source decode failed: " + error.GetAwaiter().GetResult());
        return MemoryMarshal.Cast<byte, short>(data.ToArray()).ToArray();
    }
    public static string FindEncoder(string? explicitPath = null)
    {
        explicitPath = string.IsNullOrWhiteSpace(explicitPath) ? Environment.GetEnvironmentVariable("XSHARP_FFMPEG") : explicitPath;
        if (!string.IsNullOrWhiteSpace(explicitPath)) return File.Exists(explicitPath) ? Path.GetFullPath(explicitPath) : throw new FileNotFoundException("Configured FFmpeg does not exist.", explicitPath);
        string local = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "XSharp", "AudioExtractor", "ffmpeg");
        if (Directory.Exists(local)) { string? found = Directory.EnumerateFiles(local, "ffmpeg.exe", SearchOption.AllDirectories).FirstOrDefault(); if (found != null) return found; }
        foreach (string folder in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator))
            foreach (string name in new[] { "ffmpeg.exe", "ffmpeg" }) if (File.Exists(Path.Combine(folder, name))) return Path.GetFullPath(Path.Combine(folder, name));
        throw new FileNotFoundException("Provide --ffmpeg or XSHARP_FFMPEG to prepare MP3 music.");
    }
}
