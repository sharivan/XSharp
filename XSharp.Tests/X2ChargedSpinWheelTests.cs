using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ChargedSpinWheelTests
{
    [Theory]
    [InlineData(1,0,8,0,1024)] [InlineData(2,6,6,724,724)]
    [InlineData(3,8,0,1024,0)] [InlineData(4,6,-6,724,-724)]
    [InlineData(5,0,-8,0,-1024)] [InlineData(6,-6,-6,-724,-724)]
    [InlineData(7,-8,0,-1024,0)] [InlineData(8,-6,6,-724,724)]
    public void AllEightSourceVectorsRetainAllocatedSlotFractionsAndDoNotAnimate(int number,int ox,int oy,int vx,int vy)
    {
        var control=new X2ChargedSpinWheelControl();
        control.BeginFragment(number,(100.75,100.5),55,207);
        Assert.Equal(V((100+ox)*256+55,(100+oy)*256+207),control.Origin);
        Assert.Equal(V(vx,vy),control.Velocity);
        Assert.Equal(number+18,control.Image);
        Assert.False(control.CanDamage); Assert.Null(control.SoundRequested);
        var initial=control.Snapshot;
        for(int i=1;i<=8;i++)
        {
            control.Step(0,0,9);
            Assert.True(control.CanDamage);
            Assert.Equal(V((100+ox)*256+55+i*vx,(100+oy)*256+207+i*vy),control.Origin);
            Assert.Equal(initial.Script,control.Snapshot.Script);
            Assert.Equal(initial.Remaining,control.Remaining);
            Assert.False(control.BurstRequested);
        }
        Assert.Equal(new Box(Vector.NULL_VECTOR,(-6,-6),(6,6)),control.Hitbox);
    }
    [Fact]
    public void ParentUsesAnimationEventAtUpdateFourteenAndWaitsForTheGlobalWeaponCount()
    {
        var control=new X2ChargedSpinWheelControl(); control.Begin((100.75,100.25));
        Assert.Equal(new Vector(100,100),control.Origin);
        Assert.Equal((byte)0x4F,control.SoundRequested);
        Assert.Equal(new byte[]{8,7,6,5,4,3,2,1},X2ChargedSpinWheelControl.BurstOrder.ToArray());
        for(int i=1;i<=14;i++)
        {
            control.Step(0,0,9);
            Assert.Equal(i==14,control.BurstRequested);
            Assert.True(control.CanDamage); Assert.Null(control.SoundRequested);
        }
        for(int i=0;i<100;i++)
        {
            control.Step(0,0,2); Assert.True(control.Alive); Assert.False(control.BurstRequested);
        }
        Assert.Equal((byte)6,control.Snapshot.Phase);
        control.Step(0,0,1); Assert.True(control.Alive); Assert.Equal((byte)8,control.Snapshot.Routine);
        control.Step(0,0,1); Assert.False(control.Alive);
    }
    [Fact]
    public void RemovalChecksThePreMotionWindowAndRetiresOnTheFollowingDispatch()
    {
        var control=new X2ChargedSpinWheelControl(); control.BeginFragment(3,(312,100));
        Assert.Equal(320,control.Origin.X);
        control.Step(0,0,2);
        Assert.True(control.Alive); Assert.False(control.Visible); Assert.Equal(320,control.Origin.X);
        control.Step(0,0,2); Assert.False(control.Alive);
        control.BeginFragment(3,(-72,100)); // -64 is included by unsigned D813.
        control.Step(0,0,2); Assert.True(control.Alive); Assert.Equal(-60,control.Origin.X);
        Assert.False(control.Visible); // D859 draw window is narrower than removal.
        control.Hit(); control.Step(0,0,2); Assert.False(control.Alive);
    }
    [Theory]
    [InlineData(0)] [InlineData(4)] [InlineData(8)]
    public void BinarySaveAndExplicitRestorePreserveSubpixelsAnimationAndOneShotEvents(int number)
    {
        var control=new X2ChargedSpinWheelControl();
        if(number==0) control.Begin((100,100)); else control.BeginFragment(number,(100,100),203,71);
        for(int i=0;i<10;i++) control.Step(0,0,9);
        var restored=new X2ChargedSpinWheelControl(); restored.Restore(control.Snapshot);
        using var bytes=new MemoryStream(); using var serializer=new BinarySerializer(bytes);
        serializer.WriteObject(control); bytes.Position=0;
        var clone=(X2ChargedSpinWheelControl)serializer.ReadObject();
        for(int i=0;i<90;i++)
        {
            int count=i<50?9:1;
            control.Step(0,0,count); restored.Step(0,0,count); clone.Step(0,0,count);
            Assert.Equal(control.Snapshot,restored.Snapshot); Assert.Equal(control.Snapshot,clone.Snapshot);
            Assert.Equal(control.BurstRequested,restored.BurstRequested); Assert.Equal(control.BurstRequested,clone.BurstRequested);
        }
    }
    [Fact]
    public void MalformedStatesCannotReplaceAnActiveController()
    {
        var control=new X2ChargedSpinWheelControl(); control.BeginFragment(3,(100,100));
        var saved=control.Snapshot;
        Assert.Throws<ArgumentOutOfRangeException>(()=>control.BeginFragment(9,(100,100)));
        Assert.Throws<ArgumentException>(()=>control.Restore(saved with {Vx=1}));
        Assert.Throws<ArgumentException>(()=>control.Restore(saved with {Phase=2}));
        Assert.Throws<ArgumentException>(()=>control.Restore(saved with {Remaining=2}));
        Assert.Throws<ArgumentOutOfRangeException>(()=>control.Step(0,0,-1));
        Assert.Equal(saved,control.Snapshot);
    }
    private static Vector V(int x,int y)=>new(FixedSingle.FromSubpixels(x),FixedSingle.FromSubpixels(y));
}
