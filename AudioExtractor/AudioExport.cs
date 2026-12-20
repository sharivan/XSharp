using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;

namespace XSharp.Tools.Audio;

public sealed record AudioLoop(long StartFrame, long EndFrameExclusive, long IntroTicks, long PeriodTicks,
    int PrecisionFrames, string Method = "native-sequence-rhythm; timer-grid; first-audible alignment");
public sealed record ExportedAudio(string File, string Sha256, string PcmSha256, long AudioFrames, int SampleRate,
    AudioLoop? Loop, string DeduplicationKey, bool Lossless);

public static class AudioExport
{
    static readonly Dictionary<string, string> Encoders = new(StringComparer.OrdinalIgnoreCase);
    public static string EncoderHash(string path)
    {
        path = Path.GetFullPath(path);
        if (!Encoders.TryGetValue(path, out string? hash))
            Encoders[path] = hash = Hash(path);
        return hash;
    }
    public static ExportedAudio Write(string output, string name, short[] pcm, int rate, string format,
        string? ffmpeg, int quality, AudioLoop? loop, string? clipStore = null)
    {
        if (format is not ("wav" or "flac" or "mp3"))
            throw new ArgumentException("Format must be wav, flac or mp3.");
        string pcmHash = Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(pcm.AsSpan())));
        int exportedRate = format == "mp3" ? 44100 : rate;
        AudioLoop? exportedLoop = loop == null ? null : loop with
        {
            StartFrame = (long) Math.Round(loop.StartFrame * (double) exportedRate / rate),
            // The resampler emits the last partial interval. Compute the EOF mark
            // before writing ID3 and the cache key, not only in the manifest.
            EndFrameExclusive = format == "mp3" && loop.EndFrameExclusive == pcm.LongLength / 2
                ? (loop.EndFrameExclusive * exportedRate + rate - 1) / rate
                : (long) Math.Round(loop.EndFrameExclusive * (double) exportedRate / rate),
            PrecisionFrames = (int) Math.Ceiling(loop.PrecisionFrames * (double) exportedRate / rate)
        };
        string key = Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(
            $"audio-v3|{pcmHash}|{rate}|{format}|{quality}|{(format == "wav" ? "" : EncoderHash(ffmpeg!))}|{exportedLoop?.StartFrame}|{exportedLoop?.EndFrameExclusive}"))).ToLowerInvariant();
        string directory = clipStore ?? output;
        Directory.CreateDirectory(directory);
        string file = Path.Combine(directory, (clipStore == null ? name : key) + "." + format);
        string sidecar = file + ".clip.json";
        if (clipStore != null && !File.Exists(sidecar))
        {
            string index = Path.Combine(directory, ".clip-index.json");
            if (File.Exists(index))
            {
                using var names = JsonDocument.Parse(File.ReadAllText(index));
                if (names.RootElement.TryGetProperty(Path.GetFileName(file), out var entry))
                {
                    string indexed = entry.GetString()!;
                    if (indexed != Path.GetFileName(indexed))
                        throw new InvalidDataException("Invalid cache manifest filename.");
                    sidecar = Path.Combine(directory, indexed);
                    if (!File.Exists(sidecar))
                        throw new InvalidDataException("Missing named cache manifest.");
                }
            }
        }
        if (clipStore != null && File.Exists(sidecar))
        {
            using var stored = JsonDocument.Parse(File.ReadAllText(sidecar));
            if (stored.RootElement.TryGetProperty("StoredFileName", out var named))
            {
                string filename = named.GetString()!;
                if (filename != Path.GetFileName(filename))
                    throw new InvalidDataException("Invalid cached sound filename.");
                file = Path.Combine(directory, filename);
            }
            var cached = JsonSerializer.Deserialize<ExportedAudio>(File.ReadAllText(sidecar))!;
            if (cached.DeduplicationKey != key || cached.PcmSha256 != pcmHash || cached.Sha256 != Hash(file))
                throw new InvalidDataException("Corrupted shared audio clip.");
            return cached with
            {
                File = Path.GetRelativePath(output, file).Replace('\\', '/')
            };
        }
        if (File.Exists(file))
            throw new IOException("Audio output already exists without a valid cache record.");
        if (format == "wav")
            WaveFile.Write(file, rate, pcm, loop);
        else
        {
            if (string.IsNullOrWhiteSpace(ffmpeg) || !File.Exists(ffmpeg))
                throw new FileNotFoundException("Provide --ffmpeg for compressed audio output.");
            string temporary = Path.Combine(Path.GetTempPath(), "xsharp-audio-" + Guid.NewGuid().ToString("N") + ".wav");
            try
            {
                WaveFile.Write(temporary, rate, pcm);
                var args = new List<string> { "-v", "error", "-n", "-i", temporary, "-map_metadata", "-1", "-vn" };
                if (format == "flac")
                    args.AddRange(["-c:a", "flac", "-compression_level", "8"]);
                else
                    args.AddRange(["-c:a", "libmp3lame", "-q:a", quality.ToString(), "-ar", "44100"]);
                if (exportedLoop != null)
                    args.AddRange(["-metadata", $"LOOPSTART={exportedLoop.StartFrame}", "-metadata", $"LOOPEND={exportedLoop.EndFrameExclusive}"]);
                args.Add(file);
                Run(ffmpeg, args);
            }
            finally { File.Delete(temporary); }
        }
        long frames = pcm.LongLength / 2;
        if (format == "mp3")
        {
            frames = Decode(ffmpeg!, file).Frames;
            if (exportedLoop != null && loop!.EndFrameExclusive == pcm.LongLength / 2 &&
                exportedLoop.EndFrameExclusive != frames)
                throw new InvalidDataException($"Encoded MP3 length {frames} disagrees with LOOPEND {exportedLoop.EndFrameExclusive} for {name}.");
        }
        var result = new ExportedAudio(Path.GetRelativePath(output, file).Replace('\\', '/'), Hash(file), pcmHash,
            frames, exportedRate, exportedLoop, key, format != "mp3");
        if (clipStore != null)
            File.WriteAllText(sidecar, JsonSerializer.Serialize(result));
        return result;
    }

    public static string Hash(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream));
    }
    public static void Run(string exe, IEnumerable<string> arguments)
    {
        var start = new ProcessStartInfo(exe) { UseShellExecute = false, RedirectStandardError = true, CreateNoWindow = true };
        foreach (string arg in arguments)
            start.ArgumentList.Add(arg);
        using var p = Process.Start(start) ?? throw new IOException("Cannot start audio encoder.");
        string error = p.StandardError.ReadToEnd();
        p.WaitForExit();
        if (p.ExitCode != 0)
            throw new IOException("Audio encoder failed: " + error);
    }
    public static (long Frames, string PcmSha256) Decode(string exe, string file)
    {
        var start = new ProcessStartInfo(exe) { UseShellExecute = false, RedirectStandardError = true, RedirectStandardOutput = true, CreateNoWindow = true };
        foreach (string arg in new[] { "-v", "error", "-i", file, "-f", "s16le", "-ac", "2", "-" })
            start.ArgumentList.Add(arg);
        using var p = Process.Start(start) ?? throw new IOException("Cannot start decoder.");
        var error = p.StandardError.ReadToEndAsync();
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        byte[] buffer = new byte[65536];
        long bytes = 0;
        int read;
        while ((read = p.StandardOutput.BaseStream.Read(buffer)) > 0)
        {
            hash.AppendData(buffer, 0, read);
            bytes += read;
        }
        p.WaitForExit();
        if (p.ExitCode != 0 || bytes % 4 != 0)
            throw new IOException("Audio decode failed: " + error.GetAwaiter().GetResult());
        return (bytes / 4, Convert.ToHexString(hash.GetHashAndReset()));
    }
}
