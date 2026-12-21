using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;
namespace XSharp.Tests;

public sealed class X2CrystalHunterTests
{
    [Theory]
    [InlineData(typeof(XSharp.Engine.Entities.Enemies.Scriver),true,false)]
    [InlineData(typeof(XSharp.Enemies.X2.DiskBoy08),true,false)]
    [InlineData(typeof(XSharp.Enemies.X2.PararoidV1),true,false)]
    [InlineData(typeof(XSharp.Enemies.X2.PararoidR5),true,false)]
    [InlineData(typeof(XSharp.Engine.Entities.Enemies.Aclanda),false,true)]
    [InlineData(typeof(XSharp.Enemies.X2.CannonDriver),false,true)]
    [InlineData(typeof(XSharp.Enemies.X2.BariteLaser),false,true)]
    [InlineData(typeof(XSharp.Enemies.X2.GarakutaRobot),false,true)]
    [InlineData(typeof(XSharp.Enemies.X2.HangedReploid),false,true)]
    public void ReviewedReceiversUseTheirNativeResistanceResponseRatherThanAGeometricGuess(Type type,bool captures,bool reflects)
    {
        var enemy=(XSharp.Engine.Entities.Enemies.Enemy)Activator.CreateInstance(type)!;
        Assert.Equal(captures,enemy.CanBeCrystallized);Assert.Equal(reflects,enemy.ReflectCrystalHunter);
    }
    [Fact]
    public void UnreviewedOrAuthoredEnemiesDoNotImplicitlyOptIntoCrystallization()
    {
        var enemy=new UnreviewedEnemy();Assert.False(enemy.CanBeCrystallized);Assert.False(enemy.ReflectCrystalHunter);
    }
    private sealed class UnreviewedEnemy : XSharp.Engine.Entities.Enemies.Enemy
    {
        protected override Box GetHitbox()=>Box.EMPTY_BOX;
    }
    [Theory]
    [InlineData(704)]
    [InlineData(720)]
    [InlineData(736)]
    public void StationaryCrystalClearsTheFloorWithoutLosingSlotFractions(int column)
    {
        CollisionData Read(int x, int y) => x == column && y >= 912 ? CollisionData.SOLID : CollisionData.NONE;
        var contact = X2CrystalHunterCollision.Terrain((720.25, 896.0625), false, Read);
        Assert.Equal(new Vector(720.25, 890.0625), contact.Origin);
        Assert.Equal(4, contact.Flags);
        Assert.Equal(contact, X2CrystalHunterCollision.Terrain(contact.Origin, false, Read));
        Assert.Equal(0, X2CrystalHunterCollision.Terrain((720.25, 886.0625), false, Read).Flags);
    }

    [Fact]
    public void CrystalBounceProbesTheCeilingAndOnlyTheCenterFollowsSlopes()
    {
        var ceiling = X2CrystalHunterCollision.Terrain((101.5, 99.75), true,
            (_, y) => y < 80 ? CollisionData.SOLID : CollisionData.NONE);
        Assert.Equal(new Vector(101.5, 101.75), ceiling.Origin);
        Assert.Equal(8, ceiling.Flags);
        var slope = X2CrystalHunterCollision.Terrain((101, 84), false, (_, _) => (CollisionData)4);
        Assert.Equal(new Vector(101, 77), slope.Origin);
        Assert.Equal(4, slope.Flags);
        Assert.Equal(0, X2CrystalHunterCollision.Terrain((101, 84), false,
            (x, _) => x == 101 ? CollisionData.NONE : (CollisionData)4).Flags);
    }

    [Theory]
    [InlineData(12, -33, false, Direction.DOWN, 0, -1)]
    [InlineData(22, -34, true, Direction.DOWN, 0, 0)]
    [InlineData(23, -34, true, Direction.NONE, 0, 0)]
    [InlineData(-20, 0, false, Direction.RIGHT, -2, 0)]
    [InlineData(17, 0, true, Direction.LEFT, 5, 0)]
    [InlineData(0, 36, false, Direction.UP, 0, 1)]
    public void CrystalUsesInclusivePlayerEdgesAndCappedPushes(int dx, int dy, bool dash, Direction side, int x, int y)
    {
        Assert.Equal((side, x, y), X2CrystalHunterCollision.PlayerContact(dx, dy, dash));
    }

    [Fact]
    public void AnUnattachedShotNeverBecomesAHexagonalPlatformEvenInFrontOfSolidTerrain()
    {
        var shot=new X2CrystalHunterControl();shot.Begin((100,100),true);var terrain=new Terrain{Contact=4};
        for(int i=0;i<300;i++)
        {
            shot.Step(terrain,shot.Origin.X.Floor()-128,shot.Origin.Y.Floor()-100);
            Assert.Equal(CrystalHunterPhase.Flight,shot.Phase);Assert.False(shot.Solid);Assert.False(shot.ExplosionRequested);
        }
    }
    private sealed class Terrain : IX2CrystalHunterTerrain
    {
        public byte Contact;
        public X2CrystalContact Probe(Vector origin)=>new(origin,Contact);
    }
    [Theory]
    [InlineData(true,false,152,108.5)]
    [InlineData(false,false,48,108.5)]
    [InlineData(true,true,148,88.5)]
    public void OriginalLaunchUsesSeparateDefaultAndUpwardVelocityRows(bool right,bool upward,int x,double y)
    {
        var shot=new X2CrystalHunterControl();shot.Begin((100,100),right,upward);
        for(int i=0;i<16;i++)shot.Step(new Terrain(),0,0);
        Assert.Equal((FixedSingle)x,shot.Origin.X);Assert.Equal((FixedSingle)y,shot.Origin.Y);
        Assert.Equal(upward?64:-256,shot.Snapshot.NativeVy);Assert.True(shot.CanDamage);
    }
    [Fact]
    public void ReflectedShotReversesAndHasThirtyUpdateContactCooldown()
    {
        var shot=new X2CrystalHunterControl();shot.Begin((100,100),true);shot.Reflect();
        Assert.Equal(-832,shot.Snapshot.Vx);Assert.False(shot.CanDamage);
        for(int i=0;i<29;i++)shot.Step(new Terrain(),0,0);
        Assert.False(shot.CanDamage);shot.Step(new Terrain(),0,0);Assert.True(shot.CanDamage);
    }
    [Fact]
    public void CaptureSnapsIntegerCoordinatesAndBecomesASolidCrystalOnlyAfterTheFormingMarker()
    {
        var shot=new X2CrystalHunterControl();shot.Begin((100,100),true);shot.Step(new Terrain(),0,0);
        int fraction=shot.Snapshot.Y&255;shot.Capture((120,90));
        Assert.Equal(120,shot.Origin.X.Floor());Assert.Equal(fraction,shot.Snapshot.Y&255);
        Assert.False(shot.Solid);Assert.False(shot.CanDamage);
        var floor=new Terrain{Contact=4};int updates=0;
        while(shot.Phase==CrystalHunterPhase.Capture&&updates++<50)shot.Step(floor,0,0);
        Assert.Equal(19,updates);Assert.Equal(CrystalHunterPhase.Settled,shot.Phase);
        Assert.Equal((byte)0x43,shot.SoundRequested);Assert.True(shot.Solid);
        for(int i=0;i<1000;i++)shot.Step(floor,0,0);
        Assert.True(shot.Alive);Assert.Equal(CrystalHunterPhase.Settled,shot.Phase);
    }
    [Fact]
    public void FallingCrystalUsesQuarterPixelGravityThenBouncesAtHalfItsImpactSpeed()
    {
        var shot=new X2CrystalHunterControl();var terrain=new Terrain();shot.Begin((100,50),true);shot.Capture((100,50));
        for(int i=0;shot.Phase==CrystalHunterPhase.Capture&&i<50;i++)shot.Step(terrain,0,0);
        Assert.Equal(CrystalHunterPhase.Falling,shot.Phase);
        for(int i=0;i<4;i++)shot.Step(terrain,0,0);
        Assert.Equal(-256,shot.Snapshot.NativeVy);terrain.Contact=4;shot.Step(terrain,0,0);
        Assert.Equal(CrystalHunterPhase.Bounce,shot.Phase);Assert.Equal(128,shot.Snapshot.NativeVy);
        terrain.Contact=0;shot.Step(terrain,0,0);Assert.Equal(64,shot.Snapshot.NativeVy);
        terrain.Contact=4;shot.Step(terrain,0,0);Assert.Equal(CrystalHunterPhase.Settled,shot.Phase);
    }
    [Fact]
    public void DashShatterEmitsItsRequestsOnceAndRetiresWithoutAnotherDamagePass()
    {
        var shot=new X2CrystalHunterControl();var floor=new Terrain{Contact=4};shot.Begin((100,100),true);shot.Capture((100,100));
        for(int i=0;shot.Phase==CrystalHunterPhase.Capture&&i<50;i++)shot.Step(floor,0,0);
        shot.Step(floor,0,0,dashContact:true);Assert.Equal(CrystalHunterPhase.Shatter,shot.Phase);
        shot.Step(floor,0,0);Assert.True(shot.ExplosionRequested);Assert.Equal((byte)0x2C,shot.SoundRequested);
        shot.Step(floor,0,0);Assert.False(shot.ExplosionRequested);Assert.False(shot.Alive);
    }
    [Fact]
    public void ChargedClockAdmitsExactlyHalfTheGameplayOpportunitiesAfterItsTransition()
    {
        var time=new X2CrystalHunterTimeControl();time.Begin();
        for(int i=0;i<180;i++){Assert.True(time.Admit());time.Step();}
        Assert.True(time.Slowing);int updates=0,cues=0;
        for(int i=0;i<480;i++)
        {
            bool admitted=time.Admit();Assert.Equal((i&1)!=0,admitted);
            if(admitted){time.Step();updates++;if(time.SoundRequested.HasValue)cues++;}
        }
        Assert.Equal(240,updates);Assert.Equal(3,cues);Assert.True(time.Snapshot.CleanupPending);
        Assert.False(time.Admit());Assert.True(time.Admit());time.Step();Assert.False(time.Alive);Assert.True(time.Admit());
    }
    [Fact]
    public void ChargedClockRetainsTheSkippedOpportunityPhaseAcrossSaveState()
    {
        var time=new X2CrystalHunterTimeControl();time.Begin();for(int i=0;i<180;i++)time.Step();
        Assert.False(time.Admit());var clone=Clone(time);
        for(int i=0;i<600;i++)
        {
            Assert.Equal(time.Admit(),clone.Admit());time.Step();clone.Step();Assert.Equal(time.Snapshot,clone.Snapshot);
        }
    }
    [Fact]
    public void CrystallizationContinuationRetainsAnimationAndContactStateWithoutDevices()
    {
        var shot=new X2CrystalHunterControl();var floor=new Terrain{Contact=4};shot.Begin((100,100),true);shot.Capture((100,90),expires:true);
        for(int i=0;i<8;i++)shot.Step(floor,0,0);var clone=Clone(shot);
        for(int i=0;i<300;i++)
        {
            shot.Step(floor,0,0);clone.Step(floor,0,0);Assert.Equal(shot.Snapshot,clone.Snapshot);
            Assert.Equal(shot.SoundRequested,clone.SoundRequested);Assert.Equal(shot.ExplosionRequested,clone.ExplosionRequested);
        }
        Assert.False(shot.Alive);
    }
    [Fact]
    public void FragmentUsesSourceVelocityRowsAndAlternatesDrawingIndependentlyFromMotion()
    {
        var fragment=new X2CrystalHunterFragmentControl();fragment.Begin((100,100),true,0,0);
        Assert.Equal((byte)15,fragment.Image);Assert.Equal(-512,fragment.Velocity.X.RawValue>>8);
        fragment.Step(0,0,false);Assert.True(fragment.Visible);Assert.Equal(98,fragment.Origin.X.Floor());
        fragment.Step(0,0,false);Assert.False(fragment.Visible);Assert.Equal(96,fragment.Origin.X.Floor());
    }
    private static T Clone<T>(T value)
    {
        using var bytes=new MemoryStream();using var serializer=new BinarySerializer(bytes);
        serializer.WriteObject(value);bytes.Position=0;return (T)serializer.ReadObject();
    }
}
