using System.Text.Json;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed class NativeCollectionTests
{
    public sealed class LocalAssetsAttribute : FactAttribute
    {
        public LocalAssetsAttribute()
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_AUDIO")))
                Skip = "Set XSHARP_TEST_NATIVE_AUDIO to the ignored Native asset directory for full real-asset decoding.";
        }
    }

    [LocalAssets]
    public void ActualNativeCollectionDecodesLosslesslyAndLoopsOnTheDeclaredSample()
    {
        string root = Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_AUDIO")!;
        var factory = new NAudioWaveStreamFactory();
        var summaries = new List<object>();
        foreach (string game in new[] { "X1", "X2", "X3" })
        {
            var files = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int music = 0, effects = 0, loops = 0;
            foreach (string manifest in Directory.EnumerateFiles(Path.Combine(root, game), "manifest.json", SearchOption.AllDirectories))
            {
                foreach (var entry in AudioAssetManifest.Load(manifest).Entries.Values)
                {
                    if (!files.Add(entry.FilePath))
                        continue;
                    using var pcm = factory.FromFile(entry.FilePath);
                    entry.ValidateContent(pcm);
                    if (Path.GetFileName(Path.GetDirectoryName(manifest)) == "Music")
                        music++;
                    else
                        effects++;
                    if (entry.Loop == null)
                        continue;
                    loops++;
                    var range = entry.GetByteRange(pcm);
                    int count = 256 * pcm.BlockAlign;
                    byte[] atStart = new byte[count];
                    pcm.Position = range.Loop;
                    Assert.Equal(count, pcm.Read(atStart, 0, count));
                    using var sound = new PrecachedSound("native", entry.FilePath, pcm, entry);
                    using var playback = new SoundStreamHelper(sound, range.Stop, range.Loop);
                    // Cross the exclusive endpoint inside one device buffer.
                    playback.Position = range.Stop - 32 * pcm.BlockAlign;
                    byte[] boundary = new byte[count + 32 * pcm.BlockAlign];
                    Assert.Equal(boundary.Length, playback.Read(boundary, 0, boundary.Length));
                    Assert.Equal(atStart, boundary.Skip(32 * pcm.BlockAlign));
                    Assert.True(playback.Playing);
                }
            }
            Assert.True(music > 0 && effects > 0 && loops > 0);
            summaries.Add(new
            {
                game,
                music,
                effects,
                loopFiles = loops,
                decodedFiles = files.Count
            });
        }
        string? report = Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_AUDIO_REPORT");
        if (!string.IsNullOrEmpty(report))
            File.WriteAllText(report, JsonSerializer.Serialize(new
            {
                decoder = "XSharp.Audio.NAudio: PCM WAV / Windows FLAC / NLayer 3.0.0 MP3",
                scope = "Complete encoded checksums, actual decoded rates/lengths, lossless PCM hashes and PCM loop boundary reads; no audio device or acoustic comparison",
                games = summaries
            }, new JsonSerializerOptions { WriteIndented = true }));
    }

    [LocalAssets]
    public void ExistingAuthoredMusicTimeRangesStillFitTheirDecodedFiles()
    {
        string sounds = Path.GetFullPath(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_AUDIO")!, ".."));
        var factory = new NAudioWaveStreamFactory();
        var tracks = new (string File, double Stop, double Loop)[]
        {
            ("12 - Chill Penguin.mp3", 83, 50.152),
            ("27 - Sigma Intro 2.mp3", 9.285, 4.677),
            ("19 - Boss Intro.mp3", 13, 6.328125),
            ("05 - Sigma Intro 1.mp3", 16.418, 8.226),
            ("20 - Boss Battle.mp3", 57, 28.798),
            ("06 - Sigma Boss Battle.mp3", 55.348, 0.023),
            ("28 - Sigma Battle.mp3", 35.020, 17.339),
            ("30 - Sigma Battle 2.mp3", 105.582, 52.020)
        };
        foreach (var track in tracks)
        {
            using var sound = new PrecachedSound(track.File, track.File, factory.FromFile(Path.Combine(sounds, "OST", "X1", track.File)));
            using var helper = new SoundStreamHelper(sound,
                factory.TimeToBytePosition(sound.Stream, track.Stop), factory.TimeToBytePosition(sound.Stream, track.Loop));
            CheckWrap(sound.Stream, helper);
        }
    }

    internal static void CheckWrap(IWaveStream pcm, SoundStreamHelper helper)
    {
        int before = 37 * pcm.BlockAlign;
        int after = 241 * pcm.BlockAlign;
        byte[] expected = new byte[before + after];
        pcm.Position = helper.StopPoint - before;
        Assert.Equal(before, pcm.Read(expected, 0, before));
        pcm.Position = helper.LoopPoint;
        Assert.Equal(after, pcm.Read(expected, before, after));
        foreach (int split in new[] { 0, before - pcm.BlockAlign, before, before + pcm.BlockAlign })
        {
            byte[] actual = new byte[expected.Length];
            helper.Position = helper.StopPoint - before;
            Assert.Equal(split, helper.Read(actual, 0, split));
            Assert.Equal(actual.Length - split, helper.Read(actual, split, actual.Length - split));
            Assert.Equal(expected, actual);
            Assert.Equal(helper.LoopPoint + after, helper.Position);
            Assert.True(helper.Playing);
        }
    }

    public sealed class LocalMp3Attribute : FactAttribute
    {
        public LocalMp3Attribute()
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_MP3_MANIFEST")))
                Skip = "Set XSHARP_TEST_NATIVE_MP3_MANIFEST to a real extracted music MP3 manifest.";
        }
    }

    [LocalMp3]
    public void RealExtractedMp3RetainsItsGaplessManifestLengthAndLoopOrigin()
    {
        var manifest = AudioAssetManifest.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_MP3_MANIFEST")!);
        var factory = new NAudioWaveStreamFactory();
        int loops = 0;
        foreach (var entry in manifest.Entries.Values)
        {
            using var sound = new PrecachedSound("native", entry.FilePath, factory.FromFile(entry.FilePath), entry);
            entry.ValidateContent(sound.Stream);
            var range = entry.GetByteRange(sound.Stream);
            if (entry.Loop == null)
            {
                // Long duration-capped fixtures also exercise reservoir wraps.
                // Their exact decoded length remains checked above; they must
                // end normally rather than acquiring an invented loop point.
                using var finite = new SoundStreamHelper(sound, range.Stop, range.Loop);
                finite.Position = range.Stop;
                Assert.Equal(0, finite.Read(new byte[1024], 0, 1024));
                Assert.False(finite.Playing);
                continue;
            }
            loops++;
            Assert.True(range.Loop >= 0);
            using var helper = new SoundStreamHelper(sound, range.Stop, range.Loop);
            helper.Position = range.Stop;
            byte[] expected = new byte[1024], actual = new byte[1024];
            sound.Stream.Position = range.Loop;
            Assert.Equal(1024, sound.Stream.Read(expected, 0, expected.Length));
            Assert.Equal(1024, helper.Read(actual, 0, actual.Length));
            Assert.Equal(expected, actual);
        }
        Assert.True(loops > 0, "The real MP3 fixture collection must include a native loop.");
    }
}
