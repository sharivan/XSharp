using System.Reflection;
using XSharp.Enemies.Common.Native;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;
namespace XSharp.Tests;

public sealed class X1SnowShooterControlTests
{
    private static X1SnowShooterControl Body(Vector? target=null)
    {
        var body=new X1SnowShooterControl();body.Initialize((100,100),target??new Vector(200,100));return body;
    }
    [Fact]
    public void FirstShotUsesTwentyPlusFortyEightUpdatesAndFurtherShotsUseNinetyPlusFortyEight()
    {
        var body=Body();var shots=new List<int>();
        for(int tick=1;tick<=344;tick++)body.Advance((200,100),_=>shots.Add(tick));
        Assert.Equal(new[]{68,206,344},shots);
    }
    [Fact]
    public void AimAndFacingAreLockedDuringTheWindupAndFailureStillResetsTheCycle()
    {
        var body=Body();body.Advance((200,100),_=>throw new Exception());
        var shots=new List<X1SnowShooterEmission>();
        for(int tick=2;tick<=68;tick++)body.Advance((0,200),shots.Add);
        var shot=Assert.Single(shots);Assert.True(shot.Right);Assert.Equal((short)1024,shot.Horizontal);Assert.Equal((short)0,shot.Upward);
        Assert.Equal(new Vector(100,116),shot.Origin);Assert.Equal((byte)90,body.Counter);
        body.Advance((0,200),_=>{});Assert.False(body.Right);
    }
    [Theory]
    [InlineData(200,0,true)] [InlineData(200,200,false)]
    [InlineData(0,200,true)] [InlineData(0,0,false)]
    public void ForwardAngleWindowUsesTheOriginalHalfOpenSectors(int x,int y,bool allowed)
    {
        var body=Body(new Vector(x,y));body.Advance((x,y),_=>throw new Exception());
        Assert.Equal((byte)(allowed?19:90),body.Counter);
    }
    [Fact]
    public void WindupSelectsNativeFramesWithoutAnExtraAdvanceOnTheTransition()
    {
        var body=Body();for(int i=0;i<20;i++)body.Advance((200,100),_=>{});
        Assert.Equal((byte)4,body.Phase);Assert.Equal((byte)48,body.Counter);
        Assert.Equal((byte)0,body.Animation.Frame);Assert.Equal((byte)8,body.Animation.Remaining);
        for(int i=0;i<8;i++)body.Advance((200,100),_=>{});
        Assert.Equal((byte)1,body.Animation.Frame);Assert.Equal((byte)9,body.Animation.Remaining);
    }
    [Fact]
    public void BodyVisibilityUsesTheTemporaryThirtyTwoPixelOffsetButRetirementUsesTheStoredPosition()
    {
        var body=Body();body.Initialize((100,-50),(200,0));body.UpdateViewport(0,0);
        Assert.True(body.Alive);Assert.False(body.Visible);
        body.Initialize((100,-65),(200,0));body.UpdateViewport(0,0);Assert.False(body.Alive);
    }
    [Fact]
    public void ProjectileHasSixtyThreeMovesThenExpiresAndCanEnterTheVisibleBoundsAfterInitialization()
    {
        var shot=new X1SnowShooterShotControl();shot.Initialize((100,100),(2,0),0,0);
        for(int i=0;i<63;i++)shot.Advance(0,0);
        Assert.True(shot.Alive);Assert.Equal(new Vector(226,100),shot.Origin);
        shot.Advance(0,0);Assert.False(shot.Alive);Assert.Equal(new Vector(226,100),shot.Origin);
        shot.Initialize((288,100),(-1,0),0,0);Assert.False(shot.Visible);Assert.True(shot.Alive);
        shot.Advance(0,0);Assert.True(shot.Visible);Assert.True(shot.Alive);
    }
    [Fact]
    public void SaveResumeRetainsTheStoredAimTimersAndNativeAnimationClock()
    {
        var body=Body();for(int i=0;i<31;i++)body.Advance((200,100),_=>{});
        using var stream=new MemoryStream();using var serializer=new BinarySerializer(stream);
        serializer.WriteObject(body);stream.Position=0;var copy=(X1SnowShooterControl)serializer.ReadObject();
        var left=new List<X1SnowShooterEmission>();var right=new List<X1SnowShooterEmission>();
        for(int i=0;i<180;i++)
        {
            body.Advance((0,100),left.Add);copy.Advance((0,100),right.Add);
            Assert.Equal(body.Phase,copy.Phase);Assert.Equal(body.Counter,copy.Counter);
            Assert.Equal(body.Animation.ScriptAddress,copy.Animation.ScriptAddress);Assert.Equal(body.Animation.Remaining,copy.Animation.Remaining);
        }
        Assert.Equal(left,right);
    }
    [Fact]
    public void NativeHelpersRemainPublicThroughTheirFormerAssemblyAndAreHostIndependent()
    {
        Assert.Same(typeof(FixedSingle).Assembly,typeof(NativeAim32).Assembly);
        Assert.Same(typeof(FixedSingle).Assembly,typeof(NativeSpriteAnimation).Assembly);
        Assert.Equal(typeof(NativeAim32),Type.GetType("XSharp.Enemies.Common.Native.NativeAim32, XSharp.Enemies.Common",true));
        Assert.Equal(typeof(NativeSpriteAnimation),Type.GetType("XSharp.Enemies.Common.Native.NativeSpriteAnimation, XSharp.Enemies.Common",true));
        Assert.DoesNotContain(typeof(X1SnowShooterControl).Assembly.GetReferencedAssemblies(),a=>a.Name is "XSharp" or "XSharp.Enemies.Common");
    }
}
