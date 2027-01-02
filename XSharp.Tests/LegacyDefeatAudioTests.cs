using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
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
        public void EndFade() => StopDefeatMusic();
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

    [Theory]
    [InlineData("Native/X2/Music/1A", true)]
    [InlineData("Native/X2/Music/1B", true)]
    [InlineData("Native/X2/Music/2D", true)]
    [InlineData("Native/X2/Music/2E", true)]
    [InlineData("Native/X2/Music/29", false)]
    [InlineData("Native/X2/Music/2B", false)]
    [InlineData("Native/X3/Music/1B", false)]
    public void X2DefeatFadesOnlyTheCurrentBattleTrack(string name, bool battle)
    {
        var boss = CreateAudioBoss(OriginalGame.X2);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.WaveStreamUtil))!.SetValue(engine, new Mock<WaveStreamFactory>().Object);
        using var track = DefeatTrack(name);
        using var channel = new DefeatAudioChannel();
        Set("soundChannels", Enumerable.Repeat<SoundChannel>(channel, 4).ToList());
        channel.Stream.UpdateSource(track, 8192L, 0L);
        channel.Stream.Play();
        Assert.Equal(1, boss.StageMusicGain);
        var fade = new NativeMusicFadeControl();
        fade.Submit(0xF6, 3);
        boss.StartFade();
        for (int frame = 0; frame < 90; frame++)
        {
            boss.AdvanceAudioFrame();
            fade.Advance();
            Assert.Equal(battle ? fade.Gain : 1, boss.StageMusicGain);
        }
        Assert.Equal(battle ? 0 : 1, boss.StageMusicGain);
        Assert.True(channel.Playing);
        boss.EndFade();
        Assert.Equal(!battle, channel.Playing);
        Assert.Equal(1, boss.StageMusicGain);
    }

    private static PrecachedSound DefeatTrack(string name)
    {
        var pcm = new Mock<IWaveStream>();
        pcm.SetupGet(s => s.BlockAlign).Returns(1);
        pcm.SetupGet(s => s.Length).Returns(8192);
        return new PrecachedSound(name, "battle-test", pcm.Object);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X1MaverickKeepsTheLethalHitUntilTheFirstExplosionVisit(bool chameleon, bool strict)
    {
        var player = Target();
        typeof(Player).GetProperty(nameof(Player.Physics))!.SetValue(player,
            strict ? PlayerPhysicsProfile.MegaManXStrict : PlayerPhysicsProfile.MegaManX);
        Boss boss = chameleon ? new XSharp.Bosses.X1.Chameleon() : new XSharp.Bosses.X1.Octopus();
        boss.Alive = true;
        boss.LockPlayerOnDefeat = false;
        Set("aliveEntities", new EntitySet<Entity>());
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!.SetValue(engine, new FadingControl());
        var effects = typeof(BaseEngine).GetMethod("HandleScreenEffects",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.CreateDelegate<Action>(engine);

        using var impact = DefeatTrack("Native/X1/Common/13");
        using var battle = DefeatTrack("Native/X1/Music/2E");
        using var explosion = DefeatTrack("Boss Explosion");
        var waves = new Mock<WaveStreamFactory>();
        waves.Setup(x => x.TimeToBytePosition(It.IsAny<IWaveStream>(), 5.651)).Returns(5651L);
        waves.Setup(x => x.TimeToBytePosition(It.IsAny<IWaveStream>(), 0.323)).Returns(323L);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.WaveStreamUtil))!.SetValue(engine, waves.Object);
        Set("precachedSounds", new List<PrecachedSound> { explosion });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Boss Explosion"] = 0 });
        using var hit = new DefeatAudioChannel();
        using var music = new DefeatAudioChannel();
        Set("soundChannels", new List<SoundChannel> { hit, hit, hit, music });
        hit.Stream.UpdateSource(impact, 8192L, 0L);
        music.Stream.UpdateSource(battle, 8192L, 0L);
        hit.Stream.Play();
        music.Stream.Play();

        boss.Die();
        for (int i = 0; i <= 60; i++)
        {
            if (i != 0) effects();
            Assert.True(engine.FreezingSprites);
            Assert.False(boss.Exploding);
            Assert.True(hit.Playing);
            Assert.False(music.Playing);
            Assert.Equal(0, music.Starts);
        }
        effects();
        Assert.False(engine.FreezingSprites);
        Assert.True(boss.Exploding);
        Assert.Equal(0, boss.ExplodingFrameCounter);
        Assert.Same(explosion, music.Stream.Source);
        Assert.Equal(1, music.Starts);
    }

    private void AssertFortressFade(Boss boss, bool started)
    {
        // Put only the real battle command on a silent channel for this
        // observation. Leave the encounter's other audio fixtures intact.
        var original = Get<List<SoundChannel>>("soundChannels");
        var factory = typeof(BaseEngine).GetProperty(nameof(BaseEngine.WaveStreamUtil))!;
        var previous = engine.WaveStreamUtil;
        using var channel = new DefeatAudioChannel();
        using var battle = DefeatTrack("Native/X2/Music/1B");
        try
        {
            factory.SetValue(engine, new Mock<WaveStreamFactory>().Object);
            Set("soundChannels", Enumerable.Repeat<SoundChannel>(channel, 4).ToList());
            channel.Stream.UpdateSource(battle, 8192L, 0L);
            Assert.Equal(started, boss.StageMusicGain < 1);
        }
        finally
        {
            Set("soundChannels", original);
            factory.SetValue(engine, previous);
        }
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
