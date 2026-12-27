using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private const string DefeatPath = @"X1\Boss Explosion.wav";

    private sealed class RestoredAudioBoss : Boss
    {
        public OriginalGame Game { get; set; }
        public override OriginalGame SoundGame => Game;
        protected override void OnCreate() { }
        public void StartFade() => BeginDefeatMusicFade();
    }

    private sealed class DefeatAudioChannel : SoundChannel
    {
        public int Starts { get; private set; }
        public override float Volume { get; set; }
        protected override ISoundStream CreateSoundStream() => new SoundStreamHelper();
        protected override void Init(ISoundStream stream) { }
        protected override void Play() => Starts++;
        public override void StopPlayer() { }
    }

    private RestoredAudioBoss CreateAudioBoss(OriginalGame game)
    {
        var type = typeof(RestoredAudioBoss);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        var actor = engine.Entities.Create<RestoredAudioBoss>().Target;
        actor.Game = game;
        actor.Alive = true;
        actor.LockPlayerOnDefeat = false;
        return actor;
    }

    // Use the actual stream and channel wire formats. The fake device records
    // every start, including a brief unwanted start followed by a stop.
    private void CheckDefeatAudioRestore(int suppressed, string name = "Boss Explosion", string path = DefeatPath,
        long end = 5651, long loop = 323, bool playing = true)
    {
        var pcm = new Mock<IWaveStream>();
        pcm.SetupGet(x => x.BlockAlign).Returns(1);
        pcm.SetupGet(x => x.Length).Returns(6000L);
        var waves = new Mock<WaveStreamFactory>();
        waves.Setup(x => x.TimeToBytePosition(pcm.Object, 5.651)).Returns(5651L);
        waves.Setup(x => x.TimeToBytePosition(pcm.Object, 0.323)).Returns(323L);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.WaveStreamUtil))!.SetValue(engine, waves.Object);
        using var clip = new PrecachedSound(name, path, pcm.Object);
        Set("precachedSounds", new List<PrecachedSound> { clip });
        Set("precachedSoundsByFileName", new Dictionary<string, int> { [path] = 0 });

        var channels = Enumerable.Range(0, 6).Select(_ => new DefeatAudioChannel()).ToArray();
        Set("soundChannels", channels.Cast<SoundChannel>().ToList());
        using var bytes = new MemoryStream();
        using var writer = new EngineBinarySerializer(bytes);
        writer.WriteSnapshotHeader();
        for (int i = 0; i < channels.Length; i++)
        {
            using var source = new DefeatAudioChannel { Volume = 0.5f, SavedVolume = 0.75f };
            source.Stream.UpdateSource(clip, end, loop);
            source.Stream.Position = 400 + i;
            if (playing) source.Stream.Play();
            source.Serialize(writer);
        }
        writer.WriteInt(0x78563412);
        bytes.Position = 0;
        using var reader = new EngineBinarySerializer(bytes);
        Assert.True(reader.ReadSnapshotHeader());
        engine.RestoreSoundChannels(reader);
        Assert.Equal(0x78563412, reader.ReadInt());
        Assert.Equal(bytes.Length, bytes.Position);
        for (int i = 0; i < channels.Length; i++)
        {
            using var channel = channels[i];
            bool expected = playing && i != suppressed;
            Assert.Equal(expected, channel.Playing);
            Assert.Equal(expected ? 1 : 0, channel.Starts);
            Assert.Equal(0.5f, channel.Volume);
            Assert.Equal(0.75f, channel.SavedVolume);
            Assert.Same(clip, channel.Stream.Source);
            Assert.Equal(400L + i, channel.Stream.Position);
            Assert.Equal(end, channel.Stream.StopPoint);
            Assert.Equal(loop, channel.Stream.LoopPoint);
        }
    }

    [Theory]
    [InlineData(OriginalGame.X2, true, 2)]
    [InlineData(OriginalGame.X2, false, 3)]
    [InlineData(OriginalGame.X3, false, 3)]
    [InlineData(OriginalGame.X1, false, -1)]
    public void RestoringOldDefeatSuppressesOnlyTheOriginalLoopChannel(OriginalGame game, bool fade, int suppressed)
    {
        var actor = CreateAudioBoss(game);
        // The old actor had Exploding, but neither shared burst timer.
        typeof(Boss).GetProperty(nameof(Boss.Exploding))!.SetValue(actor, true);
        if (fade) actor.StartFade();
        CheckDefeatAudioRestore(suppressed);
    }

    [Theory]
    [InlineData("Native/X2/Music/1A", "Native/X2/Music/Battle.wav", 5651, 323, true)]
    [InlineData("Boss Explosion", "Custom/Boss Explosion.wav", 5651, 323, true)]
    [InlineData("Other", DefeatPath, 5651, 323, true)]
    [InlineData("Boss Explosion", DefeatPath, 5651, -1, true)]
    [InlineData("Boss Explosion", DefeatPath, 5651, 324, true)]
    [InlineData("Boss Explosion", DefeatPath, 5650, 323, true)]
    [InlineData("Boss Explosion", DefeatPath, 5651, 323, false)]
    public void RestoringOldDefeatPreservesOtherCuesAndRanges(string name, string path, int end, int loop, bool playing)
    {
        var actor = CreateAudioBoss(OriginalGame.X2);
        typeof(Boss).GetProperty(nameof(Boss.Exploding))!.SetValue(actor, true);
        CheckDefeatAudioRestore(-1, name, path, end, loop, playing);
    }

    [Theory]
    [InlineData(OriginalGame.X2, false)]
    [InlineData(OriginalGame.X2, true)]
    [InlineData(OriginalGame.X3, false)]
    [InlineData(OriginalGame.X3, true)]
    public void CurrentOrNonExplodingBossDoesNotSuppressAnyLoop(OriginalGame game, bool exploding)
    {
        var actor = CreateAudioBoss(game);
        if (exploding) actor.Explode();
        CheckDefeatAudioRestore(-1);
    }
}
