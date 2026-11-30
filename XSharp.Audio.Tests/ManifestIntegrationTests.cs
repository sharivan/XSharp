using Moq;
using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Sound;
using XSharp.Serialization;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace XSharp.Audio.Tests;

public sealed partial class ManifestIntegrationTests : IDisposable
{
    private readonly BaseEngine previous = BaseEngine.Engine;
    private readonly BaseEngine engine = new Mock<BaseEngine>().Object;
    private readonly SilentChannel channel = new();
    private readonly string fixtures = Path.Combine(AppContext.BaseDirectory, "Fixtures");

    public ManifestIntegrationTests()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
        typeof(BaseEngine).GetProperty("WaveStreamUtil")!.SetValue(engine, new NAudioWaveStreamFactory());
        Set("precachedSounds", new List<PrecachedSound>());
        Set("precachedSoundsByName", new Dictionary<string, int>());
        Set("precachedSoundsByFileName", new Dictionary<string, int>());
        Set("soundChannels", new List<SoundChannel> { channel, channel, channel, channel });
        engine.SoundAssetsDirectory = fixtures;
    }

    [Theory]
    [InlineData(0, 4)]
    [InlineData(1, 4)]
    [InlineData(2, 4)]
    public void EngineLoadsManifestIdAndAppliesExactPcmLoopWithoutSeconds(int id, int align)
    {
        Assert.True(engine.PrecacheSoundFromManifest("native", "manifest.json", id));
        engine.PlayOST("native");
        Assert.Equal(2000L * align, channel.Stream.LoopPoint);
        Assert.Equal((id == 2 ? 22050L : 16020L) * align, channel.Stream.StopPoint);
        Assert.True(channel.Playing);
        Assert.NotNull(channel.Stream.Source.Metadata);
    }

    [Fact]
    public void DirectFilePrecacheFindsSiblingManifestAndRetainsExplicitTimeOverrides()
    {
        engine.PrecacheSound("native", "tone.flac");
        engine.PlayOST("native");
        Assert.Equal(8000, channel.Stream.LoopPoint);
        engine.PlayOST("native", 0.4, 0.1);
        Assert.Equal(3204L * 4, channel.Stream.LoopPoint);
        Assert.Equal(12816L * 4, channel.Stream.StopPoint);
        channel.ClearSoundStopPoint();
        Assert.Equal(channel.Stream.Length, channel.Stream.StopPoint);
    }

    [Fact]
    public void SaveStateRestoresIndependentPositionLoopAndNextSamples()
    {
        engine.PrecacheSoundFromManifest("native", "manifest.json", 1);
        engine.PlayOST("native");
        byte[] discard = new byte[12000];
        channel.Stream.Read(discard, 0, discard.Length);
        using var state = new MemoryStream();
        using var serializer = new BinarySerializer(state);
        channel.Serialize(serializer);
        byte[] expected = new byte[4096];
        channel.Stream.Read(expected, 0, expected.Length);
        engine.PrecacheSoundFromManifest("other", "manifest.json", 2);
        engine.PlayOST("other");
        state.Position = 0;
        channel.Deserialize(serializer);
        Assert.Equal(12000, channel.Stream.Position);
        Assert.Equal(8000, channel.Stream.LoopPoint);
        byte[] actual = new byte[4096];
        channel.Stream.Read(actual, 0, actual.Length);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void IgnoredUpdatesLeaveTheActiveChannelCursorAndDeviceUntouched()
    {
        engine.PrecacheSound("native", "tone.flac");
        engine.PrecacheSound("other", "tone.mp3");
        engine.PlaySound(0, "native", true);
        channel.Stream.Read(new byte[64], 0, 64);
        int stops = channel.Stops;
        engine.PlaySound(0, "other");
        Assert.Equal(64, channel.Stream.Position);
        Assert.Equal(stops, channel.Stops);
        Assert.Equal("tone.flac", channel.Stream.Source.RelativePath);
    }

    [Fact]
    public void MissingIdsAndConflictingNamesDoNotChangeTheCache()
    {
        Assert.Throws<KeyNotFoundException>(() => engine.PrecacheSoundFromManifest("absent", "manifest.json", 100));
        engine.PrecacheSound("first", "tone.flac");
        engine.PrecacheSound("second", "tone.mp3");
        Assert.Throws<DuplicatePrecachedSoundNameException>(() => engine.PrecacheSound("first", "tone.mp3"));
    }

    [Theory]
    [InlineData("schema")]
    [InlineData("loop")]
    [InlineData("rate")]
    [InlineData("frames")]
    [InlineData("alias")]
    [InlineData("id")]
    public void MalformedManifestsAreRejected(string fault)
    {
        var json = JsonNode.Parse(File.ReadAllText(Path.Combine(fixtures, "manifest.json")))!;
        var entries = json["entries"]!.AsArray();
        switch (fault)
        {
            case "schema":
                json["schema"] = 2;
                break;
            case "loop":
                entries[0]!["loop"]!["startFrame"] = 16020;
                break;
            case "rate":
                entries[0]!["sampleRate"] = 0;
                break;
            case "frames":
                entries[0]!["audioFrames"] = -1;
                break;
            case "alias":
                entries[1]!["file"] = "tone.wav";
                break;
            case "id":
                entries[1]!["id"] = 0;
                break;
        }
        string temporary = Path.GetTempFileName();
        try
        {
            File.WriteAllText(temporary, json.ToJsonString());
            Assert.Throws<InvalidDataException>(() => AudioAssetManifest.Load(temporary));
        }
        finally { File.Delete(temporary); }
    }

    private void Set(string name, object value)
    {
        typeof(BaseEngine)
        .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, value);
    }

    public void Dispose()
    {
        channel.Dispose();
        var sounds = (List<PrecachedSound>) typeof(BaseEngine).GetField("precachedSounds", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        foreach (var sound in sounds)
            sound.Dispose();
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, previous);
    }

    private sealed class SilentChannel : SoundChannel
    {
        public int Stops
        {
            get; private set;
        }
        public override float Volume { get; set; } = 1;
        protected override ISoundStream CreateSoundStream()
        {
            return new NAudioSoundStream();
        }

        protected override void Init(ISoundStream stream)
        {
        }
        protected override void Play()
        {
        }
        public override void StopPlayer()
        {
            Stops++;
        }
    }
}
