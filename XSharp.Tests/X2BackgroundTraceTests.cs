using System.Text.Json;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(1, 0, 0, 256)]
    [InlineData(3, 1, 136, 496)]
    public void X2BackgroundTraceReadsTheDirectCheckpointAtTheSameOddPixelsAsDrawing(int stage, ushort point,
        int left, int top)
    {
        PrepareEventSpawning();
        LoadX2BackgroundPoint(X2BackgroundPoints(stage), point);
        Assert.Null(BackgroundLayout.FindScroll());
        // The fixture keeps checkpoint coordinates on a smaller map.
        // Use the same unconstrained placement as LoadX2BackgroundPoint.
        var origin = engine.CurrentCheckpoint.CameraPos + new Vector(1, 3);
        engine.Camera.SetOrigin(origin + new Vector(128, 128), false);
        Assert.Equal(origin, engine.Camera.LeftTop);
        JsonElement Read() => JsonSerializer.SerializeToElement(engine.ObserveX2DirectBackground());
        var row = Read();
        Assert.Equal("Half", row.GetProperty("mode").GetString());
        Assert.Equal(new[] { left << 16, (top + 1) << 16 }, row.GetProperty("scroll").Deserialize<int[]>());
        Assert.Equal(new[] { 0, 0 }, row.GetProperty("offset").Deserialize<int[]>());
        Assert.Equal(row.GetRawText(), Read().GetRawText());
        Assert.Equal(origin, engine.Camera.LeftTop);
        var script = SpawnTestController<BackgroundScroll>();
        Assert.Null(engine.ObserveX2DirectBackground());
        script.Disable();
        Assert.Equal(row.GetRawText(), Read().GetRawText());
    }

    [Theory]
    [InlineData(5, true)]
    [InlineData(1, false)]
    [InlineData(0, true)]
    public void X2BackgroundTraceExcludesTrackedOptedOutAndScriptedPoints(int stage, bool native)
    {
        PrepareEventSpawning();
        LoadX2BackgroundPoint(X2BackgroundPoints(stage, native), 0);
        Assert.Null(engine.ObserveX2DirectBackground());
    }

    [Fact]
    public void X2BackgroundTraceObservesTheSelectedFollowerWithoutAdvancingItOrClaimingASlot()
    {
        PrepareEventSpawning();
        LoadX2BackgroundPoint(X2BackgroundPoints(5), 0);
        var follow = Assert.IsType<BackgroundFollow>(BackgroundLayout.FindScroll());
        var snapshot = new MovieSceneActors.Frame(engine);
        JsonElement Read() => JsonSerializer.SerializeToElement(snapshot.State(follow),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        var row = Read();
        Assert.Equal(JsonValueKind.Object, row.ValueKind);
        Assert.True(row.GetProperty("selected").GetBoolean());
        Assert.True(row.GetProperty("enabled").GetBoolean());
        Assert.True(row.GetProperty("backgroundVisible").GetBoolean());
        Assert.False(row.GetProperty("rising").GetBoolean());
        Assert.Equal("Half", row.GetProperty("mode").GetString());
        Assert.Equal(new[] { 0, 136 << 16 }, row.GetProperty("scroll").Deserialize<int[]>());
        Assert.Equal(new[] { 0, 128 << 16 }, row.GetProperty("offset").Deserialize<int[]>());
        Assert.Null(snapshot.OwnedSlots(follow));
        Assert.Equal(row.GetRawText(), Read().GetRawText());
        Assert.Equal(new Vector(0, 136), follow.BackgroundCameraPosition);
        engine.AdvanceX2OpeningEffects(1);
        Assert.Equal(new[] { 0, 152 << 16 }, Read().GetProperty("scroll").Deserialize<int[]>());

        // A script can override a live follower without removing that object.
        var script = SpawnTestController<BackgroundScroll>();
        Assert.Same(script, BackgroundLayout.FindScroll());
        Assert.False(Read().GetProperty("selected").GetBoolean());
        script.Disable();
        Assert.True(Read().GetProperty("selected").GetBoolean());
        follow.Disable();
        Assert.False(Read().GetProperty("selected").GetBoolean());
        Assert.False(Read().GetProperty("enabled").GetBoolean());
    }
}
