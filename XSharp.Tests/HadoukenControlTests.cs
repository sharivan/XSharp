using System.Globalization;
using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using XSharp.Serialization;

namespace XSharp.Tests;

public sealed class HadoukenControlTests
{
    [Fact]
    public void NativeSnes9xCastMatchesEveryImageMarkerEmissionAndFrozenCoordinate()
    {
        var control=new X1HadoukenActionControl();
        var rows=File.ReadAllLines(Path.Combine(AppContext.BaseDirectory,"Fixtures/Armor/x1-hadouken-native.csv"));
        int count=0,emissions=0;
        foreach(string line in rows.Skip(1))
        {
            var cells=line.Split(',').Select(s=>int.Parse(s,CultureInfo.InvariantCulture)).ToArray();
            if(cells[0]<5||cells[0]>47) continue;
            count++;
            var step=control.Advance();
            Assert.Equal(cells[1]==0,step.Complete);
            if(!step.Complete) {Assert.Equal(cells[3],step.Image);Assert.Equal(cells[4],step.AnimationFlags);}
            Assert.Equal(cells[0]==22,step.EmitProjectile);
            Assert.Equal(cells[0]==22?(byte?)0xAF:null,step.SoundCommand);
            Assert.Equal(33024,cells[5]); Assert.Equal(302848,cells[6]);
            if(step.EmitProjectile) emissions++;
            var restored=new X1HadoukenActionControl();
            restored.Restore(JsonSerializer.Deserialize<X1HadoukenActionControl.State>(JsonSerializer.Serialize(control.Snapshot)));
            Assert.Equal(control.Snapshot,restored.Snapshot);
            control=restored;
        }
        Assert.Equal(43,count);Assert.Equal(1,emissions);Assert.False(control.Active);
    }

    [Fact]
    public void WeaponSelectionAtEmissionSkipsVoiceAndAllocationAndTicksReleaseImmediately()
    {
        var control=new X1HadoukenActionControl();
        for(int i=1;i<=17;i++) Assert.False(control.Advance().EmitProjectile);
        var step=control.Advance(false);
        Assert.False(step.EmitProjectile);Assert.Null(step.SoundCommand);
        Assert.Equal(23,control.Snapshot.Remaining);
    }

    [Theory] [InlineData(true)] [InlineData(false)]
    public void NativeProjectileDelaysFirstMotionAndRetainsIntegerSpawnFractions(bool right)
    {
        var c=new X1HadoukenProjectileControl();
        c.Initialize(new(129,1183),right);
        var start=new Vector(right?154:104,1180);
        Assert.Equal(start,c.Origin);Assert.False(c.CanDamage);
        c.Step();Assert.Equal(start,c.Origin);Assert.True(c.CanDamage);Assert.Equal(0,c.Image);
        byte[] sequence=[0,1,1,2,2,0,0,1];
        foreach(byte image in sequence)
        {
            c.Step();start+=new Vector(right?4:-4,0);
            Assert.Equal(start,c.Origin);Assert.Equal(image,c.Image);
        }
        c.Hit(true,default);Assert.True(c.CanDamage);
        c.Hit(false,new(162,1180));Assert.False(c.CanDamage);
        c.Step();Assert.True(c.Visible);Assert.Equal(3,c.Image);Assert.Equal(new Vector(162,1180),c.Origin);
        int duration=0;while(c.Alive && duration++<30)c.Step();
        Assert.Equal(14,duration);Assert.False(c.Alive);
    }

    [Fact]
    public void FailedRestoreRejectsImpossibleActionClock()
    {
        var c=new X1HadoukenActionControl();
        Assert.Throws<ArgumentException>(()=>c.Restore(new(X1HadoukenActionControl.Phase.Prepare,0,0)));
        Assert.Throws<ArgumentException>(()=>c.Restore(new(X1HadoukenActionControl.Phase.Release,0,25)));
    }

    [Fact]
    public void BinarySnapshotContinuesFlightImpactAndFinalDrawWithoutRestartingTheClock()
    {
        var control=new X1HadoukenProjectileControl();control.Initialize(new(129,1183),true);
        for(int tick=0;tick<30;tick++)
        {
            using var bytes=new MemoryStream();using var binary=new BinarySerializer(bytes);
            binary.WriteObject(control);bytes.Position=0;
            var copy=Assert.IsType<X1HadoukenProjectileControl>(binary.ReadObject());binary.Resolve();
            Assert.Equal(control.Origin,copy.Origin);Assert.Equal(control.Image,copy.Image);Assert.Equal(control.Visible,copy.Visible);
            if(tick==8) {control.Hit(false,new(180,1180));copy.Hit(false,new(180,1180));}
            control.Step();copy.Step();
            Assert.Equal(control.Origin,copy.Origin);Assert.Equal(control.Image,copy.Image);
            Assert.Equal(control.Visible,copy.Visible);Assert.Equal(control.Alive,copy.Alive);
        }
    }
}
