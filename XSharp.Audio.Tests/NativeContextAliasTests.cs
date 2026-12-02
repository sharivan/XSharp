using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed partial class ManifestIntegrationTests
{
    [Fact]
    public void EqualNativeContextsSharePreparedCommandsAndPlayWithoutReopeningMetadata()
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-context-alias-" + Guid.NewGuid().ToString("N"));
        var channels = Enumerable.Range(0, 8).Select(_ => new SilentChannel()).ToArray();
        try
        {
            string bank = Path.Combine(root, "Native", "X2", "Sfx", "Song-12");
            Directory.CreateDirectory(bank);
            foreach (string file in new[] { "manifest.json", "tone.wav", "tone.flac", "tone.mp3" })
                File.Copy(Path.Combine(fixtures, file), Path.Combine(bank, file));
            string aliases = Path.Combine(Path.GetDirectoryName(bank)!, "context-aliases.json");
            File.WriteAllText(aliases, """{"schema":1,"aliases":{"Overlay-5A":"Song-12","Song-22":"Song-12"}}""");
            engine.SoundAssetsDirectory = root;
            Set("soundChannels", channels.Cast<SoundChannel>().ToList());
            Assert.True(engine.PrecacheNativeSoundContext(OriginalGame.X2, "overlay-5a"));
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var sounds = (System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", flags)!.GetValue(engine)!;
            int cached = sounds.Count;
            Assert.True(engine.PrecacheNativeSoundContext(OriginalGame.X2, "Song-12"));
            Assert.True(engine.PrecacheNativeSoundContext(OriginalGame.X2, "Song-22"));
            Assert.Equal(cached, sounds.Count);
            File.Delete(aliases);
            File.Delete(Path.Combine(bank, "manifest.json"));
            typeof(BaseEngine).GetProperty("LevelAssetsPrecached")!.SetValue(engine, true);
            Assert.True(engine.PlayNativeSound(OriginalGame.X2, 0, "alias", "test", "Overlay-5A", channelIndex: 5));
            Assert.Contains("Native/X2/Song-12/00", channels[5].Stream.Source.Names);
            Assert.True(engine.StopNativeSound(5, OriginalGame.X2, 0, "Song-22"));
            Assert.False(channels[5].Playing);
            Assert.Equal(cached, sounds.Count);
            object playback = typeof(BaseEngine).GetField("nativeSoundPlayback", flags)!.GetValue(engine)!;
            var contexts = ((OriginalGame Game, string Context)[]) playback.GetType().GetMethod("GetKnownContexts", flags)!.Invoke(playback, null)!;
            Assert.Equal(3, contexts.Length);
        }
        finally { foreach (var channel in channels) channel.Dispose(); if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Theory]
    [InlineData("{\"schema\":1,\"aliases\":{\"Overlay-5A\":\"../Other\"}}")]
    [InlineData("{\"schema\":1,\"aliases\":{\".. \":\"Common\"}}")]
    [InlineData("{\"schema\":1,\"aliases\":{\"A\":\"B\",\"B\":\"A\"}}")]
    [InlineData("{\"schema\":1,\"aliases\":{\"A\":\"B\",\"B\":\"Common\"}}")]
    [InlineData("{\"schema\":1,\"aliases\":{\"A\":\"Common\",\"a\":\"Other\"}}")]
    [InlineData("{\"schema\":\"1\",\"aliases\":{}}")]
    [InlineData("{\"schema\":1,\"aliases\":[]}")]
    public void InvalidAliasMetadataIsRejectedBeforePreparingAnyAudio(string json)
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-invalid-context-alias-" + Guid.NewGuid().ToString("N"));
        try
        {
            string folder = Path.Combine(root, "Native", "X2", "Sfx");
            Directory.CreateDirectory(folder);
            File.WriteAllText(Path.Combine(folder, "context-aliases.json"), json);
            engine.SoundAssetsDirectory = root;
            Assert.Throws<InvalidDataException>(() => engine.PrecacheNativeSoundContext(OriginalGame.X2));
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }
}
