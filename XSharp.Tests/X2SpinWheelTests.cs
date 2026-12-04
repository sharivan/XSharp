using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SpinWheelTests
{
    private sealed class Terrain : IX2SpinWheelTerrain
    {
        public bool Floor, Wall;
        public byte Material;
        public int Slope;
        public int ResolveCount;
        public bool LastFalling;
        public byte MaterialAt(Vector origin)=>Material;
        public int SlopeAccelerationIndex(Vector origin,short speed,bool right)=>Slope;
        public X2SpinWheelContact Resolve(Vector origin,Vector velocity,bool fallingMode)
        {
            ResolveCount++; LastFalling=fallingMode;
            return new(Floor?new(origin.X,100):origin,Floor,Wall,Material,origin.Y.Floor());
        }
    }
    [Fact]
    public void DeploymentAndFallKeepSourceAnimationGateAndPostIntegrationTerminalClamp()
    {
        var wheel=new X2SpinWheelControl(); var world=new Terrain(); wheel.Begin((100,100),true);
        Assert.False(wheel.CanDamage);
        wheel.Step(world,0,0,1); Assert.Equal((byte)0x4D,wheel.SoundRequested); Assert.True(wheel.CanDamage);
        for(int frame=2;frame<=27;frame++) { wheel.Step(world,0,0,frame); Assert.Equal((byte)0,wheel.Snapshot.Phase); }
        wheel.Step(world,0,0,28); Assert.Equal((byte)2,wheel.Snapshot.Phase); Assert.Equal((byte)0,wheel.Snapshot.Subphase);
        wheel.Step(world,0,0,29); Assert.Equal((byte)2,wheel.Snapshot.Subphase); Assert.Equal(new Vector(100,100),wheel.Origin);
        for(int move=1;move<=17;move++) wheel.Step(world,0,0,29+move);
        Assert.Equal(new Vector(100,138.25),wheel.Origin);
        Assert.Equal(new Vector(0,4),wheel.Velocity); Assert.True(world.LastFalling);
        wheel.Step(world,0,0,47); Assert.Equal(new Vector(100,142.5),wheel.Origin);
    }
    [Fact]
    public void LandingSpawnsDustAtEightPixelsAndThenFollowsAtTenForThirtyUpdates()
    {
        var world=new Terrain{Floor=true}; var wheel=Falling(world);
        wheel.Step(world,0,0,31);
        Assert.True(wheel.GroundEffectRequested); Assert.False(wheel.GroundEffectSyncRequested);
        Assert.Equal(new Vector(100,108),wheel.GroundEffectSpawnOrigin);
        Assert.Equal((byte)0x50,wheel.SoundRequested); Assert.Equal((byte)30,wheel.Snapshot.Timer);
        for(int i=0;i<30;i++)
        {
            wheel.Step(world,0,0,32+i); Assert.False(wheel.GroundEffectRequested); Assert.True(wheel.GroundEffectSyncRequested);
            Assert.Equal(new Vector(100,110),wheel.GroundEffectOrigin);
        }
        Assert.Equal((byte)4,wheel.Snapshot.Phase); Assert.Equal((byte)0,wheel.Snapshot.Subphase);
        wheel.Step(world,0,0,62); Assert.Equal((byte)0x4E,wheel.SoundRequested);
        Assert.True(wheel.GroundEffectVisible);
    }
    [Theory]
    [InlineData(true,140)] [InlineData(false,60)]
    public void ProvidedAccelerationClassZeroRetainsFourPixelsInEitherDirection(bool right,int endX)
    {
        var world=new Terrain{Floor=true}; var wheel=Rolling(world,right);
        for(int i=0;i<10;i++) wheel.Step(world,0,0,i);
        Assert.Equal(new Vector(endX,100),wheel.Origin);
        Assert.Equal((short)1024,wheel.Snapshot.Speed); Assert.Equal((byte)2,wheel.Snapshot.Subphase);
        Assert.False(world.LastFalling); Assert.True(wheel.CanDamage);
    }
    [Fact]
    public void ContactSlowdownPreservesTheNormalDispatcherAndDoesNotRestartOnFurtherHits()
    {
        var world=new Terrain{Floor=true}; var wheel=Rolling(world);
        var prior=wheel.Snapshot; wheel.Hit(); wheel.Step(world,0,0,1);
        Assert.False(wheel.CanDamage); Assert.Equal((byte)10,wheel.Snapshot.ImpactTimer);
        for(int i=0;i<10;i++) { wheel.Hit(); wheel.Step(world,0,0,2+i); }
        Assert.True(wheel.CanDamage); Assert.Equal((byte)2,wheel.Snapshot.Routine);
        Assert.Equal(prior.Phase,wheel.Snapshot.Phase); Assert.Equal(prior.Subphase,wheel.Snapshot.Subphase);
        Assert.Equal(prior.X,wheel.Snapshot.X); Assert.Equal(prior.Y,wheel.Snapshot.Y);
        Assert.Equal((short)944,wheel.Snapshot.Speed);
        Assert.Equal((byte)3,wheel.Snapshot.Selector); Assert.Equal((byte)6,wheel.GroundEffectAnimation);
        wheel.Step(world,0,0,12); Assert.Equal(new Vector(103.75,100),wheel.Origin);
    }
    [Fact]
    public void AirborneWallReversalLosesSixteenSpeedUnitsAndChangesDirectionBeforeNextMotion()
    {
        var world=new Terrain{Floor=true}; var wheel=Rolling(world);
        world.Floor=false; wheel.Step(world,0,0,1);
        Assert.Equal((byte)4,wheel.Snapshot.Subphase);
        world.Wall=true; wheel.Step(world,0,0,2);
        Assert.False(wheel.FacingRight); Assert.Equal((short)1008,wheel.Snapshot.Speed);
        Assert.Equal(new Vector(4,.25),wheel.Velocity);
        world.Wall=false; var before=wheel.Origin;
        wheel.Step(world,0,0,3); Assert.Equal(before.X-FixedSingle.FromSubpixels(1008),wheel.Origin.X);
    }
    [Fact]
    public void StalledWheelWaitsThirtyUpdatesThenUsesItsRemainingSpeedForTheHop()
    {
        var world=new Terrain{Floor=true,Wall=true}; var wheel=Rolling(world);
        wheel.Step(world,0,0,1); Assert.Equal((byte)6,wheel.Snapshot.Phase);
        wheel.Step(world,0,0,2); Assert.Equal((byte)30,wheel.Snapshot.Timer);
        for(int i=0;i<30;i++) wheel.Step(world,0,0,3+i);
        Assert.Equal((byte)4,wheel.Snapshot.Subphase);
        Assert.Equal((short)792,wheel.Snapshot.NativeVy); Assert.Equal((short)792,wheel.Snapshot.Speed);
        Assert.False(wheel.GroundEffectVisible);
    }
    [Fact]
    public void RemovalRetiresWithTheSourceAnimationAndReleasesTheSmallEffectOnce()
    {
        var world=new Terrain(); var wheel=new X2SpinWheelControl(); wheel.Begin((-100,100),true);
        wheel.Step(world,0,0,0); Assert.Equal((byte)8,wheel.Snapshot.Routine); Assert.False(wheel.Visible);
        wheel.Step(world,0,0,1); Assert.True(wheel.GroundEffectReleaseRequested); Assert.Equal((byte)10,wheel.Snapshot.Selector);
        int releases=1;
        for(int i=0;i<20;i++) { wheel.Step(world,0,0,2+i); if(wheel.GroundEffectReleaseRequested) releases++; }
        Assert.False(wheel.Alive); Assert.Equal(1,releases);
    }
    [Fact]
    public void BinaryAndExplicitRestoreContinueTheSameTerrainAndContactSequence()
    {
        var world=new Terrain{Floor=true}; var wheel=Rolling(world);
        wheel.Step(world,0,0,0); wheel.Hit(); wheel.Step(world,0,0,1);
        for(int i=0;i<3;i++) wheel.Step(world,0,0,2+i);
        var restored=new X2SpinWheelControl(); restored.Restore(wheel.Snapshot);
        using var bytes=new MemoryStream(); using var serializer=new BinarySerializer(bytes);
        serializer.WriteObject(wheel); bytes.Position=0; var clone=(X2SpinWheelControl)serializer.ReadObject();
        for(int i=0;i<100;i++)
        {
            int camera=wheel.Origin.X.Floor()-128; world.Slope=i%6; world.Floor=i%11!=0; world.Wall=i%13==0;
            wheel.Step(world,camera,0,i); restored.Step(world,camera,0,i); clone.Step(world,camera,0,i);
            Assert.Equal(wheel.Snapshot,restored.Snapshot); Assert.Equal(wheel.Snapshot,clone.Snapshot);
            Assert.Equal(wheel.SoundRequested,restored.SoundRequested); Assert.Equal(wheel.SoundRequested,clone.SoundRequested);
            Assert.Equal(wheel.GroundEffectRequested,restored.GroundEffectRequested);
        }
    }
    [Fact]
    public void InvalidRestoreDoesNotReplaceAValidWheel()
    {
        var wheel=Falling(new Terrain()); var before=wheel.Snapshot;
        Assert.Throws<ArgumentException>(()=>wheel.Restore(before with {Speed=2048}));
        Assert.Throws<ArgumentException>(()=>wheel.Restore(before with {Gravity=1}));
        Assert.Throws<ArgumentException>(()=>wheel.Restore(before with {ImpactPhase=1}));
        Assert.Throws<ArgumentException>(()=>wheel.Restore(before with {Selector=11}));
        Assert.Equal(before,wheel.Snapshot);
    }
    [Theory]
    [InlineData(0,1024)] [InlineData(1,1004)] [InlineData(2,1024)]
    [InlineData(3,1008)] [InlineData(4,1020)] [InlineData(5,1020)]
    public void SixNativeSlopeClassesUseTheExtractedSignedAccelerationAndUpperClamp(int slope,int expected)
    {
        var world=new Terrain{Floor=true,Slope=slope}; var wheel=Rolling(world);
        wheel.Step(world,0,0,0);
        Assert.Equal((short)expected,wheel.Snapshot.Speed);
        Assert.Equal(FixedSingle.FromSubpixels(100*256+expected),wheel.Origin.X);
    }
    [Fact]
    public void MaterialThirtyThreeRetiresBeforeTheInitialFallProbe()
    {
        var world=new Terrain{Material=0x33}; var wheel=new X2SpinWheelControl(); wheel.Begin((100,100),true);
        for(int i=0;i<29;i++) wheel.Step(world,0,0,i);
        Assert.Equal((byte)8,wheel.Snapshot.Routine); Assert.Equal((short)-1,wheel.Snapshot.Speed);
        Assert.Equal(0,world.ResolveCount); Assert.False(wheel.GroundEffectRequested);
    }
    private static X2SpinWheelControl Falling(Terrain world,bool right=true)
    {
        var wheel=new X2SpinWheelControl(); wheel.Begin((100,100),right);
        for(int i=1;i<=29;i++) wheel.Step(world,0,0,i);
        Assert.Equal((byte)2,wheel.Snapshot.Phase); Assert.Equal((byte)2,wheel.Snapshot.Subphase);
        return wheel;
    }
    private static X2SpinWheelControl Rolling(Terrain world,bool right=true)
    {
        var wheel=Falling(world,right);
        for(int i=0;i<32;i++) wheel.Step(world,0,0,31+i);
        Assert.Equal((byte)4,wheel.Snapshot.Phase); Assert.Equal((byte)2,wheel.Snapshot.Subphase);
        return wheel;
    }
}
