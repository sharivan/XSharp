using XSharp.Engine.Content;
using XSharp.Engine.Entities.Objects;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3IntroDoorStageTests
{
    [Fact]
    public void BothOriginalIntroDoorsObserveTheEncounterLock()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(0, 0);
        var doors = stage.Game.Entities.OfType<BossDoor>()
            .Where(d => !d.StartBossBattle).OrderBy(d => d.Origin.X.Floor()).ToArray();
        Assert.Equal(new[] { 6136, 6392 }, doors.Select(d => d.Origin.X.Floor()));
        Assert.All(doors, door => Assert.Equal(BossDoorStyle.Room, door.Style));
    }
}
