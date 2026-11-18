using System.Globalization;
using System.Security.Cryptography;
using XSharp.Enemies.X2;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public sealed class SeaCanthllerRouteTests
{
    [Fact]
    public void Cx4VelocityMatchesEveryMeasuredSteeringAngleAndSpeed()
    {
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        foreach (int speed in new[] { 32, 128, 256, 384, 512, 768 })
        for (int heading = 0; heading < 512; heading += 4)
        {
            var velocity = X2Cx4Geometry.Velocity(heading, speed);
            writer.Write((short)(velocity.X.RawValue >> 8));
            writer.Write((short)(-(velocity.Y.RawValue >> 8)));
        }
        Assert.Equal("2AE818D7F7489D6685F447921C6842FEFC6869BB082839C86BEDE137AFD1824B",
            Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
    }

    [Fact]
    public void Cx4HeadingPreservesStrictIntegerDivisionAndQuadrantWrapping()
    {
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        foreach (int dx in new[] { 256, 512 })
        for (int up = -256; up <= 255; up++)
            writer.Write((short)X2Cx4Geometry.Heading(dx, up));
        Assert.Equal("D1C4DF6BC9ABE11BA9091045258114C7C9FFD12EC52C25DD40FFA555195F45DC",
            Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
        Assert.Equal(18, X2Cx4Geometry.Heading(125, 30));
        Assert.Equal(117, X2Cx4Geometry.Heading(0, 100));
        Assert.Equal(-117, X2Cx4Geometry.Heading(0, -100));
        Assert.Equal(-256, X2Cx4Geometry.Heading(-100, 0));
    }

    [Fact]
    public void BodyReplaysOriginalWaypointsGateAndFirstForkWithMeasuredInputs()
    {
        var route = new SeaCanthllerRoute();
        route.Reset((384, 1216));
        string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", "sea-canthller-body.csv");
        int count = 0, waypoints = 0, gateCalls = 0;
        foreach (string line in File.ReadLines(path).Skip(1))
        {
            int[] values = line.Split(',').Select(s => int.Parse(s, CultureInfo.InvariantCulture)).ToArray();
            int bodyFrame = values[0];
            Assert.Equal(values[4], route.AttackCooldown);
            // Linked-child updates and the rest of the stage contribute these
            // inputs in the original dispatcher between body updates.
            route.Attack = (byte)values[3];
            int rand = 5;
            var update = route.Advance(values[2], (values[1] & 7) == 0, () =>
            {
                Assert.True(rand <= 6 && values[rand] >= 0, $"Unexpected RNG draw at {bodyFrame}.");
                return (ushort)values[rand++];
            }, broken: false);
            Assert.True(rand == 7 || values[rand] < 0, $"Missing RNG draw at {bodyFrame}.");
            var expected = (values[7], values[8], values[9], values[10], values[11], values[12], values[13], values[14]);
            var actual = (route.Origin.X.RawValue >> 8, route.Origin.Y.RawValue >> 8,
                route.Velocity.X.RawValue >> 8, route.Velocity.Y.RawValue >> 8,
                route.Cursor, route.Heading, route.NextMagnitude, (int)update.Sound);
            Assert.True(expected == actual, $"Body at native frame {bodyFrame}: expected {expected}, observed {actual}.");
            if (values[17] == 4)
            {
                Assert.Equal(new SeaCanthllerRoute.GateMove(0, values[15] - 296, values[16] - 1160), update.Gate);
                gateCalls++;
            }
            else Assert.Null(update.Gate);
            if (update.Sound == 0x70) waypoints++;
            count++;
        }
        Assert.Equal(2348, count);
        Assert.Equal(265, waypoints);
        Assert.Equal(8, gateCalls);
    }

    [SeaCanthllerRomFact]
    public void EditorGateDecoderPreservesAllPairedForegroundRecipes()
    {
        var rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Mmx2SeaCanthllerGateMap[] expected =
        [
            new(0, 296, 1160, 4), new(1, 296, 1160, 3),
            new(2, 904, 1352, 6), new(3, 904, 1352, 5),
            new(4, 3176, 712, 153), new(5, 3176, 712, 5)
        ];
        Assert.Equal(expected, Mmx2SeaCanthllerGateMaps.Read(rom));
        var payload = rom.Length % 0x8000 == 512 ? rom[512..] : rom;
        var headered = new byte[payload.Length + 512];
        payload.CopyTo(headered, 512);
        Assert.Equal(expected, Mmx2SeaCanthllerGateMaps.Read(headered));
        Assert.Throws<ArgumentException>(() => Mmx2SeaCanthllerGateMaps.Read(new byte[0x8000]));
    }

    private sealed class SeaCanthllerRomFactAttribute : FactAttribute
    {
        public SeaCanthllerRomFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the documented X2 USA ROM.";
        }
    }
}
