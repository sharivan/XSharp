using System.Text.Json.Nodes;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed partial class ManifestIntegrationTests
{
    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void SustainedCueRepeatsWithoutReloadingAndPrefersNativeLoopCoordinates(bool nativeLoop)
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-sustained-" + Guid.NewGuid().ToString("N"));
        var channels = Enumerable.Range(0, 8).Select(_ => new SilentChannel()).ToArray();
        try
        {
            string context = Path.Combine(root, "Native", "X3", "Sfx", "Common"); Directory.CreateDirectory(context);
            foreach (string file in new[] { "manifest.json", "tone.wav", "tone.flac", "tone.mp3" })
                File.Copy(Path.Combine(fixtures, file), Path.Combine(context, file));
            string path = Path.Combine(context, "manifest.json");
            var manifest = JsonNode.Parse(File.ReadAllText(path))!;
            if (!nativeLoop) manifest["entries"]![0]!["loop"] = null;
            File.WriteAllText(path, manifest.ToJsonString());
            engine.SoundAssetsDirectory = root; Set("soundChannels", channels.Cast<SoundChannel>().ToList());
            Assert.True(engine.PrecacheNativeSoundContext(OriginalGame.X3));
            Directory.Delete(root, true); // Playback/repetition must use only prepared PCM.
            Assert.True(engine.PlayNativeSound(OriginalGame.X3, 0, "capsule theme", "test", channelIndex: 5, loop: true));
            var stream = channels[5].Stream;
            Assert.True(stream.Looping); Assert.Equal(nativeLoop ? 8000 : 0, stream.LoopPoint);
            byte[] samples = new byte[checked((int)stream.StopPoint * 3)];
            Assert.Equal(samples.Length, stream.Read(samples, 0, samples.Length)); Assert.True(stream.Playing);
            Assert.True(engine.StopNativeSound(5, OriginalGame.X3, 0)); Assert.False(channels[5].Playing);
        }
        finally
        {
            foreach (var sound in channels) sound.Dispose();
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }
}
