using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static byte[] GravityLightStart(ushort cursor, byte ticks, byte image)
    {
        var ram = StationaryGravityPlatform();
        var row = ram.AsSpan(0xD18, 64);
        row[0x13] = ticks;
        BinaryPrimitives.WriteUInt16LittleEndian(row[0x14..], cursor);
        row[0x16] = 0x73;
        row[0x17] = image;
        return ram;
    }

    // X3 US $01:CC5A..CC61. These receipts hash the starting state and
    // each ordinary actor visit, including every offscreen visit, as
    // +13, +14 low, +14 high, then +17 & 127. The 33 absent passes and
    // 37 restricted scans in Frost are not script visits.
    [Theory]
    [InlineData(0xA063, 2, 0x82, 5445, "D71866831487E7337C58BD8333D37CF46DC33D3992B204509C37E421330E3C79")]
    [InlineData(0xA084, 3, 0x83, 2035, "2C983F14CA773AC0DCFF048F2D12517699657C92C99A5FE6F1B3275C0E09A853")]
    [InlineData(0xA04B, 60, 0, 712, "5BFE35586247D8F7EEF870A60FD89E906FF651CCDE2DE08355D3F99F481816B3")]
    public void RetainedGravityLightContinuesFromTheImportedScript(ushort cursor, byte ticks, byte image,
        int visits, string expected)
    {
        var platform = Assert.IsType<X3GravityWellPlatform>(PrepareGravityPlatform());
        var ram = GravityLightStart(cursor, ticks, image);
        engine.RestoreX3Terrain(ram);
        ram.AsSpan().Clear();
        Assert.Equal(image & 127, platform.CurrentAnimation.CurrentFrame);
        using var buffer = new MemoryStream();
        using var writer = new BinaryWriter(buffer);
        for (int i = 0; i <= visits; i++)
        {
            if (i != 0) StepGravityPlatform(platform);
            var light = platform.Light;
            Assert.Equal(light.Frame, platform.CurrentAnimation.CurrentFrame);
            Assert.Equal((ushort)0x0D18, platform.CameraEventSlotAddress);
            writer.Write(light.Remaining);
            writer.Write(light.Cursor);
            writer.Write(light.Frame);
        }
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(buffer.ToArray())));
    }

    [Theory]
    [InlineData(0xA063, 0, 2)]   // expired
    [InlineData(0xA063, 5, 2)]   // longer than the cell
    [InlineData(0xA064, 1, 2)]   // flag byte
    [InlineData(0xA063, 1, 3)]   // conflicting image
    [InlineData(0xA0A8, 1, 4)]   // relative branch
    [InlineData(0xA0AA, 2, 5)]   // charged field, different list
    [InlineData(0x0000, 1, 0)]
    [InlineData(0xFFFF, 1, 0)]
    public void InvalidIdleScriptLeavesTheStationaryOwnerOnItsSpawnLight(ushort cursor, byte ticks, byte image)
    {
        var platform = Assert.IsType<X3GravityWellPlatform>(PrepareGravityPlatform());
        engine.RestoreX3Terrain(GravityLightStart(cursor, ticks, image));
        Assert.True(platform.Alive);
        Assert.Equal((ushort)0x0D18, platform.CameraEventSlotAddress);
        Assert.Equal(((ushort)0xA04B, (byte)60, (byte)0), platform.Light);
        StepGravityPlatform(platform);
        Assert.Equal(((ushort)0xA04B, (byte)59, (byte)0), platform.Light);
    }

    [Fact]
    public void LastIdleCellRestoresTheLoopFlagIndependentlyOfTheSheet()
    {
        var platform = Assert.IsType<X3GravityWellPlatform>(PrepareGravityPlatform());
        engine.RestoreX3Terrain(GravityLightStart(0xA0A5, 1, 4));
        Assert.Equal(((ushort)0xA0A5, (byte)1, (byte)4), platform.Light);
        StepGravityPlatform(platform);
        Assert.Equal(((ushort)0xA04B, (byte)60, (byte)0), platform.Light);
    }

    [Fact]
    public void TheHiddenDeckUsesThePreMovementSubmissionWindowWithoutFreezingTheLight()
    {
        var platform = Assert.IsType<X3GravityWellPlatform>(PrepareGravityPlatform());
        engine.RestoreX3Terrain(GravityLightStart(0xA063, 2, 0x82));
        Assert.False(platform.Visible);
        var camera = engine.Camera;
        foreach (var (left, top, visible) in new[]
        {
            (792, 800, false), (793, 800, true), (1112, 800, true), (1113, 800, false),
            (1024, 640, false), (1024, 641, true), (1024, 928, true), (1024, 929, false)
        })
        {
            camera.SetOrigin(camera.Origin + new Vector(left, top) - camera.LeftTop, false);
            Assert.Equal(new Vector(left, top), camera.LeftTop);
            StepGravityPlatform(platform);
            Assert.Equal(visible, platform.Visible);
            Assert.True(platform.Alive);
        }
        Assert.Equal(((ushort)0xA069, (byte)2, (byte)2), platform.Light);
    }

    [Fact]
    public void ASubmissionAtImportLastsUntilTheNextOrdinaryScan()
    {
        var platform = Assert.IsType<X3GravityWellPlatform>(PrepareGravityPlatform());
        var ram = GravityLightStart(0xA04B, 53, 0x80);
        ram[0x0D18 + 14] = 0x81;
        engine.RestoreX3Terrain(ram);
        Assert.True(platform.Visible);
        var camera = engine.Camera;
        camera.SetOrigin(camera.Origin + new Vector(1024, 639) - camera.LeftTop, false);
        Assert.True(platform.Visible);
        StepGravityPlatform(platform);
        Assert.False(platform.Visible);
        Assert.Equal(((ushort)0xA04B, (byte)52, (byte)0), platform.Light);
    }
}
