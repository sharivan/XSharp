using XSharp.Engine;
using XSharp.Gameplay.X1;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X1SnowballControlTests
{
    private static X1SnowballControl Ball()
    {
        var ball = new X1SnowballControl(); ball.Initialize((100, 100)); return ball;
    }
    [Fact]
    public void NativeTerrainIsReusableWithoutLoadingTheEngineOrOptionalEnemyAssembly()
    {
        Assert.Same(typeof(FixedSingle).Assembly, typeof(X1EnemyTerrain).Assembly);
        Assert.DoesNotContain(typeof(X1EnemyTerrain).Assembly.GetReferencedAssemblies(), a => a.Name is "XSharp" or "XSharp.Enemies.X1");
    }
    [Fact]
    public void AirborneMotionHasNativeInitialSpeedGravityAndThreeImageClock()
    {
        var ball = Ball();
        for (int i = 0; i < 20; i++) ball.Advance(_ => 0, 0, 0);
        Assert.Equal(new Vector(90, 152.5), ball.Origin);
        Assert.Equal((short)-128, ball.Snapshot.Horizontal);
        Assert.Equal((short)-1280, ball.Snapshot.Upward);
        Assert.Equal((byte)0, ball.Snapshot.GroundTick);
        Assert.Equal((byte)0, ball.Snapshot.Size);
        Assert.Equal((byte)0, ball.Snapshot.Image);
        Assert.Equal((byte)3, ball.Snapshot.Remaining);
    }
    [Theory]
    [InlineData(0, 1, 4, 3)]
    [InlineData(1, 2, 8, 4)]
    public void GrowthAtTwentyEightGroundUpdatesSkipsMotionAndAnimationAdvance(byte size, byte nextSize, int shift, byte remaining)
    {
        var ball = Ball(); ball.SelectSize(size);
        ball.Restore(ball.Snapshot with { Phase=2, Contact=4, GroundTick=28 });
        var before = ball.Snapshot;
        ball.Advance(_ => 0, 0, 0);
        Assert.Equal((byte)nextSize, ball.Snapshot.Size);
        Assert.Equal((byte)nextSize, ball.Snapshot.GrowthStep);
        Assert.Equal((byte)0, ball.Snapshot.GroundTick);
        Assert.Equal(before.Origin - new Vector(0, shift), ball.Origin);
        Assert.Equal(before.Horizontal, ball.Snapshot.Horizontal);
        Assert.Equal(before.Upward, ball.Snapshot.Upward);
        Assert.Equal((byte)(nextSize*3), ball.Snapshot.Image);
        Assert.Equal(remaining, ball.Snapshot.Remaining);
    }
    [Theory]
    [InlineData(768, false, 0)]
    [InlineData(769, true, 0)]
    [InlineData(1024, true, 0)]
    [InlineData(1025, true, 512)]
    [InlineData(2048, true, 1024)]
    public void LandingMovesWithFallingSpeedBeforeStoppingOrBouncing(int falling, bool sound, int upward)
    {
        var ball = Ball(); ball.Restore(ball.Snapshot with { Contact=4, Upward=(short)(64-falling) });
        var step = ball.Advance(_ => 0, 0, 0);
        Assert.Equal(sound, step.HardLanding);
        Assert.Equal((short)upward, ball.Snapshot.Upward);
        Assert.Equal((byte)2, ball.Snapshot.Phase);
        Assert.Equal((FixedSingle)(100+falling/256.0), ball.Origin.Y);
    }
    [Fact]
    public void SourceSpeedClampsRetainTheirAlternatingAndThreeStepMagnitudes()
    {
        var ball = Ball(); ball.Restore(ball.Snapshot with { Upward=-2048 });
        ball.Advance(_ => 0, 0, 0); Assert.Equal((short)-2112, ball.Snapshot.Upward);
        ball.Advance(_ => 0, 0, 0); Assert.Equal((short)-2048, ball.Snapshot.Upward);
        ball.Restore(ball.Snapshot with { Phase=2, Contact=4, Horizontal=-1024 });
        foreach (short expected in new short[] {-1036,-1012,-1024})
        {
            ball.Restore(ball.Snapshot with { Phase=2, Contact=4 });
            ball.Advance(_ => 0, 0, 0);
            Assert.Equal(expected, ball.Snapshot.Horizontal);
        }
    }
    [Fact]
    public void WallContactStopsDrawingBeforeBreakupOnTheFollowingUpdate()
    {
        var ball = Ball(); ball.Restore(ball.Snapshot with { Visible=true });
        var contact = ball.Advance(p => p.Phase == 1 ? (byte)0x33 : (byte)0, 0, 0);
        Assert.Equal((byte)4, ball.Snapshot.Phase);
        Assert.False(contact.Explode);
        Assert.False(ball.Snapshot.Visible); // 87:E102 returns before the display helper.
        Assert.True(ball.Advance(_ => 0, 0, 0).Explode);
        Assert.False(ball.Snapshot.Alive);
    }

    [Fact]
    public void DustUsesGroundCounterAndDoesNotConsumeRandomValues()
    {
        var ball = Ball(); var dust = new List<Vector>();
        for (int i=0;i<28;i++)
        {
            ball.Restore(ball.Snapshot with { Phase=2, Contact=4 });
            ball.Advance(_=>0,0,0,dust.Add);
        }
        Assert.Equal(7,dust.Count);
        ball.Advance(_=>0,0,0,dust.Add);
        Assert.Equal(7,dust.Count);
        Assert.Equal((byte)1,ball.Snapshot.Size);
    }
    [Theory]
    [InlineData(0,6)] [InlineData(1,8)] [InlineData(2,10)] [InlineData(3,12)]
    public void DebrisCountUsesGrowthCounterAndAllocationPrecedesEveryRandomDraw(byte growth, int expected)
    {
        var ball=Ball(); ball.Restore(ball.Snapshot with { GrowthStep=growth });
        int attempts=0, draws=0; var pieces=new List<X1SnowballDebris>();
        ball.EmitDebris(()=>attempts++,()=>{draws++;return 0;},pieces.Add);
        Assert.Equal(expected,pieces.Count); Assert.Equal(expected,attempts); Assert.Equal(expected*3,draws);
        attempts=draws=0; pieces.Clear();
        ball.EmitDebris(()=>attempts++<2?attempts-1:null,()=>{draws++;return 0;},pieces.Add);
        Assert.Equal(2,pieces.Count); Assert.Equal(3,attempts); Assert.Equal(6,draws);
    }
    [Theory]
    [InlineData(0x0D37,0x275E,0xA55E)]
    [InlineData(0x1234,0x366A,0x9C6A)]
    [InlineData(0x00FF,0x0201,0xFD01)]
    [InlineData(0x8000,0x8080,0x0080)]
    [InlineData(0xABCD,0x03D0,0x67D0)]
    [InlineData(0xFFFF,0xFFFE,0xFDFE)]
    public void NativeAccumulatorReturnPreservesBWithoutChangingTheSeedRecurrence(ushort seed, ushort next, ushort accumulator)
    {
        var rng=new RNG(seed); int steps=0;
        rng.Advanced+=(before,after)=>{steps++;Assert.Equal(seed,before);Assert.Equal(next,after);};
        Assert.Equal(accumulator,rng.NextAccumulatorValue()); Assert.Equal(next,rng.Value); Assert.Equal(1,steps);
    }
    [Fact]
    public void SnowballDebrisUsesHighAccumulatorForImageAndBothBytesForVelocity()
    {
        var ball=Ball();var rng=new RNG(0x0D37);var pieces=new List<X1SnowballDebris>();int attempts=0;
        ball.EmitDebris(()=>attempts++==0?0:null,rng.NextAccumulatorValue,pieces.Add);
        Assert.Equal(new X1SnowballDebris(0,10,362,568),Assert.Single(pieces));
        Assert.Equal((ushort)0x6438,rng.Value);
    }
    [Fact]
    public void BinaryStateRetainsMotionContactsGrowthAndAnimationAcrossResume()
    {
        var ball=Ball();for(int i=0;i<7;i++)ball.Advance(_=>0,0,0);
        using var bytes=new MemoryStream();using var serializer=new BinarySerializer(bytes);
        serializer.WriteObject(ball);bytes.Position=0;var copy=(X1SnowballControl)serializer.ReadObject();
        for(int i=0;i<20;i++){ball.Advance(_=>0,0,0);copy.Advance(_=>0,0,0);Assert.Equal(ball.Snapshot,copy.Snapshot);}
    }
}
