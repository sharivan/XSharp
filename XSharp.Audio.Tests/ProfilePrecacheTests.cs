using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed partial class ManifestIntegrationTests
{
    [Theory]
    [InlineData("x1")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void BusterAndCommonProfilesUsePreparedPcmAfterSourceAssetsAreRemoved(string name)
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-profile-" + Guid.NewGuid().ToString("N"));
        var channels = Enumerable.Range(0, 8).Select(_ => new SilentChannel()).ToArray();
        try
        {
            var game = Enum.Parse<OriginalGame>(name, true);
            engine.PlayerBuster = BusterProfile.FromName(name);
            engine.CommonAudio = CommonAudioProfile.FromName(name);
            string bank = Path.Combine(root, "Native", game.ToString(), "Sfx", "Common");
            Directory.CreateDirectory(bank);
            File.Copy(Path.Combine(fixtures, "tone.wav"), Path.Combine(bank, "tone.wav"));
            var entry = JsonNode.Parse(File.ReadAllText(Path.Combine(fixtures, "manifest.json")))!["entries"]![0]!;
            var entries = new JsonArray();
            foreach (int command in new[] { 1, 2, 4, 5, 0x23, 0x10, 0x2A })
            {
                var copy = entry.DeepClone();
                copy["id"] = command;
                entries.Add(copy);
            }
            File.WriteAllText(Path.Combine(bank, "manifest.json"), new JsonObject { ["schema"] = 3, ["entries"] = entries }.ToJsonString());
            engine.SoundAssetsDirectory = root;
            Set("soundChannels", channels.Cast<SoundChannel>().ToList());
            Assert.True(engine.PrecacheNativeSoundContext(game));
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, true);
            Directory.Delete(root, true);
            foreach (var kind in Enum.GetValues<PlayerWeaponKind>())
            {
                Assert.True(engine.PlayBusterShot(kind, "test"));
                Assert.Contains($"Native/{game}/Common/{engine.PlayerBuster.ShotCommand(kind):X2}", channels[1].Stream.Source.Names);
            }
            Assert.True(engine.PlayCommonSound(CommonAudioAction.EnemyExplosion, OriginalGame.X1, "explosion", "test"));
            Assert.True(engine.PlayCommonSound(CommonAudioAction.ShotReflection, OriginalGame.X2, "reflection", "test"));
            Assert.Contains($"Native/{game}/Common/23", channels[4].Stream.Source.Names);
            Assert.Null(channels[0].Stream.Source);
            Assert.Null(channels[2].Stream.Source);
            Assert.Null(channels[3].Stream.Source);
            Assert.Throws<InvalidOperationException>(() => engine.CommonAudio = CommonAudioProfile.Custom);
        }
        finally { foreach (var c in channels) c.Dispose(); if (Directory.Exists(root)) Directory.Delete(root, true); }
    }
}
