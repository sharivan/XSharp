using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;
namespace XSharp.Tests;

public sealed class X1SeaAttackerControlTests
{
    [Theory]
    [InlineData(false,SeaAttackerRiseBand.Low,16,512)]
    [InlineData(false,SeaAttackerRiseBand.Middle,48,1536)]
    [InlineData(false,SeaAttackerRiseBand.High,112,3584)]
    [InlineData(true,SeaAttackerRiseBand.Low,32,1024)]
    [InlineData(true,SeaAttackerRiseBand.Middle,88,2816)]
    public void EachNativeGroupBandRisesForEightMovesThenWaitsBeforeTransforming(bool extended,SeaAttackerRiseBand band,int height,int upward)
    {
        var body=new X1SeaAttackerControl();body.Initialize((100.5,200.75),200,extended,band);
        Assert.Equal(upward,body.Upward);Assert.Equal(1024,body.Horizontal);Assert.Equal(0,body.Animation.Frame);
        body.Advance(200,0,0,retire:false);Assert.Equal(new Vector(100.5,200.75),body.Origin);
        for(int i=0;i<8;i++)body.Advance(200,0,0,retire:false);
        Assert.Equal(new Vector(100.5,200.75-height),body.Origin);Assert.Equal(4,body.Phase);Assert.Equal(60,body.Wait);
        for(int i=0;i<19;i++)body.Advance(200,0,0,retire:false);
        Assert.False(body.Spherical);body.Advance(200,0,0,retire:false);
        Assert.True(body.Spherical);Assert.Equal(40,body.Wait);Assert.Equal(2,body.Animation.Frame);
        Assert.Equal(new Box(-8,-8,16,16),body.Hitbox);
        for(int i=0;i<40;i++)body.Advance(0,0,0,retire:false);
        Assert.Equal(2,body.Subphase);Assert.Equal(8,body.Animation.Frame);Assert.False(body.Right);
        Assert.Equal(0,body.Upward);Assert.Equal(-1024,body.Horizontal);
        var position=body.Origin;body.Advance(0,0,0,retire:false);Assert.Equal(position+(-4,0),body.Origin);
    }
    [Fact]
    public void HomeDistanceIsCheckedBeforeTheNextHorizontalMoveAndThenFallsAtSixPixels()
    {
        var body=new X1SeaAttackerControl();body.Initialize((100,200),200);
        for(int i=0;i<69;i++)body.Advance(200,0,0,retire:false);
        Assert.Equal(2,body.Subphase);
        for(int i=0;i<32;i++)body.Advance(200,0,0,retire:false);
        Assert.Equal(new Vector(228,184),body.Origin);
        body.Advance(200,0,0,retire:false);
        Assert.Equal(new Vector(228,190),body.Origin);Assert.Equal(0,body.Horizontal);Assert.Equal(-1536,body.Upward);
        Assert.Equal(5,body.Animation.Frame);
    }
    [Theory]
    [InlineData(false,3)] [InlineData(true,2)]
    public void EmitterPreparesFor36UpdatesAndAllocatesBandsInDescendingOrder(bool extended,int count)
    {
        var emitter=new X1SeaAttackerSpawnerControl();emitter.Initialize((100,200),extended);
        int randoms=0,paletteBoundaries=0;var bands=new List<SeaAttackerRiseBand>();
        void Step()=>emitter.Advance(100,()=>{randoms++;return 0;},b=>{bands.Add(b);return true;},()=>paletteBoundaries++,0,0,retire:false);
        Step();Assert.Equal(4,emitter.Phase);Assert.Equal(36,emitter.Wait);Assert.Empty(bands);
        for(int i=0;i<36;i++)Step();Assert.Equal(6,emitter.Phase);Assert.Empty(bands);
        Step();Assert.Equal(Enumerable.Range(0,count).Reverse().Select(i=>(SeaAttackerRiseBand)i),bands);
        Assert.Equal(60,emitter.Wait);Assert.Equal(1,randoms);Assert.Equal(1,paletteBoundaries);
    }
    [Fact]
    public void FarPlayerDoesNotConsumeTheCooldownOrRngAndFailedAllocationStillRearms()
    {
        var emitter=new X1SeaAttackerSpawnerControl();emitter.Initialize((100,200),false);
        int calls=0;
        for(int i=0;i<200;i++)emitter.Advance(228,()=>throw new Exception("Unexpected RNG"),_=>throw new Exception("Unexpected allocation"),null,0,0,retire:false);
        Assert.Equal(1,emitter.Wait);
        for(int i=0;i<38;i++)emitter.Advance(100,()=>0,_=>{calls++;return false;},null,0,0,retire:false);
        Assert.Equal(1,calls);Assert.Equal(2,emitter.Phase);Assert.Equal(60,emitter.Wait);
    }
    [Fact]
    public void SubsequentAdmissionUsesThreeLowRollsButHighRollBypassesTheCountdown()
    {
        var emitter=new X1SeaAttackerSpawnerControl();emitter.Initialize((100,200),true);
        void Step(byte random)=>emitter.Advance(100,()=>random,_=>true,null,0,0,retire:false);
        for(int i=0;i<38;i++)Step(0);
        Assert.Equal(3,emitter.Rolls);
        for(int i=0;i<60;i++)Step(0);
        Assert.Equal(2,emitter.Phase);Assert.Equal(2,emitter.Rolls);Assert.Equal(128,emitter.Wait);
        for(int i=0;i<128;i++)Step(13);
        Assert.Equal(4,emitter.Phase);Assert.Equal(2,emitter.Rolls);
    }
    [Fact]
    public void BodyRetirementAndDestructionAreDistinctAndInvalidNativeBandIsRejected()
    {
        var body=new X1SeaAttackerControl();body.Initialize((500,200),200);body.Advance(200,0,0);
        Assert.False(body.Alive);Assert.False(body.Destruction);
        body.Initialize((100,200),200);body.BeginDestruction();Assert.True(body.Alive);body.Advance(200,0,0);
        Assert.False(body.Alive);Assert.True(body.Destruction);
        Assert.Throws<ArgumentOutOfRangeException>(()=>body.Initialize((100,200),200,true,SeaAttackerRiseBand.High));
    }
}
