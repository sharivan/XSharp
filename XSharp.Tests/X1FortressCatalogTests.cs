using XSharp.Bosses.X1;
using XSharp.Enemies.X1;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public sealed class X1FortressCatalogTests
{
    [Theory]
    [InlineData(9, 0x64, 2)]
    [InlineData(9, 0x66, 1)]
    public void PackagedFortressEventsSelectAnX1ActorWithoutClaimingOtherGames(int stage, byte selector, int count)
    {
        var package = LevelPackage.Read(Path.Combine(NativeLevelAnimationTests.Root,
            "XSharp.LevelSandbox", "Assets", "Levels", "X1", $"{stage:D2}.xlevel"));
        var events = package.Entries["events/native.json"].EnumerateArray().Where(row =>
            row.GetProperty("type").GetInt32() == 3 && row.GetProperty("id").GetInt32() == selector);
        Assert.Equal(count, events.Count());
        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new X1ObjectsModule());
        registry.RegisterModule(new X1EnemiesModule());
        registry.RegisterModule(new X1BossesModule());
        var actor = registry.GetDefaultActorType(OriginalGame.X1, selector);
        Assert.NotNull(actor);
        Assert.True(typeof(Sprite).IsAssignableFrom(actor));
        Assert.Null(registry.GetDefaultActorType(OriginalGame.X2, selector));
        Assert.Null(registry.GetDefaultActorType(OriginalGame.X3, selector));
    }
}
