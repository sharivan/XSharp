using Xunit;
using Batton = XSharp.Enemies.X1.BattonBone;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(1, false)]
    [InlineData(129, true)]
    public void BattonBoneUsesCameraColumnsAndTranslatesTheVerticalLimit(int source, bool limited)
    {
        Prepare(typeof(Batton));
        var values = Batton.Data.PlacementParameters((ushort)source, (1637, 1104));
        Assert.Null(values.GetType().GetProperty("Subtype"));
        Batton bat = engine.Entities.Create<Batton>(values);
        Assert.True(bat.SpawnOnCameraColumn);
        Assert.Equal(limited, bat.LimitVerticalPursuit);
    }
}
