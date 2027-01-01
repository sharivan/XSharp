using System.Reflection;
using XSharp.Enemies.X1;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;
namespace XSharp.Tests;
public sealed class X1SpikyControlTests
{
    private static byte Floor(X1TerrainSample p)=>(byte)(p.Y>=128?0x13:0);
    private static X1SpikyControl Body(Func<X1TerrainSample,byte>? sample=null)
    {
        var c=new X1SpikyControl();c.Initialize((100,109),(200,109),sample??Floor);return c;
    }
    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void AReusedWheelRetainsTheSideByteUntilTheFirstHorizontalProbe(int direction)
    {
        var wheel = new X1SpikyControl();
        var queries = new List<byte>();
        byte Sample(X1TerrainSample sample)
        {
            queries.Add(sample.Phase);
            return sample.Phase == 1 ? (byte)2 : Floor(sample);
        }
        wheel.Initialize((100,109), (100 + direction,109), Sample, previousSide: 9);
        Assert.DoesNotContain((byte)1, queries);
        Assert.Equal(9, wheel.Side);
        wheel.Advance(Sample);
        Assert.Contains((byte)1, queries);
        Assert.Equal(2, wheel.Side);
        wheel.Initialize((100,109), (100 + direction,109), Sample);
        Assert.Equal(0, wheel.Side);
    }

    [Theory]
    [InlineData(624, 368, 0, 0, 0x34, 364, 4)]
    [InlineData(3936, 342, 0xC0, 0x58, 0, 342, 0)]
    public void FirstHighwayDispatchClassifiesTheResolvedSurfaceBeforeRolling(
        int x, int y, byte fractionX, byte fractionY, byte tile, int resolvedY, byte contact)
    {
        var wheel = new X1SpikyControl();
        var startX = FixedSingle.FromPixelsAndSubPixels(x, fractionX);
        var startY = FixedSingle.FromPixelsAndSubPixels(y, fractionY);
        wheel.Initialize((startX, startY), (x - 100, y), p => p.Phase == 3 ? tile : (byte)0);
        Assert.Equal(new Vector(startX, FixedSingle.FromPixelsAndSubPixels(resolvedY, fractionY)), wheel.Origin);
        Assert.Equal(2, wheel.Phase);
        Assert.Equal(0, wheel.Subphase);
        Assert.Equal(contact, wheel.Contact);
        Assert.Equal(tile, wheel.Below);
        Assert.Equal(5, wheel.Grade);
        Assert.Equal(3, wheel.Animation.Remaining);
    }

    [Fact]
    public void InitialSlopeContactSelectsSlopeModeWithoutAnExtraRoll()
    {
        byte Slope(X1TerrainSample p) => p.Phase == 3 ? (byte)1 : (byte)0;
        var wheel = Body(Slope);
        Assert.Equal(1, wheel.Grade);
        Assert.Equal(2, wheel.Subphase);
        Assert.Equal(0, wheel.SlopePhase);
        var atContact = wheel.Origin;
        wheel.Advance(Slope);
        Assert.Equal(atContact, wheel.Origin);
        Assert.Equal(2, wheel.SlopePhase);
    }
    [Fact]
    public void FlatRollingRetainsTheConstantNativeSpeedAndFrameProgram()
    {
        var c=Body();Assert.Equal(new Vector(100,108),c.Origin);Assert.Equal(0,c.Animation.Frame);
        for(int i=0;i<20;i++)c.Advance(Floor);
        Assert.Equal(new Vector(130,108),c.Origin);Assert.Equal(new Vector(1.5,4),c.Velocity);
        Assert.Equal((byte)0,c.Subphase);Assert.Equal(0,c.Gravity);Assert.Equal((byte)4,c.Contact);
    }
    [Fact]
    public void GroundWallStartsAStationarySixPixelHopAndReversesOnLanding()
    {
        byte Terrain(X1TerrainSample p)=>(byte)(p.Phase==1 && p.X>=160?0x34:p.Y>=128?0x13:0);
        var c=Body(Terrain);int frames=0;
        while(c.Subphase!=4 && frames++<50)c.Advance(Terrain);
        Assert.Equal((byte)4,c.Subphase);Assert.True(c.Right);Assert.Equal(0,c.Horizontal);Assert.Equal(1536,c.Upward);
        var start=c.Origin;c.Advance(Terrain);
        Assert.Equal(new Vector(start.X,start.Y-5.25),c.Origin);Assert.Equal(1344,c.Upward);
        for(int i=0;i<40 && c.Subphase==4;i++)c.Advance(Terrain);
        Assert.Equal((byte)0,c.Subphase);Assert.False(c.Right);Assert.Equal(-384,c.Horizontal);Assert.Equal(-1024,c.Upward);
        Assert.Equal((FixedSingle)108,c.Origin.Y);
    }
    [Fact]
    public void WallWithoutGroundReversesWithoutInventingAJump()
    {
        byte Terrain(X1TerrainSample p)=>(byte)(p.Phase==1 && p.X>=128?0x34:0);
        var c=new X1SpikyControl();c.Initialize((100,10),(200,10),Terrain);
        for(int i=0;i<25 && c.Right;i++)c.Advance(Terrain);
        Assert.False(c.Right);Assert.Equal((byte)0,c.Subphase);Assert.Equal(-384,c.Horizontal);Assert.Equal(-1024,c.Upward);
    }
    [Theory]
    [InlineData(1,1,-4)] [InlineData(3,0,4)] [InlineData(5,3,-3)] [InlineData(9,2,3)]
    public void SlopesUseTheirOwnAccelerationAndAdvanceAnimationTwice(byte tile,byte grade,int acceleration)
    {
        byte Terrain(X1TerrainSample p)=>p.Phase==3?tile:(byte)0;
        // Approach the slope from flat terrain. Initial contact is covered separately.
        var c=Body();c.Advance(Terrain);Assert.Equal(grade,c.Grade);Assert.Equal((byte)2,c.Subphase);
        Vector position=c.Origin;c.Advance(Terrain);
        Assert.Equal(position,c.Origin);Assert.Equal((byte)2,c.SlopePhase);Assert.Equal(1,c.Animation.Remaining);
        c.Advance(Terrain);Assert.Equal(384+acceleration,c.Horizontal);
    }
    [Fact]
    public void SlopeSpeedGuardComparesTheHighByteRatherThanClampingTheWord()
    {
        byte Terrain(X1TerrainSample p)=>p.Phase==3?(byte)1:(byte)0;
        var c=Body(Terrain);c.Advance(Terrain);c.Advance(Terrain);
        typeof(X1SpikyControl).GetProperty(nameof(c.Horizontal))!.SetValue(c,(short)0x4FF);
        c.Advance(Terrain);Assert.Equal(0x4FF,c.Horizontal);
        typeof(X1SpikyControl).GetProperty(nameof(c.Horizontal))!.SetValue(c,(short)0x500);
        c.Advance(Terrain);Assert.Equal(0x4FC,c.Horizontal);
    }
    [Fact]
    public void ExposedWheelUsesAnimationFlagFrictionAndItsTerminalMarkerThenThreeUpdateDelay()
    {
        var c=Body();c.ShedShell();
        c.Advance(Floor);Assert.Equal(379,c.Horizontal);Assert.Equal((FixedSingle)108,c.Origin.Y);
        for(int i=1;i<43;i++)c.Advance(Floor);
        Assert.Equal(0x80,c.Animation.Flags);Assert.Equal(0,c.DeathCounter);Assert.True(c.Alive);
        var position=c.Origin;c.Advance(Floor);Assert.Equal(3,c.DeathCounter);
        c.Advance(Floor);c.Advance(Floor);Assert.True(c.Alive);c.Advance(Floor);
        Assert.False(c.Alive);Assert.True(c.Destruction);Assert.False(c.SuppressDrop);Assert.Equal(position,c.Origin);
    }
    [Fact]
    public void UnsupportedWheelAndHazardHaveDistinctNativeDeathDelaysAndDropPolicy()
    {
        var c=new X1SpikyControl();c.Initialize((100,100),(200,100),_=>0);c.ShedShell();c.Advance(_=>0);
        Assert.Equal(3,c.DeathCounter);Assert.False(c.SuppressDrop);
        byte Hazard(X1TerrainSample p)=>p.Phase==0?(byte)0x3F:Floor(p);
        var hazard=Body(Hazard);hazard.Advance(Hazard);Assert.True(hazard.SuppressDrop);Assert.Equal(1,hazard.DeathCounter);
        Assert.Equal(0,hazard.Animation.Frame);hazard.Advance(Hazard);Assert.False(hazard.Alive);Assert.True(hazard.Destruction);
    }
    [Fact]
    public void SaveResumeRetainsSlopeAndExposedMotionAndDeathClocks()
    {
        foreach(bool bare in new[]{false,true})
        {
            var c=Body();for(int i=0;i<6;i++)c.Advance(Floor);if(bare)c.ShedShell();
            using var stream=new MemoryStream();using var serializer=new BinarySerializer(stream);
            serializer.WriteObject(c);stream.Position=0;var copy=(X1SpikyControl)serializer.ReadObject();
            for(int i=0;i<90;i++)
            {
                c.Advance(Floor);copy.Advance(Floor);
                Assert.Equal((c.Origin,c.Velocity,c.Phase,c.Subphase,c.Contact,c.Animation.Frame,c.Animation.Remaining,c.Alive,c.DeathCounter),
                    (copy.Origin,copy.Velocity,copy.Phase,copy.Subphase,copy.Contact,copy.Animation.Frame,copy.Animation.Remaining,copy.Alive,copy.DeathCounter));
            }
        }
    }
}
