using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Assets;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed class NativeDistributionPackageTests
{
    private sealed class DistributionAttribute : FactAttribute
    {
        public DistributionAttribute(bool requiresSource = false)
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_DISTRIBUTION_HOST")))
                Skip = "Set XSHARP_TEST_NATIVE_DISTRIBUTION_HOST to the MP3 Sandbox build directory.";
            else if (requiresSource && string.IsNullOrEmpty(Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_AUDIO")))
                Skip = "Set XSHARP_TEST_NATIVE_AUDIO to the canonical Native asset directory.";
        }
    }

    [Distribution]
    public void EmbeddedMp3LoopTagsMatchEveryDistributedMusicAndCapsuleRange()
    {
        string root = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_DISTRIBUTION_HOST")!,
            "Assets", "Sounds", "Native");
        foreach (string game in new[] { "X1", "X2", "X3" })
        {
            var stage = AudioAssetManifest.Load(Path.Combine(root, game, "Music", "manifest.json"));
            var effects = AudioAssetManifest.Load(Path.Combine(root, game, "Sfx", "Common", "manifest.json"));
            var theme = effects.Entries[game == "X1" ? 0xAE : 0x5B];
            Assert.NotNull(theme.Loop);
            foreach (var cue in stage.Entries.Values.Where(e => e.Loop != null).Append(theme))
            {
                // Native FFmpeg exports put their only two TXXX frames first, before TSSE.
                using var file = File.OpenRead(cue.FilePath);
                byte[] header = new byte[512];
                file.ReadExactly(header);
                string tags = System.Text.Encoding.ASCII.GetString(header);
                Assert.Contains($"LOOPSTART\0{cue.Loop!.StartFrame}\0", tags);
                Assert.Contains($"LOOPEND\0{cue.Loop.EndFrameExclusive}\0", tags);
            }
        }
    }

    [Distribution]
    public void DistributedFortressMusicUsesTheDecodedMp3TailWhenWrapping()
    {
        string host = Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_DISTRIBUTION_HOST")!;
        NativeMusicTransitionTests.CheckFortressMusic(Path.Combine(host, "Assets", "Sounds", "Native"));
    }

    [Distribution]
    public void DistributedMusicWrapsOnTheExactDecodedPcmFrames()
    {
        string host = Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_DISTRIBUTION_HOST")!;
        var factory = new NAudioWaveStreamFactory();
        foreach (string game in new[] { "X1", "X2", "X3" })
        {
            var manifest = AudioAssetManifest.Load(Path.Combine(host, "Assets", "Sounds", "Native", game, "Music", "manifest.json"));
            var loops = manifest.Entries.Values.Where(e => e.Loop != null).ToArray();
            Assert.NotEmpty(loops);
            foreach (var entry in loops)
            {
                using var sound = new PrecachedSound("music", entry.FilePath, factory.FromFile(entry.FilePath), entry);
                entry.ValidateContent(sound.Stream);
                var range = entry.GetByteRange(sound.Stream);
                Assert.Equal(sound.Stream.Length, range.Stop);
                using var helper = new SoundStreamHelper(sound, range.Stop, range.Loop);
                NativeCollectionTests.CheckWrap(sound.Stream, helper);
            }
        }
    }

    [Distribution(requiresSource: true)]
    public void DistributedOstOmitsCoverArtAndPreservesTheEntireDecodedTrack()
    {
        string host = Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_DISTRIBUTION_HOST")!;
        string sources = Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_AUDIO")!;
        string directory = Path.Combine(host, "Assets", "Sounds", "OST", "X1");
        var tracks = Directory.GetFiles(directory, "*.mp3");
        Assert.NotEmpty(tracks);
        int reduced = 0;
        foreach (string path in tracks)
        {
            string original = Path.Combine(sources, "..", "OST", "X1", Path.GetFileName(path));
            var source = File.ReadAllBytes(original);
            var package = File.ReadAllBytes(path);
            if (source.AsSpan(0, System.Math.Min(1024, source.Length)).IndexOf("APIC"u8) >= 0)
            {
                Assert.True(package.Length < source.Length, path);
                reduced++;
            }
            else
                Assert.Equal(source, package);
            Assert.Equal(DecodedHash(original), DecodedHash(path));
        }
        Assert.True(reduced > 0);

        static byte[] DecodedHash(string path)
        {
            using var pcm = new NAudioWaveStreamFactory().FromFile(path);
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            byte[] buffer = new byte[65536];
            int read;
            while ((read = pcm.Read(buffer, 0, buffer.Length)) > 0)
                hash.AppendData(buffer, 0, read);
            return hash.GetHashAndReset();
        }
    }

    [Distribution]
    public void ProfilePackagesExcludeBulkStageMusicAndEmbedTheSameMp3CapsuleCuesAsTheHost()
    {
        string host = Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_DISTRIBUTION_HOST")!;
        foreach (var (game, command) in new[] { ("X1", 0xAE), ("X2", 0x5B), ("X3", 0x5B) })
        {
            var assembly = Assembly.LoadFrom(Path.Combine(host, $"XSharp.Assets.{game}.dll"));
            Assert.Empty(assembly.DefinedTypes);
            Assert.DoesNotContain(assembly.GetManifestResourceNames(), n => n.StartsWith($"Sounds/Native/{game}/Music/", StringComparison.Ordinal));
            var package = new AssemblyAssetPackage(assembly);
            string relative = $"Sounds/Native/{game}/Sfx/Common/manifest.json";
            using var embedded = package.Open(relative);
            using var manifest = JsonDocument.Parse(embedded);
            var cue = manifest.RootElement.GetProperty("entries").EnumerateArray().Single(e => e.GetProperty("id").GetInt32() == command);
            string file = cue.GetProperty("file").GetString()!;
            Assert.Equal(".mp3", Path.GetExtension(file));
            Assert.False(cue.GetProperty("lossless").GetBoolean());
            string resource = Path.GetRelativePath(".", Path.Combine("Sounds/Native", game, "Sfx/Common", file)).Replace('\\', '/');
            using var data = package.Open(resource);
            Assert.Equal(cue.GetProperty("sha256").GetString(), Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(data)));
            string loose = Path.Combine(host, "Assets", relative);
            using var looseManifest = JsonDocument.Parse(File.ReadAllText(loose));
            var looseCue = looseManifest.RootElement.GetProperty("entries").EnumerateArray().Single(e => e.GetProperty("id").GetInt32() == command);
            Assert.Equal(cue.GetProperty("sha256").GetString(), looseCue.GetProperty("sha256").GetString());
        }
    }
}
