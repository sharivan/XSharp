using System.Text.Json;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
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
