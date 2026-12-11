using System.Reflection;
using System.Text.Json;
using XSharp.Assets;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed class NativeDistributionPackageTests
{
    private sealed class DistributionAttribute : FactAttribute
    {
        public DistributionAttribute()
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("XSHARP_TEST_NATIVE_DISTRIBUTION_HOST")))
                Skip = "Set XSHARP_TEST_NATIVE_DISTRIBUTION_HOST to the MP3 Sandbox build directory.";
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
