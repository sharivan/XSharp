using Moq;
using Moq.Protected;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class LevelAudioTests : IDisposable
{
    private readonly BaseEngine previous = BaseEngine.Engine;
    private readonly BaseEngine engine = new Mock<BaseEngine>().Object;
    private readonly Mock<ISoundStream> stream = new();
    private readonly List<(string File, double Stop, double Loop)> plays = [];
    private int stopped;

    public LevelAudioTests()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
        var waves = new Mock<WaveStreamFactory>();
        waves.Setup(w => w.FromFile(It.IsAny<string>())).Returns(() => new Mock<IWaveStream>().Object);
        typeof(BaseEngine).GetProperty("WaveStreamUtil")!.SetValue(engine, waves.Object);
        Set("precachedSounds", new List<PrecachedSound>());
        Set("precachedSoundsByName", new Dictionary<string, int>());
        Set("precachedSoundsByFileName", new Dictionary<string, int>());
        stream.SetupProperty(s => s.Source);
        stream.SetupProperty(s => s.Playing);
        stream.SetupProperty(s => s.LoopPoint, -1L);
        stream.Setup(s => s.UpdateSource(It.IsAny<PrecachedSound>(), It.IsAny<double>(), It.IsAny<double>(), It.IsAny<bool>()))
            .Callback<PrecachedSound, double, double, bool>((sound, stop, loop, _) =>
            {
                stream.Object.Source = sound;
                stream.Object.LoopPoint = (long)loop;
                plays.Add((sound.RelativePath, stop, loop));
            });
        stream.Setup(s => s.Play()).Callback(() => stream.Object.Playing = true);
        stream.Setup(s => s.Stop()).Callback(() => { stopped++; stream.Object.Playing = false; });
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(stream.Object);
        channel.SetupProperty(c => c.CueGain, 1f);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
    }
    private void Set(string name, object value)
    {
        typeof(BaseEngine).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, value);
    }

    private static LevelSoundDefinition Sound(string json)
    {
        using var document = JsonDocument.Parse(json);
        return LevelSoundDefinition.Read(document.RootElement);
    }

    [Fact]
    public void NativeMusicFollowsTheLevelGameAndHonorsReplacedFiles()
    {
        var cue = Sound("""{"nativeCommand":43,"file":"Native/X3/Music/x3-music-2B.flac"}""");
        Assert.Equal((byte)0x2B, cue.NativeMusicCommand(OriginalGame.X3));
        Assert.Null(cue.NativeMusicCommand(OriginalGame.X2));
        Assert.Null(Sound("""{"nativeCommand":43,"file":"other.mp3"}""").NativeMusicCommand(OriginalGame.X3));
        Assert.Null(Sound("""{"file":"Native/X3/Music/x3-music-2B.flac"}""").NativeMusicCommand(OriginalGame.X3));
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("256")]
    [InlineData("null")]
    public void InvalidMusicCommandIsRejectedDuringValidation(string command)
    {
        using var input = JsonDocument.Parse($$"""{"nativeCommand":{{command}},"file":"test.flac"}""");
        Assert.Throws<InvalidDataException>(() => LevelPackage.ValidateMusicDefinition(input.RootElement));
    }

    [Theory]
    [InlineData("mp3")]
    [InlineData("wav")]
    [InlineData("flac")]
    public void LevelManifestPreloadsMusicAndDispatchesItsLoopRange(string extension)
    {
        var definition = Sound($$"""{"file":"Music/test.{{extension}}","stopTime":20,"loopTime":3} """);
        definition.Precache(engine);
        Assert.Empty(plays);
        typeof(BaseEngine).GetProperty("LevelAssetsPrecached")!.SetValue(engine, true);
        definition.PlayMusic(engine);
        Assert.Equal((Path.Combine("Music", "test." + extension), 20d, 3d), plays.Single());
    }

    [Theory]
    [InlineData("../outside.wav")]
    [InlineData("Music/../outside.wav")]
    [InlineData("C:/outside.wav")]
    [InlineData("/outside.wav")]
    [InlineData("Music//test.wav")]
    [InlineData("Music/test.exe")]
    [InlineData("Music/.. /outside.wav")]
    [InlineData("Music/NUL.wav")]
    [InlineData("Music/test.wav:stream")]
    public void LevelAudioRejectsPathsOutsideItsAssetRootAndUnsupportedFormats(string file)
    {
        Assert.Throws<InvalidDataException>(() => Sound(JsonSerializer.Serialize(new { file })));
    }

    [Theory]
    [InlineData(0, -1)]
    [InlineData(3, 3)]
    [InlineData(3, 4)]
    [InlineData(-2, -1)]
    public void LevelAudioRejectsInvalidExplicitLoopRanges(double stopTime, double loopTime)
    {
        Assert.Throws<InvalidDataException>(() => Sound(JsonSerializer.Serialize(new { file = "Music/test.wav", stopTime, loopTime })));
    }

    [Fact]
    public void AmbientInputsDispatchAndOnlyStopTheirOwnTrack()
    {
        var first = Sound("""{"name":"stage","file":"Music/stage.wav"}""");
        var second = Sound("""{"name":"boss","file":"Music/boss.wav"}""");
        first.Precache(engine);
        second.Precache(engine);
        var emitter = new AmbientGeneric { SoundName = "stage", StartSilent = true, StopTime = 20, LoopTime = 3 };
        emitter.PlaySound();
        Assert.True(emitter.Active);
        Assert.Single(plays);
        emitter.ToggleSound();
        Assert.False(emitter.Active);
        Assert.Equal(1, stopped);
        emitter.ToggleSound();
        Assert.True(emitter.Active);
        Assert.Equal(2, plays.Count);
        second.PlayMusic(engine);
        emitter.StopSound();
        Assert.Equal(1, stopped);
        Assert.True(stream.Object.Playing);
        emitter.Disable();
        emitter.PlaySound();
        Assert.Equal(3, plays.Count);
        Assert.Throws<InvalidOperationException>(() => new AmbientGeneric { SoundName = "stage", Channel = 8 }.PlaySound());
    }

    private sealed class TestEmitter : AmbientGeneric
    {
        public void Advance(int frames)
        {
            for (int i = 0; i < frames; i++)
                base.OnThink();
        }
    }

    [Theory]
    [InlineData("Volume")]
    [InlineData("FadeIn")]
    [InlineData("FadeOut")]
    public void AmbientGainInputsAreExposedToLevelOutputs(string input)
    {
        var schema = EntitySchema.Describe("ambient_generic", typeof(AmbientGeneric));
        var handler = Assert.Single(schema.Inputs, i => i.Name == input);
        Assert.Equal(typeof(float), Assert.Single(handler.Method.GetParameters()).ParameterType);
    }

    [Fact]
    public void FadeUsesFiveStepsPerSecondAndStopsOnlyAfterCrossingZero()
    {
        Sound("""{"name":"stage","file":"Music/stage.wav"}""").Precache(engine);
        var emitter = new TestEmitter { SoundName = "stage" };
        var channel = engine.GetSoundChannelByIndex(3);
        emitter.PlaySound();
        emitter.FadeOut(1);
        emitter.Advance(5);
        Assert.Equal(1f, channel.CueGain);
        emitter.Advance(1);
        Assert.Equal(.8f, channel.CueGain);
        emitter.Advance(48);
        Assert.Equal(0f, channel.CueGain);
        Assert.True(emitter.Playing);
        emitter.Advance(12);
        Assert.False(emitter.Active);
        Assert.False(emitter.Playing);
        Assert.Equal(1, stopped);
    }

    [Fact]
    public void VolumeAndReversedRampAffectOnlyTheCurrentPlayback()
    {
        Sound("""{"name":"stage","file":"Music/stage.wav"}""").Precache(engine);
        var emitter = new TestEmitter { SoundName = "stage" };
        var channel = engine.GetSoundChannelByIndex(3);
        emitter.PlaySound();
        emitter.PlaySound();
        Assert.Equal(2, plays.Count);
        emitter.SetVolume(4.24f);
        Assert.Equal(.42f, channel.CueGain);
        emitter.FadeOut(1);
        emitter.Advance(6);
        Assert.Equal(.22f, channel.CueGain);
        emitter.FadeIn(1);
        emitter.Advance(6);
        Assert.Equal(.42f, channel.CueGain);
        emitter.FadeOut(0);
        emitter.Advance(60);
        Assert.Equal(.42f, channel.CueGain);
        emitter.SetVolume(12);
        Assert.Equal(1f, channel.CueGain);
        emitter.FadeOut(1);
        emitter.Advance(6);
        engine.PlaySound(3, "stage");
        Assert.False(emitter.Playing);
        emitter.SetVolume(0);
        emitter.Advance(120);
        Assert.Equal(1f, channel.CueGain);
        Assert.True(channel.Playing);
        Assert.Equal(0, stopped);
    }

    [Fact]
    public void ReplacedEmitterCannotStopEvenAnIdenticalCue()
    {
        Sound("""{"name":"stage","file":"Music/stage.wav"}""").Precache(engine);
        var first = new AmbientGeneric { SoundName = "stage" };
        var second = new AmbientGeneric { SoundName = "stage" };
        first.PlaySound();
        second.PlaySound();
        first.StopSound();
        Assert.True(stream.Object.Playing);
        second.Channel = 8;
        second.SoundName = "edited";
        second.StopSound();
        Assert.False(stream.Object.Playing);
    }

    [Fact]
    public void BlockedPlayNeverTakesOwnershipAndToggleRestartsAnEndedCue()
    {
        Sound("""{"name":"stage","file":"Music/stage.wav"}""").Precache(engine);
        var owner = new AmbientGeneric { SoundName = "stage" };
        var blocked = new AmbientGeneric { SoundName = "stage" };
        owner.PlaySound();
        stream.SetupGet(s => s.IgnoreUpdatesUntilPlayed).Returns(true);
        var channel = engine.GetSoundChannelByIndex(3);
        channel.SavedVolume = .5f;
        blocked.PlaySound();
        Assert.Equal(.5f, channel.SavedVolume);
        Assert.False(blocked.Active);
        blocked.StopSound();
        Assert.True(stream.Object.Playing);
        stream.Object.Playing = false;
        owner.ToggleSound();
        Assert.Equal(-1f, channel.SavedVolume);
        Assert.Equal(2, plays.Count);
    }

    [Fact]
    public void ExplicitLoopIsNotRestartedByDuplicatePlay()
    {
        Sound("""{"name":"stage","file":"Music/stage.wav"}""").Precache(engine);
        var emitter = new AmbientGeneric { SoundName = "stage", StopTime = 20, LoopTime = 3 };
        emitter.PlaySound();
        emitter.PlaySound();
        Assert.Single(plays);
    }

    [Fact]
    public void PackagePreflightAcceptsMusicAndEmittersAndRejectsInvalidEmitterChannels()
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["music"] = JsonNode.Parse("""{"file":"Music/test.flac"}""");
        fixture["entities/entities.json"].AsArray().Add(JsonNode.Parse("""{"ClassName":"ambient_generic","Properties":{"file":"Music/test.flac","targetname":"music","startSilent":true}}"""));
        using (var archive = LevelPackageTests.Archive(fixture))
            LevelPackage.Read(archive).ValidateForRuntime();
        fixture["entities/entities.json"][0]!["Properties"]!["channel"] = 8;
        using var invalid = LevelPackageTests.Archive(fixture);
        Assert.Throws<InvalidDataException>(() => LevelPackage.Read(invalid).ValidateForRuntime());
    }

    public void Dispose()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, previous);
    }
}
