using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Menus;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1MovieTerminalUsesStageIntensityOnlyForTheVictoryExit(bool intro)
    {
        var x = X1VictoryPlayer();
        Set("player", engine.Entities.GetReferenceTo<Player>(x));
        if (intro)
        {
            x.RequestX1IntroExit();
            typeof(Player).GetField("victoryPhase", System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic)!.SetValue(x, Player.X1VictoryPhase.Fade);
        }
        var fade = new FadingControl();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!.SetValue(engine, fade);
        engine.OnPlayerTeleported();
        int completions = 0;
        Assert.NotNull(fade.OnFadingComplete);
        fade.OnFadingComplete = () => completions++;
        for (int visit = 0; visit <= 60; ++visit)
        {
            int brightness = visit < 30 ? 15 : System.Math.Max(0, 14 - (visit - 30) / 2);
            Assert.Equal(intro ? brightness : 15, engine.GameplayBrightness);
            Assert.Equal(intro ? 0f : visit / 60f, fade.FadingLevel.X);
            Assert.True(fade.Fading);
            Assert.Equal(0, completions);
            fade.DoFrame();
        }
        Assert.False(fade.Fading);
        Assert.Equal(1, completions);
    }

    [Fact]
    public void X1MovieTerminalFreezesTheLastGameplayTickBeforeWalking()
    {
        var x = X1VictoryPlayer();
        x.AlignX1LogicClock(0xDF);
        x.RequestX1IntroExit();
        for (int i = 0; i < 4; i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            x.Tick(Keys.NONE);
            Assert.Equal(0xDF, x.X1LogicCounter);
        }
    }

    [Fact]
    public void X1MovieTerminalDoesNotChangeTheOrdinaryStageClock()
    {
        var x = X1VictoryPlayer();
        x.AlignX1LogicClock(0xFF);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        Assert.Equal(0, x.X1LogicCounter);
    }
}

public sealed class X1MovieTerminalTests
{
    private static bool Eligible(OriginalGame game = OriginalGame.X1, byte stage = 0,
        int offset = 0x1F81, byte value = 2)
    {
        byte[] ram = new byte[8192];
        ram[0xBA9] = 2;
        ram[0x1F9A] = 16;
        ram[0x1FA0] = 0x16;
        ram[offset] = value;
        var movie = DemoMovieTests.SavedMovie(stage, "|..|............|", ram, cx4Game: game);
        return MovieSceneTrace.SupportsX1IntroPassword(MovieSceneTrace.RequireStartup(movie));
    }

    [Fact]
    public void X1MovieTerminalSupportsOnlyTheReviewedIntroAndKeepsHostDefaults()
    {
        var level = new LevelDefinition("stage", () => Stream.Null);
        Assert.False(new LevelTestGameManager(level).ShowX1IntroPassword);
        Assert.False(new DemoGameManager("demo", level).ShowX1IntroPassword);
        Assert.True(Eligible());
        Assert.True(Eligible(value: 0));
        Assert.False(Eligible(stage: 1));
        Assert.False(Eligible(OriginalGame.X2));
        Assert.False(Eligible(OriginalGame.X3));
    }

    [Theory]
    [InlineData(0x1F7B, 1)]
    [InlineData(0x1F7E, 128)]
    [InlineData(0x1F83, 128)]
    [InlineData(0x1F86, 129)]
    [InlineData(0x1F88, 64)]
    [InlineData(0x1F96, 64)]
    [InlineData(0x1F99, 1)]
    [InlineData(0x1F9A, 18)]
    [InlineData(0x1F9C, 2)]
    [InlineData(0x1FA0, 0)]
    public void X1MovieTerminalDeclinesOtherInventoryAndRoutes(int offset, byte value) =>
        Assert.False(Eligible(offset: offset, value: value));

    [Fact]
    public void X1MovieTerminalKeepsTheForcedBlankAfterTheThirtyFadeUpdates()
    {
        Assert.Equal(15, Player.X1ExitFadeBrightness(31));
        for (int i = 0; i < 30; i++)
            Assert.Equal(14 - i / 2, Player.X1ExitFadeBrightness(30 - i));
        Assert.Equal(0, Player.X1ExitFadeBrightness(0));
    }

    [Fact]
    public void X1MovieTerminalDistinguishesVideoIntervalsFromMainTaskScans()
    {
        // Rev 1 password setup. The task at $30, the $80:87A2 call and the
        // two final page transfers account for every held $0B9B interval.
        var screen = new X1PasswordScreen();
        byte scan = 0x8F;
        var rng = new RNG(0x2789);
        var held = new List<int>();
        for (int tick = 1; tick <= 185; tick++)
        {
            if (screen.ContinuesTask)
                held.Add(tick);
            else
                scan = unchecked((byte)(scan + 1));
            screen.Advance(false, rng.NextValue);
        }
        Assert.Equal(new[] { 2, 4, 5, 6, 7, 8, 9, 10, 11, 12, 24, 27 }, held);
        Assert.Equal(0x3C, scan);
        Assert.Equal(0xA663, rng.Value);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1MovieTerminalPreservesTheClearedStageWithoutChangingLegacyLayout(bool named)
    {
        var screen = new X1PasswordScreen();
        screen.RetainStage(2, 0xDF);
        screen.Advance(false, () => 0);
        Assert.Throws<InvalidOperationException>(() => screen.RetainStage(0, 0));
        using var bytes = new MemoryStream();
        using var writer = new BinarySerializer(bytes);
        if (named)
            writer.WriteSnapshotHeader();
        writer.WriteValue(typeof(X1PasswordScreen), screen);
        writer.WriteInt(0x12345678);
        bytes.Position = 0;
        using var reader = new BinarySerializer(bytes);
        Assert.Equal(named, reader.ReadSnapshotHeader());
        var restored = Assert.IsType<X1PasswordScreen>(reader.ReadValue(typeof(X1PasswordScreen)));
        Assert.Equal(named ? (ushort?)2 : null, restored.StageCheckpoint);
        Assert.Equal(named ? (byte?)0xDF : null, restored.StageClock);
        Assert.Equal(1, restored.Age);
        Assert.Equal(0x12345678, reader.ReadInt());
    }
}
