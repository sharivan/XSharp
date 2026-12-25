using System.Text.Json.Nodes;

using XSharp.Engine.Demos;
using XSharp.Engine.IO;

using Xunit;

namespace XSharp.Tests;

public sealed class X1MovieResourcesTests
{
    private static LevelPackage Map(string game = "X1")
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = game;
        fixture["level.json"]["stageId"] = 7;
        fixture["level.json"]["objectTile"] = 4;
        fixture["resources/index.json"] = JsonNode.Parse("""
            [
                {"objectTile":3,"path":null},
                {"objectTile":7,"palette":1,"path":null},
                {"objectTile":6,"backgroundTile":1,"palette":2,"path":null}
            ]
            """);
        using var stream = LevelPackageTests.Archive(fixture);
        return LevelPackage.Read(stream);
    }

    private static byte[] Playing()
    {
        var ram = new byte[8192];
        ram[0xBA9] = 2;
        ram[0xD2] = ram[0xD3] = 4;
        ram[0x1F7A] = 7;
        ram[0x1F08] = 7;
        ram[0x1F0A] = 1;
        // Upper bytes of adjacent fields are not part of the task state.
        ram[0x51] = ram[0x91] = ram[0x1F25] = 1;
        return ram;
    }

    [Theory]
    [InlineData(7, 0, 1)]
    [InlineData(3, 0, 0)]
    [InlineData(6, 1, 2)]
    [InlineData(4, 0, 0)]
    public void RestoresOneCompleteResourceKey(byte objects, byte background, byte palette)
    {
        var ram = Playing();
        ram[0x1F08] = objects;
        ram[0x1F09] = background;
        ram[0x1F0A] = palette;
        var map = Map();
        Assert.Equal(new LevelResourceState(objects, background, palette), BizHawkStart.X1Resources(map, ram));
        Assert.Equal(new LevelResourceState(4, 0, 0), map.DefaultResources);
    }

    [Theory]
    [InlineData(0x1F7A, 8)] // different stage
    [InlineData(0xBA9, 0)] // player not initialized
    [InlineData(0xD2, 2)]
    [InlineData(0xD3, 2)] // READY
    [InlineData(0xD3, 10)] // stage exit
    [InlineData(0x40, 2)] // object task remains active after decoding
    [InlineData(0x50, 2)] // background task
    [InlineData(0x90, 3)]
    [InlineData(0xF4, 1)]
    [InlineData(0x1F09, 1)] // individual selectors exist but not this combination
    public void DoesNotBindIncompleteOrUnrelatedSelections(int offset, byte value)
    {
        var ram = Playing();
        ram[offset] = value;
        Assert.Null(BizHawkStart.X1Resources(Map(), ram));
    }

    [Fact]
    public void ExcludesOtherGamesAndMissingMaps()
    {
        var ram = Playing();
        Assert.Null(BizHawkStart.X1Resources(null, ram));
        Assert.Null(BizHawkStart.X1Resources(Map("X2"), ram));
        Assert.Null(BizHawkStart.X1Resources(Map("X3"), ram));
    }
}
