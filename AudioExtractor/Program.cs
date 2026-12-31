using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Levels;
using XSharp.Tools.Audio;

try
{
    string Option(string key, string? fallback = null)
    {
        int p = Array.IndexOf(args, key);
        return p >= 0 && p + 1 < args.Length ? args[p + 1] : fallback ?? throw new ArgumentException($"Missing {key}");
    }
    var json = new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase, PropertyNameCaseInsensitive = true };
    if (args.Length == 0 || args.Contains("--help"))
    {
        Console.WriteLine("AudioExtractor --rom <ROM> [--catalog | --core <DLL> --output <empty directory> [--music] [--format wav|flac|mp3] [--ffmpeg <exe>] [--mp3-quality 0..9] [--ids <decimal IDs>] [--seconds <cap>] [--clip-store <shared SFX directory>]]\nAudioExtractor --rom <ROM> --core <DLL> --probe-sfx <decimal ID> [--context Common|Song-15] [--repeat-every 8] [--repeat-count 8] [--probe-frames 180] [--report <JSON>]\nMusic defaults to intro + one native sequence cycle; --no-loop-trim restores duration mode.\nAudioExtractor --verify-assets <root> [--ffmpeg <exe>] [--report <JSON>] [--game X1|X2|X3]\nAudioExtractor --name-assets <root> [--name-map <JSON>] (rename identified SFX and update manifest/cache references)");
        Console.WriteLine("AudioExtractor --rom <ROM> --analyze-music [--report <JSON>] (static native voice/tempo/loop analysis; no core required)");
        Console.WriteLine("AudioExtractor --prepare-distribution <lossless-root> --output <owned-cache> [--games X1,X2,X3] [--effects-only] [--ffmpeg <exe>] [--mp3-quality 2] (MP3 music overlay; preserves source assets and ordinary effects)");
        Console.WriteLine("AudioExtractor --rom <ROM> --core <DLL> --probe-music <decimal ID> [--probe-frames 5500] [--report <JSON>] (muted original-driver cursor/control observations)");
        Console.WriteLine("AudioExtractor --rom <ROM> --analyze-effect <decimal ID> [--report <JSON>]\nReviewed X2/X3 effect5B uses its native sequence loop and --effect-sequence-seconds cap (default1800), independently of the short --seconds effect cap.");
        return 0;
    }
    string? encoder = Option("--ffmpeg", Environment.GetEnvironmentVariable("XSHARP_FFMPEG") ?? "");
    if (args.Contains("--prepare-distribution"))
    {
        var result = NativeMusicDistribution.Prepare(Option("--prepare-distribution"), Option("--output"),
            Option("--games", "X1,X2,X3").Split(',', StringSplitOptions.RemoveEmptyEntries),
            !args.Contains("--effects-only"), encoder, int.Parse(Option("--mp3-quality", "2"), CultureInfo.InvariantCulture));
        Console.WriteLine(JsonSerializer.Serialize(result, json));
        return 0;
    }
    if (args.Contains("--name-assets"))
    {
        string nativeRoot = Option("--name-assets");
        int renamed = NativeSoundNames.Apply(nativeRoot);
        string map = Option("--name-map", Path.Combine(nativeRoot, "sound-renames.json"));
        int documented = NativeSoundNames.WriteRenameMap(nativeRoot, map);
        Console.WriteLine($"Renamed {renamed} identified native clips; documented {documented} original/new filenames in {map}. Manifests and cache references updated.");
        return 0;
    }
    if (args.Contains("--verify-assets"))
    {
        string report = AssetVerification.Verify(Option("--verify-assets"), encoder, Option("--game", ""));
        Console.WriteLine(report);
        string path = Option("--report", "");
        if (path.Length > 0)
            File.WriteAllText(path, report);
        return 0;
    }
    var rom = AudioRom.Read(File.ReadAllBytes(Option("--rom")));
    var catalog = rom.Catalog();
    if (args.Contains("--catalog"))
    {
        Console.WriteLine(JsonSerializer.Serialize(catalog, json));
        return 0;
    }
    if (args.Contains("--analyze-effect"))
    {
        byte command = byte.Parse(Option("--analyze-effect"), CultureInfo.InvariantCulture);
        var sequence = MusicSequence.ReadEffect(rom, command, []);
        string report = JsonSerializer.Serialize(new { game = rom.Game, romSha1 = rom.Sha1, command,
            seconds = sequence.FrameAt(sequence.EndTicks, 32040) / 32040.0, sequence }, json);
        Console.WriteLine(report);
        string path = Option("--report", "");
        if (path.Length > 0) File.WriteAllText(path, report);
        return 0;
    }
    if (args.Contains("--analyze-music"))
    {
        const int rate = 32040;
        string report = JsonSerializer.Serialize(new { schema = 1, game = rom.Game, romSha1 = rom.Sha1,
            sampleRate = rate, timing = "native sequence estimate; not decoded PCM or DSP recurrence",
            entries = catalog.Songs.Select(song => { var sequence = MusicSequence.Read(rom, song.Id);
                return new { id = song.Id, estimatedSequenceSeconds = sequence.Silent ? 0 : sequence.FrameAt(sequence.EndTicks, rate) / (double)rate, sequence }; }) }, json);
        Console.WriteLine(report);
        string path = Option("--report", "");
        if (path.Length > 0) File.WriteAllText(path, report);
        return 0;
    }
    if (args.Contains("--probe-music"))
    {
        var result = NativeMusicLoopProbe.Run(rom, Path.GetFullPath(Option("--core")),
            byte.Parse(Option("--probe-music"), CultureInfo.InvariantCulture),
            int.Parse(Option("--probe-frames", "5500"), CultureInfo.InvariantCulture));
        string report = JsonSerializer.Serialize(result, json);
        Console.WriteLine(report);
        string path = Option("--report", "");
        if (path.Length > 0) File.WriteAllText(path, report);
        return result.ControlStable ? 0 : 2;
    }
    if (args.Contains("--probe-capsule-fade"))
    {
        var result = NativeCapsuleFadeProbe.Run(rom, Path.GetFullPath(Option("--core")));
        string report = JsonSerializer.Serialize(result, json);
        string path = Option("--report", "");
        if (path.Length > 0) File.WriteAllText(path, report);
        Console.WriteLine($"Original {result.Game} music fade restored full volume at frame {result.FirstFullVolumeFrame}, requested at {result.FadeInFrame}.");
        return 0;
    }
    if (args.Contains("--probe-sfx"))
    {
        var result = NativeSoundRepeatProbe.Run(rom, Path.GetFullPath(Option("--core")), Option("--context", "Common"),
            byte.Parse(Option("--probe-sfx"), CultureInfo.InvariantCulture), int.Parse(Option("--repeat-every", "8"), CultureInfo.InvariantCulture),
            int.Parse(Option("--repeat-count", "8"), CultureInfo.InvariantCulture), int.Parse(Option("--probe-frames", "180"), CultureInfo.InvariantCulture));
        string report = JsonSerializer.Serialize(result, json);
        Console.WriteLine(report);
        string path = Option("--report", "");
        if (path.Length > 0)
            File.WriteAllText(path, report);
        return 0;
    }
    string corePath = Path.GetFullPath(Option("--core")), output = Path.GetFullPath(Option("--output"));
    bool music = args.Contains("--music"), trimLoop = !args.Contains("--no-loop-trim");
    int seconds = int.Parse(Option("--seconds", music ? "1800" : "10"), CultureInfo.InvariantCulture);
    int effectSequenceSeconds = int.Parse(Option("--effect-sequence-seconds", "1800"), CultureInfo.InvariantCulture);
    int boot = int.Parse(Option("--boot-frames", "240")), quality = int.Parse(Option("--mp3-quality", "2"));
    string format = Option("--format", "wav").ToLowerInvariant();
    if (seconds is < 1 or > 1800 || effectSequenceSeconds is < 1 or > 1800 || boot is < 60 or > 3600 || quality is < 0 or > 9 || format is not ("wav" or "flac" or "mp3"))
        throw new ArgumentException("Invalid duration, initialization, quality or format.");
    if (format != "wav" && (encoder == null || !File.Exists(encoder)))
        throw new ArgumentException("Compressed output needs --ffmpeg.");
    if (Directory.Exists(output) && Directory.EnumerateFileSystemEntries(output).Any())
        throw new IOException("Use an empty output directory.");
    Directory.CreateDirectory(output);
    var ids = new SortedSet<byte>();
    foreach (string piece in Option("--ids", music ? (rom.Game == "x1" ? "16-48" : "16-49") : string.Join(',', catalog.EffectContexts[0].Ids)).Split(','))
    {
        var ends = piece.Split('-');
        int a = int.Parse(ends[0]), b = ends.Length == 1 ? a : int.Parse(ends[1]);
        if (ends.Length > 2 || a < 0 || b > 255 || a > b)
            throw new ArgumentException("Invalid ID range.");
        for (int i = a; i <= b; i++)
            ids.Add((byte) i);
    }
    if (ids.Count == 0 || music && ids.Any(id => id < 16 || id > (rom.Game == "x1" ? 48 : 49)))
        throw new ArgumentException("Invalid selected music IDs.");
    byte[] banks = Option("--banks", "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(byte.Parse).ToArray();
    string pool = Option("--clip-store", "");
    if (music && pool.Length > 0)
        throw new ArgumentException("--clip-store is for SFX only.");
    using var core = new SnesCore(corePath, rom.HarnessImage(null));
    for (int i = 0; i < boot; i++)
        core.Run();
    int peak = 0;
    core.Audio = s => { foreach (short x in s) peak = Math.Max(peak, Math.Abs((int) x)); };
    for (int i = 0; i < 60; i++)
        core.Run();
    core.Audio = null;
    if (peak > 8)
        throw new InvalidDataException("Initialization is not quiet.");
    byte[] baseline = core.Save();
    string baselineHash = Convert.ToHexString(SHA256.HashData(baseline));
    int resourceStart = rom.ReadBank((byte) (rom.Game == "x1" ? 0x10 : 0x11))[0].Target;
    var common = rom.ReadBank(1).Concat(rom.ReadBank(2)).ToArray();
    var entries = new List<object>();
    var exportedMusic = new Dictionary<string, ExportedAudio>();
    foreach (byte id in ids)
    {
        MusicSequence? sequence = music ? MusicSequence.Read(rom, id) :
            MusicSequence.IsMusicEffect(rom.Game, id) ? MusicSequence.ReadEffect(rom, id, banks) : null;
        var selected = music ? catalog.Songs.Single(s => s.Id == id).CaptureBanks(rom.Game).Concat(banks).ToArray() : banks;
        var resources = selected.SelectMany(bank => rom.ReadBank(bank));
        if (music && !sequence!.Silent)
            resources = resources.Concat(rom.ReadBank((byte) sequence.Sequence));
        byte[] state = SnesAudioState.WithResources(baseline, common, resources, resourceStart);
        core.Restore(state);
        var audio = new List<short>();
        int silent = 0;
        bool heard = false;
        core.Audio = s => { audio.AddRange(s); for (int i = 0; i < s.Length; i += 2) { if (Math.Abs((int) s[i]) > 4 || Math.Abs((int) s[i + 1]) > 4) { heard = true; silent = 0; } else silent++; } };
        long plannedEnd = sequence == null || sequence.Silent ? 0 : sequence.FrameAt(sequence.EndTicks, core.SampleRate);
        double budget = sequence != null && trimLoop ? sequence.Silent ? 0 : Math.Min(music ? seconds : effectSequenceSeconds,
            plannedEnd / (double) core.SampleRate + (sequence.PeriodTicks > 0 ? 2 : 10)) : seconds;
        if (!(music && sequence!.Silent))
            rom.Enqueue(core, music ? (byte) 0xFB : id);
        string end = "duration-limit";
        for (int updates = 0; updates < (int) Math.Ceiling(budget * core.Fps); updates++)
        {
            core.Run();
            bool allowSilence = sequence == null || sequence.PeriodTicks == 0 && audio.Count / 2 > plannedEnd + core.SampleRate;
            if (allowSilence && heard && silent >= core.SampleRate)
            {
                end = "silence";
                break;
            }
            if (!music && !heard && updates > core.Fps * 3)
            {
                end = "no-audio";
                break;
            }
        }
        core.Audio = null;
        var range = WaveFile.AudibleRange(CollectionsMarshal.AsSpan(audio));
        int first = range.Start, length = range.Length;
        AudioLoop? loop = null;
        if (sequence != null && range.Length > 0 && trimLoop)
        {
            int origin = sequence.CaptureOrigin(first, core.SampleRate);
            if (sequence.PeriodTicks > 0 && origin + plannedEnd <= audio.Count / 2)
            {
                first = origin;
                length = checked((int) plannedEnd);
                loop = new(sequence.FrameAt(sequence.IntroTicks, core.SampleRate), plannedEnd,
                    sequence.IntroTicks, sequence.PeriodTicks, (int) Math.Ceiling(512.0 * core.SampleRate / 32040));
                end = "native-sequence-loop";
            }
            else if (sequence.PeriodTicks == 0 && audio.Count / 2 >= origin + plannedEnd)
                end = "native-sequence-end";
        }
        ExportedAudio? exported = null;
        if (length > 0)
        {
            short[] pcm = CollectionsMarshal.AsSpan(audio).Slice(first * 2, length * 2).ToArray();
            // Reuse equal music after canonical start/timing, regardless of preset ID.
            string musicKey = Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(pcm.AsSpan()))) + $"|{loop?.StartFrame}|{loop?.EndFrameExclusive}";
            if (music && exportedMusic.TryGetValue(musicKey, out var previous))
                exported = previous;
            else
            {
                string stem = music ? NativeStageMusic.Stem(rom.Game, id) : $"{rom.Game}-sfx-{id:X2}";
                exported = AudioExport.Write(output, stem, pcm, core.SampleRate,
                    format, encoder, quality, loop, pool.Length == 0 ? null : pool);
                if (music)
                    exportedMusic[musicKey] = exported;
            }
        }
        else
            end = "no-audio";
        entries.Add(new
        {
            id = (int) id,
            hex = id.ToString("X2"),
            file = exported?.File,
            sha256 = exported?.Sha256,
            pcmSha256 = exported?.PcmSha256,
            audioFrames = exported?.AudioFrames ?? 0,
            sampleRate = exported?.SampleRate ?? core.SampleRate,
            loop = exported?.Loop,
            deduplicationKey = exported?.DeduplicationKey,
            lossless = exported?.Lossless ?? format != "mp3",
            end,
            leadingTrimFrames = first,
            sourceAudioFrames = length,
            captureBanks = music ? selected.Select(bank => (int) bank).ToArray() : null,
            sequence
        });
        Console.WriteLine($"{rom.Game} {id:X2}: {exported?.File ?? end}");
    }
    File.WriteAllText(Path.Combine(output, "manifest.json"), JsonSerializer.Serialize(new
    {
        schema = 3,
        game = rom.Game,
        romSha1 = rom.Sha1,
        coreSha256 = AudioExport.Hash(corePath),
        coreName = core.Name,
        coreVersion = core.Version,
        coreSampleRate = core.SampleRate,
        coreFps = core.Fps,
        seconds,
        effectSequenceSeconds,
        bootFrames = boot,
        extraBanks = banks.Select(b => (int) b).ToArray(),
        baselinePeak = peak,
        captureProfile = music ? "canonical-music-v1" : SnesAudioState.CaptureProfile,
        canonicalStateSha256 = baselineHash,
        format,
        mp3Quality = quality,
        encoderSha256 = format == "wav" ? null : AudioExport.EncoderHash(encoder!),
        loopPolicy = trimLoop ? "intro-and-one-native-control-flow-cycle" : "duration",
        loopPrecision = "native sequencer update grid; first audible onset; not sample-exact DSP-state recurrence",
        entries
    }, json));
    return 0;
}
catch (Exception e) { Console.Error.WriteLine(e.Message); return 1; }
