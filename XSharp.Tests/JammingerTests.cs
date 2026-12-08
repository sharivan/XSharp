using XSharp.Engine.Entities.Enemies;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;
namespace XSharp.Tests;
public class JammingerTests
{
    [Fact]
    public void HealthMatchesOriginalInitialization() => Assert.Equal(2, Jamminger.HEALTH);
    [Theory]
    [InlineData(0,-4)] [InlineData(1,-4)] [InlineData(10,-4)] [InlineData(11,-4)]
    [InlineData(12,0)] [InlineData(13,0)] [InlineData(59,0)] [InlineData(60,0)]
    [InlineData(70,0)] [InlineData(71,0)]
    public void LaughingAppliesOriginalEscapeThenPause(int frame,int speedY)
    {
        var control=new X1JammingerControl();control.Initialize((100,100));
        control.Advance((120,100));control.Advance((120,100),true);
        Vector delta=default;
        for(int i=0;i<=frame;i++) { var before=control.Origin;control.Advance((120,100));delta=control.Origin-before; }
        Assert.Equal(new Vector(0,speedY),delta);
        Assert.NotEqual(0,control.Horizontal); // Native Y-only helper retains VX.
    }
    [Fact]
    public void LaughingUsesTwelveEscapeFramesAndSixtyPauseFrames()
    {
        Assert.Equal(12,Jamminger.LAUGHING_ESCAPE_FRAMES);Assert.Equal(60,Jamminger.LAUGHING_PAUSE_FRAMES);
    }
}
