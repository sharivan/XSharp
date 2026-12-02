using System.Text.Json.Nodes;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed partial class ManifestIntegrationTests
{
    [Theory]
    [InlineData(OriginalGame.X1, 0x0C, 0)]
    [InlineData(OriginalGame.X2, 0x15, 1)]
    [InlineData(OriginalGame.X3, 0x15, 1)]
    public void NativeBossFillUsesReviewedCommandAndHpOrderOnlyOnAlternateUpdates(OriginalGame game, int command, int firstHp)
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-boss-fill-" + Guid.NewGuid().ToString("N"));
        var channels = Enumerable.Range(0, 8).Select(_ => new SilentChannel()).ToArray();
        try
        {
            string bank = Path.Combine(root, "Native", game.ToString(), "Sfx", "Common");
            Directory.CreateDirectory(bank);
            foreach (string file in new[] { "manifest.json", "tone.wav", "tone.flac", "tone.mp3" })
                File.Copy(Path.Combine(fixtures, file), Path.Combine(bank, file));
            var manifest = JsonNode.Parse(File.ReadAllText(Path.Combine(bank, "manifest.json")))!;
            manifest["entries"]![0]!["id"] = command;
            File.WriteAllText(Path.Combine(bank, "manifest.json"), manifest.ToJsonString());
            engine.SoundAssetsDirectory = root;
            Set("soundChannels", channels.Cast<SoundChannel>().ToList());
            Assert.True(engine.PrecacheNativeSoundContext(game));
            var boss = new HealthFillBoss { Game = game };
            boss.Begin();
            var requestedAt = new List<int>();
            var hpBeforeCue = new List<int>();
            engine.NativeSoundRequested += request =>
            {
                Assert.Equal(game, request.Game);
                Assert.Equal(command, request.Command);
                Assert.Equal(0, request.ChannelIndex);
                Assert.Equal("Boss health fill tick", request.Action);
                requestedAt.Add(boss.HealthFillingFrameCounter);
                hpBeforeCue.Add(boss.Health.Floor());
            };
            // An otherwise empty legacy cache makes an accidental old-sound request fail.
            for (int tick = 0; tick < 70; tick++)
                boss.Tick();
            Assert.Equal(Enumerable.Range(0, 32).Select(n => n * 2), requestedAt);
            Assert.Equal(Enumerable.Range(firstHp, 32), hpBeforeCue);
            Assert.Equal(32, boss.Health);
            Assert.False(boss.HealthFilling);
            Assert.Equal(1, boss.BattleStarts);
            Assert.NotNull(channels[0].Stream.Source);
            foreach (int index in new[] { 1, 2, 3, 4, 5, 6, 7 })
                Assert.Null(channels[index].Stream.Source);
        }
        finally { foreach (var c in channels) c.Dispose(); if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    private sealed class HealthFillBoss : Boss
    {
        public OriginalGame Game
        {
            get; init;
        }
        public override OriginalGame SoundGame => Game;
        public int BattleStarts
        {
            get; private set;
        }
        public void Begin()
        {
            MaxHealth = 32;
            typeof(Boss).GetProperty(nameof(HealthFilling))!.SetValue(this, true);
        }
        public void Tick()
        {
            OnThink();
        }

        protected override void OnStartBattle()
        {
            BattleStarts++;
        }
    }
}
