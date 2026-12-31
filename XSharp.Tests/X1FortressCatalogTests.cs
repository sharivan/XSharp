using XSharp.Bosses.X1;
using XSharp.Enemies.X1;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Objects.X1;
using XSharp.LevelSandbox;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1FortressCatalogTests
{
    [Fact]
    public void LastListedSigmaThreeCheckpointLoadsTheDRexApproach()
    {
        string root = Path.Combine(NativeLevelAnimationTests.Root, "XSharp.LevelSandbox", "Assets", "Levels");
        var catalog = new SandboxLevelCatalog(root);
        var level = Assert.Single(catalog.Levels, entry => entry.Game == OriginalGame.X1 && entry.Stage == 11);
        var file = new SandboxLevelCatalog(Path.Combine(root, "X1")).AddFile(level.Path);
        Assert.Equal(file.CheckpointCount, level.CheckpointCount);
        Assert.Equal(6, level.CheckpointCount);
        Assert.False(level.HasCheckpoint(6));
        using var stage = new PackagedStage(false);
        stage.LoadX1(11, (ushort)(level.CheckpointCount - 1), levelTest: true);
        for (int t = 0; t < 340; t++) stage.Tick();
        Assert.Equal(5, stage.Game.CurrentCheckpoint.Point);
        Assert.Equal(4096, stage.Game.Camera.Left.Floor());
        Assert.True(stage.Game.Player.Alive);
    }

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
