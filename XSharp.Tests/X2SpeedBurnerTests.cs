using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;
namespace XSharp.Tests;

public sealed class X2SpeedBurnerTests
{
    private sealed class Terrain : IX2SpeedBurnerTerrain
    {
        public bool Water;public byte FloorMaterial,Contact;public int Probes;
        public bool IsWater(Vector origin)=>Water;
        public byte MaterialBelow(Vector origin)=>FloorMaterial;
        public X2SpeedBurnerContact ProbeGroundFlame(Vector origin,Vector velocity)
        {Probes++;return new((Contact&4)!=0?new(origin.X,100):origin,Contact);}
    }
    [Theory]
    [InlineData(true,135)] [InlineData(false,65)]
    public void LaunchGrowsHitboxBeforeEnteringTheFullFireballLoop(bool right,int x)
    {
        var world=new Terrain();var fire=new X2SpeedBurnerControl();fire.Begin((100,100),right);
        Assert.Equal((byte)0x38,fire.SoundRequested);Assert.Equal(12,fire.Hitbox.Width.Floor());
        fire.Step(world,0,0,1);Assert.Equal(12,fire.Hitbox.Width.Floor());
        fire.Step(world,0,0,2);Assert.Equal(18,fire.Hitbox.Width.Floor());
        fire.Step(world,0,0,3);fire.Step(world,0,0,4);Assert.Equal(20,fire.Hitbox.Width.Floor());
        for(int i=5;i<=7;i++)fire.Step(world,0,0,i);
        Assert.Equal((byte)2,fire.Snapshot.Phase);Assert.Equal(x,fire.Origin.X.Floor());
        Assert.Equal(24,fire.Hitbox.Width.Floor());Assert.Equal(32,fire.Hitbox.Height.Floor());
    }
    [Fact]
    public void GroundFlamesAndTrailsUseTheirOwnFourUpdateAllocationCadence()
    {
        var world=new Terrain{FloorMaterial=0x34};var fire=new X2SpeedBurnerControl();fire.Begin((100,100),true);
        for(int frame=1;frame<=16;frame++)
        {
            var before=fire.Origin;
            fire.Step(world,0,0,frame);Assert.Equal(before,fire.ChildOrigin);Assert.Equal(frame%4==0,fire.GroundFlameRequested);
            Assert.Equal(frame>=8&&frame%4==0,fire.TrailRequested);
        }
        world.FloorMaterial=0;fire.Step(world,0,0,20);Assert.False(fire.GroundFlameRequested);Assert.True(fire.TrailRequested);
    }
    [Fact]
    public void WaterConversionDoesNotCancelTheDryTrailAllocatedEarlierInTheSameUpdate()
    {
        var fire=new X2SpeedBurnerControl();var world=new Terrain();fire.Begin((100,100),true);
        for(int i=1;i<12;i++)fire.Step(world,0,0,i);
        world.Water=true;fire.Step(world,0,0,12);
        Assert.True(fire.TrailRequested);Assert.False(fire.WaterPlumesRequested);Assert.True(fire.Snapshot.Water);
        fire.Step(world,0,0,13);Assert.False(fire.TrailRequested);Assert.True(fire.WaterPlumesRequested);
    }
    [Fact]
    public void UnderwaterAliasKeepsContactAndRequestsBothVaporChildren()
    {
        var fire=new X2SpeedBurnerControl();var world=new Terrain{Water=true};fire.Begin((100,100),true,submerged:true);
        Assert.Equal((byte)0x39,fire.SoundRequested);Assert.True(fire.CanDamage);
        fire.Step(world,0,0,1);Assert.True(fire.WaterPlumesRequested);Assert.False(fire.Visible);Assert.Equal(100,fire.Origin.X.Floor());
        fire.Step(world,0,0,2);Assert.False(fire.WaterPlumesRequested);Assert.Equal(105,fire.Origin.X.Floor());
        for(int i=0;i<100&&fire.Alive;i++)fire.Step(world,0,0,i);
        Assert.False(fire.Alive);
    }
    [Fact]
    public void EnteringWaterKeepsTheConversionUpdateBeforeTheAliasDispatcher()
    {
        var fire=new X2SpeedBurnerControl();var world=new Terrain();fire.Begin((100,100),true);
        fire.Step(world,0,0,1);world.Water=true;fire.Step(world,0,0,2);
        Assert.Equal((byte)14,fire.Snapshot.Routine);Assert.True(fire.CanDamage);Assert.Equal(110,fire.Origin.X.Floor());
        fire.Step(world,0,0,3);Assert.True(fire.WaterPlumesRequested);Assert.False(fire.Visible);
    }
    [Fact]
    public void ImpactStopsMovingAndRetiresThroughTheNativeTerminalMarker()
    {
        var fire=new X2SpeedBurnerControl();var world=new Terrain();fire.Begin((100,100),true);
        fire.Step(world,0,0,1);var origin=fire.Origin;fire.Hit();
        for(int i=0;i<16&&fire.Alive;i++){fire.Step(world,0,0,i);Assert.Equal(origin,fire.Origin);Assert.False(fire.CanDamage);}
        Assert.False(fire.Alive);
    }
    [Fact]
    public void GroundChildFallsThenRollsAndExpiresOnWallsWithoutBecomingAParentFireball()
    {
        var world=new Terrain{Contact=4};var fire=new X2SpeedBurnerControl();fire.Begin((100,80),true,groundChild:true);
        Assert.False(fire.CanDamage);fire.Step(world,0,0,1);Assert.Equal(101,fire.Origin.X.Floor());
        fire.Step(world,0,0,2);Assert.Equal((byte)2,fire.Snapshot.Phase);Assert.Equal((byte)60,fire.Snapshot.Timer);
        Assert.True(fire.CanDamage);Assert.Equal((short)512,fire.Snapshot.Vx);
        fire.Step(world,0,0,3);Assert.Equal(105,fire.Origin.X.Floor());Assert.Equal((byte)59,fire.Snapshot.Timer);
        world.Contact=5;fire.Step(world,0,0,4);fire.Step(world,0,0,5);
        Assert.Equal((byte)4,fire.Snapshot.Phase);Assert.False(fire.GroundFlameRequested);
        for(int i=0;i<20&&fire.Alive;i++)fire.Step(world,0,0,i);Assert.False(fire.Alive);
    }
    [Theory]
    [InlineData(true,48)] [InlineData(false,24)]
    public void ChargedDashMovesThroughTimerUnderflowAndNeverIntegratesStoredVerticalSpeed(bool ground,int duration)
    {
        var dash=new X2SpeedBurnerDashControl();dash.Begin(ground,true,0x1234);
        for(int i=0;i<duration;i++)
        {
            dash.Step(new(ground,false,false,false));Assert.True(dash.Active);
            Assert.Equal(i==0,dash.SoundRequested);Assert.Equal(0x475,dash.Motion.X.RawValue>>8);Assert.Equal(0,dash.Motion.Y.RawValue);
            Assert.Equal(0xCC,dash.Velocity.Y.RawValue>>8);
        }
        Assert.Equal(0,dash.Timer);
        dash.Step(new(ground,false,false,false));
        Assert.False(dash.Active);
        Assert.Equal(255,dash.Timer);
        Assert.Equal(dash.Velocity.XVector,dash.Motion);
        dash.Step(new(ground,false,false,false));
        Assert.Equal(default,dash.Motion);
        Assert.Equal(ground?SpeedBurnerExit.GroundRecovery:SpeedBurnerExit.AirRecovery,dash.Exit);
    }
    [Theory]
    [InlineData(true)] [InlineData(false)]
    public void ChargedDashDirectionIsFixedAndStopsAtTheFacingWallOrOppositeInput(bool wall)
    {
        var dash=new X2SpeedBurnerDashControl();dash.Begin(false,false,0);dash.Step(new(false,false,false,false));
        Assert.Equal(-0x475,dash.Motion.X.RawValue>>8);
        dash.Step(new(false,wall,!wall,false));Assert.False(dash.Active);Assert.Equal(default,dash.Motion);
    }
    [Fact]
    public void GroundJumpPrecedesSupportLossWhileAnAirJumpDoesNotGrantAnExtraJump()
    {
        var dash=new X2SpeedBurnerDashControl();dash.Begin(true,true,0);dash.Step(new(false,false,false,true));
        Assert.Equal(SpeedBurnerExit.Jump,dash.Exit);
        dash.Begin(true,true,0);dash.Step(new(false,false,false,false));Assert.Equal(SpeedBurnerExit.SupportLost,dash.Exit);
        dash.Begin(false,true,0);dash.Step(new(false,false,false,true));Assert.True(dash.Active);
    }
    [Fact]
    public void ChargedAuraUsesItsOwnAlternatingContactAndPaletteClockAndHidesInWater()
    {
        var aura=new X2SpeedBurnerAuraControl();aura.Begin(false);Assert.True(aura.CanDamage);
        aura.Step(true,false,1);Assert.False(aura.CanDamage);
        aura.Step(true,false,2);Assert.True(aura.CanDamage);Assert.Equal((byte)1,aura.PalettePhase);
        aura.Step(true,true,4);Assert.False(aura.Visible);Assert.False(aura.CanDamage);Assert.True(aura.BubbleRequested);
        aura.Step(false,false,5);Assert.False(aura.Alive);
    }
    [Theory]
    [InlineData(767, false)]
    [InlineData(768, true)]
    [InlineData(769, false)]
    [InlineData(770, false)]
    public void ChargedSubmersionWritesTheLowWaterlineByteEvenWhileHidden(int line, bool open)
    {
        var aura = new X2SpeedBurnerAuraControl();
        aura.Begin(false);
        aura.Step(true, true, 1, unchecked((byte)line));
        Assert.False(aura.Visible);
        Assert.Equal(open, aura.CanDamage);
        aura.Step(true, false, 2);
        Assert.Equal(line == 769, aura.CanDamage);
    }

    [Fact]
    public void ControllerSnapshotsContinueTheSameMovementMarkersAndRequestsWithoutDevices()
    {
        var fire=new X2SpeedBurnerControl();var world=new Terrain{FloorMaterial=0x34};fire.Begin((100,100),true);
        for(int i=0;i<5;i++)fire.Step(world,0,0,i);
        using var bytes=new MemoryStream();using var serializer=new BinarySerializer(bytes);serializer.WriteObject(fire);bytes.Position=0;
        var clone=(X2SpeedBurnerControl)serializer.ReadObject();
        for(int i=0;i<60;i++)
        {
            if(i==12){fire.Hit();clone.Hit();}fire.Step(world,0,0,i);clone.Step(world,0,0,i);
            Assert.Equal(fire.Snapshot,clone.Snapshot);Assert.Equal(fire.GroundFlameRequested,clone.GroundFlameRequested);
            Assert.Equal(fire.TrailRequested,clone.TrailRequested);Assert.Equal(fire.WaterPlumesRequested,clone.WaterPlumesRequested);
        }
    }
}
