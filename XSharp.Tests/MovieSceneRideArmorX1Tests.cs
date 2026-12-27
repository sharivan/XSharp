using System.Buffers.Binary;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X1MovieRideReportsTheLinkedPilotClockWithoutAdvancingIt()
    {
        using var trace = OpenRideTrace();
        byte[] ram = new byte[8192];
        trace.ReadExactly(ram);
        var (player, body) = ImportOccupiedRide(ram);
        var pilot = Assert.Single(engine.Entities.OfType<Sprite>().Where(e => e.GetType().Name == "RideArmorRider"));
        JsonElement Read() => JsonSerializer.SerializeToElement(MovieSceneActors.Describe(OriginalGame.X1, body));

        var observation = Read();
        Assert.True(observation.GetProperty("mounted").GetBoolean());
        Assert.Equal(player.Index, observation.GetProperty("rider").GetInt32());
        Assert.Equal(pilot.Index, observation.GetProperty("pilot").GetInt32());
        var script = observation.GetProperty("pilotScript");
        Assert.Equal(ram[0xBBF] & 127, script.GetProperty("image").GetInt32());
        Assert.Equal(ram[0xBBB], script.GetProperty("remaining").GetByte());
        Assert.Equal(BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0xBBC)), script.GetProperty("cursor").GetUInt16());
        Assert.Equal(observation.GetRawText(), Read().GetRawText());

        player.DismountVehicle(Vector.NULL_VECTOR);
        Assert.Equal(JsonValueKind.Null, Read().ValueKind);
    }
}
