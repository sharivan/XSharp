using System.Text.Json;

namespace XSharp.Tools.Audio;

public static class AssetVerification
{
    public static string Verify(string root, string? ffmpeg, string onlyGame = "")
    {
        root = Path.GetFullPath(root);
        var summaries = new List<object>();
        foreach (string game in new[] { "X1", "X2", "X3" })
        {
            if (onlyGame.Length > 0 && !game.Equals(onlyGame, StringComparison.OrdinalIgnoreCase))
                continue;
            string gamePath = Path.Combine(root, game);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var catalog = JsonSerializer.Deserialize<NativeAudioCatalog>(File.ReadAllText(Path.Combine(gamePath, "source-catalog.json")), options)!;
            VerifyContextAliases(gamePath, catalog);
            string gameId = game.ToLowerInvariant();
            var contexts = new List<(string Path, int[] Ids, int[] Banks, string Kind)> { ("Music", catalog.Songs.Select(s => s.Id).ToArray(), [], "music") };
            contexts.AddRange(catalog.EffectContexts.Select(c => (Path.Combine("Sfx", c.Name), c.Ids, c.Banks, "sfx")));
            string? baseline = null;
            var files = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var music = new HashSet<string>();
            var effects = new HashSet<string>();
            var keys = new Dictionary<string, string>();
            int silent = 0, references = 0, loops = 0, capped = 0, musicCapped = 0;
            foreach (var context in contexts)
            {
                string directory = Path.Combine(gamePath, context.Path);
                using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "manifest.json")));
                var m = doc.RootElement;
                if (m.GetProperty("schema").GetInt32() != 3 || m.GetProperty("romSha1").GetString() != catalog.RomSha1 ||
                    !m.GetProperty("extraBanks").EnumerateArray().Select(v => v.GetInt32()).SequenceEqual(context.Banks) ||
                    !m.GetProperty("entries").EnumerateArray().Select(e => e.GetProperty("id").GetInt32()).SequenceEqual(context.Ids))
                    throw new InvalidDataException("Catalog/manifest mismatch: " + directory);
                string state = m.GetProperty("canonicalStateSha256").GetString()!;
                baseline ??= state;
                if (state != baseline)
                    throw new InvalidDataException("Canonical capture state drift.");
                foreach (var e in m.GetProperty("entries").EnumerateArray())
                {
                    if (context.Kind == "music" || MusicSequence.IsMusicEffect(gameId, e.GetProperty("id").GetByte()))
                        VerifyMusicTiming(e);
                    if (e.GetProperty("file").ValueKind == JsonValueKind.Null)
                    {
                        silent++;
                        continue;
                    }
                    references++;
                    string path = Path.GetFullPath(Path.Combine(directory, e.GetProperty("file").GetString()!));
                    if (!path.StartsWith(gamePath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("Escaping asset path.");
                    if (AudioExport.Hash(path) != e.GetProperty("sha256").GetString())
                        throw new InvalidDataException("Asset checksum mismatch: " + path);
                    string key = context.Kind + ":" + e.GetProperty("deduplicationKey").GetString();
                    if (keys.TryGetValue(key, out var other) && path != other)
                        throw new InvalidDataException("Duplicate stored audio payload.");
                    keys[key] = path;
                    bool loop = e.GetProperty("loop").ValueKind != JsonValueKind.Null;
                    if (loop)
                    {
                        var l = e.GetProperty("loop");
                        long start = l.GetProperty("startFrame").GetInt64(), end = l.GetProperty("endFrameExclusive").GetInt64();
                        if (start < 0 || end <= start || end > e.GetProperty("audioFrames").GetInt64())
                            throw new InvalidDataException("Invalid loop bounds.");
                        if (end != e.GetProperty("audioFrames").GetInt64())
                            throw new InvalidDataException("Music stores repeated cycles after its loop endpoint.");
                        loops++;
                    }
                    if (e.GetProperty("end").GetString() == "duration-limit")
                    {
                        capped++;
                        if (context.Kind == "music")
                            musicCapped++;
                    }
                    if (files.Add(path))
                    {
                        if (string.IsNullOrEmpty(ffmpeg))
                            throw new ArgumentException("--ffmpeg is required for decoded asset verification.");
                        var decoded = AudioExport.Decode(ffmpeg, path);
                        if (decoded.Frames != e.GetProperty("audioFrames").GetInt64() || e.GetProperty("lossless").GetBoolean() && decoded.PcmSha256 != e.GetProperty("pcmSha256").GetString())
                            throw new InvalidDataException("Decoded PCM mismatch: " + path);
                    }
                    (context.Kind == "music" ? music : effects).Add(path);
                }
            }
            var media = Directory.EnumerateFiles(gamePath, "*", SearchOption.AllDirectories).Where(f => new[] { ".wav", ".flac", ".mp3" }.Contains(Path.GetExtension(f).ToLowerInvariant())).ToArray();
            if (media.Any(p => !files.Contains(p)))
                throw new InvalidDataException("Unreferenced audio file.");
            summaries.Add(new
            {
                game,
                musicFiles = music.Count,
                uniqueEffectFiles = effects.Count,
                audioFiles = files.Count,
                bytes = media.Sum(p => new FileInfo(p).Length),
                references,
                silentEntries = silent,
                loopReferences = loops,
                durationLimitedEntries = capped,
                musicDurationLimitedEntries = musicCapped,
                canonicalStateSha256 = baseline,
                decodedPcmAndHashesValid = true
            });
        }
        return JsonSerializer.Serialize(new
        {
            schema = 3,
            games = summaries,
            loopAccuracy = "native sequence ticks mapped to the 512-sample driver update grid; not sample-exact DSP-state recurrence"
        }, new JsonSerializerOptions { WriteIndented = true });
    }

    /// <summary>Check stage and capsule timing from a manifest entry without decoding its audio.</summary>
    public static void VerifyMusicTiming(JsonElement entry)
    {
        const int nativeRate = 32040;
        var id = entry.GetProperty("id").GetInt32();
        InvalidDataException Invalid(string reason) => new($"Invalid music timing for {id:X2}: {reason}.");
        if (entry.GetProperty("end").GetString() == "duration-limit")
            throw Invalid("capture reached its duration limit");

        bool silent = entry.GetProperty("file").ValueKind == JsonValueKind.Null;
        if (!entry.TryGetProperty("sequence", out var source) || source.ValueKind == JsonValueKind.Null)
        {
            if (silent) return;
            throw Invalid("missing sequence");
        }
        var sequence = source.Deserialize<MusicSequence>(JsonSerializerOptions.Web)!;
        if (silent != sequence.Silent)
            throw Invalid("file and sequence disagree on silence");

        var loop = entry.GetProperty("loop");
        if (sequence.PeriodTicks == 0)
        {
            if (loop.ValueKind != JsonValueKind.Null)
                throw Invalid("finite sequence has a loop");
            return;
        }
        if (silent || loop.ValueKind != JsonValueKind.Object || sequence.IntroTicks < 0 || sequence.PeriodTicks < 0 ||
            sequence.EndTicks - sequence.IntroTicks != sequence.PeriodTicks ||
            loop.GetProperty("introTicks").GetInt64() != sequence.IntroTicks ||
            loop.GetProperty("periodTicks").GetInt64() != sequence.PeriodTicks)
            throw Invalid("loop differs from the sequence");

        // Quantize on the original driver's grid before resampling. The loop
        // start uses the nearest sample. The exclusive end includes the last
        // partial interval, even if the file and its tags agree on a longer loop.
        int rate = entry.GetProperty("sampleRate").GetInt32();
        long start = sequence.FrameAt(sequence.IntroTicks, nativeRate);
        long end = sequence.FrameAt(sequence.EndTicks, nativeRate);
        if (rate <= 0 || start >= end ||
            entry.TryGetProperty("sourceAudioFrames", out var retained) && retained.GetInt64() != end)
            throw Invalid("source must retain the intro and one period");

        long expectedEnd = checked((end * rate + nativeRate - 1) / nativeRate);
        if (loop.GetProperty("startFrame").GetInt64() != (long)Math.Round(start * (double)rate / nativeRate) ||
            loop.GetProperty("endFrameExclusive").GetInt64() != expectedEnd ||
            entry.GetProperty("audioFrames").GetInt64() != expectedEnd)
            throw Invalid("sample boundaries differ from one native cycle");
    }

    private static void VerifyContextAliases(string gamePath, NativeAudioCatalog catalog)
    {
        var expected = catalog.EffectContexts.SelectMany(c => c.Aliases.Select(a => (Alias: a, Canonical: c.Name)))
            .ToDictionary(p => p.Alias, p => p.Canonical, StringComparer.OrdinalIgnoreCase);
        string path = Path.Combine(gamePath, "Sfx", "context-aliases.json");
        if (!File.Exists(path))
        {
            if (expected.Count != 0)
                throw new InvalidDataException("Missing native context alias metadata; resume the import with the current extractor.");
            return; // Older catalog captures without aliases remain readable.
        }
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        var root = document.RootElement;
        if (root.GetProperty("schema").GetInt32() != 1 || root.GetProperty("aliases").ValueKind != JsonValueKind.Object)
            throw new InvalidDataException("Invalid native context alias metadata.");
        var actual = root.GetProperty("aliases").EnumerateObject()
            .ToDictionary(p => p.Name, p => p.Value.GetString(), StringComparer.OrdinalIgnoreCase);
        if (actual.Count != expected.Count || expected.Any(p => !actual.TryGetValue(p.Key, out string? target) || target != p.Value))
            throw new InvalidDataException("Native context aliases differ from the source catalog.");
    }
}
