using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed partial class ManifestIntegrationTests
{
    [Fact]
    public void NativeCommandsUseFreeEnemyChannelsAndNeverReplacePlayerOrMusic()
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-native-playback-" + Guid.NewGuid().ToString("N"));
        var channels = Enumerable.Range(0, 8).Select(_ => new SilentChannel()).ToArray();
        try
        {
            string context = Path.Combine(root, "Native", "X2", "Sfx", "Common");
            Directory.CreateDirectory(context);
            foreach (string file in new[] { "manifest.json", "tone.wav", "tone.flac", "tone.mp3" })
                File.Copy(Path.Combine(fixtures, file), Path.Combine(context, file));
            engine.SoundAssetsDirectory = root;
            Set("soundChannels", channels.Cast<SoundChannel>().ToList());
            var requests = new List<NativeSoundRequest>();
            engine.NativeSoundRequested += requests.Add;
            Assert.True(engine.PrecacheNativeSoundContext(OriginalGame.X2));
            Assert.False(engine.PrecacheNativeSoundContext(OriginalGame.X1));
            Assert.True(engine.PlayNativeSound(OriginalGame.X2, 0, "first", "test"));
            Assert.True(engine.PlayNativeSound(OriginalGame.X2, 1, "second", "test"));
            Assert.True(engine.PlayNativeSound(OriginalGame.X2, 2, "third", "test"));
            foreach (int index in new[] { 4, 6, 7 })
                Assert.True(channels[index].Playing);
            foreach (int index in new[] { 0, 1, 2, 3, 5 })
                Assert.False(channels[index].Playing);
            Assert.Equal(3, requests.Count);
            // Deduplication is an optional host policy, not a property of the ROM's spatial helper.
            int stops = channels.Sum(c => c.Stops);
            Assert.True(engine.PlayNativeSound(OriginalGame.X2, 2, "same frame", "test", deduplicate: true));
            Assert.Equal(stops, channels.Sum(c => c.Stops));
            Assert.True(engine.PlayNativeSound(OriginalGame.X2, 2, "new command", "test"));
            Assert.True(channels.Sum(c => c.Stops) > stops);
            Assert.False(engine.PlayNativeSound(OriginalGame.X1, 0, "missing game", "test"));
            Assert.False(engine.PlayNativeSound(OriginalGame.X2, 99, "missing command", "test"));
            Assert.True(engine.PlayNativeSound(OriginalGame.X2, 0, "sustained", "test", channelIndex: 5));
            Assert.Equal(5, requests.Last().ChannelIndex);
            Assert.True(channels[5].Playing);
            Assert.Throws<ArgumentOutOfRangeException>(() => engine.PlayNativeSound(OriginalGame.X2, 0, "invalid", "test", channelIndex: 8));
            int sustainedStops = channels[5].Stops;
            Assert.True(engine.StopNativeSound(5, OriginalGame.X2, 0));
            Assert.False(channels[5].Playing);
            Assert.Equal(sustainedStops + 1, channels[5].Stops);
            engine.PlaySound(5, "Native/X2/Common/01");
            sustainedStops = channels[5].Stops;
            Assert.False(engine.StopNativeSound(5, OriginalGame.X2, 0));
            Assert.True(channels[5].Playing);
            Assert.Equal(sustainedStops, channels[5].Stops);
            Assert.True(engine.PlayNativeSound(OriginalGame.X2, 2, "dedicated same frame", "test", deduplicate: true, channelIndex: 5));
            Assert.Contains("Native/X2/Common/02", channels[5].Stream.Source.Names);
            var sustained = channels[5].Stream.Source;
            Assert.True(engine.PlayNativeSound(OriginalGame.X2, 0, "short effect during sustained", "test"));
            Assert.Same(sustained, channels[5].Stream.Source);
            Assert.True(channels[5].Playing);
            typeof(BaseEngine).GetMethod("StopNativeEffectVoices", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.Invoke(engine, null);
            Assert.All(channels, channel => Assert.False(channel.Playing));
            //F1 clears voice ownership. A later command in that same frame must
            //play again even when the host normally deduplicates repeated cues.
            Assert.True(engine.PlayNativeSound(OriginalGame.X2, 2, "after effect stop", "test", deduplicate: true, channelIndex: 5));
            Assert.True(channels[5].Playing);
            Assert.Contains("Native/X2/Common/02", channels[5].Stream.Source.Names);
        }
        finally
        {
            foreach (var c in channels)
                c.Dispose();
            Directory.Delete(root, true);
        }
    }

    [Fact]
    public void FirstNativePlaybackUsesPreparedPcmAfterAllSourceFilesAreRemoved()
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-precache-" + Guid.NewGuid().ToString("N"));
        var channels = Enumerable.Range(0, 8).Select(_ => new SilentChannel()).ToArray();
        try
        {
            string context = Path.Combine(root, "Native", "X2", "Sfx", "Common");
            Directory.CreateDirectory(context);
            foreach (string file in new[] { "manifest.json", "tone.wav", "tone.flac", "tone.mp3" })
                File.Copy(Path.Combine(fixtures, file), Path.Combine(context, file));
            engine.SoundAssetsDirectory = root;
            Set("soundChannels", channels.Cast<SoundChannel>().ToList());
            Assert.True(engine.PrecacheNativeSoundContext(OriginalGame.X2));
            Assert.False(engine.PrecacheNativeSoundContext(OriginalGame.X1));
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, true);
            Directory.Delete(root, true);
            Assert.True(engine.HasNativeSoundAssets(OriginalGame.X2));
            Assert.True(engine.HasNativeSoundAssets(OriginalGame.X2, "common"));
            Assert.False(engine.HasNativeSoundAssets(OriginalGame.X1));
            Assert.True(engine.PrecacheNativeSoundContext(OriginalGame.X2, "common"));
            for (int id = 0; id < 3; id++)
            {
                Assert.True(engine.PlayNativeSound(OriginalGame.X2, (byte) id, "first play", "test"));
                var pcm = channels[new[] { 4, 6, 7 }[id]].Stream;
                Assert.Equal(64, pcm.Read(new byte[64], 0, 64));
            }
            Assert.False(engine.PlayNativeSound(OriginalGame.X1, 0, "optional absent", "test"));
            Assert.False(engine.PlayNativeSound(OriginalGame.X2, 99, "silent ID", "test"));
            Assert.True(engine.StopNativeSound(4, OriginalGame.X2, 0));
            Assert.False(engine.StopNativeSound(4, OriginalGame.X1, 0));
            Assert.Throws<InvalidOperationException>(() => engine.PlayNativeSound(OriginalGame.X3, 0, "undeclared bank", "test"));
            Assert.Throws<InvalidOperationException>(() => engine.PrecacheSound("late", "never-opened.wav"));
            // A cached legacy alias must also work without reloading its sibling manifest.
            Assert.False(engine.PrecacheSound("cached alias", Path.Combine("Native", "X2", "Sfx", "Common", "tone.flac")));
        }
        finally
        {
            foreach (var c in channels)
                c.Dispose();
            if (Directory.Exists(root))
                Directory.Delete(root, true);
        }
    }

    [Fact]
    public void NativeContextSnapshotIncludesAudibleOverlaysAndAbsentOptionalBanksWithoutCaseDuplicates()
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-bank-snapshot-" + Guid.NewGuid().ToString("N"));
        try
        {
            string context = Path.Combine(root, "Native", "X2", "Sfx", "Overlay-5B");
            Directory.CreateDirectory(context);
            foreach (string file in new[] { "manifest.json", "tone.wav", "tone.flac", "tone.mp3" })
                File.Copy(Path.Combine(fixtures, file), Path.Combine(context, file));
            engine.SoundAssetsDirectory = root;
            Assert.True(engine.PrecacheNativeSoundContext(OriginalGame.X2, "Overlay-5B"));
            Assert.True(engine.PrecacheNativeSoundContext(OriginalGame.X2, "overlay-5b"));
            Assert.False(engine.PrecacheNativeSoundContext(OriginalGame.X3, "Optional"));
            var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            object playback = typeof(BaseEngine).GetField("nativeSoundPlayback", flags)!.GetValue(engine)!;
            var contexts = ((OriginalGame Game, string Context)[]) playback.GetType()
                .GetMethod("GetKnownContexts", flags)!.Invoke(playback, null)!;
            Assert.Equal(2, contexts.Length);
            Assert.Contains((OriginalGame.X2, "Overlay-5B"), contexts);
            Assert.Contains((OriginalGame.X3, "Optional"), contexts);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public void NativeBossImpactDoesNotAlsoRequireOrPlayTheLegacyBigHit()
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-boss-feedback-" + Guid.NewGuid().ToString("N"));
        var channels = Enumerable.Range(0, 8).Select(_ => new SilentChannel()).ToArray();
        try
        {
            string context = Path.Combine(root, "Native", "X1", "Sfx", "Common");
            Directory.CreateDirectory(context);
            foreach (string file in new[] { "manifest.json", "tone.wav", "tone.flac", "tone.mp3" })
                File.Copy(Path.Combine(fixtures, file), Path.Combine(context, file));
            string path = Path.Combine(context, "manifest.json");
            var manifest = JsonNode.Parse(File.ReadAllText(path))!;
            manifest["entries"]![0]!["id"] = 0x13;
            File.WriteAllText(path, manifest.ToJsonString());
            engine.SoundAssetsDirectory = root;
            Set("soundChannels", channels.Cast<SoundChannel>().ToList());
            Assert.True(engine.PrecacheNativeSoundContext(OriginalGame.X1));
            var boss = new DamageFeedbackBoss { Health = 10 };
            var attacker = new XSharp.Engine.Entities.Weapons.BusterLemon();
            var requests = new List<NativeSoundRequest>();
            engine.NativeSoundRequested += requests.Add;
            Assert.True(boss.PlayNativeDamageSound(attacker, 1));
            boss.Health = 9;
            int stops = channels.Sum(c => c.Stops);
            // No legacy sounds are cached: an extra Big Hit would fail as well as duplicate feedback.
            boss.Damaged(attacker);
            Assert.True(boss.Invincible);
            Assert.Equal(0x13, Assert.Single(requests).Command);
            Assert.Equal(stops, channels.Sum(c => c.Stops));
            Assert.True(channels[4].Playing);
        }
        finally
        {
            foreach (var c in channels)
                c.Dispose();
            if (Directory.Exists(root))
                Directory.Delete(root, true);
        }
    }

    private sealed class DamageFeedbackBoss : XSharp.Engine.Entities.Enemies.Bosses.Boss
    {
        public void Damaged(XSharp.Engine.Entities.Sprite attacker)
        {
            OnDamaged(attacker, 1);
        }
    }

    [Theory]
    [InlineData("../Other")]
    [InlineData("..")]
    [InlineData("C:\\Other")]
    public void NativeContextCannotEscapeItsBank(string context)
    {
        Assert.Throws<ArgumentException>(() => engine.PrecacheNativeSoundContext(OriginalGame.X1, context));
    }

    [Fact]
    public void HeadlessSoundRequestsRemainObservableWithoutLoadingAssets()
    {
        typeof(BaseEngine).GetProperty("WaveStreamUtil")!.SetValue(engine, null);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        Assert.False(engine.PlayNativeSound(OriginalGame.X3, 0x44, "Blade deployment", "Blady"));
        var request = Assert.Single(requests);
        Assert.Equal(OriginalGame.X3, request.Game);
        Assert.Equal(0x44, request.Command);
        Assert.Equal("Blade deployment", request.Action);
        Assert.Equal("Common", request.Context);
        Assert.Equal("Blady", request.Source);
    }
}
