using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Tools.Audio;

try
{
    if (args.Length == 0 || args.Contains("--help"))
    {
        Console.WriteLine("AudioExtractor --rom <ROM> [--catalog | --core <snes9x_libretro.dll> --output <new directory> [--ids 1-176] [--seconds 180] [--boot-frames 240] [--music] [--banks 66,71]]");
        return 0;
    }
    string Option(string key, string? fallback = null)
    {
        int p = Array.IndexOf(args, key);
        return p >= 0 && p + 1 < args.Length ? args[p + 1] : fallback ?? throw new ArgumentException($"Missing {key}");
    }
    string romPath = Path.GetFullPath(Option("--rom"));
    var rom = AudioRom.Read(File.ReadAllBytes(romPath));
    if (args.Contains("--catalog"))
    {
        Console.WriteLine(JsonSerializer.Serialize(rom.Catalog(), new JsonSerializerOptions { WriteIndented = true }));
        return 0;
    }
    string corePath = Path.GetFullPath(Option("--core")), output = Path.GetFullPath(Option("--output"));
    int seconds = int.Parse(Option("--seconds", args.Contains("--music") ? "180" : "10"), CultureInfo.InvariantCulture), boot = int.Parse(Option("--boot-frames", "240"));
    if (seconds is < 1 or > 1800 || boot is < 60 or > 3600)
        throw new ArgumentException("Seconds 1..1800, boot frames 60..3600 required.");
    bool music = args.Contains("--music");
    var ids = new SortedSet<byte>();
    foreach (string piece in Option("--ids", music ? (rom.Game == "x1" ? "16-48" : "16-49") : string.Join(',', rom.Catalog().EffectContexts[0].Ids)).Split(','))
    {
        var ends = piece.Split('-');
        int a = int.Parse(ends[0]), b = ends.Length == 1 ? a : int.Parse(ends[1]);
        if (ends.Length > 2 || a < 0 || b > 255 || a > b)
            throw new ArgumentException("Invalid sound ID range.");
        for (int i = a; i <= b; i++)
            ids.Add((byte)i);
    }
    if (ids.Count == 0)
        throw new ArgumentException("No commands selected.");
    if (Directory.Exists(output) && Directory.EnumerateFileSystemEntries(output).Any())
        throw new IOException("Use an empty output directory.");
    Directory.CreateDirectory(output);
    if (music && ids.Any(id => id < 16 || id > (rom.Game == "x1" ? 48 : 49)))
        throw new ArgumentException("Music ID outside the reviewed game song directory.");
    byte[] banks = Option("--banks", "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(byte.Parse).ToArray();
    using var core = new SnesCore(corePath, rom.HarnessImage(music ? ids.First() : null, banks));
    if (!music)
        for (int i = 0; i < boot; i++)
            core.Run();
    // Validate a quiet, initialized baseline rather than exporting title music under every ID.
    int baselinePeak = 0;
    core.Audio = s => { foreach (short x in s) baselinePeak = Math.Max(baselinePeak, Math.Abs((int)x)); };
    if (!music)
        for (int i = 0; i < 60; i++)
            core.Run();
    core.Audio = null;
    if (!music && baselinePeak > 8)
        throw new InvalidDataException($"Baseline is not silent (peak {baselinePeak}); refusing contaminated extraction.");
    byte[] state = core.Save();
    var entries = new List<object>();
    foreach (byte id in ids)
    {
        if (music)
            core.Reload(rom.HarnessImage(id, banks));
        else
            core.Restore(state);
        var audio = new List<short>();
        int silent = 0;
        bool heard = false;
        core.Audio = s => { audio.AddRange(s); for (int i = 0; i < s.Length; i += 2) { if (Math.Abs((int)s[i]) > 4 || Math.Abs((int)s[i + 1]) > 4) { heard = true; silent = 0; } else silent++; } };
        if (!music)
            rom.Enqueue(core, id);
        int updates = 0;
        string end = "duration-limit";
        for (; updates < (int)Math.Ceiling(seconds * core.Fps); updates++)
        {
            core.Run();
            if (!music && heard && silent >= core.SampleRate)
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
        var pcm = CollectionsMarshal.AsSpan(audio);
        var range = WaveFile.AudibleRange(pcm);
        string? file = null;
        string? sha = null;
        if (range.Length > 0)
        {
            file = $"{rom.Game}-{(music ? "music" : "sfx")}-{id:X2}.wav";
            WaveFile.Write(Path.Combine(output, file), core.SampleRate, pcm.Slice(range.Start * 2, range.Length * 2));
            sha = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(output, file))));
        }
        if (range.Length == 0)
            end = "no-audio";
        entries.Add(new
        {
            id = (int)id,
            hex = id.ToString("X2"),
            file,
            sha256 = sha,
            end,
            leadingTrimFrames = range.Start,
            audioFrames = range.Length
        });
        Console.WriteLine($"{rom.Game} {id:X2}: {file ?? end}");
    }
    File.WriteAllText(Path.Combine(output, "manifest.json"), JsonSerializer.Serialize(new
    {
        schema = 1,
        game = rom.Game,
        romSha1 = rom.Sha1,
        coreSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(corePath))),
        coreName = core.Name,
        coreVersion = core.Version,
        coreSampleRate = core.SampleRate,
        coreFps = core.Fps,
        seconds,
        bootFrames = music ? 0 : boot,
        extraBanks = banks.Select(bank => (int)bank).ToArray(),
        baselinePeak,
        enqueueFileOffset = rom.EnqueueOffset,
        writeIndex = rom.WriteIndex,
        readIndex = rom.ReadIndex,
        queue = rom.Queue,
        format = "PCM16 stereo WAV",
        kind = music ? "music" : "sfx",
        loopPointsDetected = false,
        scope = "Command candidates rendered through native driver; control IDs and silence are not named tracks. Duration-limited recordings may truncate looping music. In-memory initial game task replaced by native driver/bank/song bootstrap and frame-yield loop to suppress game requests; source ROM untouched.",
        entries
    }, new JsonSerializerOptions { WriteIndented = true }));
    return 0;
}
catch (Exception e) { Console.Error.WriteLine(e.Message); return 1; }
