using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1FlammingleControlTests
{
    private static readonly Box Target=((20,100),(-6,-17),(6,17));
    [Fact]
    public void SourceWaitMarkerAndEmissionHaveTheNativeOrder()
    {
        var control=new X1FlammingleControl();control.Initialize((100,100));
        Assert.Equal(3,control.Animation.Frame);Assert.Equal(34,control.Animation.Remaining);
        var shots=new List<X1FlammingleEmission>();
        for(int i=1;i<=159;i++)
        {
            control.Advance(Target,shots.Add);
            Assert.Empty(shots);
            if(i==1) { Assert.Equal(120,control.Counter);Assert.Equal(0,control.Phase); }
            if(i==121) { Assert.Equal(0,control.Counter);Assert.Equal(0,control.Phase); }
            if(i==122) { Assert.Equal(2,control.Phase);Assert.Equal(0,control.Subphase); }
            if(i==123) { Assert.Equal(11,control.Animation.Frame);Assert.Equal(32,control.Animation.Remaining); }
        }
        Assert.Equal(0x42,control.Animation.Flags);
        control.Advance(Target,shots.Add);
        Assert.Equal(new X1FlammingleEmission((84,84),false),Assert.Single(shots));
        for(int i=0;i<100;i++)control.Advance(Target,shots.Add);
        Assert.Single(shots);
    }
    [Fact]
    public void PlayerBehindTheBodyDoesNotCauseTheUnreachableAutomaticTurn()
    {
        var control=new X1FlammingleControl();control.Initialize((100,100));
        int shots=0;
        for(int i=0;i<1000;i++)control.Advance(((150,100),(-6,-17),(6,17)),_=>shots++);
        Assert.False(control.Right);Assert.Equal(0,control.Phase);Assert.Equal(0,shots);
    }
    [Fact]
    public void ChildFeedbackPlaysBothReactionProgramsWithoutEmitting()
    {
        var control=new X1FlammingleControl();control.Initialize((100,100));
        control.Advance(Target,null);control.NotifyProjectileOutcome();control.Advance(Target,null);
        Assert.Equal(6,control.Phase);Assert.Equal(0,control.PendingFeedback);Assert.Equal(120,control.Counter);
        int shots=0,second=0;
        for(int i=0;i<200 && control.Phase==6;i++)
        {
            control.Advance(Target,_=>shots++);
            if(control.Subphase==4)second++;
        }
        Assert.True(second>0);Assert.Equal(0,shots);Assert.Equal(0,control.Phase);
    }
    [Theory]
    [InlineData(false,0,100,24,-512,0)]
    [InlineData(false,200,100,26,-472,195)]
    [InlineData(false,100,200,22,-472,-195)]
    [InlineData(true,200,100,8,512,0)]
    [InlineData(true,0,100,10,472,-195)]
    [InlineData(true,100,0,6,472,195)]
    public void FlameUsesTheFacingRestrictionAndTheOriginalFixedVelocity(bool right,int x,int y,int angle,int vx,int up)
    {
        var shot=new X1FlammingleShotControl();
        Vector initial=(FixedSingle.FromSubpixels(25600+63),FixedSingle.FromSubpixels(25600+127));
        shot.Initialize(initial,right);shot.Advance((x,y),100,0,0,retire:false);
        Assert.Equal(angle,shot.Angle);Assert.Equal(vx,shot.Horizontal);Assert.Equal(up,shot.Upward);
        Assert.Equal(initial+(FixedSingle.FromSubpixels(vx),FixedSingle.FromSubpixels(-up)),shot.Origin);
        Assert.Equal(2,shot.Animation.Frame);
    }
    [Fact]
    public void ParentDistanceRetiresAt288AndTheNextUpdatePerformsCleanup()
    {
        var shot=new X1FlammingleShotControl();shot.Initialize((84,84),false);
        for(int i=0;i<135;i++)shot.Advance((0,84),100,0,0,retire:false);
        Assert.Equal(2,shot.Phase);
        shot.Advance((0,84),100,0,0,retire:false);
        Assert.Equal(4,shot.Phase);Assert.True(shot.Alive);
        var position=shot.Origin;shot.Advance((0,84),100,0,0,retire:false);
        Assert.False(shot.Alive);Assert.Equal(position,shot.Origin);
    }
    [Fact]
    public void DeathPairMatchesPenguinUpperAndLowerBurstOrigins()
    {
        // Post-capsule. $0EE8 retains its subpixels. The new effects only copy
        // whole pixels and have their own retained fractions in $19C8/$19E8.
        var control = new X1FlammingleControl();
        control.Initialize((3341.484375, 603.73828125));
        var draws = new Queue<ushort>(new ushort[] { 2, 1 });
        var pair = control.DeathEffects(draws.Dequeue);
        Assert.Equal(new Vector(3333, 593), pair.Above);
        Assert.Equal(new Vector(3345, 623), pair.Below);
        Assert.Empty(draws);
    }

    [Fact]
    public void DeathPairUsesTwoDrawsAndSwapsTheIndicesForTheSecondBurst()
    {
        var control=new X1FlammingleControl();control.Initialize((100,100));
        var draws=new Queue<ushort>(new ushort[]{2,3});
        var pair=control.DeathEffects(()=>draws.Dequeue());
        Assert.Equal(new Vector(92,76),pair.Above);Assert.Equal(new Vector(96,120),pair.Below);
        Assert.Empty(draws);
        control.BeginDestruction();Assert.True(control.Alive);control.Advance(Target,null);
        Assert.False(control.Alive);Assert.True(control.Destruction);
    }
}
