using XSharp.Enemies.X1;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;
namespace XSharp.Tests;
public sealed class X1RayBitControlTests
{
    private static byte Floor(X1TerrainSample p)=>(byte)(p.Y>=128?0x13:0);
    private static X1RayBitControl Body()
    {
        var body=new X1RayBitControl();body.Initialize((100,117),(500,117));return body;
    }
    private static void Land(X1RayBitControl body,Func<ushort> random)
    {
        bool airborne=body.Phase==4;
        for(int i=0;i<160;i++)
        {
            body.Advance((500,117),Floor,random,null);airborne|=body.Phase==4;
            if(airborne && body.Phase==2)return;
        }
        throw new InvalidOperationException("Native Ray Bit did not complete a jump.");
    }
    [Fact]
    public void FirstJumpIsMarkerDrivenAndDoesNotDrawRandomness()
    {
        var body=Body();int calls=0;
        for(int i=0;i<26;i++)body.Advance((500,117),Floor,()=>{calls++;return 0;},null);
        Assert.Equal(new Vector(100,117),body.Origin);Assert.Equal((byte)4,body.Phase);
        body.Advance((500,117),Floor,()=>{calls++;return 0;},null);
        Assert.Equal(new Vector(101.5,113.25),body.Origin);Assert.Equal((short)960,body.Upward);Assert.Equal(0,calls);
    }
    [Fact]
    public void LandingUsesNativeTerrainAndOnlySamplesChoiceAtTheThirtyUpdateBoundary()
    {
        var body=Body();int calls=0;ushort Random(){calls++;return 0;}
        Land(body,Random);Assert.Equal(0,calls);Assert.Equal((byte)30,body.Counter);
        Assert.Equal(117,body.Origin.Y.Floor());Assert.Equal((byte)4,(byte)(body.Contact&4));
        for(int i=0;i<29;i++)body.Advance((500,117),Floor,Random,null);
        Assert.Equal(0,calls);body.Advance((500,117),Floor,Random,null);
        Assert.Equal(1,calls);Assert.Equal((byte)2,body.Choice);Assert.Equal((byte)2,body.Phase);
        for(int i=0;i<16;i++)body.Advance((500,117),Floor,Random,null);
        Assert.Equal((byte)2,body.Phase);body.Advance((500,117),Floor,Random,null);
        Assert.Equal((byte)6,body.Phase);Assert.Equal(1,calls);
    }
    [Fact]
    public void RandomJumpChoicesEventuallyForceShootingAndPatrolReversesAtHomeLimit()
    {
        var body=Body();int calls=0;ushort Random(){calls++;return 1;}
        Land(body,Random);
        bool turnedLeft=false;
        for(int i=0;i<900 && body.Phase!=6;i++) { body.Advance((500,117),Floor,Random,null);turnedLeft|=!body.Right; }
        Assert.Equal((byte)6,body.Phase);Assert.Equal(4,calls);Assert.Equal((byte)0,body.JumpChoices);
        Assert.True(turnedLeft); // Patrol limit reverses one excursion even while X remains to the right.
    }
    [Fact]
    public void PatrolUsesUnsignedWordOrderingRatherThanSignedShortestDistance()
    {
        var body=Body();Land(body,()=>1);
        for(int i=0;i<14;i++)body.Advance((500,117),Floor,()=>1,null);
        Assert.Equal((byte)16,body.Counter);
        typeof(X1RayBitControl).GetProperty(nameof(X1RayBitControl.Origin))!.SetValue(body,new Vector(-1,117));
        body.Advance((-1,117),Floor,()=>1,null);
        Assert.False(body.Right);Assert.Equal((short)-384,body.Horizontal);
    }
    [Fact]
    public void ShootingUsesTheAnimationMarkerAndEmitsOnlyOnceAtTheUnshiftedBodyOrigin()
    {
        var body=Body();body.StartShooting();var events=new List<X1RayBitEmission>();
        for(int i=0;i<23;i++)body.Advance((500,117),Floor,()=>throw new Exception("Unexpected RNG"),events.Add);
        Assert.Equal(new Vector(100,117),Assert.Single(events).Origin);
        Assert.Equal((byte)2,body.Phase);Assert.Equal((byte)30,body.Counter);
    }
    [Theory]
    [InlineData(true)] [InlineData(false)]
    public void MuzzleArmsAtElevenBeforeAnyMotionThenExpiresBeforeMoveSixtyFour(bool right)
    {
        var shot=new X1RayBitShotControl();shot.Initialize((100.25,100.5),right);int cues=0;
        for(int i=0;i<10;i++)if(shot.Advance(0,0,retire:false))cues++;
        Assert.Equal(new Vector(100.25,100.5),shot.Origin);Assert.False(shot.ContactEnabled);
        Assert.True(shot.Advance(0,0,retire:false));cues++;
        var arm=new Vector(100.25+(right?18:-18),80.5);Assert.Equal(arm,shot.Origin);
        Assert.False(shot.ContactEnabled);Assert.Equal((byte)10,shot.Animation.Frame);
        for(int i=0;i<63;i++)Assert.False(shot.Advance(0,0,retire:false));
        Assert.Equal(arm+63*shot.Velocity,shot.Origin);Assert.True(shot.Alive);Assert.True(shot.ContactEnabled);
        var last=shot.Origin;shot.Advance(0,0,retire:false);
        Assert.False(shot.Alive);Assert.Equal(last,shot.Origin);Assert.Equal(1,cues);
    }
    [Fact]
    public void MuzzleOutsideTheViewportSurvivesUntilActiveAndRetirementUsesStoredOrigin()
    {
        var shot=new X1RayBitShotControl();shot.Initialize((400,100),true);
        for(int i=0;i<11;i++) { shot.Advance(0,0);Assert.True(shot.Alive); }
        shot.Advance(0,0);Assert.False(shot.Alive);
    }
    [Fact]
    public void SaveResumeRetainsTerrainAnimationAndChoiceClocksAndLaserArming()
    {
        var body=Body();for(int i=0;i<35;i++)body.Advance((500,117),Floor,()=>1,null);
        var copy=Copy(body);
        for(int i=0;i<400;i++)
        {
            body.Advance((0,117),Floor,()=>1,null);copy.Advance((0,117),Floor,()=>1,null);
            Assert.Equal((body.Origin,body.Velocity,body.Counter,body.Choice,body.Phase,body.Contact,body.Animation.ScriptAddress,body.Animation.Remaining),
                (copy.Origin,copy.Velocity,copy.Counter,copy.Choice,copy.Phase,copy.Contact,copy.Animation.ScriptAddress,copy.Animation.Remaining));
        }
        var shot=new X1RayBitShotControl();shot.Initialize((100,100),true);
        for(int i=0;i<5;i++)shot.Advance(0,0);
        var restored=Copy(shot);
        for(int i=0;i<90;i++)
        {
            Assert.Equal(shot.Advance(0,0,retire:false),restored.Advance(0,0,retire:false));
            Assert.Equal((shot.Origin,shot.ContactEnabled,shot.Remaining,shot.Animation.Frame),(restored.Origin,restored.ContactEnabled,restored.Remaining,restored.Animation.Frame));
        }
    }
    private static T Copy<T>(T value)
    {
        using var stream=new MemoryStream();using var serializer=new BinarySerializer(stream);
        serializer.WriteObject(value);stream.Position=0;return (T)serializer.ReadObject();
    }
}
