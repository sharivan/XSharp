using System.Globalization;
using XSharp.Engine.Parity;
using System.Security.Cryptography;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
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
                writer.Write((short) (velocity.X.RawValue >> 8));
                writer.Write((short) (-(velocity.Y.RawValue >> 8)));
            }
        Assert.Equal("2AE818D7F7489D6685F447921C6842FEFC6869BB082839C86BEDE137AFD1824B",
            Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
    }

    [Fact]
    public void BodyExitMatchesEveryDestructionUpdateOfTheUnmodifiedMovie()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", "sea-canthller-exit.csv");
        var rng = new RNG();
        var route = new SeaCanthllerRoute();
        int updates = 0, sounds = 0, effects = 0, gateWrites = 0;
        foreach (string line in File.ReadLines(path).Skip(1))
        {
            string[] fields = line.Split(',');
            int[] values = fields.Take(20).Select(s => int.Parse(s, CultureInfo.InvariantCulture)).ToArray();
            int frame = values[0];
            if (updates == 0)
                BeginExit(route, values[3], FromSubpixels(values[4], values[5]), FromSubpixels(values[6], values[7]));

            rng.UpdateSeed((ushort) values[2]);
            int draws = 0;
            var result = route.Advance(0, values[1], () =>
            {
                draws++;
                return rng.NextValue();
            }, broken: true);

            var expected = (FromSubpixels(values[8], values[9]), FromSubpixels(values[10], values[11]));
            Assert.True(expected == (route.Origin, route.Velocity), $"Body motion at movie frame {frame}.");
            Assert.Equal(values[12], result.Sound);
            Assert.Equal(values[13] < 0 ? (Vector?) null : (new Vector(values[13], values[14])), result.Trail);
            Assert.Equal(values[17] < 0 ? (SeaCanthllerRoute.GateMove?) null : new(2, values[15] - 904, values[16] - 1352), result.Gate);
            Assert.Equal(values[18] == 1, route.Removed);
            Assert.Equal((values[12] == 0 ? 0 : 1) + (values[13] < 0 ? 0 : 2) + 3 * values[19], draws);
            SeaCanthllerRoute.AmmoDrop[] drops = fields[20].Split(';', StringSplitOptions.RemoveEmptyEntries).Select(field =>
            {
                string[] parts = field.Split(':');
                return new SeaCanthllerRoute.AmmoDrop(new Vector(int.Parse(parts[0]), int.Parse(parts[1])), parts[2] == "1");
            }).ToArray();
            Assert.Equal(drops, result.Drops ?? []);
            if (result.Sound != 0)
                sounds++;
            if (result.Trail != null)
                effects++;
            if (result.Gate != null)
                gateWrites++;
            updates++;
        }
        Assert.Equal((242, 14, 29, 1), (updates, sounds, effects, gateWrites));
    }

    [Fact]
    public void EarlyExitRollsWeaponEnergyAndRestoresTheSecondGateBeforeRemoval()
    {
        var route = new SeaCanthllerRoute();
        BeginExit(route, 0x0D, (400, 1200), Vector.NULL_VECTOR);
        int tick = 0;
        // Setup and 239 trail updates precede the final motion update.
        for (; tick < 240; tick++)
            route.Advance(0, tick, () => 0, broken: true);

        var rng = new Queue<ushort>([0, 0, 219, 63, 31, 220, 2, 16, 243, 32, 0, 244]);
        var result = route.Advance(0, tick++, rng.Dequeue, broken: true);
        Vector origin = route.Origin.RoundToFloor();
        Assert.Empty(rng);
        Assert.Equal([
            new SeaCanthllerRoute.AmmoDrop(origin + (-32, -16), Large: false),
            new SeaCanthllerRoute.AmmoDrop(origin + (31, 15), Large: false),
            new SeaCanthllerRoute.AmmoDrop(origin + (-30, 0), Large: true),
            new SeaCanthllerRoute.AmmoDrop(origin + (0, -16), Large: true),
        ], result.Drops);
        Assert.Null(result.Gate);
        Assert.False(route.Removed);

        // The measured early exit waits 60 updates, writes 14 strips every
        // four updates with 5D, then makes a separate silent final write.
        for (int offset = 1; offset <= 113; offset++)
        {
            result = route.Advance(0, tick++, () => throw new InvalidOperationException("Unexpected RNG draw."), broken: true);
            if (offset >= 60 && offset <= 112 && (offset - 60) % 4 == 0)
            {
                Assert.Equal(0x5D, result.Sound);
                Assert.Equal(new SeaCanthllerRoute.GateMove(2, (13 - (offset - 60) / 4) * 16, 0), result.Gate);
            }
            else
            {
                Assert.Equal(0, result.Sound);
                Assert.Equal(offset == 113 ? new SeaCanthllerRoute.GateMove(2, 208, 0) : (SeaCanthllerRoute.GateMove?) null, result.Gate);
            }
            Assert.Equal(offset == 113, route.Removed);
        }
    }

    [Fact]
    public void ExitGroupFiveCoversEveryByteAndConsumesAllFourCoordinatePairs()
    {
        int misses = 0, small = 0, large = 0;
        for (int roll = 0; roll < 256; roll += 4)
        {
            var route = new SeaCanthllerRoute();
            BeginExit(route, 0x0D, (400, 1200), Vector.NULL_VECTOR);
            for (int tick = 0; tick < 240; tick++)
                route.Advance(0, tick, () => 0, broken: true);
            int draws = 0;
            var result = route.Advance(0, 240, () =>
            {
                int index = draws++;
                return (ushort)(index % 3 == 2 ? roll + index / 3 : index / 3);
            }, broken: true);
            Assert.Equal(12, draws);
            int selected = 0;
            for (int i = 0; i < 4; i++)
            {
                if (roll + i < 178)
                {
                    misses++;
                    continue;
                }
                Assert.True(selected < result.Drops!.Count, $"Missing weapon drop for roll {roll + i}");
                var drop = result.Drops[selected++];
                Assert.Equal(route.Origin.RoundToFloor() + (i - 32, i - 16), drop.Origin);
                Assert.Equal(roll + i >= 226, drop.Large);
                if (drop.Large) large++;
                else small++;
            }
            Assert.Equal(selected, result.Drops!.Count);
        }
        Assert.Equal((178, 48, 30), (misses, small, large));
    }

    private static Vector FromSubpixels(int x, int y)
    {
        return new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    }

    private static void BeginExit(SeaCanthllerRoute route, int cursor, Vector origin, Vector velocity)
    {
        route.Reset((384, 1216));
        // Seed only the state at the destruction boundary, independently of earlier stage and actor scheduling.
        typeof(SeaCanthllerRoute).GetProperty(nameof(SeaCanthllerRoute.Cursor), System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(route, cursor);
        typeof(SeaCanthllerRoute).GetProperty(nameof(SeaCanthllerRoute.Origin), System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(route, origin);
        typeof(SeaCanthllerRoute).GetProperty(nameof(SeaCanthllerRoute.Velocity), System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(route, velocity);
        route.Advance(0, 0, () => throw new InvalidOperationException("Unexpected RNG draw."), broken: true);
    }

    [Fact]
    public void Cx4HeadingPreservesStrictIntegerDivisionAndQuadrantWrapping()
    {
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        foreach (int dx in new[] { 256, 512 })
            for (int up = -256; up <= 255; up++)
                writer.Write((short) X2Cx4Geometry.Heading(dx, up));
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
            route.Attack = (byte) values[3];
            int rand = 5;
            var update = route.Advance(values[2], values[1], () =>
            {
                Assert.True(rand <= 6 && values[rand] >= 0, $"Unexpected RNG draw at {bodyFrame}.");
                return (ushort) values[rand++];
            }, broken: false);
            Assert.True(rand == 7 || values[rand] < 0, $"Missing RNG draw at {bodyFrame}.");
            var expected = (values[7], values[8], values[9], values[10], values[11], values[12], values[13], values[14]);
            var actual = (route.Origin.X.RawValue >> 8, route.Origin.Y.RawValue >> 8,
                route.Velocity.X.RawValue >> 8, route.Velocity.Y.RawValue >> 8,
                route.Cursor, route.Heading, route.NextMagnitude, (int) update.Sound);
            Assert.True(expected == actual, $"Body at native frame {bodyFrame}: expected {expected}, observed {actual}.");
            if (values[17] == 4)
            {
                Assert.Equal(new SeaCanthllerRoute.GateMove(0, values[15] - 296, values[16] - 1160), update.Gate);
                gateCalls++;
            }
            else
                Assert.Null(update.Gate);
            if (update.Sound == 0x70)
                waypoints++;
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
