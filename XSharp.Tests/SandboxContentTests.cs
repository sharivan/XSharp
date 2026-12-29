using XSharp.Engine.Content;
using XSharp.LevelSandbox;
using Xunit;

namespace XSharp.Tests;

public class SandboxContentTests
{
    [Fact]
    public void X2CameraTransitionsRunByDefaultWithAnExplicitLegacyControl()
    {
        Assert.True(SandboxContent.UseNativeCameraBounds([]));
        Assert.True(SandboxContent.UseNativeCameraBounds(["--native-camera-bounds"]));
        Assert.False(SandboxContent.UseNativeCameraBounds(["--LEGACY-camera-bounds"]));
        var modules = SandboxContent.CreateModules(nativeCameraBounds: false);
        Assert.False(Assert.Single(modules.OfType<Gameplay.X2.X2GameplayModule>()).EnableNativeCameraBounds);
    }

    [Fact]
    public void OriginalDustCanBeEnabledIndependentlyOfPlayerAnimation()
    {
        var defaults = SandboxContent.CreateModules();
        var slots = SandboxContent.CreateModules(nativeDust: true);
        Assert.False(Assert.Single(defaults.OfType<Gameplay.X2.X2GameplayModule>()).EnableNativeDust);
        var gameplay = Assert.Single(slots.OfType<Gameplay.X2.X2GameplayModule>());
        Assert.True(gameplay.EnableNativeDust);
        Assert.False(gameplay.EnableNativePlayerAnimation);
    }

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
