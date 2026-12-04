using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Tools.Audio;
using Xunit;

namespace AudioExtractor.Tests;

public sealed class NativeSoundNamingTests
{
    [Theory]
    [InlineData("X1", 0x38, "Ride Armor Jump", "ride-armor-jump")]
    [InlineData("X1", 3, "Buster Charge", "buster-charge")]
    [InlineData("X1", 5, "Buster Arm Wave", "buster-arm-wave")]
    [InlineData("X1", 6, "X Jump", "x-jump")]
    [InlineData("X1", 8, "X Dash", "x-dash")]
    [InlineData("X1", 0xAF, "Hadouken Voice", "hadouken-voice")]
    [InlineData("X2", 0x07, "Buster Stored Shot Ready", "buster-stored-shot-ready")]
    [InlineData("X2", 0x4D, "Spin Wheel Deploy", "spin-wheel-deploy")]
    [InlineData("X2", 0x4E, "Spin Wheel Roll", "spin-wheel-roll")]
    [InlineData("X2", 0x4F, "Spin Wheel Charged Burst", "spin-wheel-charged-burst")]
    [InlineData("X2", 0x50, "Spin Wheel Ground Drill", "spin-wheel-ground-drill")]
    [InlineData("X3", 0x07, "Buster Stored Shot Ready", "buster-stored-shot-ready")]
    [InlineData("X3", 0x1E, "Dialogue Text", "dialogue-text")]
    [InlineData("X3", 0x46, "Z-Saber Slash", "z-saber-slash")]
    public void SemanticRenamePreservesAliasesHashesAndResumableClipIdentity(string game, int command, string displayName, string slug)
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-sound-naming-" + Guid.NewGuid().ToString("N"));
        string common = Path.Combine(root, game, "Sfx", "Common"), other = Path.Combine(root, game, "Sfx", "Song-11");
        string clips = Path.Combine(root, game, "Sfx", "Clips");
        string filename = $"{game.ToLowerInvariant()}-{command:X2}-{slug}.wav";
        Directory.CreateDirectory(common);
        Directory.CreateDirectory(other);
        try
        {
            short[] pcm = Enumerable.Range(0, 512).Select(i => (short) (i * 17)).ToArray();
            var audio = AudioExport.Write(common, "original", pcm, 32040, "wav", null, 2, null, clips);
            foreach (string directory in new[] { common, other })
                File.WriteAllText(Path.Combine(directory, "manifest.json"), JsonSerializer.Serialize(new
                {
                    schema = 3,
                    entries = new[] { new { id = command, file = audio.File, sha256 = audio.Sha256 } }
                }));
            Assert.Equal(1, NativeSoundNames.Apply(root));
            var named = JsonNode.Parse(File.ReadAllText(Path.Combine(common, "manifest.json")))!["entries"]![0]!;
            string relative = named["file"]!.GetValue<string>();
            Assert.EndsWith(filename, relative);
            Assert.Equal(displayName, named["displayName"]!.GetValue<string>());
            Assert.Equal(audio.Sha256, AudioExport.Hash(Path.Combine(common, relative)));
            Assert.Equal(relative, JsonNode.Parse(File.ReadAllText(Path.Combine(other, "manifest.json")))!["entries"]![0]!["file"]!.GetValue<string>());
            Assert.Equal(0, NativeSoundNames.Apply(root));
            string map = Path.Combine(root, "renames.json");
            Assert.Equal(1, NativeSoundNames.WriteRenameMap(root, map));
            var documented = JsonNode.Parse(File.ReadAllText(map))!["entries"]![0]!;
            Assert.EndsWith(audio.DeduplicationKey + ".wav", documented["originalFile"]!.GetValue<string>());
            Assert.EndsWith(filename, documented["renamedFile"]!.GetValue<string>());
            Assert.Equal(audio.Sha256, documented["sha256"]!.GetValue<string>());
            Assert.EndsWith(filename + ".clip.json", documented["renamedManifest"]!.GetValue<string>());
            Assert.True(File.Exists(Path.Combine(root, documented["renamedManifest"]!.GetValue<string>())));
            Assert.False(File.Exists(Path.Combine(root, documented["originalManifest"]!.GetValue<string>())));
            Assert.Contains(filename, File.ReadAllText(Path.ChangeExtension(map, ".md")));
            string before = File.ReadAllText(map);
            NativeSoundNames.Apply(root);
            NativeSoundNames.WriteRenameMap(root, map);
            Assert.Equal(before, File.ReadAllText(map));
            var resumed = AudioExport.Write(other, "ignored", pcm, 32040, "wav", null, 2, null, clips);
            Assert.Equal(relative, resumed.File);
            Assert.Single(Directory.GetFiles(clips, "*.wav"));
        }
        finally { Directory.Delete(root, true); }
    }
}
