using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Tools.Audio;
using Xunit;

namespace AudioExtractor.Tests;

public sealed class NativeSoundNamingTests
{
    [Fact]
    public void SemanticRenamePreservesAliasesHashesAndResumableClipIdentity()
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-sound-naming-" + Guid.NewGuid().ToString("N"));
        string common = Path.Combine(root, "X1", "Sfx", "Common"), other = Path.Combine(root, "X1", "Sfx", "Song-11");
        string clips = Path.Combine(root, "X1", "Sfx", "Clips");
        Directory.CreateDirectory(common); Directory.CreateDirectory(other);
        try
        {
            short[] pcm = Enumerable.Range(0, 512).Select(i => (short)(i * 17)).ToArray();
            var audio = AudioExport.Write(common, "original", pcm, 32040, "wav", null, 2, null, clips);
            foreach (string directory in new[] { common, other })
                File.WriteAllText(Path.Combine(directory, "manifest.json"), JsonSerializer.Serialize(new
                {
                    schema = 3,
                    entries = new[] { new { id = 0x38, file = audio.File, sha256 = audio.Sha256 } }
                }));
            Assert.Equal(1, NativeSoundNames.Apply(root));
            var named = JsonNode.Parse(File.ReadAllText(Path.Combine(common, "manifest.json")))!["entries"]![0]!;
            string relative = named["file"]!.GetValue<string>();
            Assert.Contains("ride-armor-jump.wav", relative);
            Assert.Equal("Ride Armor Jump", named["displayName"]!.GetValue<string>());
            Assert.Equal(audio.Sha256, AudioExport.Hash(Path.Combine(common, relative)));
            Assert.Equal(relative, JsonNode.Parse(File.ReadAllText(Path.Combine(other, "manifest.json")))!["entries"]![0]!["file"]!.GetValue<string>());
            Assert.Equal(0, NativeSoundNames.Apply(root));
            string map = Path.Combine(root, "renames.json");
            Assert.Equal(1, NativeSoundNames.WriteRenameMap(root, map));
            var documented = JsonNode.Parse(File.ReadAllText(map))!["entries"]![0]!;
            Assert.EndsWith(audio.DeduplicationKey + ".wav", documented["originalFile"]!.GetValue<string>());
            Assert.EndsWith("x1-38-ride-armor-jump.wav", documented["renamedFile"]!.GetValue<string>());
            Assert.Equal(audio.Sha256, documented["sha256"]!.GetValue<string>());
            Assert.EndsWith("x1-38-ride-armor-jump.wav.clip.json", documented["renamedManifest"]!.GetValue<string>());
            Assert.True(File.Exists(Path.Combine(root, documented["renamedManifest"]!.GetValue<string>())));
            Assert.False(File.Exists(Path.Combine(root, documented["originalManifest"]!.GetValue<string>())));
            Assert.Contains("x1-38-ride-armor-jump.wav", File.ReadAllText(Path.ChangeExtension(map, ".md")));
            string before = File.ReadAllText(map);
            NativeSoundNames.Apply(root); NativeSoundNames.WriteRenameMap(root, map);
            Assert.Equal(before, File.ReadAllText(map));
            var resumed = AudioExport.Write(other, "ignored", pcm, 32040, "wav", null, 2, null, clips);
            Assert.Equal(relative, resumed.File);
            Assert.Single(Directory.GetFiles(clips, "*.wav"));
        }
        finally { Directory.Delete(root, true); }
    }
}
