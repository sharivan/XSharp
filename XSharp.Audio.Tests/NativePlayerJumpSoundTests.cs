using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed partial class ManifestIntegrationTests
{
    [Theory]
    [InlineData("x1", OriginalGame.X1, true, false, false)]
    [InlineData("x1", OriginalGame.X1, true, false, true)]
    [InlineData("x1", OriginalGame.X1, true, true, false)]
    [InlineData("x1", OriginalGame.X1, true, true, true)]
    [InlineData("x2", OriginalGame.X2, true, false, false)]
    [InlineData("x3", OriginalGame.X3, true, true, false)]
    [InlineData("x2", OriginalGame.X2, false, true, false)]
    [InlineData("custom", null, false, false, false)]
    public void JumpSoundUsesThePlayerBundleAndPreparedMovementChannel(
        string profile, OriginalGame? game, bool native, bool wallJump, bool boots)
    {
        engine.PlayerProfile = PlayerProfile.FromName(profile);
        var manager = new DemoGameManager("jump-fixture", new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        if (boots)
            engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X1));
        byte command = game == OriginalGame.X1 ? (byte) 0x06 : (byte) 0x08;
        engine.PlayerBuster = BusterProfile.Custom;
        engine.CommonAudio = CommonAudioProfile.Custom;
        string root = Path.Combine(Path.GetTempPath(), "xsharp-jump-audio-" + Guid.NewGuid().ToString("N"));
        var channels = Enumerable.Range(0, 8).Select(_ => new SilentChannel()).ToArray();
        try
        {
            engine.SoundAssetsDirectory = root;
            Set("soundChannels", channels.Cast<SoundChannel>().ToList());
            if (native)
            {
                string bank = Path.Combine(root, "Native", game.ToString()!, "Sfx", "Common");
                Directory.CreateDirectory(bank);
                foreach (string file in new[] { "tone.wav", "tone.flac", "tone.mp3" })
                    File.Copy(Path.Combine(fixtures, file), Path.Combine(bank, file));
                var manifest = JsonNode.Parse(File.ReadAllText(Path.Combine(fixtures, "manifest.json")))!;
                manifest["entries"]![0]!["id"] = command;
                File.WriteAllText(Path.Combine(bank, "manifest.json"), manifest.ToJsonString());
            }
            if (game is { } sourceGame)
                Assert.Equal(native, engine.PrecacheNativeSoundContext(sourceGame));
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, true);
            if (Directory.Exists(root))
                Directory.Delete(root, true);

            var requests = new List<NativeSoundRequest>();
            engine.NativeSoundRequested += requests.Add;
            var playJump = typeof(BaseEngine).GetMethod("TryPlayPlayerJumpSound",
                BindingFlags.Instance | BindingFlags.NonPublic)!;
            Assert.Equal(native, Assert.IsType<bool>(playJump.Invoke(engine, [wallJump])));
            if (game != null)
            {
                var request = Assert.Single(requests);
                Assert.Equal(game, request.Game);
                Assert.Equal(command, request.Command);
                Assert.Equal(0, request.ChannelIndex);
                Assert.Equal(wallJump ? "Player wall jump" : "Player ground jump", request.Action);
            }
            else
                Assert.Empty(requests);

            if (native)
                Assert.Contains($"Native/{game}/Common/{command:X2}", channels[0].Stream.Source.Names);
            else
                Assert.Null(channels[0].Stream.Source);
            Assert.All(channels.Skip(1), channel => Assert.Null(channel.Stream.Source));
        }
        finally
        {
            foreach (var channel in channels)
                channel.Dispose();
            if (Directory.Exists(root))
                Directory.Delete(root, true);
        }
    }
}
