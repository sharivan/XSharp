using Moq;
using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed partial class ManifestIntegrationTests
{
    [Theory]
    [InlineData(OriginalGame.X1, 0x0C, true, null)]
    [InlineData(OriginalGame.X2, 0x15, true, null)]
    [InlineData(OriginalGame.X3, 0x15, true, null)]
    [InlineData(OriginalGame.X1, 0x0C, false, null)]
    [InlineData(OriginalGame.X3, 0x0C, true, "x1")]
    [InlineData(OriginalGame.X1, 0x15, true, "x2")]
    public void HealthRecoveryUsesPreparedProfileBankWithoutReplacingOtherChannels(OriginalGame stage, int command, bool native, string? profile)
    {
        engine.CommonAudio = CommonAudioProfile.FromName(profile);
        OriginalGame game = engine.CommonAudio.SourceGame ?? stage;
        string root = Path.Combine(Path.GetTempPath(), "xsharp-health-recovery-" + Guid.NewGuid().ToString("N"));
        var channels = Enumerable.Range(0, 8).Select(_ => new SilentChannel()).ToArray();
        try
        {
            Directory.CreateDirectory(root);
            File.Copy(Path.Combine(fixtures, "tone.wav"), Path.Combine(root, "legacy.wav"));
            engine.SoundAssetsDirectory = root;
            Set("soundChannels", channels.Cast<SoundChannel>().ToList());
            if (native)
            {
                string bank = Path.Combine(root, "Native", game.ToString(), "Sfx", "Common");
                Directory.CreateDirectory(bank);
                foreach (string file in new[] { "manifest.json", "tone.wav", "tone.flac", "tone.mp3" })
                    File.Copy(Path.Combine(fixtures, file), Path.Combine(bank, file));
                var manifest = JsonNode.Parse(File.ReadAllText(Path.Combine(bank, "manifest.json")))!;
                manifest["entries"]![0]!["id"] = command;
                File.WriteAllText(Path.Combine(bank, "manifest.json"), manifest.ToJsonString());
            }
            Assert.Equal(native, engine.PrecacheNativeSoundContext(game));
            engine.PrecacheSound("X Life Gain", "legacy.wav");
            var romBoundary = new Mock<IRomLevelRuntime>();
            romBoundary.SetupGet(r => r.Type).Returns((byte) stage);
            Set("mmx", romBoundary.Object); // Game identity only; no ROM or decoder is opened.
            var player = new Player { Health = 10 };
            Set("player", new RecoveryPlayerReference(player));
            var requests = new List<NativeSoundRequest>();
            var healthAtCue = new List<int>();
            engine.NativeSoundRequested += r => { requests.Add(r); healthAtCue.Add(player.Health.Floor()); };
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, true);
            Directory.Delete(root, true);
            var recover = typeof(BaseEngine).GetMethod("HealthRecoveringStep", BindingFlags.Instance | BindingFlags.NonPublic)!;
            for (int remaining = 3; remaining > 0; remaining--)
                recover.Invoke(engine, [remaining]);
            Assert.Equal(13, player.Health);
            Assert.Equal(new[] { 11, 12, 13 }, healthAtCue);
            Assert.Equal(3, requests.Count);
            Assert.All(requests, r => { Assert.Equal(game, r.Game); Assert.Equal(command, r.Command); Assert.Equal(0, r.ChannelIndex); });
            Assert.Contains(native ? $"Native/{game}/Common/{command:X2}" : "X Life Gain", channels[0].Stream.Source.Names);
            for (int index = 1; index < 8; index++)
                Assert.Null(channels[index].Stream.Source);
        }
        finally { foreach (var c in channels) c.Dispose(); if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    private sealed class RecoveryPlayerReference : EntityReference<Player>
    {
        public RecoveryPlayerReference(Player player)
        {
            target = player;
        }
    }
}
