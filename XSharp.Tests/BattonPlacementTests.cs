using Xunit;
using Batton = XSharp.Enemies.X1.BattonBone;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void CaveSecondBatUsesIntegerSectorAtFirstDive()
    {
        var data = Batton.Data.Art.OriginalAnimation;
        int angle = XSharp.Enemies.Common.Native.NativeAim32.SelectX1(1784, 1204, 1675, 1136);
        Assert.Equal(26, angle);
        Assert.Equal(-229, (short)data.Read(0x86EE37 + angle * 4, false) >> 1);
        Assert.Equal(114, (short)data.Read(0x86EE39 + angle * 4, false) >> 1);
    }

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
