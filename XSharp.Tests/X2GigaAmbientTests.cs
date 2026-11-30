using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2GigaAmbientTests
{
    private static readonly string Root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor");
    private static Vector V(int x, int y)
    {
        return new(FixedSingle.FromSubpixels((x << 8) >> 8), FixedSingle.FromSubpixels((y << 8) >> 8));
    }

    [Fact]
    public void EveryCapturedSmallActorEntryMatchesPositionSpeedLifecycleAndAnimation()
    {
        byte[] trace = File.ReadAllBytes(Path.Combine(Root, "x2-giga-small-updates.csv"));
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "x2-giga-small-capture.json")));
        Assert.Equal(receipt.RootElement.GetProperty("traceSha256").GetString(), Convert.ToHexStringLower(SHA256.HashData(trace)));
        var models = new Dictionary<int, X2GigaAmbientControl>();
        int compared = 0, stars = 0, flares = 0;
        foreach (string line in System.Text.Encoding.UTF8.GetString(trace).Split('\n').Skip(1).Where(line => !string.IsNullOrWhiteSpace(line)))
        {
            string[] row = line.TrimEnd('\r').Split(',');
            int N(int i) => int.Parse(row[i], CultureInfo.InvariantCulture);
            byte[] bytes = Convert.FromHexString(row[4]);
            int U(int i) => bytes[i] | bytes[i + 1] << 8;
            int L(int i) => U(i) | bytes[i + 2] << 16;
            var player = V(N(5), N(6));
            int slot = N(3);
            if (bytes[1] == 0)
            {
                var model = new X2GigaAmbientControl();
                var rng = new RNG((ushort) N(10));
                model.Initialize(bytes[11], V(L(4), L(7)), player, N(7), N(8), rng.NextValue);
                models[slot] = model;
                if (bytes[11] < 4)
                    flares++;
                else
                    stars++;
                continue;
            }
            var actual = models[slot];
            Assert.True(actual.Alive);
            Assert.Equal(bytes[1], actual.Routine);
            Assert.Equal(bytes[2], actual.State);
            Assert.Equal(bytes[16], actual.Timer);
            Assert.Equal(bytes[17], actual.Attributes);
            Assert.Equal(V(L(4), L(7)), actual.Origin);
            Assert.Equal(V((short) U(26), -(short) U(28)), actual.Velocity);
            Assert.Equal(bytes[15], actual.Flags);
            Assert.Equal(bytes[19], actual.Remaining);
            Assert.Equal((ushort) U(20), actual.Script);
            Assert.Equal((byte) (bytes[23] & 127), actual.Image);
            if (bytes[11] >= 128)
                Assert.Equal(bytes[14] != 0, actual.Visible);
            actual.Step(player, N(7), N(8), (byte) N(9));
            compared++;
        }
        Assert.True(compared > 200);
        Assert.Equal(4, flares);
        Assert.True(stars > 10);
    }

    [Fact]
    public void FlaresUseNoRandomnessAndStarInitializationConsumesExactlyTwoDrawsThenSavesWithoutDevices()
    {
        int draws = 0;
        ushort Draw()
        {
            draws++;
            return 17;
        }
        var flare = new X2GigaAmbientControl();
        flare.Initialize(0, (0.5, 0.25), (100, 100), 0, 0, Draw);
        Assert.Equal(0, draws);
        Assert.Equal(new Vector(36.5, 36.25), flare.Origin);
        flare.Step((100, 100), 0, 0, 1);
        Assert.True(flare.Visible);
        flare.Step((100, 100), 0, 0, 2);
        Assert.False(flare.Visible);
        var star = new X2GigaAmbientControl();
        star.Initialize(0x81, (0.5, 0.25), (100, 100), 0, 0, Draw);
        Assert.Equal(2, draws);
        Assert.Equal(new Vector(17.5, 17.25), star.Origin);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(star);
        stream.Position = 0;
        var clone = (X2GigaAmbientControl) serializer.ReadObject();
        for (int i = 0; i < 50; i++)
        {
            star.Step((0, 0), 0, 0, (byte) i);
            clone.Step((0, 0), 0, 0, (byte) i);
            Assert.Equal(star.Alive, clone.Alive);
            Assert.Equal(star.Origin, clone.Origin);
            Assert.Equal(star.Velocity, clone.Velocity);
            Assert.Equal(star.Routine, clone.Routine);
            Assert.Equal(star.Visible, clone.Visible);
        }
        Assert.Equal(2, draws);
        Assert.False(star.Alive);
    }
}
