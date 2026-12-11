using System.Text.Json;
using XSharp.Gameplay.X1;
using Xunit;

namespace XSharp.Tests;

public sealed class X1AxeMaxSourceTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    public void CustomPileSizesKeepTheirExistingBurstSizeWithoutChangingTheNativeDefault(int count)
    {
        var body=new X1AxeMaxCycle();body.Initialize(count);int released=0;
        bool finished=false;
        for(int i=0;i<400&&!finished;i++)finished=body.Advance(true,true,()=>released++);
        Assert.True(finished);Assert.Equal(count,released);
    }

    [Fact]
    public void NativeAxeMaxClocksMatchTheConsecutivePenguinWindowWithDeclaredExternalInputs()
    {
        using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/X1/axemax-penguin-window.json")));
        var body=new X1AxeMaxCycle();var regeneration=new X1AxeMaxRegeneration();
        body.Initialize();regeneration.Initialize();
        foreach(var row in json.RootElement.GetProperty("rows").EnumerateArray())
        {
            int frame=row.GetProperty("frame").GetInt32();
            if(frame!=293)
            {
                bool lower=row.GetProperty("lowerExists").GetBoolean(),upper=row.GetProperty("upperExists").GetBoolean();
                // Maintenance promotes a surviving upper child before action/regeneration.
                regeneration.Advance(lower&&upper,body.Throwing,lower||upper);
                if(body.Advance(lower&&row.GetProperty("upperReady").GetBoolean(),lower||upper,()=>{}))regeneration.DelayAfterThrow();
                if(row.GetProperty("bodyDiedNow").GetBoolean())body.BodyDied();
            }
            Assert.True(row.GetProperty("phase").GetByte()==body.Phase,$"{frame}: phase {body.Phase}");
            Assert.Equal(row.GetProperty("subphase").GetByte(),body.Subphase);
            Assert.Equal(row.GetProperty("actionTimer").GetByte(),body.Timer);
            Assert.Equal(row.GetProperty("regenerationTimer").GetByte(),regeneration.Timer);
            Assert.Equal(row.GetProperty("flags").GetByte(),body.Animation.Flags);
            Assert.Equal(row.GetProperty("remaining").GetByte(),body.Animation.Remaining);
            Assert.Equal(row.GetProperty("scriptAddress").GetUInt16(),body.Animation.ScriptAddress);
        }
    }

    [Fact]
    public void NativeAxeMaxWaitsThirtyThenReleasesTwoLogsFromItsAnimationSequence()
    {
        var body=new X1AxeMaxCycle();body.Initialize();int released=0;
        for(int i=0;i<29;i++) { body.Advance(true,true,()=>released++);Assert.Equal(2,body.Phase); }
        body.Advance(true,true,()=>released++);Assert.Equal(4,body.Phase);Assert.Equal(0,released);
        for(int i=0;i<35;i++) { body.Advance(true,true,()=>released++);Assert.Equal(0,released); }
        body.Advance(true,true,()=>released++);Assert.Equal(1,released);
        bool finished=false;
        for(int i=0;i<150&&!finished;i++)finished=body.Advance(true,true,()=>released++);
        Assert.True(finished);Assert.Equal(2,released);Assert.Equal(2,body.Phase);Assert.Equal(32,body.Timer);
    }
}
