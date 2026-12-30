using System.Reflection;
using System.Text.Json;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed partial class NativeEffectLevelTests : IDisposable
{
    private readonly BaseEngine? previous = BaseEngine.Engine;
    private readonly BaseEngine engine = new Mock<BaseEngine>().Object;
    private readonly List<SilentChannel> channels = Enumerable.Range(0, 8).Select(_ => new SilentChannel()).ToList();

    // No output device, decoded samples or files, even during initialization.
    private sealed class PickupChannel : SilentChannel
    {
        protected override ISoundStream CreateSoundStream() => new SoundStreamHelper();
    }

    private class SilentChannel : SoundChannel
    {
        public SilentChannel() => ConsoleMuted = true;
        public override float Volume { get; set; } = 0.25f;
        public int Starts { get; private set; }
        public bool Tail { get; set; }
        public override bool OutputPending => Tail || Playing;

        protected override ISoundStream CreateSoundStream()
        {
            var stream = new Mock<ISoundStream>();
            stream.SetupAllProperties();
            stream.Setup(s => s.UpdateSource(It.IsAny<PrecachedSound>(), It.IsAny<double>(), It.IsAny<double>(), false))
                .Callback<PrecachedSound, double, double, bool>((sound, _, _, _) => stream.Object.Source = sound);
            stream.Setup(s => s.UpdateSource(It.IsAny<PrecachedSound>(), It.IsAny<long>(), It.IsAny<long>(), false))
                .Callback<PrecachedSound, long, long, bool>((sound, _, _, _) => stream.Object.Source = sound);
            stream.Setup(s => s.Play()).Callback(() => stream.Object.Playing = true);
            stream.Setup(s => s.Stop()).Callback(() => stream.Object.Playing = false);
            return stream.Object;
        }

        protected override void Init(ISoundStream stream) { }
        protected override void Play() => Starts++;
        public override void StopPlayer() { }
    }

    private readonly List<PrecachedSound> prepared = [];
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    public NativeEffectLevelTests()
    {
        engine.ConsoleAutoConfig = false;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.Engine))!.SetValue(null, engine);
        typeof(BaseEngine).GetField("soundChannels", Private)!.SetValue(engine, channels.Cast<SoundChannel>().ToList());
    }

    public void Dispose()
    {
        foreach (var channel in channels) channel.Dispose();
        foreach (var sound in prepared) sound.Dispose();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.Engine))!.SetValue(null, previous);
    }

    private static PrecachedSound Source(string name, string path, string? profile = "canonical-apu-v1")
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(new
        {
            schema = 3,
            captureProfile = profile,
            entries = new[] { new { id = 2, file = "tone.flac", sampleRate = 32040,
                audioFrames = 100, lossless = true, pcmSha256 = "pcm", sha256 = "file" } }
        });
        var metadata = AudioAssetManifest.Load("manifest.json", _ => new MemoryStream(bytes)).GetEntry(2);
        var pcm = new Mock<IWaveStream>();
        pcm.SetupGet(s => s.BlockAlign).Returns(4);
        pcm.SetupGet(s => s.Length).Returns(400);
        pcm.SetupGet(s => s.SampleRate).Returns(32040);
        return new PrecachedSound(name, path, pcm.Object, metadata);
    }

    [Theory]
    [InlineData("Native/X1/Sfx/Common/tone.wav", "canonical-apu-v1", 1f)]
    [InlineData("Native/X2/Sfx/Clips/tone.flac", "canonical-apu-v1", 1f)]
    [InlineData(@"Native\X3\Sfx\Clips\tone.mp3", "canonical-apu-v1", 1f)]
    [InlineData("Native/X2/Sfx/Clips/tone.flac", null, 2.75f)]
    [InlineData("Native/X2/Sfx/Clips/tone.flac", "custom", 2.75f)]
    [InlineData("Native/X2/Music/tone.flac", "canonical-music-v1", 1f)]
    [InlineData("X1/legacy.wav", "canonical-apu-v1", 1f)]
    public void EffectLevelsFollowTheSourceProfileAndPreserveExplicitOverrides(string path, string? profile, float expected)
    {
        var channel = channels[4];
        using var source = Source("arbitrary", path, profile);
        channel.Play(source);
        Assert.Equal(expected, channel.PlaybackGain);
        Assert.Equal(0.25f, channel.Volume);
        Assert.Equal(1, channel.CueGain);
        engine.NativeSoundGain = 0;
        channel.Play(source);
        Assert.Equal(path.Contains("Sfx") ? 0 : 1, channel.PlaybackGain);
        engine.NativeSoundGain = 1.5f;
        channel.Play(source);
        Assert.Equal(path.Contains("Sfx") ? 1.5f : 1, channel.PlaybackGain);
    }

    [Theory]
    [InlineData(OriginalGame.X1, 3)]
    [InlineData(OriginalGame.X2, 2)]
    [InlineData(OriginalGame.X3, 2)]
    public void ChargePreservesTheRecordedMixBeforeApplyingThePlayerSetting(OriginalGame game, byte command)
    {
        Prepare("Common", command, game: game);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        engine.StartNativeChargeSound(game);
        var request = Assert.Single(requests);
        Assert.Equal((game, command, "Common", 2), (request.Game, request.Command, request.Context, request.ChannelIndex!.Value));
        Assert.Equal(0.5f, request.CueGain);
        var player = channels[2];
        Assert.True(player.Playing);
        Assert.True(player.ConsoleMuted);
        Assert.Equal(0.125f, player.Volume * player.PlaybackGain * player.CueGain);
        engine.NativeSoundGain = 0.5f;
        engine.StartNativeChargeSound(game);
        Assert.Equal(0.0625f, player.Volume * player.PlaybackGain * player.CueGain);
        using var legacy = new PrecachedSound("legacy", "X1/legacy.wav");
        player.Play(legacy);
        Assert.Equal(0.25f, player.Volume * player.PlaybackGain * player.CueGain);
    }

    [Theory]
    [InlineData("Song-19", 0x72, 1, 8)]
    [InlineData("Song-19", 0x72, 2, 8)]
    [InlineData("Song-19", 0x72, 3, 8)]
    [InlineData("Song-19", 0x71, 2, 16)]
    [InlineData("Song-29", 0x72, 2, 16)]
    [InlineData("Common", 0x5D, 1, 1)]
    public void X2MachineryCannotStackConcurrentCopiesOfItsOwnVoices(
        string context, byte command, int requests, int interval)
    {
        Prepare(context, command);
        var audit = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += audit.Add;
        for (int visit = 0; visit < 8; visit++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)visit * interval);
            for (int repeat = 0; repeat < requests; repeat++)
                Assert.True(engine.PlayNativeSound(OriginalGame.X2, command, "field", $"emitter {repeat}", context));
            Assert.Equal((visit + 1) * requests, audit.Count);
            var channel = Assert.Single(channels.Where(c => c.Playing));
            Assert.Equal(visit + 1, channel.Starts);
            Assert.Equal(1, channel.PlaybackGain);
            Assert.True(channel.ConsoleMuted);
        }
    }

    [Theory]
    [InlineData("canonical-apu-v1", 1f)]
    [InlineData(null, 2.75f)]
    public void RestoringAChannelUsesCurrentGainAndKeepsTheStoredVolume(string? profile, float expected)
    {
        using var source = Source("restore", "Native/X2/Sfx/Clips/tone.flac", profile);
        var channel = channels[4];
        var reader = new Mock<ISerializer>();
        reader.SetupSequence(r => r.ReadFloat()).Returns(0.375f).Returns(-1f).Returns(0.25f).Returns(-1f);
        channel.Stream.Source = source;
        channel.Deserialize(reader.Object);
        Assert.Equal(0.375f, channel.Volume);
        Assert.Equal(expected, channel.PlaybackGain);
        engine.NativeSoundGain = 0.5f;
        channel.Deserialize(reader.Object);
        Assert.Equal(0.25f, channel.Volume);
        Assert.Equal(0.5f, channel.PlaybackGain);
        Assert.True(channel.ConsoleMuted);
    }

    [Theory]
    [InlineData(OriginalGame.X1, 0x28)]
    [InlineData(OriginalGame.X2, 0x1A)]
    [InlineData(OriginalGame.X3, 0x1A)]
    public void ExtraLifeKeepsThePlayerVoiceUntilTheCueEnds(OriginalGame game, byte command)
    {
        engine.CommonAudio = game switch
        {
            OriginalGame.X1 => CommonAudioProfile.X1,
            OriginalGame.X2 => CommonAudioProfile.X2,
            _ => CommonAudioProfile.X3
        };
        Prepare("Common", command, game: game);
        // Use the real cursor and completion guard with silent, in-memory reads.
        using var voice = new PickupChannel();
        var outputs = (List<SoundChannel>)typeof(BaseEngine).GetField("soundChannels", Private)!.GetValue(engine)!;
        outputs[0] = voice;
        Mock.Get(prepared[0].Stream).Setup(s => s.Read(It.IsAny<byte[]>(), It.IsAny<int>(), It.IsAny<int>()))
            .Returns<byte[], int, int>((_, _, count) => count);
        engine.PlayCollectionSound(CollectionAudioAction.ExtraLife);
        Assert.Same(prepared[0], voice.Stream.Source);
        using var step = Source("step", "Native/X2/Sfx/Clips/step.flac");
        byte[] buffer = new byte[400];
        Assert.Equal(16, voice.Stream.Read(buffer, 0, 16));
        voice.Play(step);
        Assert.Same(prepared[0], voice.Stream.Source);
        Assert.Equal(1, voice.Starts);
        Assert.Equal(16, voice.Stream.Position);
        Assert.Equal(384, voice.Stream.Read(buffer, 0, buffer.Length));
        Assert.False(voice.OutputPending);
        Assert.False(voice.Stream.IgnoreUpdatesUntilPlayed);
        voice.Play(step);
        Assert.Same(step, voice.Stream.Source);
        Assert.Equal(2, voice.Starts);
    }

    [Fact]
    public void DifferentContextsAndDedicatedChannelsRemainIndependent()
    {
        var playback = Prepare("Song-19", 0x72);
        var belt = new NativeSoundRequest(OriginalGame.X2, 0x72, "machine", "Song-19", "test", 0);
        Assert.True(playback.Play(belt with { Context = "Song-29" }));
        Assert.True(playback.Play(belt));
        Assert.True(playback.Play(belt with { ChannelIndex = 2 }));
        Assert.Equal(3, channels.Count(c => c.Playing));
        channels[4].Stop();
        // A free earlier output must not take a second copy of the program on 6.
        Assert.True(playback.Play(belt with { Frame = 8 }));
        Assert.False(channels[4].Playing);
        Assert.Equal(2, channels[6].Starts);
        Assert.Equal(1, channels[2].Starts);
        Assert.False(channels[7].Playing);
        // A different owner may have taken 6 since the last native command.
        using var replacement = Source("other", "Native/X2/Sfx/Clips/other.flac");
        channels[6].Play(replacement);
        Assert.True(playback.Play(belt with { Frame = 16 }));
        Assert.Same(replacement, channels[6].Stream.Source);
        Assert.Equal(2, channels[4].Starts);
    }

    [Fact]
    public void RestoredFiniteProgramReusesItsOutputWithoutKeepingThePreviousFrameGuard()
    {
        var playback = Prepare("Song-19", 0x72);
        var request = new NativeSoundRequest(OriginalGame.X2, 0x72, "machine", "Song-19", "test", 8);
        Assert.True(playback.Play(request));
        var output = channels[4];
        var reader = new Mock<ISerializer>();
        reader.SetupSequence(r => r.ReadFloat()).Returns(0.25f).Returns(-1f);
        output.Stream.LoopPoint = -1;
        output.Deserialize(reader.Object);
        int count = output.Starts;
        Assert.True(playback.Play(request));
        Assert.Equal(count + 1, output.Starts);
        Assert.Same(output, Assert.Single(channels.Where(c => c.Playing)));
        Assert.True(playback.Play(request));
        Assert.Equal(count + 1, output.Starts);
    }

    [Theory]
    [InlineData(null, 2.75f, 4, 6, 7, 4, 7, 4)]
    [InlineData("canonical-apu-v1", 1f, 4, 4, 4, 4, 4, 4)]
    public void SharedOutputsStayBusyUntilTheLastDeviceTailDrains(
        string? profile, float gain, params int[] choices)
    {
        var playback = Prepare("Song-19", 0x72, profile);
        var request = new NativeSoundRequest(OriginalGame.X2, 0x72, "machine", "Song-19", "test", 0);
        for (int visit = 0; visit < choices.Length; visit++)
        {
            if (visit == 4)
                channels[7].Tail = false;
            if (visit == 5)
                foreach (var channel in channels) channel.Tail = false;

            Assert.All(channels, c => Assert.False(c.Playing));
            var before = channels.Select(c => c.PlaybackRevision).ToArray();
            Assert.True(playback.Play(request with { Frame = 8 * visit }));
            int selected = Assert.Single(Enumerable.Range(0, channels.Count)
                .Where(i => channels[i].PlaybackRevision != before[i]));
            Assert.Equal(choices[visit], selected);
            var output = channels[selected];
            Assert.True(output.ConsoleMuted);
            Assert.Equal((0.25f, gain, 1f), (output.Volume, output.PlaybackGain, output.CueGain));

            // SoundStreamHelper.Finish leaves Source installed. The device can
            // still have data to drain after the decoder reports end of stream.
            output.Stream.Playing = false;
            output.Tail = true;
        }
    }

    [Fact]
    public void BanksWithoutTheCaptureProfileKeepLegacyPoolSelection()
    {
        var playback = Prepare("Song-19", 0x72, null);
        var request = new NativeSoundRequest(OriginalGame.X2, 0x72, "machine", "Song-19", "test", 0);
        Assert.True(playback.Play(request));
        Assert.True(playback.Play(request with { Deduplicate = true }));
        Assert.Single(channels.Where(c => c.Playing));
        Assert.True(playback.Play(request));
        Assert.Equal(2, channels.Count(c => c.Playing));
        Assert.All(channels.Where(c => c.Playing), channel => Assert.Equal(2.75f, channel.PlaybackGain));
    }

    private NativeSoundPlayback Prepare(string context, byte command, string? profile = "canonical-apu-v1",
        OriginalGame game = OriginalGame.X2) =>
        Prepare(game, profile, context == "Song-19"
            ? [(context, command), ("Song-29", command)] : [(context, command)]);

    private NativeSoundPlayback Prepare(OriginalGame game, string? profile, params (string Bank, byte Command)[] effects)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.WaveStreamUtil))!
            .SetValue(engine, new Mock<WaveStreamFactory>(MockBehavior.Strict).Object);
        var playback = new NativeSoundPlayback(engine);
        typeof(BaseEngine).GetField("nativeSoundPlayback", Private)!.SetValue(engine, playback);
        var banks = (Dictionary<string, Dictionary<int, string>>)typeof(NativeSoundPlayback)
            .GetField("contexts", Private)!.GetValue(playback)!;
        var names = new Dictionary<string, int>();
        foreach (var (bank, command) in effects)
        {
            string label = $"Native/{game}/{bank}/{command:X2}";
            if (!banks.TryGetValue($"{game}/{bank}", out var commands))
                banks[$"{game}/{bank}"] = commands = new();
            commands.Add(command, label);
            names.Add(label, prepared.Count);
            prepared.Add(Source(label, $"Native/{game}/Sfx/Clips/{bank}-{command:X2}.flac", profile));
        }
        typeof(BaseEngine).GetField("precachedSounds", Private)!.SetValue(engine, prepared);
        typeof(BaseEngine).GetField("precachedSoundsByName", Private)!.SetValue(engine, names);
        return playback;
    }
}
