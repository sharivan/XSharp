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

    [Theory]
    [InlineData("PLAYER_MAX_HEALTH", "32", "XSHARP_PLAYER_MAX_HEALTH", "24")]
    [InlineData("PLAYER_ARMOR_HELMET", "x2", "XSHARP_ARMOR_HELMET", "x1")]
    [InlineData("PLAYER_ARMOR_ARMS", "x2", "XSHARP_ARMOR_ARMS", "x1")]
    [InlineData("PLAYER_ARMOR_BODY", "x3:enhanced", "XSHARP_ARMOR_BODY", "x2")]
    [InlineData("PLAYER_ARMOR_LEGS", "x1", "XSHARP_ARMOR_LEGS", "x3")]
    [InlineData("PLAYER_HADOUKEN", "1", "XSHARP_HADOUKEN", "0")]
    [InlineData("PLAYER_SHORYUKEN", "1", "XSHARP_SHORYUKEN", "0")]
    [InlineData("PLAYER_Z_SABER", "1", "XSHARP_Z_SABER", "0")]
    public void PlayerStartupBindingsAcceptConVarNamesAndPreferExistingProfiles(
        string name, string value, string originalName, string originalValue)
    {
        var (engine, _, _) = Host();
        var console = engine.Console;
        var variable = console.Variables[name.ToLowerInvariant()];
        var commands = new List<string>();
        console.CommandExecuted += (command, _) => commands.Add(command);
        console.ApplyEnvironment(key => key == "XSHARP_CVAR_" + name ? value : null);
        Assert.Equal(value, variable.String);
        console.ApplyEnvironment(key => key == originalName ? originalValue :
            key == "XSHARP_CVAR_" + name ? value : null);
        Assert.Equal(originalValue, variable.String);
        Assert.Empty(commands);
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
