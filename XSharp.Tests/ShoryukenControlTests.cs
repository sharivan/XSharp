using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using Xunit;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Tests;

public sealed class ShoryukenControlTests
{
    [Theory] [InlineData(false)] [InlineData(true)]
    public void SourceMotionUsesIndependentAxisAccelerationAndKeepsTheSignCrossingDisplacement(bool right)
    {
        var c=new X2ShoryukenActionControl(right);
        for(int tick=1;tick<=6;tick++)
        {
            var step=c.Advance(true);Assert.False(step.EmitWeapon);Assert.Equal(29,step.Image);Assert.Equal(default,step.Motion);
        }
        var launch=c.Advance(true);
        Assert.True(launch.EmitWeapon);Assert.Equal(109,launch.Image);Assert.Equal(default,launch.Motion);
        Assert.Equal(right?1633:-1633,c.Snapshot.Vx);Assert.Equal(2227,c.Snapshot.Vy);
        for(int move=1;move<=23;move++)
        {
            var step=c.Advance(false);
            Assert.Equal(FixedSingle.FromSubpixels((right?1:-1)*(1633-74*move)),step.Motion.X);
            Assert.Equal(FixedSingle.FromSubpixels(-(2227-84*move)),step.Motion.Y);
            if(move==23)
            {
                Assert.Equal(X2ShoryukenActionControl.Phase.Rise,c.Snapshot.Phase);
                Assert.Equal(0,c.Snapshot.Vx);
                Assert.Equal(FixedSingle.FromSubpixels(right?-69:69),step.Motion.X);
            }
            var copy=new X2ShoryukenActionControl(false);
            copy.Restore(JsonSerializer.Deserialize<X2ShoryukenActionControl.State>(JsonSerializer.Serialize(c.Snapshot)));
            Assert.Equal(c.Snapshot,copy.Snapshot);c=copy;
        }
        while(c.Snapshot.Phase!=X2ShoryukenActionControl.Phase.Fall)c.Advance(false);
        Assert.Equal(110,c.Image);
        for(int fall=1;fall<=18;fall++)
        {
            var step=c.Advance(false);
            if(fall==18)
            {
                Assert.Equal(FixedSingle.FromSubpixels(1553),step.Motion.Y);
                Assert.Equal(-1297,c.Snapshot.Vy); // F9EF -> FAEF; retain fractionEF.
            }
        }
        Assert.Equal(111,c.Advance(true).Image);
        int landing=0;while(c.Active&&landing++<10)c.Advance(true);
        Assert.Equal(5,landing);Assert.False(c.Active);
    }

    [Fact]
    public void FlameWeaponUsesAlternatingDamageAndIndependentTrailInitializationRng()
    {
        var weapon=new X2ShoryukenFlameControl();weapon.InitializeWeapon(new(128,128),true,100);
        Assert.True(weapon.CanDamage);Assert.False(weapon.RequestTrail);Assert.Equal(0,weapon.Image);
        weapon.Step(new(130,120),101,true);Assert.False(weapon.CanDamage);Assert.True(weapon.RequestTrail);Assert.Equal(1,weapon.Image);
        Assert.Equal(new Vector(130,120),weapon.Origin);
        weapon.Step(new(132,112),102,true);Assert.True(weapon.CanDamage);Assert.False(weapon.RequestTrail);
        weapon.Step(default,103,false);Assert.False(weapon.Alive);Assert.False(weapon.Draw);

        int calls=0;var trail=new X2ShoryukenFlameControl();
        trail.InitializeTrail(new(128,128),true,()=>++calls==1?255:1);
        Assert.Equal(2,calls);Assert.Equal(4,trail.Image);Assert.False(trail.Draw);
        for(int tick=1;tick<=31;tick++)
        {
            trail.Step(default,tick,true);
            Assert.True(trail.Alive);Assert.True(trail.Draw);Assert.False(trail.CanDamage);Assert.Equal(2,calls);
            Assert.Equal(FixedSingle.FromSubpixels(128*256-511*tick),trail.Origin.X);
            Assert.Equal(FixedSingle.FromSubpixels(128*256+8*tick*(tick+1)/2),trail.Origin.Y);
            using var bytes=new MemoryStream();using var binary=new BinarySerializer(bytes);
            binary.WriteObject(trail);bytes.Position=0;var copy=Assert.IsType<X2ShoryukenFlameControl>(binary.ReadObject());binary.Resolve();
            Assert.Equal(trail.Origin,copy.Origin);Assert.Equal(trail.Image,copy.Image);trail=copy;
        }
        trail.Step(default,32,true);Assert.False(trail.Alive);Assert.False(trail.Draw);
    }
}
