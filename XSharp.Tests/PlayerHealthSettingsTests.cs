using Moq;
using XSharp.Engine;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using Xunit;

namespace XSharp.Tests;

public sealed class PlayerHealthSettingsTests
{
    private static (BaseEngine Engine, DemoGameManager Manager, LevelDefinition Level) Host()
    {
        var engine = new Mock<BaseEngine>().Object;
        var level = new LevelDefinition("health-test", () => new MemoryStream());
        var manager = new DemoGameManager("health-test", level);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.ConsoleAutoConfig = false;
        return (engine, manager, level);
    }

    [Fact]
    public void ConsoleHealthOverrideRequiresCheatsAndZeroRestoresHeartProgression()
    {
        var (engine, manager, level) = Host();
        var console = engine.Console;
        void Run(string commands) { console.Enqueue(commands); console.AdvanceFrame(); }
        Run("player_max_health 32");
        Assert.Equal(0, engine.PlayerMaxHealthOverride);
        Run("sv_cheats 1; player_max_health 32");
        Assert.Equal(32, engine.HealthCapacity);
        manager.OnLevelLoaded(engine, level);
        Assert.Equal(32, engine.HealthCapacity);
        manager.Context.HeartTanks.Add("heart-1");
        Run("player_max_health 0");
        Assert.Equal(18, engine.HealthCapacity);
        Assert.Equal(0, engine.PlayerMaxHealthOverride);
    }

    [Fact]
    public void StartupEnvironmentAndSessionRestorationRetainCapacityBeforePlayerSpawn()
    {
        var (engine, manager, level) = Host();
        engine.Console.ApplyEnvironment(name => name == "XSHARP_PLAYER_MAX_HEALTH" ? "32" : null);
        Assert.Equal(32, engine.PlayerMaxHealthOverride);
        string saved = manager.CaptureState();
        engine.PlayerMaxHealthOverride = 0;
        manager.RestoreState(saved);
        manager.OnLevelLoaded(engine, level);
        Assert.Equal(32, engine.HealthCapacity);
        engine.Console.Enqueue("status"); engine.Console.AdvanceFrame();
        Assert.Contains(engine.Console.Lines, line => line.Text.Contains("HP: /32"));
    }

    [Theory]
    [InlineData(-1)] [InlineData(256)]
    public void InvalidCapacityCannotMutateTheSession(int value)
    {
        var (engine, manager, _) = Host();
        engine.PlayerMaxHealthOverride = 32;
        string saved = manager.CaptureState();
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.PlayerMaxHealthOverride = value);
        Assert.Equal(saved, manager.CaptureState());
        Assert.Throws<InvalidDataException>(() => new SessionContext { PlayerMaxHealthOverride = value }.Validate());
    }
}
