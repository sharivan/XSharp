using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed partial class ManifestIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NativeX1DoorCuesRetainOpeningGateAndDistinguishSecondDoorClosing(bool second)
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-door-audio-" + Guid.NewGuid().ToString("N"));
        var channels = Enumerable.Range(0, 8).Select(_ => new SilentChannel()).ToArray();
        try
        {
            string bank = Path.Combine(root, "Native", "X1", "Sfx", "Common");
            Directory.CreateDirectory(bank);
            foreach (string file in new[] { "manifest.json", "tone.wav", "tone.flac", "tone.mp3" })
                File.Copy(Path.Combine(fixtures, file), Path.Combine(bank, file));
            var manifest = JsonNode.Parse(File.ReadAllText(Path.Combine(bank, "manifest.json")))!;
            for (int i = 0; i < 3; i++)
                manifest["entries"]![i]!["id"] = 0x40 + i;
            File.WriteAllText(Path.Combine(bank, "manifest.json"), manifest.ToJsonString());
            engine.SoundAssetsDirectory = root;
            Set("soundChannels", channels.Cast<SoundChannel>().ToList());
            Assert.True(engine.PrecacheNativeSoundContext(OriginalGame.X1));
            var door = new BossDoor { StartBossBattle = second };
            var requests = new List<NativeSoundRequest>();
            engine.NativeSoundRequested += requests.Add;
            var opening = typeof(BossDoor).GetMethod("OnOpening", BindingFlags.Instance | BindingFlags.NonPublic)!;
            for (long tick = 0; tick <= 60; tick++)
                opening.Invoke(door, [tick]);
            Assert.Equal(0x40, Assert.Single(requests).Command);
            typeof(BossDoor).GetMethod("OnStartClosing", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(door, null);
            Assert.Equal(new byte[] { 0x40, second ? (byte) 0x41 : (byte) 0x40 }, requests.Select(r => r.Command));
            Assert.Equal(new[] { "Boss door opening", "Boss door closing" }, requests.Select(r => r.Action));
            Assert.Null(channels[0].Stream.Source);
            Assert.Null(channels[3].Stream.Source);
        }
        finally { foreach (var channel in channels) channel.Dispose(); if (Directory.Exists(root)) Directory.Delete(root, true); }
    }
}
