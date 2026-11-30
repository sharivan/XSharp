using XSharp.Enemies.Common.Native;
using Xunit;

namespace XSharp.Tests;

public class NativeAim32Tests
{
    [Theory]
    [InlineData(100, 0, 0)]
    [InlineData(200, 0, 4)]
    [InlineData(200, 100, 8)]
    [InlineData(200, 200, 12)]
    [InlineData(100, 200, 16)]
    [InlineData(0, 200, 20)]
    [InlineData(0, 100, 24)]
    [InlineData(0, 0, 28)]
    [InlineData(100, 100, 0)]
    [InlineData(101, 92, 0)] // Exact 1/8 stays in the preceding sector.
    [InlineData(102, 92, 1)]
    [InlineData(103, 92, 1)] // Exact 3/8.
    [InlineData(104, 92, 2)]
    [InlineData(105, 92, 2)] // Exact 5/8.
    [InlineData(106, 92, 3)]
    [InlineData(107, 92, 3)] // Exact 7/8.
    [InlineData(108, 92, 4)]
    public void OriginalIntegerOctantBoundariesAndCoincidentPositionArePreserved(ushort x, ushort y, byte expected)
    {
        var data = XSharp.Enemies.X1.CragMan.Data.Art.OriginalAnimation;
        Assert.Equal(expected, NativeAim32.Select(100, 100, x, y, index => (byte) data.Read(0x86BB5A + index, true)));
    }

    [Theory]
    [InlineData(65535, 0, 0, 0, 8)]
    [InlineData(0, 0, 65535, 0, 24)]
    [InlineData(0, 65535, 0, 0, 16)]
    [InlineData(0, 0, 0, 65535, 0)]
    public void CoordinateDifferencesKeepNativeWordWrap(ushort x, ushort y, ushort targetX, ushort targetY, byte expected)
    {
        var data = XSharp.Enemies.X1.CragMan.Data.Art.OriginalAnimation;
        Assert.Equal(expected, NativeAim32.Select(x, y, targetX, targetY, index => (byte) data.Read(0x86BB5A + index, true)));
    }
}
