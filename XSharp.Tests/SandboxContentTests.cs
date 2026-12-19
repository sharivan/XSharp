using XSharp.Engine.Content;
using XSharp.LevelSandbox;
using Xunit;

namespace XSharp.Tests;

public class SandboxContentTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SandboxLoadsTheThreeBossModulesAndKeepsPlayerAnimationOptIn(bool nativePlayerAnimation)
    {
        var modules = SandboxContent.CreateModules(nativePlayerAnimation);
        var registry = new EnemyContentRegistry();
        foreach (var module in modules)
            registry.RegisterModule(module);

        foreach (string game in new[] { "X1", "X2", "X3" })
        {
            Assert.Contains($"XSharp.Bosses.{game}", registry.Modules);
            Assert.Contains($"XSharp.Enemies.{game}", registry.Modules);
        }
        Assert.Equal(nativePlayerAnimation, Assert.Single(modules.OfType<Gameplay.X2.X2GameplayModule>()).EnableNativePlayerAnimation);
        Assert.True(Assert.Single(modules.OfType<Enemies.X2.X2EnemiesModule>()).EnableAclanda);
    }
}
