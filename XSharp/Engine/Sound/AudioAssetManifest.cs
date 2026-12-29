using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;

namespace XSharp.Engine.Sound;

/// <summary>Loop coordinates are decoded PCM frames, with an exclusive end.</summary>
public sealed record SoundLoop(long StartFrame, long EndFrameExclusive, int PrecisionFrames = 0);

/// <summary>Playback data only: loading audio never requires a ROM or the extractor.</summary>
public sealed record AudioAssetMetadata(int Id, string FilePath, int SampleRate, long AudioFrames,
    SoundLoop Loop, bool Lossless, string PcmSha256, string Sha256)
{
    /// <summary>The effect capture retains the original driver mix without loudness normalization.</summary>
    public bool PreservesApuMix { get; init; }

    public void Validate(IWaveStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        if (stream.SampleRate != SampleRate || stream.BlockAlign <= 0 ||
            stream.Length % stream.BlockAlign != 0 || stream.Length / stream.BlockAlign != AudioFrames)
            throw new InvalidDataException($"Decoded audio does not match its manifest: {FilePath}");
    }

    public (long Stop, long Loop) GetByteRange(IWaveStream stream)
    {
        Validate(stream);
        return Loop == null ? (stream.Length, -1) :
            (checked(Loop.EndFrameExclusive * stream.BlockAlign), checked(Loop.StartFrame * stream.BlockAlign));
    }

    /// <summary>Validate once when caching, never on an audio callback or at a loop boundary.</summary>
    public void ValidateContent(IWaveStream stream, Func<string, Stream> openRead = null)
    {
        Validate(stream);
        using (var file = (openRead ?? File.OpenRead)(FilePath))
            if (!string.Equals(Convert.ToHexString(SHA256.HashData(file)), Sha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Audio file checksum differs from its manifest.");
        if (!Lossless)
            return;
        lock (stream)
        {
            long saved = stream.Position;
            try
            {
                stream.Position = 0;
                using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
                byte[] buffer = new byte[65536 - 65536 % stream.BlockAlign];
                int n;
                while ((n = stream.Read(buffer, 0, buffer.Length)) > 0)
                    hash.AppendData(buffer, 0, n);
                if (!string.Equals(Convert.ToHexString(hash.GetHashAndReset()), PcmSha256, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Lossless decoded PCM differs from its manifest.");
            }
            finally { stream.Position = saved; }
        }
    }
}

/// <summary>Reader for schema-3 AudioExtractor manifests. Aliases retain their native IDs.</summary>
public sealed class AudioAssetManifest
{
    private readonly Dictionary<int, AudioAssetMetadata> entries;
    public IReadOnlyDictionary<int, AudioAssetMetadata> Entries => entries;

    private AudioAssetManifest(Dictionary<int, AudioAssetMetadata> entries) => this.entries = entries;

    public AudioAssetMetadata GetEntry(int id)
    {
        return entries.TryGetValue(id, out var entry) ? entry
        : throw new KeyNotFoundException($"Manifest has no audible entry with ID {id}.");
    }

    public static AudioAssetManifest Load(string path, Func<string, Stream> openRead = null)
    {
        path = Path.GetFullPath(path);
        using var input = (openRead ?? File.OpenRead)(path);
        using var document = JsonDocument.Parse(input);
        var root = document.RootElement;
        if (root.GetProperty("schema").GetInt32() != 3)
            throw new InvalidDataException("Unsupported audio manifest schema; regenerate with AudioExtractor schema 3.");
        bool preservesMix = root.TryGetProperty("captureProfile", out var profile)
            && profile.ValueKind == JsonValueKind.String && profile.ValueEquals("canonical-apu-v1");
        var result = new Dictionary<int, AudioAssetMetadata>();
        var ids = new HashSet<int>();
        foreach (var entry in root.GetProperty("entries").EnumerateArray())
        {
            int id = entry.GetProperty("id").GetInt32();
            if (!ids.Add(id))
                throw new InvalidDataException("Duplicate native audio ID.");
            if (entry.GetProperty("file").ValueKind == JsonValueKind.Null)
                continue;
            string relative = entry.GetProperty("file").GetString();
            if (string.IsNullOrWhiteSpace(relative) || Path.IsPathRooted(relative))
                throw new InvalidDataException("Audio manifest filenames must be relative.");
            string file = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path), relative));
            string extension = Path.GetExtension(file).ToLowerInvariant();
            if (extension is not (".wav" or ".flac" or ".mp3"))
                throw new InvalidDataException("Unsupported manifest audio format.");
            int rate = entry.GetProperty("sampleRate").GetInt32();
            long frames = entry.GetProperty("audioFrames").GetInt64();
            if (rate <= 0 || frames <= 0)
                throw new InvalidDataException("Invalid audio rate or length.");
            SoundLoop loop = null;
            if (entry.TryGetProperty("loop", out var l) && l.ValueKind != JsonValueKind.Null)
            {
                loop = new(l.GetProperty("startFrame").GetInt64(), l.GetProperty("endFrameExclusive").GetInt64(),
                    l.TryGetProperty("precisionFrames", out var precision) ? precision.GetInt32() : 0);
                if (loop.StartFrame < 0 || loop.EndFrameExclusive <= loop.StartFrame ||
                    loop.EndFrameExclusive > frames || loop.PrecisionFrames < 0)
                    throw new InvalidDataException("Invalid audio loop bounds.");
            }
            var metadata = new AudioAssetMetadata(id, file, rate, frames, loop,
                entry.GetProperty("lossless").GetBoolean(), entry.GetProperty("pcmSha256").GetString(),
                entry.GetProperty("sha256").GetString()) { PreservesApuMix = preservesMix };
            var alias = result.Values.FirstOrDefault(e => string.Equals(e.FilePath, file, StringComparison.OrdinalIgnoreCase));
            if (alias != null && alias with
            {
                Id = id
            } != metadata)
                throw new InvalidDataException("Conflicting metadata for an audio alias.");
            result.Add(id, metadata);
        }
        return new(result);
    }

    public static AudioAssetMetadata FindForFile(string file, Func<string, Stream> openRead = null, Func<string, bool> exists = null)
    {
        file = Path.GetFullPath(file);
        string manifest = Path.Combine(Path.GetDirectoryName(file), "manifest.json");
        return (exists ?? File.Exists)(manifest) ? Load(manifest, openRead).entries.Values.FirstOrDefault(e =>
            string.Equals(e.FilePath, file, StringComparison.OrdinalIgnoreCase)) : null;
    }
}
