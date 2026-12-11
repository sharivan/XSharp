using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X1MissileControlTests
{
    [Theory]
    [InlineData(0,6)] [InlineData(1,6)] [InlineData(2,7)]
    [InlineData(3,1)] [InlineData(4,22)] [InlineData(5,4)]
    public void NativeVariantsWaitForDamageThenRemoveOneStripEverySixUpdates(int variant,int count)
    {
        var v=X1MissileData.Variants[variant];
        var control=new X1MissileControl(); control.Initialize(v.Target,v.StripStart-v.Target,v.Strips,v.Blank);
        int random=0,explosions=0,shakes=0;
        var patches=new List<X1MissileMapWrite[]>();
        void Step()=>control.Advance(()=>{random++;return 0;},_=>explosions++,patches.Add,()=>shakes++);
        for(int i=0;i<40;i++)Step();
        Assert.Equal(v.Target,control.Origin); Assert.Equal(0,random); Assert.Equal(0,explosions);
        control.RequestDestruction(); Assert.Equal(2,control.Phase); Step(); Assert.Equal(4,control.Phase);
        for(int i=0;i<5;i++)Step(); Assert.Empty(patches);
        for(int i=0;i<6*count-5;i++)Step();
        Assert.False(control.Alive); Assert.Equal(count,control.RemovedStrips);
        Assert.Equal(count*2,explosions); Assert.Equal(count*4,random); Assert.Equal(count,shakes);
        for(int strip=0;strip<count;strip++)
        {
            var expected=v.Blank?new[]{0,0,0}:(strip&1)==0?new[]{56,58,58,61}:new[]{57,59,59,61};
            Assert.Equal(expected,patches[strip].Select(p=>p.Map));
            Assert.Equal(v.StripStart+(strip*16,0),patches[strip][0].Position);
            Assert.Equal(v.StripStart+(strip*16,(expected.Length-1)*16),patches[strip][^1].Position);
        }
    }

    [Fact]
    public void EachPairConsumesFourWordDrawsBeforeTheIndependentVisualAttempts()
    {
        var c=new X1MissileControl();c.Initialize((100,100),(-48,-32),1,false);c.RequestDestruction();
        var values=new Queue<ushort>(new ushort[]{0xF012,0x1234,0x004F,0x00FF});
        var trace=new List<string>();var points=new List<Vector>();
        for(int i=0;i<7;i++)c.Advance(()=>{trace.Add("rng");return values.Dequeue();},p=>{trace.Add("visual-failed");points.Add(p);},_=>trace.Add("patch"),()=>trace.Add("shake"));
        Assert.Equal(new[]{new Vector(54,120),new Vector(67,131)},points);
        Assert.Equal(new[]{"shake","rng","rng","visual-failed","rng","rng","visual-failed","patch"},trace);
        Assert.False(c.Alive);
    }

    [Fact]
    public void DestructionClockAndPartialStripStateResumeWithoutChangingTheRngSchedule()
    {
        var a=new X1MissileControl();a.Initialize((200,300),(-48,-32),6,false);a.RequestDestruction();
        for(int i=0;i<10;i++)a.Advance(()=>77,_=>{},_=>{},()=>{});
        using var stream=new MemoryStream();using var serializer=new BinarySerializer(stream);serializer.WriteObject(a);stream.Position=0;
        var b=(X1MissileControl)serializer.ReadObject();
        for(int i=0;i<40;i++)
        {
            var x=new List<Vector>();var y=new List<Vector>();int rngA=0,rngB=0;
            var px=new List<X1MissileMapWrite>();var py=new List<X1MissileMapWrite>();
            a.Advance(()=>{rngA++;return 123;},x.Add,p=>px.AddRange(p),()=>{});
            b.Advance(()=>{rngB++;return 123;},y.Add,p=>py.AddRange(p),()=>{});
            Assert.Equal(x,y);Assert.Equal(px,py);Assert.Equal(rngA,rngB);
            Assert.Equal(a.Origin,b.Origin);Assert.Equal(a.Alive,b.Alive);Assert.Equal(a.Phase,b.Phase);
        }
    }

    [Fact]
    public void CustomReplacementColumnsAreCopiedInsteadOfMutatingTheNativeTables()
    {
        var maps=new[]{101,102};var c=new X1MissileControl();
        c.Initialize((100,100),(0,0),1,false,maps,new[]{201},new[]{0});maps[0]=999;c.RequestDestruction();
        var written=new List<X1MissileMapWrite>();
        for(int i=0;i<7;i++)c.Advance(()=>0,_=>{},p=>written.AddRange(p),()=>{});
        Assert.Equal(new[]{101,102},written.Select(w=>w.Map));Assert.Equal(56,X1MissileData.EvenColumn[0]);
    }

    [Fact]
    public void HorizontalCameraRequestUsesTheSourceSixUpdateToggleAndResetsOnAnotherRequest()
    {
        var c=new X1HorizontalShakeControl();c.Begin(6,5,2);var offsets=new List<int>();
        for(int i=0;i<6;i++){c.Advance();offsets.Add(c.Offset);}
        Assert.Equal(new[]{5,0,0,5,5,0},offsets);Assert.False(c.Active);
        c.Begin(6,5,2);c.Advance();Assert.Equal(5,c.Offset);
        c.Advance();Assert.Equal(0,c.Offset);c.Begin(6,5,2);c.Advance();Assert.Equal(5,c.Offset);
    }
}
