using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X2HunterWaterTests
{
    private static readonly X2CameraLimits Target = new(3072, 3072, 512, 512);

    [Theory]
    [InlineData(8, 3, 6, true)]
    [InlineData(0x43, 8, 6, true)]
    [InlineData(8, 6, 0x13, true)]
    [InlineData(8, 0x83, 3, false)]
    [InlineData(8, 0xC3, 6, false)]
    [InlineData(0, 0, 0, false)]
    public void FirstMatchingStageOwnsTheDefeatFlag(byte first, byte second, byte third, bool eligible)
    {
        Assert.Equal(eligible, X2HunterWaterControl.Assigned([first, second, third]));
    }

    [Fact]
    public void OnlyAdmittedVisitsAboveTheLineAndOutsideShoryukenCanBegin()
    {
        var water = new X2HunterWaterControl();
        Assert.False(water.TryBegin(160, 192, 687, false, false, true));
        Assert.False(water.TryBegin(160, 192, 687, false, true, false));
        Assert.False(water.TryBegin(160, 192, 687, true, true, true));
        Assert.False(water.TryBegin(160, 192, 688, false, true, true));
        Assert.False(water.TryBegin(160, 192, -1, false, true, true));
        Assert.False(water.TryBegin(320, 192, 687, false, true, true));
        Assert.False(water.TryBegin(160, 288, 687, false, true, true));
        Assert.False(water.TryBegin(-65, 192, 687, false, true, true));
        Assert.False(water.TryBegin(160, -65, 687, false, true, true));
        Assert.Null(water.SurfaceY);
        Assert.True(water.TryBegin(-64, -64, 687, false, true, true));
        Assert.Equal(688, water.SurfaceY);
        Assert.Equal(Target, X2HunterWaterControl.Room);
    }

    [Theory]
    [InlineData(48, 0x10E0)]
    [InlineData(49, 0x10E1)]
    [InlineData(80, 0x1000)]
    public void BothMaximaMustConvergeAndRetirementOnlyRewritesTheHighByte(int release, int final)
    {
        var water = new X2HunterWaterControl();
        Assert.True(water.TryBegin(319, 287, 687, false, true, true));
        var bounds = new NativeCameraBoundsControl();
        // Unmatched minima never delay release. Alternate which maximum is late.
        var matched = Target with { MinX = 3000, MinY = 400 };
        for (int tick = 1; tick < release; tick++)
        {
            var actual = tick < 48 ? matched : (tick & 1) == 0
                ? matched with { MaxX = 3073 } : matched with { MaxY = 513 };
            bounds.Initialize(actual, Target);
            Assert.False(water.Advance(bounds.Requested, bounds.Effective));
            Assert.Equal(688 + tick, water.SurfaceY);
        }
        bounds.Initialize(matched, Target);
        Assert.True(water.Advance(bounds.Requested, bounds.Effective));
        Assert.Equal(final, water.SurfaceY);
        Assert.False(water.Advance(bounds.Requested, bounds.Effective));
        Assert.False(water.TryBegin(160, 192, 687, false, true, true));
        Assert.Equal(final, water.SurfaceY);
    }
}
