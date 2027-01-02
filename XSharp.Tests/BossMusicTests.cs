using Moq;
using Moq.Protected;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Enemies.Bosses.Bosspider;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Entities.Enemies.Bosses.DRex;
using XSharp.Engine.Entities.Enemies.Bosses.RangdaBangda;
using XSharp.Engine.Entities.Enemies.Bosses.Sigma;
using XSharp.Engine.Entities.Enemies.Bosses.Vile;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

/// <summary>Exercises actual music dispatch, precaching and stop behavior without opening audio devices.</summary>
public sealed class BossMusicTests : IDisposable
{
    // Music dispatch does not need to construct HUDs, animations or the actor factory lifecycle.
    private sealed class DirectBossReference : EntityReference<Boss>
    {
        internal DirectBossReference(Boss boss)
        {
            target = boss;
        }
    }

    private readonly BaseEngine engine = new Mock<BaseEngine>().Object;
    private readonly BaseEngine previousEngine = BaseEngine.Engine;
    private readonly Mock<ISoundStream> stream = new();
    private readonly List<(string Path, double Stop, double Loop)> played = [];

    public BossMusicTests()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
        var waves = new Mock<WaveStreamFactory>();
        waves.Setup(factory => factory.FromFile(It.IsAny<string>())).Returns(() => new Mock<IWaveStream>().Object);
        typeof(BaseEngine).GetProperty("WaveStreamUtil")!.SetValue(engine, waves.Object);
        Set("precachedSounds", new List<PrecachedSound>());
        Set("precachedSoundsByName", new Dictionary<string, int>());
        Set("precachedSoundsByFileName", new Dictionary<string, int>());
        stream.SetupProperty(sound => sound.Source);
        stream.SetupProperty(sound => sound.Playing);
        stream.Setup(sound => sound.UpdateSource(It.IsAny<PrecachedSound>(), It.IsAny<double>(), It.IsAny<double>(), It.IsAny<bool>()))
            .Callback<PrecachedSound, double, double, bool>((sound, stop, loop, _) =>
            {
                stream.Object.Source = sound;
                played.Add((sound.RelativePath, stop, loop));
            });
        stream.Setup(sound => sound.Play()).Callback(() => stream.Object.Playing = true);
        stream.Setup(sound => sound.Stop()).Callback(() => stream.Object.Playing = false);
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(stream.Object);
        Set("soundChannels", new List<SoundChannel> { channel.Object, channel.Object, channel.Object, channel.Object });
        Set("romLoaded", true);
        Boss.Precache();
    }

    [Fact]
    public void StandardBossPrecacheDoesNotLoadFortressMusic()
    {
        var cues = (Dictionary<string, int>)typeof(BaseEngine)
            .GetField("precachedSoundsByName", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        Assert.Contains("Boss Battle", cues.Keys);
        Assert.DoesNotContain("Sigma Boss Intro", cues.Keys);
        Assert.DoesNotContain("Sigma Boss Battle", cues.Keys);
        engine.StopBossBattleOST();
    }

    private void Set(string name, object value)
    {
        typeof(BaseEngine)
        .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, value);
    }

    public static IEnumerable<object[]> BossEntryTypes()
    {
        var assemblies = new[] { typeof(Boss).Assembly, typeof(Bosspider).Assembly,
            typeof(XSharp.Bosses.X2.X2BossesModule).Assembly, typeof(XSharp.Bosses.X3.X3BossesModule).Assembly };
        foreach (var type in assemblies.Distinct().SelectMany(a => a.GetTypes())
            .Where(t => typeof(Boss).IsAssignableFrom(t) && !t.IsAbstract && t.GetConstructor(Type.EmptyTypes) != null))
            foreach (bool directRom in new[] { false, true })
                yield return new object[] { type, directRom };
    }

    [Theory]
    [MemberData(nameof(BossEntryTypes))]
    public void BossEntrySchedulesIntroductionForAssetAndLegacyRomHosts(Type bossType, bool directRom)
    {
        Set("romLoaded", directRom);
        var boss = (Boss) Activator.CreateInstance(bossType)!;
        if (boss is FortressBoss)
            FortressBoss.PrecacheFortressMusic();
        if (boss is JediSigma)
            FortressBoss.PrecacheIntroduction();
        Set("boss", new DirectBossReference(boss));
        if (boss is JediSigma)
            engine.StartSigmaBossBattle();
        else
            engine.StartBossBattle();
        Assert.True(engine.BossBattle);
        Assert.True(engine.BossIntroducing);
        if (boss is XSharp.Bosses.X1.RangdaRoom or XSharp.Bosses.X1.DRexRoom or
            XSharp.Bosses.X1.Eagle or XSharp.Bosses.X1.Chameleon or XSharp.Bosses.X1.Octopus or XSharp.Bosses.X1.Mammoth or XSharp.Bosses.X1.Armadillo or XSharp.Bosses.X1.Mandrill or XSharp.Bosses.X1.Kuwanger or
            XSharp.Bosses.X2.WheelGator or XSharp.Bosses.X2.MagnaCentipede or XSharp.Bosses.X2.CrystalSnail or XSharp.Bosses.X2.BubbleCrab or XSharp.Bosses.X2.MorphMoth or XSharp.Bosses.X2.WireSponge or XSharp.Bosses.X2.FlameStag or
            XSharp.Bosses.X2.Violen or XSharp.Bosses.X2.X2HunterBody or
            XSharp.Bosses.X2.SergesTank or XSharp.Bosses.X2.AgileFlyer or
            XSharp.Bosses.X3.BlizzardBuffalo or XSharp.Bosses.X3.BlastHornet or XSharp.Bosses.X3.GravityBeetle or
            XSharp.Bosses.X3.ToxicSeahorse or XSharp.Bosses.X3.VoltCatfish or XSharp.Bosses.X3.CrushCrawfish or
            XSharp.Bosses.X3.TunnelRhino or XSharp.Bosses.X3.NeonTiger or XSharp.Bosses.X3.PressDisposer or
            XSharp.Bosses.X3.Godkarmachine or XSharp.Bosses.X3.VileMkII or XSharp.Bosses.X3.VoltKurageil or
            XSharp.Bosses.X3.DoctorDoppler or XSharp.Bosses.X3.Maoh)
        {
            Assert.True(boss.ControlsDoorIntroduction);
            Assert.Equal(0, engine.DelayedActionFrames);
            Assert.NotNull(engine.DelayedAction);
            Assert.Same(boss, engine.DelayedAction.Target);
            Assert.Equal(nameof(Boss.Spawn), engine.DelayedAction.Method.Name);
            Assert.Empty(played);
            return;
        }
        Assert.False(boss.ControlsDoorIntroduction);
        Assert.Equal(boss is JediSigma ? 60 : boss is ChillPenguin ? 59 : 64, engine.DelayedActionFrames);
        Assert.NotNull(engine.DelayedAction);
        Assert.Same(boss, engine.DelayedAction.Target);
        if (boss is JediSigma)
        {
            Assert.Empty(played);
            return;
        }
        Assert.Single(played);
        bool sigmaMusic = boss.UsesSigmaBossMusic;
        Assert.Equal(sigmaMusic ? @"OST\X1\05 - Sigma Intro 1.mp3" : @"OST\X1\19 - Boss Intro.mp3", played[0].Path);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EntryWithoutARegisteredBossDoesNotStartAnIncompleteBattle(bool sigma)
    {
        Set("romLoaded", false);
        if (sigma)
            engine.StartSigmaBossBattle();
        else
            engine.StartBossBattle();
        Assert.False(engine.BossBattle);
        Assert.Null(engine.DelayedAction);
        Assert.Empty(played);
    }

    [Theory]
    [InlineData(typeof(Bosspider), true)]
    [InlineData(typeof(Vile), true)]
    [InlineData(typeof(RideArmorVile), true)]
    [InlineData(typeof(RangdaBangda), true)]
    [InlineData(typeof(DRex), true)]
    [InlineData(typeof(ChillPenguin), false)]
    public void RoomEntryAndHealthFillSelectMatchingTracksAndExistingLoops(Type bossType, bool sigmaMusic)
    {
        var boss = (Boss) Activator.CreateInstance(bossType)!;
        if (boss is FortressBoss)
            FortressBoss.PrecacheFortressMusic();
        Set("boss", new DirectBossReference(boss));
        engine.StartBossBattle();
        Assert.Equal(sigmaMusic
            ? (@"OST\X1\05 - Sigma Intro 1.mp3", 16.418, 8.226)
            : (@"OST\X1\19 - Boss Intro.mp3", 13.0, 6.328125), played.Single());
        Assert.True(engine.BossBattle);
        Assert.Equal(boss is ChillPenguin ? 59 : 64, engine.DelayedActionFrames);

        typeof(Boss).GetMethod("OnPlayBossBattleOST", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(boss, null);
        Assert.Equal(sigmaMusic
            ? (@"OST\X1\06 - Sigma Boss Battle.mp3", 55.348, 0.023)
            : (@"OST\X1\20 - Boss Battle.mp3", 57.0, 28.798), played.Last());
        engine.StopBossBattleOST();
        Assert.False(stream.Object.Playing);
    }

    [Fact]
    public void RepeatedDoorAdmissionDoesNotRestartTheIntroduction()
    {
        var boss = new ChillPenguin();
        Set("boss", new DirectBossReference(boss));
        engine.StartBossBattle();
        var pending = engine.DelayedAction;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.DelayedActionFrameCounter))!.SetValue(engine, 12);
        engine.StartBossBattle();
        Assert.Equal(12, engine.DelayedActionFrameCounter);
        Assert.Same(pending, engine.DelayedAction);
        Assert.Single(played);
    }

    [Fact]
    public void JediSigmaDefersTheHatchCueUntilThePairAppears()
    {
        var boss = new JediSigma();
        FortressBoss.PrecacheIntroduction();
        Set("boss", new DirectBossReference(boss));
        engine.PrecacheSound("Jedi Sigma Battle", @"OST\X1\28 - Sigma Battle.mp3");
        engine.StartSigmaBossBattle();
        Assert.Empty(played);
        typeof(Boss).GetMethod("OnPlayBossBattleOST", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(boss, null);
        Assert.Equal((@"OST\X1\28 - Sigma Battle.mp3", 35.020, 17.339), played.Last());
        engine.StopBossBattleOST();
        Assert.False(stream.Object.Playing);
    }

    [Fact]
    public void WolfSigmaUsesItsOwnLongTrackAndStopsIndependentlyOfOtherMusic()
    {
        engine.PrecacheSound("Wolf Sigma Battle", @"OST\X1\30 - Sigma Battle 2.mp3");
        engine.PlayWolfSigmaBatleOST();
        Assert.Equal((@"OST\X1\30 - Sigma Battle 2.mp3", 105.582, 52.020), played.Single());
        engine.StopBossBattleOST();
        Assert.False(stream.Object.Playing);

        engine.PlayOST("Boss Intro", 13, 6.328125);
        engine.StopBossBattleOST();
        Assert.True(stream.Object.Playing);
    }

    public void Dispose()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, previousEngine);
    }
}
