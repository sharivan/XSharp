using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X3TornadoFangTests
{
    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void FirstDrillAdvancesForEightUpdatesThenWaitsUntilTheSixtieth(bool right)
    {
        var drill=new X3TornadoFangControl();drill.Begin((128,100),right);
        for(int i=0;i<8;i++)drill.Step(0,0);
        Assert.Equal((FixedSingle)(right?144:112),drill.Origin.X);
        Assert.Equal((byte)2,drill.Snapshot.Phase);Assert.True(drill.AdmissionMarker);
        for(int i=8;i<59;i++)drill.Step(0,0);
        Assert.Null(drill.SoundRequested);Assert.Equal((byte)2,drill.Snapshot.Phase);
        drill.Step(0,0);
        Assert.Equal((byte)4,drill.Snapshot.Phase);Assert.Equal((byte?)0x44,drill.SoundRequested);
        Assert.False(drill.AdmissionMarker);Assert.Equal(Vector.NULL_VECTOR,drill.Velocity);
        drill.Step(0,0);Assert.Equal(right?32:-768,drill.Velocity.X.RawValue>>8);
    }
    [Theory]
    [InlineData(false,false)] [InlineData(false,true)] [InlineData(true,false)] [InlineData(true,true)]
    public void SplitVolleyUsesNativeThreeMotionRowsAndOppositeVerticalLegs(bool right,bool lower)
    {
        var drill=new X3TornadoFangControl();drill.Begin((128,100),right,true,lower);
        Assert.False(drill.AdmissionMarker);
        for(int i=0;i<18;i++)drill.Step(0,0);
        Assert.Equal((FixedSingle)(right?152:104),drill.Origin.X);
        Assert.Equal((FixedSingle)(lower?118:82),drill.Origin.Y);
        Assert.Equal((byte)2,drill.Snapshot.Phase);
    }
    [Theory]
    [InlineData(false,768)] [InlineData(true,1024)]
    public void NativeTerrainWordAffectsLeftwardDrillAfterIntegration(bool fast,int limit)
    {
        var drill=new X3TornadoFangControl();drill.Begin((512,100),false,fastSurface:fast);
        for(int i=0;i<61;i++)drill.Step(drill.Origin.X.Floor()-128,0);
        Assert.Equal(-limit,drill.Velocity.X.RawValue>>8);
        drill.Step(384,0);
        Assert.Equal(-limit-32,drill.Velocity.X.RawValue>>8);Assert.True(drill.Alive);
    }
    [Fact]
    public void DrillingAlternatesPhasesForThirtyUpdatesAndExhaustsSevenContacts()
    {
        var drill=new X3TornadoFangControl();drill.Begin((128,100),true);
        for(int contact=0;contact<7;contact++)
        {
            Assert.True(drill.CanDamage);drill.DrillContact();
            Assert.False(drill.CanDamage);
            drill.Step(0,0);
            if(contact==6)break;
            Assert.True(drill.DebrisRequested);Assert.Equal((byte?)0x45,drill.SoundRequested);
            Assert.False(drill.CanDamage);
            for(int i=1;i<29;i++){drill.Step(0,0);Assert.False(drill.CanDamage);}
            drill.Step(0,0);Assert.True(drill.CanDamage);Assert.Equal((byte?)0x44,drill.SoundRequested);
        }
        Assert.False(drill.Alive);Assert.True(drill.ExplosionRequested);
    }
    [Fact]
    public void ReflectionLeavesAVisibleArcWithoutFurtherDamageAndOffscreenRetiresOnNextUpdate()
    {
        var drill=new X3TornadoFangControl();drill.Begin((128,100),true);drill.Reflect();
        Assert.False(drill.CanDamage);Assert.Equal(-768,drill.Velocity.Y.RawValue>>8);
        drill.Step(0,0);Assert.Equal(-752,drill.Velocity.Y.RawValue>>8);
        drill.Step(1000,1000);Assert.True(drill.Alive);Assert.False(drill.Visible);
        drill.Step(1000,1000);Assert.False(drill.Alive);
    }
    [Theory]
    [InlineData(13,25,-5,12)] [InlineData(15,25,-5,16)] [InlineData(16,25,-4,17)]
    [InlineData(40,-7,-21,13)] [InlineData(41,-9,-16,14)]
    public void ChargedAttachmentUsesImageLookupSignedOffsetsAndFacing(int image,int dx,int dy,int pose)
    {
        foreach(bool right in new[]{false,true})
        {
            Assert.True(X3ChargedTornadoFangControl.TryAttachment((100.75,90.5),(byte)image,right,out var gun,out var nativePose));
            Assert.Equal(new Vector(100+(right?dx:-dx),90+dy),gun);Assert.Equal(pose,nativePose);
        }
        Assert.False(X3ChargedTornadoFangControl.TryAttachment((0,0),0,true,out _,out _));
        Assert.False(X3ChargedTornadoFangControl.TryAttachment((0,0),127,true,out _,out _));
    }
    [Theory]
    [InlineData(false, 63, 0)]
    [InlineData(true, 64, 768)]
    public void X3DrillLifetimeChecksReleaseBeforeDebitAndMissingGunAfterDebit(bool held, int age, int cost)
    {
        var drill = new X3ChargedTornadoFangControl();
        drill.Begin((100, 90), true);
        for (int i = 0; i < 63; i++)
            drill.Step((100, 90), true, 12, true);
        var before = drill.Snapshot;
        drill.Step(default, true, 0, held);
        Assert.Equal(age, drill.Snapshot.Age);
        Assert.Equal(cost, drill.EnergyDebit);
        Assert.False(drill.Alive);
        Assert.False(drill.Visible);
        Assert.Equal(before.GraphicsClock, drill.GraphicsClock);
        Assert.Equal(before.Image, drill.Image);
        Assert.Equal(new Vector(100, 90), drill.Origin);
        Assert.Equal(Box.EMPTY_BOX, drill.Hitbox);
    }

    [Fact]
    public void ChargedHoldFollowsGunChangesGraphicsEveryOtherUpdateAndRequestsTheFullChargedPrice()
    {
        var drill=new X3ChargedTornadoFangControl();drill.Begin((100,100),true);
        Assert.False(drill.ChargedGraphicsReady);
        for(int i=1;i<=130;i++)
        {
            drill.Step((100+i,90),true,12,true);
            Assert.Equal(new Vector(100+i,90),drill.Origin);Assert.True(drill.Attached);
            Assert.Equal(i%64==0?768:0,drill.EnergyDebit);
            Assert.Equal(i>=2,drill.ChargedGraphicsReady);
            Assert.Equal(i<2?0:((i/2-1)&3),drill.GraphicsPhase);
        }
    }
    [Fact]
    public void WallPoseUsesTallContactBoxAndEmitsDebrisEverySixteenUpdates()
    {
        var drill=new X3ChargedTornadoFangControl();drill.Begin((100,100),true,14);
        drill.Step((100,100),true,14,true,false);Assert.Equal(32,drill.Hitbox.Height.Floor());
        for(int i=1;i<=32;i++)
        {
            drill.Step((100,100),true,14,true,true);Assert.Equal((byte)15,drill.Image);
            Assert.Equal(i%16==0,drill.DebrisRequested);
        }
        Assert.Equal(0,drill.Hitbox.Height.Floor());
    }
    [Fact]
    public void ExplicitDetachRetainsLastGunAndFacingThenFliesWithNativeGravityInsteadOfFollowingX()
    {
        var drill=new X3ChargedTornadoFangControl();drill.Begin((100,100),false);
        var attachedBox=drill.Hitbox;
        drill.Detach();Assert.False(drill.Attached);Assert.Equal(new Vector(100,100),drill.Origin);
        Assert.Equal(attachedBox,drill.Hitbox);
        Assert.Equal(new Vector(-3,-3),drill.Velocity);
        drill.Step((900,900),true,12,true);Assert.Equal(new Vector(97,97.25),drill.Origin);
        for(int i=0;i<20;i++)drill.Step((900,900),true,12,true);
        Assert.True(drill.Velocity.Y>0);Assert.Equal(0,drill.EnergyDebit);
    }
    [Fact]
    public void EveryChargedNativePoseAndGraphicsPhaseHasItsOwnAtlasCell()
    {
        byte[] images=[12,13,14,15,16,17,36,37,38,39,40,41];
        Assert.Equal(Enumerable.Range(0,48),Enumerable.Range(0,4).SelectMany(phase=>images.Select(image=>X3ChargedTornadoFangControl.AtlasFrame(image,(byte)phase))));
        Assert.Throws<ArgumentOutOfRangeException>(()=>X3ChargedTornadoFangControl.AtlasFrame(11,0));
    }
    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void OrdinaryFullStateRetainsDelayedLaunchDrillingAndAnimation(bool split)
    {
        var drill=new X3TornadoFangControl();drill.Begin((128.25,100.5),true,split,true);
        for(int i=0;i<9;i++)drill.Step(0,0);var clone=Clone(drill);
        for(int i=0;i<150;i++)
        {
            if(i==30){drill.DrillContact();clone.DrillContact();}
            int camera=drill.Origin.X.Floor()-128;drill.Step(camera,0);clone.Step(camera,0);
            Assert.Equal(drill.Snapshot,clone.Snapshot);Assert.Equal(drill.SoundRequested,clone.SoundRequested);
        }
    }
    [Fact]
    public void ChargedFullStateRetainsDebitClockUploadPhaseAndDetachedArc()
    {
        var drill=new X3ChargedTornadoFangControl();drill.Begin((100,100),false);
        for(int i=0;i<59;i++)drill.Step((100,100),false,16,true);var clone=Clone(drill);
        for(int i=0;i<80;i++)
        {
            if(i==7){drill.Detach();clone.Detach();}
            drill.Step((100,100),false,16,true);clone.Step((100,100),false,16,true);
            Assert.Equal(drill.Snapshot,clone.Snapshot);Assert.Equal(drill.EnergyDebit,clone.EnergyDebit);
        }
    }
    private static T Clone<T>(T value)
    {
        using var bytes=new MemoryStream();using var serializer=new BinarySerializer(bytes);
        serializer.WriteObject(value);bytes.Position=0;return (T)serializer.ReadObject();
    }
}
