using XSharp.Bosses.X2;
using XSharp.Engine.Content;
using Xunit;

namespace XSharp.Tests;

public class X2OstrichEncounterTests
{
    [Theory]
    [InlineData(-33, 0, true)]
    [InlineData(-32, -16, false)]
    [InlineData(0, -17, true)]
    [InlineData(287, 239, false)]
    [InlineData(288, 0, true)]
    [InlineData(0, 240, true)]
    public void BodyAdmissionUsesThePreviousScreenMargin(int x, int y, bool outside) =>
        Assert.Equal(outside, OverdriveOstrich.IsOutside(x, y));

    [Fact]
    public void PlacedBodyIsRegisteredOnlyByTheOptionalBossModule()
    {
        var content = new EnemyContentRegistry();
        content.RegisterModule(new Enemies.X2.X2EnemiesModule());
        Assert.Null(content.GetDefaultActorType(OriginalGame.X2, 0x35));
        Assert.Null(content.GetDefaultActorType(OriginalGame.X2, 0x3E));
        content.RegisterModule(new X2BossesModule());
        Assert.Equal(typeof(OverdriveRocket), content.GetDefaultActorType(OriginalGame.X2, 0x3E));
        Assert.Equal("XSharp.Bosses.X2.OverdriveOstrich", content.GetDefaultActorType(OriginalGame.X2, 0x35)?.FullName);
    }
}
