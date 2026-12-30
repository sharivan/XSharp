using System.Reflection;
using System.Security.Cryptography;
using Moq;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Levels;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class SandboxStageRecoveryTests
{
    private const string Debris = "Objects/X3/CrawfishDebris.bin";

    [Theory]
    [InlineData(OriginalGame.X1, 1, 0)]
    [InlineData(OriginalGame.X1, 5, 0)]
    [InlineData(OriginalGame.X1, 6, 0)]
    [InlineData(OriginalGame.X3, 1, 0, StageVariant.Original)]
    [InlineData(OriginalGame.X3, 1, 0, StageVariant.BeetleDefeated)]
    [InlineData(OriginalGame.X3, 3, 0, StageVariant.Original)]
    [InlineData(OriginalGame.X3, 3, 1)]
    [InlineData(OriginalGame.X3, 5, 0, StageVariant.Original)]
    [InlineData(OriginalGame.X3, 6, 0, StageVariant.Original)]
    [InlineData(OriginalGame.X3, 8, 0)]
    [InlineData(OriginalGame.X3, 9, 0)]
    [InlineData(OriginalGame.X3, 10, 0, StageVariant.Original)]
    [InlineData(OriginalGame.X3, 10, 0, StageVariant.BitAndByteDestroyed)]
    [InlineData(OriginalGame.X3, 11, 0, StageVariant.VileAlive)]
    [InlineData(OriginalGame.X3, 11, 0, StageVariant.Original)]
    [InlineData(OriginalGame.X3, 12, 0)]
    [InlineData(OriginalGame.X3, 13, 0)]
    public void TheModuleSuppliesBanksMissingFromTheProfile(OriginalGame game, int level, ushort point,
        StageVariant variant = StageVariant.Automatic)
    {
        using var stage = new PackagedStage(false, nativeCameraBounds: true) { IncludeStageObject = _ => false };
        if (game == OriginalGame.X3)
            stage.LoadX3(level, point, levelTest: true, variant: variant);
        else
            stage.LoadX1(level, point, levelTest: true);
        stage.Tick();
        Assert.Equal(game, stage.Game.CurrentGame);
        Assert.Equal(StageNumber(level, variant), stage.Game.CurrentStage);
        Assert.Equal(point, stage.Game.CurrentCheckpoint.Point);
        Assert.True(stage.Game.LevelAssetsPrecached);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AValidatedMapSwitchCancelsThePreviousScreenAndMusicCallbacks(bool dying)
    {
        using var stage = new PackagedStage(false);
        stage.LoadX1(9, 4, levelTest: true);
        var game = stage.Game;
        var next = Level(OriginalGame.X1, 10);
        if (dying) game.StartDyingEffect();
        else game.OnPlayerTeleported();
        bool stopped = false;
        game.StartFadingOST(0, 2, () => stopped = true);
        var callback = game.FadingControl.OnFadingComplete;
        Assert.NotNull(callback);
        Assert.Throws<ArgumentOutOfRangeException>(() => game.LoadLevel(next, ushort.MaxValue));
        Assert.Same(callback, game.FadingControl.OnFadingComplete);
        Assert.True(game.FadingOST);
        game.LoadLevel(next, 1);
        Assert.False(game.FadingControl.Fading);
        Assert.Null(game.FadingControl.OnFadingComplete);
        Assert.False(game.FadingOST);
        Assert.Null(game.OnFadingOSTComplete);
        Assert.False(game.DyingEffectActive);
        for (int i = 0; i < 4; i++) stage.Tick();
        Assert.False(stopped);
        Assert.Equal(1, game.CurrentCheckpoint.Point);
    }

    [Fact]
    public void RetryAfterUnavailableCrawfishDebrisDoesNotDuplicateTheMaceOwner()
    {
        using var stage = new PackagedStage(false);
        var engine = stage.Game;
        var source = FailFirstDebrisRead(engine);
        var missing = Assert.Throws<TargetInvocationException>(() => engine.CallPrecacheAction<HammaHamma>());
        Assert.Equal(Debris, Assert.IsType<FileNotFoundException>(missing.GetBaseException()).FileName);
        engine.CallPrecacheAction<HammaHamma>();
        engine.CallPrecacheAction<HammaHamma>();
        source.Verify(a => a.GetManifestResourceStream(Debris), Times.Exactly(2));
        Assert.NotNull(engine.GetSpriteSheetByName(HammaHamma.Data.Key));
    }

    [Theory]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void SwitchingToPenguinPreparesTheX1VictoryCue(OriginalGame first)
    {
        using var stage = new PackagedStage(false, nativeCameraBounds: true);
        var engine = stage.Game;
        stage.MountData(OriginalGame.X1);
        if (first == OriginalGame.X2)
            stage.LoadX2(1, 0);
        else
            stage.LoadX3(2, 0, levelTest: true);
        stage.Tick();
        Assert.Equal(first, engine.CurrentGame);
        engine.LoadLevel(Level(OriginalGame.X1, 8), 2);
        Assert.Equal(OriginalGame.X1, engine.CurrentGame);
        Assert.Equal(2, engine.CurrentCheckpoint.Point);
        engine.BeginBossVictory(engine.Player);
        Assert.Contains("Boss Defeated", engine.precachedSoundsByName.Keys);
        Assert.True(engine.Player.InputLocked);
        Assert.NotNull(engine.DelayedAction);
        Assert.Equal(390, engine.DelayedActionFrames);
        stage.Tick();
    }

    [Fact]
    public void MissingOptionalVictoryCueWarnsAndKeepsDepartureScheduled()
    {
        using var stage = new PackagedStage(false);
        var engine = stage.Game;
        stage.LoadX1(8, 2, levelTest: true);
        stage.Tick();
        engine.PlayerPhysics = Engine.Players.PlayerProfile.X1.Physics;
        Assert.True(engine.precachedSoundsByName.Remove("Boss Defeated"));
        var messages = new List<EngineLogEntry>();
        engine.Logged += messages.Add;
        engine.BeginBossVictory(engine.Player);
        Assert.NotNull(engine.DelayedAction);
        Assert.Equal(390, engine.DelayedActionFrames);
        stage.Tick();
        var warning = Assert.Single(messages, x => x.Message.Contains("Boss Defeated"));
        Assert.Equal(EngineLogSeverity.Warning, warning.Severity);
        Assert.True(engine.DelayedActionFrameCounter > 0);
    }

    [Fact]
    public void AFileMissingAtPrecacheWarnsOnlyOnceAndCanBeRetried()
    {
        using var stage = new PackagedStage(false);
        var engine = stage.Game;
        var decoder = Mock.Get(engine.WaveStreamUtil);
        const string file = "21 - Boss Defeated.mp3";
        bool absent = true;
        var messages = new List<EngineLogEntry>();
        engine.Logged += messages.Add;
        decoder.Setup(w => w.FromFile(It.Is<string>(p => absent && p.EndsWith(file, StringComparison.Ordinal))))
            .Throws(new FileNotFoundException("Unavailable victory track.", file));
        stage.LoadX1(8, 2, levelTest: true);
        Assert.DoesNotContain("Boss Defeated", engine.precachedSoundsByName.Keys);
        engine.PlayVictorySound();
        stage.Tick();
        var warning = Assert.Single(messages, m => m.Message.Contains("Boss Defeated"));
        Assert.Equal(EngineLogSeverity.Warning, warning.Severity);
        absent = false;
        engine.LoadLevel(Level(OriginalGame.X1, 8), 2);
        Assert.Contains("Boss Defeated", engine.precachedSoundsByName.Keys);
        engine.PlayVictorySound();
        stage.Tick();
        Assert.Single(messages, m => m.Message.Contains("Boss Defeated"));
    }

    [Fact]
    public void ADecoderDependencyFailureStillReachesTheLevelSelector()
    {
        using var stage = new PackagedStage(false);
        var engine = stage.Game;
        var missing = new FileNotFoundException("Missing decoder.", "Decoder.dll");
        Mock.Get(engine.WaveStreamUtil).Setup(w => w.FromFile(It.Is<string>(p => p.EndsWith("21 - Boss Defeated.mp3", StringComparison.Ordinal))))
            .Throws(missing);
        var failure = Record.Exception(() => stage.LoadX1(8, 2, levelTest: true));
        Assert.NotNull(failure);
        Assert.Same(missing, failure.GetBaseException());
    }

    [Fact]
    public void AFailedCrawfishLoadCanRestoreBuffaloRetryAndSwitchToTiger()
    {
        using var stage = new PackagedStage(false, nativeCameraBounds: true) { IncludeStageObject = path => path != Debris };
        var engine = stage.Game;
        var source = FailFirstDebrisRead(engine);
        stage.LoadX3(2, 0, levelTest: true);
        stage.Tick();
        var previous = engine.CurrentLevelDefinition;
        var crawfish = Level(OriginalGame.X3, 6);
        var first = Record.Exception(() => engine.LoadLevel(crawfish));
        Assert.NotNull(first);
        Assert.Equal(Debris, Assert.IsType<FileNotFoundException>(first.GetBaseException()).FileName);
        engine.LoadLevel(previous);
        stage.Tick();
        Assert.Equal(2, engine.CurrentStage);
        engine.LoadLevel(crawfish);
        stage.Tick();
        Assert.Equal(6, engine.CurrentStage);
        engine.LoadLevel(Level(OriginalGame.X3, 8));
        stage.Tick();
        Assert.Equal(8, engine.CurrentStage);
        Assert.True(engine.LevelAssetsPrecached);
        source.Verify(a => a.GetManifestResourceStream(Debris), Times.Exactly(2));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SelectorReachesVileAfterTigerAndAfterTheVileAliveDopplerRoute(bool limited)
    {
        using var stage = new PackagedStage(limited, nativeCameraBounds: true) { IncludeStageObject = _ => false };
        var engine = stage.Game;
        stage.LoadX3(2, 0, levelTest: true);
        ReachControl(2, 0);
        Switch(3, 1);
        Switch(8, 0);
        Switch(9, 0);
        Switch(11, 0, StageVariant.VileAlive);
        Switch(9, 0);

        void Switch(int level, ushort point, StageVariant variant = StageVariant.Automatic)
        {
            engine.LoadLevel(Level(OriginalGame.X3, level, variant), point);
            ReachControl(StageNumber(level, variant), point);
        }

        void ReachControl(int number, ushort point)
        {
            for (int tick = 0; tick < 480; tick++)
            {
                stage.Tick();
                if (engine.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false, Landed: true }) continue;
                Assert.Equal(OriginalGame.X3, engine.CurrentGame);
                Assert.Equal(number, engine.CurrentStage);
                Assert.Equal(point, engine.CurrentCheckpoint.Point);
                Assert.True(engine.LevelAssetsPrecached);
                int x = engine.Player.PixelOrigin.X.Floor();
                for (int move = 0; move < 12; move++)
                    stage.Tick(Keys.RIGHT);
                Assert.True(engine.Player.Alive);
                Assert.True(engine.Player.PixelOrigin.X.Floor() > x, $"No movement at X3 {number}/{point}");
                return;
            }
            Assert.Fail($"X3 stage {number} checkpoint {point} did not release control.");
        }
    }

    [Fact]
    public void OneSandboxCanSelectTheReportedStagesThenFinishPenguin()
    {
        using var stage = new PackagedStage(false, nativeCameraBounds: true) { IncludeStageObject = _ => false };
        var engine = stage.Game;
        stage.MountData(OriginalGame.X1);
        stage.LoadX3(1, 0, levelTest: true, variant: StageVariant.Original);
        stage.Tick();
        Select(OriginalGame.X3, 1, StageVariant.BeetleDefeated);
        Select(OriginalGame.X3, 3, StageVariant.Original);
        Select(OriginalGame.X3, 5, StageVariant.Original);
        Select(OriginalGame.X3, 6, StageVariant.Original);
        Select(OriginalGame.X3, 8);
        Select(OriginalGame.X3, 10, StageVariant.Original);
        Select(OriginalGame.X3, 10, StageVariant.BitAndByteDestroyed);
        Select(OriginalGame.X3, 11, StageVariant.VileAlive);
        Select(OriginalGame.X3, 12);
        Select(OriginalGame.X3, 13);
        Select(OriginalGame.X1, 1);
        Select(OriginalGame.X1, 5);
        Select(OriginalGame.X1, 5);
        Select(OriginalGame.X1, 6, StageVariant.Original);
        Select(OriginalGame.X1, 8, point: 2);
        engine.BeginBossVictory(engine.Player);
        Assert.Contains("Boss Defeated", engine.precachedSoundsByName.Keys);
        Assert.NotNull(engine.DelayedAction);
        Assert.Equal(390, engine.DelayedActionFrames);
        stage.Tick();
        Assert.True(engine.DelayedActionFrameCounter > 0);

        void Select(OriginalGame game, int id, StageVariant variant = StageVariant.Automatic, ushort point = 0)
        {
            engine.LoadLevel(Level(game, id, variant), point);
            stage.Tick();
            Assert.Equal(game, engine.CurrentGame);
            Assert.Equal(StageNumber(id, variant), engine.CurrentStage);
            Assert.Equal(point, engine.CurrentCheckpoint.Point);
            Assert.True(engine.LevelAssetsPrecached);
        }
    }

    [Theory]
    [InlineData("Objects/X1/LaunchWhirlpool.bin")]
    [InlineData("Objects/X1/Airport.Programs.bin")]
    [InlineData("Objects/X1/ThunderSlimerPalette.bin")]
    [InlineData("Objects/X2/X2DefeatEffects.bin")]
    [InlineData("Objects/X3/ShaftLift.bin")]
    [InlineData("Objects/X3/GravityWellPlatform.bin")]
    [InlineData("Objects/X3/CrawfishDebris.bin")]
    [InlineData("Objects/X3/DoctorDoppler.bin")]
    [InlineData("Objects/X3/DopplerHatch.bin")]
    public void ModuleBankMatchesTheGeneratedProfile(string name)
    {
        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new XSharp.Objects.X1.X1ObjectsModule());
        registry.RegisterModule(new XSharp.Bosses.X2.X2BossesModule());
        registry.RegisterModule(new X3EnemiesModule());
        using var profile = GetType().Assembly.GetManifestResourceStream(name);
        Assert.NotNull(profile);
        var package = registry.ObjectAssetSource(name);
        Assert.NotNull(package);
        using var actual = package.Open(name);
        Assert.Equal(SHA256.HashData(profile), SHA256.HashData(actual));
    }

    private static Mock<Assembly> FailFirstDebrisRead(BaseEngine engine)
    {
        var source = new Mock<Assembly>();
        int attempts = 0;
        source.Setup(a => a.GetName()).Returns(new AssemblyName("TemporaryFailure"));
        source.Setup(a => a.GetManifestResourceNames()).Returns([Debris]);
        source.Setup(a => a.GetManifestResourceStream(Debris)).Returns(() =>
            ++attempts == 1 ? null : typeof(SandboxStageRecoveryTests).Assembly.GetManifestResourceStream(Debris));
        engine.RegisterAssetAssembly(source.Object);
        return source;
    }

    // The selector shares 11.xlevel between the two Doppler II routes.
    // The Vile-alive package reports its own native stage number.
    private static int StageNumber(int level, StageVariant variant) =>
        variant == StageVariant.VileAlive ? 14 : level;

    private static LevelDefinition Level(OriginalGame game, int id, StageVariant variant = StageVariant.Automatic)
    {
        var path = Path.Combine(NativeLevelAnimationTests.Root, "XSharp.LevelSandbox", "Assets", "Levels",
            game.ToString(), $"{id:00}.xlevel");
        return LevelDefinition.FromFile(NativeStageFiles.Resolve(path), variant);
    }
}
