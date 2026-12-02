using System.Text.Json;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X3CapsulePlayerTests
{
    [Fact]
    public void CelebrationUsesTheNativeMarkerBeforeAdvancingAndFinishesBeforeSixtyFrameWalkout()
    {
        var control = new X3CapsulePlayerAnimation();
        var markers = new List<int>(); var drawn = new List<byte>(); int finished = 0;
        for (int update = 1; update <= 65; update++)
        {
            var result = control.Advance();
            if (result.CrystalAndSound) markers.Add(update);
            if (result.Draw) drawn.Add(result.Image);
            if (result.Finished) finished = update;
        }
        Assert.Equal(new[] { 10 }, markers); Assert.Equal(59, finished);
        Assert.Equal(58, drawn.Count); Assert.All(drawn, image => Assert.Equal(80, image));
        Assert.False(control.Presenting);
    }
    [Fact]
    public void CrystalInitializesWithoutDrawingAndRemovesAfterItsLastNativeImage()
    {
        var control = new X3CapsulePlayerAnimation(true); var images = new List<byte>();
        Assert.False(control.Advance().Draw);
        for (int update = 2; update <= 9; update++)
        { var result = control.Advance(); Assert.True(result.Draw); Assert.False(result.CrystalAndSound); images.Add(result.Image); }
        Assert.Equal(new byte[] { 0, 1, 1, 2, 2, 3, 3, 3 }, images);
        Assert.True(control.Advance().Finished); Assert.False(control.Presenting);
    }
    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void EveryAnimationBoundarySurvivesSnapshotContinuation(bool crystal)
    {
        var control = new X3CapsulePlayerAnimation(crystal);
        for (int tick = 0; tick < 65; tick++)
        {
            var restored = new X3CapsulePlayerAnimation(crystal);
            restored.Restore(JsonSerializer.Deserialize<X3CapsulePlayerAnimation.State>(JsonSerializer.Serialize(control.Snapshot)));
            Assert.Equal(control.Advance(), restored.Advance()); Assert.Equal(control.Snapshot, restored.Snapshot);
        }
    }
    [Fact]
    public void PreparedPlayerAndCrystalAtlasesHaveAllNativeLayersAndNoMissingTiles()
    {
        X3CapsulePresentation.Atlas Read(string name) => JsonSerializer.Deserialize<X3CapsulePresentation.Atlas>(File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "Fixtures/Capsules", name + ".json")))!;
        var player = Read("ArmorCapsulePlayerX3"); var crystal = Read("ArmorCapsuleCrystalX3");
        X3CapsulePresentation.ValidatePlayer(player); X3CapsulePresentation.ValidateCrystal(crystal);
        Assert.Equal(5, player.Frames.Length); Assert.Equal(4, crystal.Frames.Length);
        Assert.True(player.Frames[0].Height >= 40); Assert.True(player.Frames[1].Height >= 40);
        Assert.Throws<InvalidDataException>(() => X3CapsulePresentation.ValidatePlayer(crystal));
    }
}
