using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;
namespace XSharp.Tests;
public sealed class X1JammingerControlTests
{
    private static X1JammingerControl Body() { var c=new X1JammingerControl();c.Initialize((100,100));return c; }
    [Fact]
    public void InitialPursuitRetargetsEveryUpdateAndUsesNativeImageClock()
    {
        var c=Body();Assert.Equal(1,c.Animation.Frame);
        c.Advance((200,102));Assert.Equal(new Vector(103,100),c.Origin);Assert.Equal(8,c.Angle);
        c.Advance((103,250));Assert.Equal(new Vector(103,103),c.Origin);Assert.Equal(16,c.Angle);
        Assert.Equal(3,c.Animation.Frame);
    }
    [Fact]
    public void NearPursuitDeceleratesForThirtyTwoUpdatesThenWaitsThirtyBeforeOneShotAim()
    {
        var c=Body();c.Advance((120,100));Assert.Equal((byte)4,c.Phase);Assert.Equal(32,c.Counter);
        for(int i=0;i<32;i++)c.Advance((120,100));
        Assert.Equal(new Vector(133,100),c.Origin);Assert.Equal(new Vector(-1,0),c.Velocity);
        Assert.Equal((byte)6,c.Phase);Assert.Equal(30,c.Counter);
        for(int i=0;i<29;i++)c.Advance((120,100));
        Assert.Equal(new Vector(133,100),c.Origin);Assert.Equal((byte)6,c.Phase);
        c.Advance((120,100));Assert.Equal((byte)8,c.Phase);Assert.Equal(new Vector(133,100),c.Origin);
        c.Advance((1000,100));Assert.Equal(new Vector(132,100),c.Origin); // No retarget in phase8.
    }
    [Theory]
    [InlineData(120,80,519,519)] [InlineData(120,120,519,-519)]
    [InlineData(80,120,-519,-519)] [InlineData(80,80,-519,519)]
    public void DecelerationUsesTheNativeQuadrantAndByteMagnitudes(int tx,int ty,int vx,int up)
    {
        var c=Body();c.Advance((tx,ty));Assert.Equal((byte)4,c.Phase);
        c.Advance((tx,ty));Assert.Equal(vx,c.Horizontal);Assert.Equal(up,c.Upward);
    }
    [Fact]
    public void ContactIsIgnoredInInitialPursuitAndWaitButLaughsAfterMovementInDeceleration()
    {
        var c=Body();c.Advance((1000,100),true);Assert.Equal((byte)2,c.Phase);
        c.Advance((120,100),true);Assert.Equal((byte)4,c.Phase);
        c.Advance((120,100),true);Assert.Equal((byte)10,c.Phase);Assert.Equal(12,c.Counter);
        Assert.Equal(5,c.Animation.Frame);var p=c.Origin;short vx=c.Horizontal;
        for(int i=0;i<12;i++)c.Advance((120,100),true);
        Assert.Equal(new Vector(p.X,p.Y-48),c.Origin);Assert.Equal(vx,c.Horizontal);Assert.Equal((byte)1,c.Subphase);
        for(int i=0;i<60;i++)c.Advance((120,100),true);
        Assert.Equal((byte)2,c.Phase);Assert.Equal(new Vector(p.X,p.Y-48),c.Origin);Assert.Equal(1,c.Animation.Frame);
        var wait=Body();wait.Advance((120,100));for(int i=0;i<32;i++)wait.Advance((120,100));
        wait.Advance((120,100),true);Assert.Equal((byte)6,wait.Phase);
    }
    [Fact]
    public void EscapeStartsAtOneHundredSixtyHorizontalPixelsAndOnlyAppliesVerticalMotion()
    {
        var c=Body();for(int i=0;i<53;i++)c.Advance((1000,100));Assert.Equal((byte)2,c.Phase);
        c.Advance((1000,100));Assert.Equal((byte)12,c.Phase);Assert.Equal(new Vector(262,100),c.Origin);
        c.Advance((0,0),true);Assert.Equal(new Vector(262,97),c.Origin);Assert.Equal(2,c.Animation.Frame);
        Assert.Equal(768,c.Horizontal);c.UpdateViewport(0,0);Assert.True(c.Alive);
        c.UpdateViewport(1000,1000);Assert.False(c.Alive);Assert.False(c.Visible);
    }
    [Fact]
    public void SaveResumePreservesAimDecelerationContactWaitAndAnimation()
    {
        foreach(int steps in new[]{0,5,34,64,80})
        {
            var c=Body();for(int i=0;i<steps;i++)c.Advance((120,100),i==65);
            using var stream=new MemoryStream();using var serializer=new BinarySerializer(stream);
            serializer.WriteObject(c);stream.Position=0;var copy=(X1JammingerControl)serializer.ReadObject();
            for(int i=0;i<240;i++)
            {
                c.Advance((400,180),i==2);copy.Advance((400,180),i==2);
                Assert.Equal((c.Origin,c.Velocity,c.Phase,c.Subphase,c.Counter,c.Angle,c.Animation.Frame,c.Animation.Remaining),
                    (copy.Origin,copy.Velocity,copy.Phase,copy.Subphase,copy.Counter,copy.Angle,copy.Animation.Frame,copy.Animation.Remaining));
            }
        }
    }
}
