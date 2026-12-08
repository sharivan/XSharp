using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X1TombotControlTests
{
    [Fact]
    public void OrdinaryAndImmediateLaunchRetainDifferentNativeVerticalSpeeds()
    {
        var body=new X1TombotControl();body.Initialize((100,100),(200,100));
        Assert.Equal(0x180,body.Upward);
        for(int i=1;i<=15;i++)body.Advance((200,100),i,0,null);
        Assert.Equal(new Vector(100,77.5),body.Origin);
        body.Advance((200,100),16,0,null);
        Assert.Equal((byte)4,body.Phase);Assert.Equal((byte)2,body.Counter);Assert.Equal(0,body.Upward);
        body.Initialize((100,100),(200,100),false,true);
        Assert.Equal(0x100,body.Upward);Assert.True(body.Right);
        body.Initialize((100,100),(0,100),true,true);Assert.True(body.Right); // OR, not overwrite.
        body.Initialize((100,100),(0,100),false,true);Assert.False(body.Right);
    }

    [Theory]
    [InlineData(true)] [InlineData(false)]
    public void TakeoffReleasesTwoDirectedPiecesAtUpdateSixtyTwoAndEmitsThreeDustEvents(bool right)
    {
        var body=new X1TombotControl();Vector target=right?new(300,100):new(0,100);
        body.Initialize((150,100),target,right,true);
        var effects=new List<(int Frame,X1TombotEmission Effect)>();
        for(int i=1;i<=61;i++) { int frame=i;body.Advance(target,i,0,e=>effects.Add((frame,e))); }
        Assert.Equal(new[]{8,10,16},effects.Select(e=>e.Frame));
        Assert.All(effects,e=>Assert.Equal(X1TombotEffectKind.TakeoffDust,e.Effect.Kind));
        var before=body.Origin;body.Advance(target,62,0,e=>effects.Add((62,e)));
        Assert.Equal(before,body.Origin);Assert.Equal((byte)6,body.Phase);
        var fragments=effects.Where(e=>e.Frame==62).Select(e=>e.Effect).ToArray();
        Assert.Equal(2,fragments.Length);
        Assert.Equal(X1TombotEffectKind.FrontFragment,fragments[0].Kind);
        Assert.Equal(X1TombotEffectKind.RearFragment,fragments[1].Kind);
        Assert.Equal(new Vector(before.X.Floor()+(right?1:-1),before.Y.Floor()+9),fragments[0].Origin);
        Assert.Equal(new Vector(before.X.Floor()+(right?9:-9),before.Y.Floor()+9),fragments[1].Origin);
    }

    [Fact]
    public void TurningWaitsForNativeMarkerAndKeepsItsPreviousVelocity()
    {
        var body=new X1TombotControl();body.Initialize((150,100),(0,100),true,true);
        for(int i=1;i<=62;i++)body.Advance((0,100),i,0,null);
        Assert.True(body.TurnPending);var velocity=body.Velocity;var origin=body.Origin;
        body.Advance((300,100),63,0,null);
        Assert.Equal((byte)8,body.Phase);Assert.Equal(origin,body.Origin);
        for(int i=0;i<14;i++)body.Advance((300,100),64+i,0,null);
        Assert.True(body.Right);Assert.Equal((byte)8,body.Phase);
        body.Advance((300,100),78,0,null);
        Assert.False(body.Right);Assert.Equal((byte)6,body.Phase);Assert.Equal((byte)1,body.Counter);
        Assert.Equal(velocity,body.Velocity);Assert.Equal(origin+15*velocity,body.Origin);
    }

    [Fact]
    public void RetargetUsesTheNativePhaseAndGlobalFrameWithoutRandomDraws()
    {
        var body=new X1TombotControl();body.Initialize((100,100),(300,100),true,true);
        for(int i=1;i<=62;i++)body.Advance((300,100),i,3,null);
        Assert.Equal((byte)33,body.Counter);
        Assert.InRange(System.Math.Abs(body.Horizontal),0,256);
        Assert.InRange(System.Math.Abs(body.Upward),0,256);
        Assert.DoesNotContain(typeof(X1TombotControl).Assembly.GetReferencedAssemblies(),a=>a.Name is "XSharp" or "XSharp.Enemies.Common");
    }

    [Fact]
    public void HorizontalHomeLimitChangesToStraightUpEscapeAtTwoHundredNinetySixPixels()
    {
        var body=new X1TombotControl();body.Initialize((100,100),(4000,100),true,true);
        for(int i=1;i<600 && body.Phase!=10;i++)body.Advance((4000,100),i,0,null);
        Assert.Equal((byte)10,body.Phase);Assert.InRange(body.Origin.X.Floor()-100,296,297);
        Assert.Equal(new Vector(0,-1),body.Velocity);
    }

    [Fact]
    public void FragmentsMoveOnHiddenBirthAndExpireBeforeTheirTwoHundredFiftySixthMove()
    {
        var piece=new X1TombotEffectControl();piece.Initialize(new(X1TombotEffectKind.FrontFragment,(100,100),true));
        piece.Advance(0,0,retire:false);
        Assert.Equal((byte)255,piece.Remaining);Assert.False(piece.Visible);
        Assert.Equal(new Vector(100.5,100.1875),piece.Origin);Assert.Equal((byte)22,piece.Animation.Frame);
        piece.Advance(0,0,retire:false);Assert.True(piece.Visible);
        Assert.Equal(new Vector(101,100.5625),piece.Origin);
        for(int i=2;i<255;i++)piece.Advance(0,0,retire:false);
        Assert.True(piece.Alive);var last=piece.Origin;
        piece.Advance(0,0,retire:false);Assert.False(piece.Alive);Assert.Equal(last,piece.Origin);
    }

    [Fact]
    public void DustHasNoBirthMotionAndRetiresOnThePreviousTerminalFlag()
    {
        var dust=new X1TombotEffectControl();dust.Initialize(new(X1TombotEffectKind.TakeoffDust,(100,100),false));
        Assert.False(dust.Visible);Assert.Equal(new Vector(100,100),dust.Origin);
        for(int i=1;i<=24;i++) { dust.Advance(0,0,retire:false);Assert.True(dust.Alive); }
        Assert.Equal(new Vector(100,81.25),dust.Origin);Assert.Equal((byte)0x80,dust.Animation.Flags);
        dust.Advance(0,0,retire:false);Assert.False(dust.Alive);
    }

    [Fact]
    public void BodyAndBothEffectKindsResumeTheirExactStoredClocksAndMotion()
    {
        var body=new X1TombotControl();body.Initialize((100.25,100.5),(200,100),true,true);
        for(int i=1;i<=40;i++)body.Advance((200,100),i,3,null);
        var copy=Copy(body);var a=new List<X1TombotEmission>();var b=new List<X1TombotEmission>();
        for(int i=41;i<240;i++)
        {
            body.Advance((0,100),i,3,a.Add);copy.Advance((0,100),i,3,b.Add);
            Assert.Equal((body.Origin,body.Velocity,body.Phase,body.Counter,body.Right,body.Animation.ScriptAddress,body.Animation.Remaining),
                (copy.Origin,copy.Velocity,copy.Phase,copy.Counter,copy.Right,copy.Animation.ScriptAddress,copy.Animation.Remaining));
        }
        Assert.Equal(a,b);
        foreach(var kind in Enum.GetValues<X1TombotEffectKind>())
        {
            var effect=new X1TombotEffectControl();effect.Initialize(new(kind,(100.25,100.5),false));
            for(int i=0;i<7;i++)effect.Advance(0,0,retire:false);
            var restored=Copy(effect);
            for(int i=0;i<260;i++)
            {
                effect.Advance(0,0,retire:false);restored.Advance(0,0,retire:false);
                Assert.Equal((effect.Origin,effect.Velocity,effect.Visible,effect.Alive,effect.Remaining,effect.Animation.ScriptAddress,effect.Animation.Remaining),
                    (restored.Origin,restored.Velocity,restored.Visible,restored.Alive,restored.Remaining,restored.Animation.ScriptAddress,restored.Animation.Remaining));
            }
        }
    }
    private static T Copy<T>(T value)
    {
        using var stream=new MemoryStream();using var serializer=new BinarySerializer(stream);
        serializer.WriteObject(value);stream.Position=0;return (T)serializer.ReadObject();
    }
}
