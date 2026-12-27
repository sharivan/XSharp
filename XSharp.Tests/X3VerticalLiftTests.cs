using XSharp.Engine;
using Xunit;
using static XSharp.Engine.Parity.X3VerticalLiftControl;

namespace XSharp.Tests;

public class X3VerticalLiftTests
{
    [Theory]
    [InlineData(false, 2, -10)]
    [InlineData(true, 8, -16)]
    public void TransporterSeparatesTheDeckFromTheUpperHousing(bool dash, int floor, int ceiling)
    {
        foreach (int dx in new[] { -23, 0, 23 })
        {
            Assert.Equal((Direction.DOWN, 0, 0), TransportContact(dx, floor, dash));
            Assert.Equal((Direction.DOWN, 0, -2), TransportContact(dx, floor + 2, dash));
            Assert.Equal((Direction.UP, 0, 1), TransportContact(dx, ceiling, dash));
            Assert.Equal(Direction.NONE, TransportContact(dx, floor - 1, dash).Side);
            Assert.Equal(Direction.NONE, TransportContact(dx, ceiling + 1, dash).Side);
        }
        Assert.Equal(Direction.NONE, TransportContact(-24, floor, dash).Side);
        Assert.Equal(Direction.NONE, TransportContact(24, floor, dash).Side);
    }

    [Theory]
    [InlineData(0, -640)]
    [InlineData(1, -624)]
    [InlineData(2, -656)]
    [InlineData(3, -528)]
    [InlineData(4, 280)]
    public void IntegerChecksPrecedeMovement(int route, int travel)
    {
        Assert.Equal(travel, Travel(route));
        Assert.False(Reached(1200, 1200, travel, false));
        Assert.Equal(travel < 0, Reached(1200 + travel, 1200, travel, false));
        Assert.True(Reached(1200 + travel + System.Math.Sign(travel), 1200, travel, false));
        Assert.False(Reached(1200 + travel, 1200, travel, true));
        Assert.Equal(travel < 0, Reached(1200, 1200, travel, true));
        Assert.True(Reached(1200 - System.Math.Sign(travel), 1200, travel, true));
        Assert.Equal(144, EndpointDelay);
    }

    [Theory]
    [InlineData(-50, false)]
    [InlineData(8, false)]
    [InlineData(-44, true)]
    [InlineData(14, true)]
    public void VileLiftSupportsBothDecksAndRespectsWidth(int dy, bool dash)
    {
        Assert.Equal(Direction.DOWN, FortressContact(38, dy, dash).Side);
        Assert.Equal(Direction.NONE, FortressContact(39, dy, dash).Side);
        Assert.Equal(Direction.NONE, FortressContact(0, dy - 1, dash).Side);
    }

    [Fact]
    public void OnlyTheSpecialLiftNeedsTwoThroughSevenWeaponsAndAnOpenRoute()
    {
        for (int count = 0; count <= 8; count++)
        {
            Assert.Equal(count is >= 2 and < 8, CanStart(true, count, false));
            Assert.False(CanStart(true, count, true));
            Assert.True(CanStart(false, count, true));
        }
    }

    [Fact]
    public void BodyAndDashHaveDifferentCentersButTheSameFoot()
    {
        Assert.Equal(default, Contact(2, -23, 32, false));
        Assert.Equal((Direction.DOWN, 0, -1), Contact(2, -21, 32, false));
        Assert.Equal((Direction.DOWN, 0, 0), Contact(9, -16, 32, true));
        Assert.Equal((Direction.DOWN, 0, 0), Contact(-38, -22, 32, false));
        Assert.Equal(default, Contact(-39, -22, 32, false));
        Assert.Equal((Direction.UP, 0, 3), Contact(0, 20, 32, false));
        Assert.Equal((Direction.LEFT, 2, 0), Contact(22, 0, 18, false));
        Assert.Equal((Direction.RIGHT, -6, 0), Contact(-10, 0, 18, false));
    }

    [Theory]
    [InlineData(-33, 0, false)]
    [InlineData(0, -33, false)]
    [InlineData(-32, -32, true)]
    [InlineData(287, 255, true)]
    [InlineData(288, 0, false)]
    [InlineData(0, 256, false)]
    [InlineData(200, 257, false)]
    public void TheDrawWindowEndsBeforeTheRetirementWindow(int x, int y, bool draw)
    {
        Assert.Equal(draw, CanDraw(x, y));
        Assert.False(Outside(x, y));
    }

    [Fact]
    public void RetiresOnlyBeyondTheCameraMargin()
    {
        Assert.False(Outside(-64, -64));
        Assert.False(Outside(319, 287));
        Assert.True(Outside(-65, 0));
        Assert.True(Outside(0, -65));
        Assert.True(Outside(320, 0));
        Assert.True(Outside(0, 288));
    }
}
