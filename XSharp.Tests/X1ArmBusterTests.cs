using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X1ArmBusterTests
{
    [Fact]
    public void VisibleSmallActorsReadTheCurrentWeaponRingHeadWithoutVerticalFlipping()
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "x1-arm-trail-capture.json")));
        var data = File.ReadAllBytes(Path.Combine(Root, "x1-arm-trails.csv"));
        Assert.Equal(receipt.RootElement.GetProperty("files").GetProperty("x1-arm-trails.csv").GetProperty("sha256").GetString(),
            Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant());
        var trails = File.ReadLines(Path.Combine(Root, "x1-arm-trails.csv")).Skip(1).Select(line => line.Split(','))
            .Where(row => N(row, 8) == 14 && (Convert.ToByte(row[12].Substring(28, 2), 16) & 1) != 0)
            .ToLookup(row => (row[0], row[1], ((N(row, 5) - 0x1228) / 64).ToString(CultureInfo.InvariantCulture)));
        int compared = 0;
        foreach (var group in File.ReadLines(Path.Combine(Root, "x1-arm-shots.csv")).Skip(1).Select(line => line.Split(','))
            .Where(row => N(row, 5) == 2).GroupBy(row => (row[0], row[4])))
        {
            var first = group.First();
            var control = new X1ArmBusterControl();
            control.Initialize((byte) N(first, 6), first[0] == "arm-right", Point(N(first, 10), N(first, 11)), Point(N(first, 12), -N(first, 13)));
            foreach (var row in group)
            {
                if (row != first)
                    control.Step(Point(N(row, 24), N(row, 25)), (byte) N(row, 26), N(row, 27), N(row, 28));
                foreach (var trail in trails[(row[0], row[1], row[4])])
                {
                    byte offset = X1ArmBusterControl.TrailHistoryOffset(N(trail, 4));
                    Assert.True(control.TryHistory(offset, out var origin, out var alternateQueue), $"{row[0]}/{row[1]}/slot{row[4]}/trail{trail[4]} offset{offset}");
                    Assert.Equal(Point(N(trail, 6), N(trail, 7)), origin);
                    Assert.Equal(N(trail, 11) != 0, alternateQueue);
                    compared++;
                }
            }
        }
        Assert.Equal(534, compared);
    }

    private static readonly string Root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor");
    private static int N(string[] row, int i)
    {
        return int.Parse(row[i], CultureInfo.InvariantCulture);
    }

    private static Vector Point(int x, int y)
    {
        return new(FixedSingle.FromSubpixels((x << 8) >> 8), FixedSingle.FromSubpixels((y << 8) >> 8));
    }

    [Fact]
    public void OriginalCaptureFingerprintsAndEveryChargeUpdateMatch()
    {
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "x1-arm-capture.json")));
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", manifest.RootElement.GetProperty("romSha1").GetString());
        foreach (var file in manifest.RootElement.GetProperty("files").EnumerateObject())
            Assert.Equal(file.Value.GetProperty("sha256").GetString(), Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(Root, file.Name)))).ToLowerInvariant());
        int compared = 0;
        foreach (var group in File.ReadLines(Path.Combine(Root, "x1-arm-charge.csv")).Skip(1).Select(line => line.Split(',')).GroupBy(row => row[0]))
        {
            var control = new X1BusterChargeControl();
            foreach (var r in group)
            {
                Assert.Equal(0, N(r, 3));
                control.Step(N(r, 4) != 0, N(r, 5) != 0, frozen: N(r, 13) != 0 || N(r, 14) == 0,
                    cancelled: N(r, 15) != 0, controlLocked: N(r, 16) != 0, visible: N(r, 17) != 0);
                Assert.True(new X1BusterChargeControl.State((byte) N(r, 6), (byte) N(r, 7), (byte) N(r, 8), (byte) N(r, 9), (byte) N(r, 10), N(r, 11) != 0) == control.Snapshot,
                    $"{r[0]}/{r[1]}: {control.Snapshot}");
                compared++;
            }
        }
        Assert.Equal(938, compared);
    }

    [Fact]
    public void AllNativeWaveVariantsMatchPositionVelocityDelaysAnimationAndRetirement()
    {
        int compared = 0, starts = 0, histories = 0;
        var history = File.ReadLines(Path.Combine(Root, "x1-arm-history.csv")).Skip(1).Select(line => line.Split(','))
            .ToLookup(row => (row[0], row[1], row[2]));
        var rows = File.ReadLines(Path.Combine(Root, "x1-arm-shots.csv")).Skip(1).Select(line => line.Split(','))
            .Where(row => N(row, 5) == 2).GroupBy(row => (row[0], row[4]));
        foreach (var group in rows)
        {
            var first = group.First();
            var control = new X1ArmBusterControl();
            bool right = first[0] == "arm-right";
            control.Initialize((byte) N(first, 6), right, Point(N(first, 10), N(first, 11)), Point(N(first, 12), -N(first, 13)));
            foreach (var r in group)
            {
                if (r != first)
                    control.Step(Point(N(r, 24), N(r, 25)), (byte) N(r, 26), N(r, 27), N(r, 28));
                var state = control.OriginalState;
                Assert.True(Point(N(r, 10), N(r, 11)) == control.Origin, $"{r[0]}/slot{r[4]}/{r[1]}: {control.Origin}");
                Assert.Equal(Point(N(r, 12), -N(r, 13)), control.Velocity);
                Assert.Equal((byte) N(r, 7), state.Routine);
                Assert.Equal((byte) N(r, 8), state.State);
                Assert.Equal((byte) N(r, 9), state.Substate);
                Assert.Equal((byte) N(r, 20), state.DamageFlags);
                Assert.Equal((byte) N(r, 21), state.Timer);
                Assert.Equal((byte) N(r, 22), state.Mode);
                Assert.Equal((byte) N(r, 23), state.TrailIndex);
                Assert.Equal(Convert.ToByte(r[29].Substring(36, 2), 16), state.RenderClass);
                if (r != first)
                {
                    Assert.Equal((byte) N(r, 15), state.AnimationFlags);
                    Assert.Equal((byte) N(r, 16), state.AnimationRemaining);
                    Assert.Equal((byte) N(r, 17), state.AnimationFrame);
                    Assert.Equal((ushort) N(r, 18), state.AnimationScript);
                }
                if (control.StartTrail)
                    starts++;
                foreach (var sample in history[(r[0], r[1], r[6])])
                {
                    Assert.True(control.TryHistory((byte) N(sample, 3), out var position, out bool flip));
                    Assert.Equal(new Vector(N(sample, 4), N(sample, 5)), position);
                    Assert.Equal(N(sample, 6) != 0, flip);
                    histories++;
                }
                compared++;
            }
            var last = group.Last();
            control.Step(Point(N(last, 24), N(last, 25)), (byte) N(last, 26), N(last, 27), N(last, 28));
            Assert.False(control.Alive);
        }
        Assert.Equal(286, compared);
        Assert.Equal(6, starts);
        Assert.Equal(58, histories);
    }

    [Fact]
    public void WaveHistoryAndOscillationSerializeIndependentlyOfAHost()
    {
        var control = new X1ArmBusterControl();
        control.Initialize(4, true, (128, 120));
        for (int i = 0; i < 12; i++)
            control.Step((128, 120), 0, 0, 0);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(control);
        stream.Position = 0;
        var restored = (X1ArmBusterControl) serializer.ReadObject();
        for (int i = 0; i < 60; i++)
        {
            control.Step((128, 120), 0, 0, 0);
            restored.Step((128, 120), 0, 0, 0);
            Assert.Equal(control.OriginalState, restored.OriginalState);
            Assert.Equal(control.Origin, restored.Origin);
            Assert.Equal(control.TryHistory(4, out var original), restored.TryHistory(4, out var resumed));
            Assert.Equal(original, resumed);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ContactRetiresThroughAnIndependentHistoryDrain(bool reflected)
    {
        var control = new X1ArmBusterControl();
        control.Initialize(0, true, (100.25, 120.75));
        for (int i = 0; i < 7; i++)
            control.Step((100, 120), 0, 0, 0);
        Assert.True(control.CanDamage);
        if (reflected)
            control.Reflect((110.875, 100.125));
        else
            control.Hit(false, (110.875, 100.125));
        Assert.False(control.CanDamage);
        int steps = 0;
        while (control.Alive && ++steps < 64)
        {
            control.Step((100, 120), 0, 0, 0);
            Assert.False(control.CanDamage);
        }
        Assert.False(control.Alive);
        Assert.Equal(reflected ? 27 : 18, steps);
    }
}
