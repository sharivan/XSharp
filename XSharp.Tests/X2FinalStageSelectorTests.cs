using XSharp.Engine.Content;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.LevelSandbox;
using Xunit;

namespace XSharp.Tests;

public sealed class X2FinalStageSelectorTests
{
    [Fact]
    public void FinalStageFollowsBossRushAndReopensWithItsOwnVariant()
    {
        var root = Path.Combine(NativeLevelAnimationTests.Root, "XSharp.LevelSandbox", "Assets", "Levels");
        var catalog = new SandboxLevelCatalog(root);
        var levels = catalog.Levels.Where(l => l.Game == OriginalGame.X2).ToList();
        var hub = levels.Single(l => l.Stage == 12);
        var ordinary = levels.Single(l => l.Stage == 5 && l.Label.Contains("Centipede"));
        var finale = Assert.Single(levels.Where(l => l.Label.Contains("Final Stage")));
        Assert.Equal(levels.IndexOf(hub) + 1, levels.IndexOf(finale));
        Assert.StartsWith("13: ", finale.Label);
        Assert.Equal(13, finale.MenuNumber);
        Assert.Equal(StageVariant.X2Final, finale.Variant);
        Assert.Equal(StageVariant.Original, ordinary.Variant);
        Assert.Equal((ordinary.Stage, ordinary.Path), (finale.Stage, finale.Path));
        Assert.Equal(4, ordinary.CheckpointCount);
        Assert.True(finale.HasCheckpoint(0));
        Assert.False(finale.HasCheckpoint(1));
        Assert.Equal(ordinary, catalog.Find(ordinary.Path));
        Assert.NotEqual(ordinary.Variant, finale.Variant);
        Assert.Same(finale, catalog.Find(ordinary.Path, finale.Variant));
        var selected = LevelDefinition.FromFile(finale.Path, finale.Variant);
        var reopened = LevelDefinition.FromFileState(selected.FileStateReference);
        Assert.Equal(selected.FilePath, reopened.FilePath);
        Assert.Equal(finale.Variant, reopened.Variant);
    }
}
