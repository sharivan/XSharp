using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HornetOriginalCheckpointPassesItsCeilingOnlyWithTheAuthoredTeleportTimer(bool restored)
    {
        using var data = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x3-hornet-spawn.json")));
        var stage = data.RootElement;
        foreach (var cell in stage.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX3;
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = new Vector(128, 0)
        });
        player.Prepare(engine.PlayerPhysics);
        player.Origin = (128, 0);
        player.BeginTeleport(restored ? stage.GetProperty("delay").GetByte() : (byte) 0);
        for (int i = 0; i < 48 && player.PlayerSpawning; i++)
            player.Tick(Keys.NONE);
        if (restored)
        {
            Assert.False(player.PlayerSpawning);
            Assert.True(player.Landed);
            Assert.Equal(175, player.CollisionBox.Bottom.Floor());
        }
        else
            Assert.True(player.Origin.Y < 64); // The reported upper-structure regression.
    }
}

public sealed class X3HornetCheckpointTests
{
    [Theory]
    [InlineData(OriginalGame.X3, false, true, 0, 18)]
    [InlineData(OriginalGame.X3, true, true, 0, 0)]
    [InlineData(OriginalGame.X3, false, false, 0, 0)]
    [InlineData(OriginalGame.X3, false, true, 7, 7)]
    [InlineData(OriginalGame.X2, false, true, 0, 0)]
    [InlineData(OriginalGame.X1, false, true, 0, 0)]
    public void LegacyX3ImportCanRecoverItsTimerWithoutOverridingNewOrCustomCheckpointValues(
        OriginalGame game, bool authoritative, bool originalSource, byte authored, byte expected)
    {
        using var data = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x3-hornet-spawn.json")));
        string record = data.RootElement.GetProperty("nativeRecord").GetString()!;
        var level = JsonSerializer.SerializeToElement(new
        {
            checkpointTeleportTimers = authoritative,
            sourceSha1 = originalSource ? data.RootElement.GetProperty("romSha1").GetString() : "custom"
        });
        var checkpoint = JsonSerializer.SerializeToElement(new
        {
            teleportCollisionDelay = authored,
            nativeRecord = record
        });
        Assert.Equal(expected, JsonLevelLoader.ReadTeleportCollisionDelay(game, level, checkpoint));
    }
}
