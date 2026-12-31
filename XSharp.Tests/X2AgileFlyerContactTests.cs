using XSharp.Bosses.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // $29:CDEE sees the last $00:D859 result, before the post-move test.
    // Each side starts at y=43. On move 17 the spark reaches -16.5,
    // still eligible from -13. Move 18 reaches -20 without a contact.
    [Theory]
    [InlineData(false, -48, 0)]
    [InlineData(true, -48, 0)]
    [InlineData(false, -40, 0)]
    [InlineData(true, -40, 0)]
    [InlineData(false, -39, 17)]
    [InlineData(true, -39, 17)]
    [InlineData(false, 37, 2)]
    [InlineData(true, 37, 2)]
    public void AgileFlyerRisingSparkChecksThePreviousSubmissionBeforeRetirement(
        bool right, int relativeY, int hitMove)
    {
        var boss = SelectAgileAction(0x6B);
        Get<Dictionary<string, int>>("precachedSoundsByName")["X Hurt"] = 0;
        var player = engine.Player;
        int wall = right ? 3302 : 3098;
        AgileFlyerShot? spark = null;
        for (int t = 0; t < 32 && spark == null; t++)
        {
            TickAgile(boss);
            spark = engine.Entities.OfType<AgileFlyerShot>()
                .SingleOrDefault(s => s.Variant == 2 && s.Alive && s.Age == 1 && s.Origin.X.Floor() == wall);
        }
        Assert.NotNull(spark);
        Assert.Equal(new Vector(wall, 3115), spark.Origin);
        player.Origin = (right ? 3306 : 3094, 3072 + relativeY);
        player.NoClip = player.Invincible = player.Blinking = false;
        int hp = player.Health.Floor();
        int lastVisible = 0;
        for (int i = 1; i <= 32; i++)
        {
            StepCrystalRoom(spark);
            if (spark.Visible) lastVisible = i;
            Assert.Equal(hp - (i == hitMove ? 2 : 0), player.Health.Floor());
            if (i == hitMove) return;
            if (i is 16 or 17 or 18 or 31 or 32)
            {
                Assert.True(spark.Alive);
                Assert.Equal(System.Math.Min(i, 31) * -896 + (3115 << 8), spark.Origin.Y.RawValue >> 8);
                Assert.False(player.Invincible);
            }
        }
        Assert.Equal(16, lastVisible);
        StepCrystalRoom(spark);
        Assert.True(!spark.Alive || spark.MarkedToRemove);
    }
}
