using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Entities.Weapons;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class MovieSceneActorsX1Tests
{
    private static JsonElement Read(Entity actor) =>
        JsonSerializer.SerializeToElement(MovieSceneActors.Describe(OriginalGame.X1, actor),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

    [Fact]
    public void NativeClocksAreReadWithoutAdvancingControllers()
    {
        var body = new Jamminger();
        var control = body.OriginalControl;
        control.Initialize((100, 100));
        control.Advance((120, 100));
        var first = Read(body);
        Assert.Equal(4, first.GetProperty("phase").GetInt32());
        Assert.Equal(32, first.GetProperty("counter").GetInt32());
        Assert.Equal(100, first.GetProperty("homeX").GetInt32());
        Assert.Equal(control.Quadrant, first.GetProperty("quadrant").GetByte());
        Assert.Equal(control.SlowdownHorizontal, first.GetProperty("slowdownHorizontal").GetByte());
        Assert.Equal(control.SlowdownUpward, first.GetProperty("slowdownUpward").GetByte());
        Assert.False(first.GetProperty("pendingContact").GetBoolean());
        var script = first.GetProperty("script");
        Assert.Equal(control.Animation.ScriptAddress, script.GetProperty("cursor").GetUInt16());
        Assert.Equal(control.Animation.Remaining, script.GetProperty("remaining").GetByte());
        Assert.Equal(control.Animation.Frame, script.GetProperty("image").GetByte());
        Assert.Equal(control.Animation.Flags, script.GetProperty("flags").GetByte());
        Assert.Equal(first.GetRawText(), Read(body).GetRawText());
        Assert.Equal(32, control.Counter);
    }

    [Fact]
    public void TriggerDirectionAndBothValuesSelectTheEventIndependentlyOfVisibility()
    {
        var line = new ChangeDynamicPropertyTrigger
        {
            Property = DynamicProperty.PALETTE, Orientation = SplitterTriggerOrientation.HORIZONTAL,
            Forward = 3, Backward = 15
        };
        var state = Read(line);
        Assert.Equal(0x1A, state.GetProperty("dispatch").GetInt32());
        Assert.Equal(3, state.GetProperty("forward").GetInt32());
        Assert.Equal(15, state.GetProperty("backward").GetInt32());
        Assert.Equal(JsonValueKind.Null, state.GetProperty("side").ValueKind);
        line.Orientation = SplitterTriggerOrientation.VERTICAL;
        Assert.Equal(0x17, Read(line).GetProperty("dispatch").GetInt32());
    }

    [Fact]
    public void LogicalLightExportsRestoredScratchWordsWithoutRunningItsScan()
    {
        var light = new HighwayLight();
        byte[] record = [1, 0, 0, 0, 1, 0x34, 0x12, 0x78, 0x56, 0, 0x11, 3, 0, 0, 0, 0];
        Assert.True(light.Control.RestoreFromSlots(record));
        var state = Read(light);
        Assert.Equal(0x1234, state.GetProperty("left").GetInt32());
        Assert.Equal(0x5678, state.GetProperty("gap").GetInt32());
        Assert.Equal(1, state.GetProperty("level").GetInt32());
        Assert.Equal(3, state.GetProperty("parameter").GetInt32());
        Assert.Equal(state.GetRawText(), Read(light).GetRawText());
    }

    [Fact]
    public void ShotMetadataUsesTheStoredPairOffsetAndNeverInventsAnOwner()
    {
        var lemon = Read(new BusterLemon { InitialX1GunPose = 12 });
        Assert.Equal(12, lemon.GetProperty("gunPose").GetInt32());
        Assert.Equal(JsonValueKind.Null, lemon.GetProperty("shooter").ValueKind);
        Assert.Equal(JsonValueKind.Null, lemon.GetProperty("pendingImpact").ValueKind);
        var semi = Read(new BusterSemiCharged { InitialX1GunPose = 6 });
        Assert.Equal(6, semi.GetProperty("gunPose").GetInt32());
        Assert.Equal(0, semi.GetProperty("impactTicks").GetInt32());
        Assert.Equal(JsonValueKind.Null, semi.GetProperty("shooter").ValueKind);
        using var host = new LadderGapPhysicsTests();
        var charge = new ChargingEffect { Level = 2 };
        var particle = Read(charge);
        Assert.Equal(JsonValueKind.Null, particle.GetProperty("charger").ValueKind);
        Assert.Equal(2, particle.GetProperty("stage").GetInt32());
        Assert.Equal(charge.NativeParticleImage, particle.GetProperty("image").GetByte());
        Assert.Equal(particle.GetRawText(), Read(charge).GetRawText());
    }

    [Fact]
    public void HiddenEffectsAndDashShotsKeepTheirSelectorInputs()
    {
        var spark = new X1MovementFlash { Visible = false };
        var state = Read(spark);
        Assert.False(state.GetProperty("wallKick").GetBoolean());
        Assert.Equal(5, state.GetProperty("image").GetInt32());
        Assert.Equal(4, state.GetProperty("remaining").GetInt32());
        Assert.False(spark.Visible);
        var shot = new BusterLemon();
        Assert.False(Read(shot).GetProperty("dashLemon").GetBoolean());
        shot.DashLemon = true;
        Assert.True(Read(shot).GetProperty("dashLemon").GetBoolean());
    }
}
