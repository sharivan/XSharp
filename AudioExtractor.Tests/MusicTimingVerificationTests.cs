using System.Text.Json;
using XSharp.Tools.Audio;
using Xunit;

namespace AudioExtractor.Tests;

public sealed class MusicTimingVerificationTests
{
    private sealed class InstalledTimingAttribute : FactAttribute
    {
        public InstalledTimingAttribute()
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_AUDIO")) ||
                string.IsNullOrEmpty(Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_DISTRIBUTION_HOST")))
                Skip = "Set XSHARP_TEST_NATIVE_AUDIO and XSHARP_TEST_NATIVE_DISTRIBUTION_HOST for manifest checks.";
        }
    }

    [InstalledTiming]
    public void NativeAndDistributedManifestsRetainOnePeriodIncludingCapsules()
    {
        string source = Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_AUDIO")!;
        string host = Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_DISTRIBUTION_HOST")!;
        foreach (string root in new[] { source, Path.Combine(host, "Assets", "Sounds", "Native") })
        foreach (string game in new[] { "X1", "X2", "X3" })
        {
            string directory = Path.Combine(root, game);
            using var music = Read(Path.Combine(directory, "Music", "manifest.json"));
            int loops = 0;
            foreach (var item in music.RootElement.GetProperty("entries").EnumerateArray())
            {
                AssetVerification.VerifyMusicTiming(item);
                if (item.GetProperty("loop").ValueKind == JsonValueKind.Object) loops++;
            }
            Assert.Equal(game switch { "X1" => 27, "X2" => 26, _ => 29 }, loops);

            using var effects = Read(Path.Combine(directory, "Sfx", "Common", "manifest.json"));
            var theme = Assert.Single(effects.RootElement.GetProperty("entries").EnumerateArray(),
                entry => entry.GetProperty("id").GetInt32() == (game == "X1" ? 0xAE : 0x5B));
            AssetVerification.VerifyMusicTiming(theme);
            Assert.Equal(JsonValueKind.Object, theme.GetProperty("loop").ValueKind);
        }

        static JsonDocument Read(string path) => JsonDocument.Parse(File.ReadAllText(path));
    }

    // A text marker stands in for a track. The verifier must catch invalid
    // timing before requesting a decoder, even when the hash and length agree.
    [Theory]
    [InlineData("two-periods")]
    [InlineData("no-loop")]
    [InlineData("wrong-intro")]
    [InlineData("wrong-period")]
    [InlineData("duration-limit")]
    [InlineData("wrong-source-frames")]
    [InlineData("short-mp3")]
    [InlineData("native")]
    [InlineData("resampled")]
    public void VerifyChecksTheSequenceBeforeDecoding(string kind)
    {
        string root = Directory.CreateTempSubdirectory("xsharp-music-timing-").FullName;
        try
        {
            string game = Path.Combine(root, "X2");
            string music = Directory.CreateDirectory(Path.Combine(game, "Music")).FullName;
            var catalog = new NativeAudioCatalog("x2", "fixture", 0, 1, [new(1, 1, [])], [], "fixture");
            File.WriteAllText(Path.Combine(game, "source-catalog.json"), JsonSerializer.Serialize(catalog));
            string marker = Path.Combine(music, "timing.txt");
            File.WriteAllText(marker, "metadata only");
            bool mp3 = kind is "resampled" or "short-mp3";
            int start = mp3 ? 8457 : kind == "wrong-intro" ? 6145 : 6144;
            int frames = kind switch
            {
                "two-periods" => 55296,
                "resampled" => 42284,
                "short-mp3" => 42283,
                _ => 30720
            };
            var entry = new
            {
                id = 1, file = "timing.txt", sha256 = AudioExport.Hash(marker), deduplicationKey = "fixture",
                audioFrames = frames, sampleRate = mp3 ? 44100 : 32040,
                sourceAudioFrames = kind == "wrong-source-frames" ? 30721 : 30720,
                end = kind == "duration-limit" ? "duration-limit" : "native-sequence-loop",
                loop = kind == "no-loop" ? null : new AudioLoop(start, frames, 12, kind == "wrong-period" ? 24 : 48, 512),
                sequence = new MusicSequence(1, false, 12, 48, 60, 0, [], [new(0, 256, 0)], "looping")
            };
            var manifest = new { schema = 3, romSha1 = "fixture", extraBanks = Array.Empty<int>(),
                canonicalStateSha256 = "fixture", entries = new[] { entry } };
            File.WriteAllText(Path.Combine(music, "manifest.json"), JsonSerializer.Serialize(manifest, JsonSerializerOptions.Web));

            string Verify() => AssetVerification.Verify(root, null, "X2");
            if (kind is "native" or "resampled")
                Assert.Contains("--ffmpeg", Assert.Throws<ArgumentException>(Verify).Message);
            else
                Assert.Contains("music", Assert.Throws<InvalidDataException>(Verify).Message, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }
}
