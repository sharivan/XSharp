using XSharp.Gameplay.X1;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X1IglooSpawnerControlTests
{
    [Fact]
    public void InitialAndLaterBurstsUseNativeWordTimersAndSkipBoundarySpawns()
    {
        var control=new X1IglooSpawnerControl();control.Initialize();
        var attempts=new List<int>();
        for(int frame=1;frame<=1020;frame++)control.Advance(0,()=>attempts.Add(frame));
        Assert.Equal(new[]{156,252,732,828,924},attempts);
        Assert.Equal((byte)6,control.Phase);Assert.Equal((ushort)288,control.Remaining);
    }

    [Fact]
    public void SixActiveTombotsEndTheBurstBeforeDecrementingTheSpawnCounter()
    {
        var control=new X1IglooSpawnerControl();control.Initialize();
        for(int i=0;i<60;i++)control.Advance(0,()=>throw new Exception());
        control.Advance(6,()=>throw new Exception());
        Assert.Equal((byte)6,control.Phase);Assert.Equal((byte)96,control.SpawnCounter);
        for(int i=0;i<288;i++)control.Advance(0,()=>throw new Exception());
        Assert.Equal((byte)4,control.Phase);Assert.Equal((ushort)384,control.Remaining);
        int attempts=0;
        for(int i=0;i<96;i++)control.Advance(0,()=>attempts++);
        Assert.Equal(1,attempts);
    }

    [Fact]
    public void FailedAllocationsStillWaitNinetySixUpdatesBeforeAnotherAttempt()
    {
        var control=new X1IglooSpawnerControl();control.Initialize();
        int attempts=0;
        for(int i=0;i<156;i++)control.Advance(0,()=>attempts++);
        Assert.Equal(1,attempts);
        for(int i=0;i<95;i++)control.Advance(0,()=>attempts++);
        Assert.Equal(1,attempts);
        control.Advance(0,()=>attempts++);Assert.Equal(2,attempts);
    }

    [Fact]
    public void SaveResumeRetainsAllWordAndByteCountdowns()
    {
        var control=new X1IglooSpawnerControl();control.Initialize();
        for(int i=0;i<269;i++)control.Advance(0,()=>{});
        using var memory=new MemoryStream();using var serializer=new BinarySerializer(memory);
        serializer.WriteObject(control);memory.Position=0;
        var copy=(X1IglooSpawnerControl)serializer.ReadObject();
        var left=new List<int>();var right=new List<int>();
        for(int i=0;i<900;i++)
        {
            control.Advance(0,()=>left.Add(i));copy.Advance(0,()=>right.Add(i));
            Assert.Equal(control.Phase,copy.Phase);Assert.Equal(control.Remaining,copy.Remaining);
            Assert.Equal(control.SpawnCounter,copy.SpawnCounter);
        }
        Assert.Equal(left,right);
    }
}
