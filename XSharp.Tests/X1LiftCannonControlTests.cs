using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X1LiftCannonControlTests
{
    [Theory]
    [InlineData(600,6,501.5)]
    [InlineData(400,4,498.5)]
    public void NativeTargetSelectionUsesOneUpdateBeforeOneAndHalfPixelMotion(int playerY,int phase,double y)
    {
        var c=Create();Step(c,playerY);Assert.Equal(phase,c.Phase);Assert.Equal(new Vector(100,500),c.Origin);
        Step(c,playerY);Assert.Equal(new Vector(100,y),c.Origin);Assert.Equal(8,c.PlatformAnimation.Frame);
    }
    [Fact]
    public void GunAlternatesHorizontalAndDiagonalPairsWithItsOwnMuzzlePositions()
    {
        var c=Create();var shots=new List<X1LiftCannonEmission>();var smoke=new List<Vector>();
        for(int i=0;i<220 && shots.Count<4;i++)c.Advance(0,false,_=>0,e=>{shots.Add(e);return true;},p=>{smoke.Add(p);return true;});
        Assert.Equal(4,shots.Count);Assert.Equal(4,smoke.Count);
        Assert.All(shots.Take(2),e=>Assert.False(e.Diagonal));Assert.All(shots.Skip(2),e=>Assert.True(e.Diagonal));
        Assert.Equal(new Vector(-2,0),shots[0].Velocity);Assert.Equal(new Vector(2,0),shots[1].Velocity);
        Assert.Equal(new Vector(-1.4375,-1.4375),shots[2].Velocity);Assert.Equal(new Vector(1.4375,-1.4375),shots[3].Velocity);
        Assert.Equal(new Vector(32,0),shots[1].Origin-shots[0].Origin);Assert.Equal(new Vector(16,0),shots[3].Origin-shots[2].Origin);
        Assert.Equal(shots[0].Origin+(-4,0),smoke[0]);Assert.Equal(shots[2].Origin+(-4,-4),smoke[2]);
    }
    [Fact]
    public void AFailedLeftShotStopsItsPairButStillAttemptsTheTwoIndependentSmokeSlots()
    {
        var c=Create();int attempts=0,smoke=0;
        for(int i=0;i<70 && attempts==0;i++)c.Advance(0,false,_=>0,_=>{attempts++;return false;},_=>{smoke++;return true;});
        Assert.Equal(1,attempts);Assert.Equal(2,smoke);Assert.Equal(8,c.Phase);Assert.Equal(4,c.HeadPhase);
    }
    [Fact]
    public void HeadLossSelectsNativeGravityAndNinetyConsecutiveRiderUpdatesBeforeRecovery()
    {
        var c=Create();c.LoseHead();Step(c,0);Assert.Equal(12,c.Phase);Assert.Equal(0,c.Upward);
        Step(c,0);Assert.Equal(new Vector(100,500.25),c.Origin);Assert.Equal(-64,c.Upward);
        // Native flat terrain13 at y>=512 gives a stable corrected landing.
        for(int i=0;i<30 && c.Phase!=14;i++)c.Advance(0,false,p=>p.Y>=512?(byte)0x13:(byte)0,_=>true,_=>true);
        Assert.Equal(14,c.Phase);Assert.False(c.HeadAlive);
        for(int i=0;i<50;i++)Step(c,0,true);Step(c,0,false);Assert.Equal(0,c.RiderWait);
        for(int i=0;i<89;i++)Step(c,0,true);Assert.Equal(14,c.Phase);Step(c,0,true);Assert.Equal(16,c.Phase);
        var floor=c.Origin;Step(c,0,true);Assert.Equal(floor+(0,-1.5),c.Origin);
        for(int i=0;i<200;i++)Step(c,0,true);
        Assert.True(c.Origin.Y<floor.Y-200);var stopped=c.Origin;for(int i=0;i<5;i++)Step(c,0,true);Assert.Equal(stopped,c.Origin);
    }
    [Fact]
    public void SourceUpperBoundAddsOneColumnAndWaitsForItsRider()
    {
        var c=Create();for(int i=0;i<250 && c.Phase!=10;i++)Step(c,0);
        Assert.Equal(10,c.Phase);Assert.True(c.SecondaryColumn);
        var upper=c.Origin;for(int i=0;i<5;i++)Step(c,0,true);Assert.Equal(upper,c.Origin);Assert.Equal(10,c.Phase);
        Step(c,0,false);Assert.Equal(2,c.Phase);
    }
    [Fact]
    public void SerializedCoupledClocksAndAnimationReproduceTheSameEmissionsAndCoordinates()
    {
        var c=Create();for(int i=0;i<43;i++)Step(c,0);
        using var stream=new MemoryStream();using var serializer=new BinarySerializer(stream);serializer.WriteObject(c);stream.Position=0;
        var restored=(X1LiftCannonControl)serializer.ReadObject();
        for(int i=0;i<100;i++)
        {
            var a=new List<X1LiftCannonEmission>();var b=new List<X1LiftCannonEmission>();
            c.Advance(0,false,_=>0,e=>{a.Add(e);return true;},_=>true);restored.Advance(0,false,_=>0,e=>{b.Add(e);return true;},_=>true);
            Assert.Equal(a,b);Assert.Equal(c.Origin,restored.Origin);Assert.Equal(c.Velocity,restored.Velocity);Assert.Equal(c.Phase,restored.Phase);
            Assert.Equal(c.HeadAnimation.ScriptAddress,restored.HeadAnimation.ScriptAddress);Assert.Equal(c.HeadAnimation.Remaining,restored.HeadAnimation.Remaining);
        }
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HostileThirteenAndTwentySevenUseTheirNativeLaunchAndNinetySixUpdateLifetime(bool diagonal)
    {
        var c=new X1LiftCannonShotControl();var velocity=diagonal?new Vector(-1.4375,-1.4375):new Vector(2,0);
        c.Initialize((100,100),velocity,diagonal,0,0);Assert.Equal(!diagonal,c.Visible);Assert.Equal(new Vector(100,100),c.Origin);
        for(int i=1;i<=95;i++)c.Advance(c.Origin.X.Floor()-100,c.Origin.Y.Floor()-100,retire:false);
        Assert.True(c.Alive);Assert.Equal(new Vector(100,100)+velocity*95,c.Origin);
        c.Advance(0,0,retire:false);Assert.False(c.Alive);
    }
    private static X1LiftCannonControl Create(){var c=new X1LiftCannonControl();c.Initialize((100,500));return c;}
    private static void Step(X1LiftCannonControl c,int y,bool rider=false)=>c.Advance((ushort)y,rider,_=>0,_=>true,_=>true);
}
