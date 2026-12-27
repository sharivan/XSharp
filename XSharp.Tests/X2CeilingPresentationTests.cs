using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("gap-first-ceiling.json", 8, 43, 254, "WallJumping", 3)]
    [InlineData("gap-late-ceiling.json", 3, 25, 4, "GoingUp", 0)]
    public void X2CeilingContactHoldsTheOutgoingAirCellUntilFallEntry(
        string fixture, int request, int image, int ticks, string sequence, int index)
    {
        using var geometry = LoadGeometry();
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", fixture)));
        var trace = source.RootElement.GetProperty("trace");
        bool rising = trace[0].GetProperty("state").GetInt32() == 6;
        if (!rising)
            engine.Camera.SetOrigin((256, 512), false);
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        if (rising)
            player.AscendingJump(11); // +$13 = 2 in the repeating third cell, elapsed age ten.

        for (int i = 1; i < request; i++)
            player.Tick(Input(trace[i]));
        var before = player.Origin;
        var velocity = player.Velocity;
        var pose = new Player.X1AirPose((byte)image, (byte)ticks, sequence, index);
        Assert.Equal(pose, player.AirPresentation);

        player.Tick(Input(trace[request]));
        Assert.True(player.Falling);
        Assert.False(player.WallJumping);
        Assert.Equal(before, player.Origin);
        Assert.Equal(velocity, player.Velocity);
        Assert.Equal(pose, player.AirPresentation);

        player.Tick(Input(trace[request + 1]));
        Assert.True(player.AirPresentation is { Image: 25, Ticks: 3, Sequence: "GoingUp", Index: 0 });
        Assert.True(player.Velocity.Y > 0);
    }
}
