using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2GigaCrushTests
{
    private static string Root => Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor");
    private static int N(string[] row, int index)
    {
        return int.Parse(row[index], CultureInfo.InvariantCulture);
    }

    private static Vector V(int x, int y)
    {
        return new(FixedSingle.FromSubpixels((x << 8) >> 8), FixedSingle.FromSubpixels((y << 8) >> 8));
    }

    [Fact]
    public void SourceCaptureRetainsItsFingerprint()
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "x2-giga-crush-capture.json")));
        foreach (var file in receipt.RootElement.GetProperty("files").EnumerateObject())
            Assert.Equal(file.Value.GetString(), Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Path.Combine(Root, file.Name)))));
    }
    [Fact]
    public void EveryCompletedNativePlayerUpdateMatchesMotionPhasesRadiiTimersAndAnimation()
    {
        int compared = 0;
        foreach (var group in File.ReadLines(Path.Combine(Root, "x2-giga-crush-updates.csv")).Skip(1).Select(line => line.Split(',')).GroupBy(row => row[0]))
        {
            var first = group.First();
            var model = new X2GigaCrushControl();
            model.Begin(V(N(first, 4), N(first, 5)), true);
            foreach (var row in group.Skip(1))
            {
                model.Step(N(row, 17));
                Assert.Equal((byte) N(row, 3), model.Phase);
                Assert.Equal(V(N(row, 4), N(row, 5)), model.Origin);
                Assert.Equal(V(N(row, 6), -N(row, 7)), model.Velocity);
                Assert.Equal((byte) N(row, 8), model.Radius);
                Assert.Equal((byte) N(row, 9), model.Inner);
                Assert.Equal((byte) N(row, 10), model.Timer);
                Assert.Equal((byte) (N(row, 11) & 127), model.Image);
                Assert.Equal((byte) N(row, 12), model.Flags);
                Assert.Equal((byte) N(row, 13), model.Remaining);
                Assert.Equal((ushort) N(row, 14), model.Script);
                Assert.Equal(N(row, 16) != 0, model.WorldFrozen);
                compared++;
            }
            Assert.Equal((byte) 22, model.Phase);
            Assert.True(model.Active);
            model.Step(N(first, 17));
            Assert.False(model.Active);
        }
        Assert.Equal(684, compared);
    }
    [Theory]
    [InlineData(32, 32, 14)]
    [InlineData(0, 0, 16)]
    [InlineData(32, 113, 14)]
    [InlineData(0, 32, 16)]
    public void ExpansionRetainsTheCenterFromPhase0EAcrossCameraMotionAndSaves(int entryLeft, int nextLeft, int visits)
    {
        var attack = new X2GigaCrushControl();
        attack.Begin((152.5, 128), true);
        for (int i = 0; i < 180 && attack.Phase != 14; i++)
            attack.Step(entryLeft);
        Assert.Equal(14, attack.Phase);
        Assert.Equal(160, attack.Origin.X.Floor());
        attack.Step(entryLeft);
        for (int visit = 1; visit <= visits; visit++)
        {
            Assert.Equal(16, attack.Phase);
            Assert.True(attack.WorldFrozen);
            if (visit == 6)
            {
                var saved = attack.Snapshot;
                attack = new();
                attack.Restore(saved);
            }
            attack.Step(nextLeft);
        }
        Assert.Equal(18, attack.Phase);
        Assert.False(attack.WorldFrozen);
    }

    [Fact]
    public void SaveResumeKeepsAttackEventsAndFractionalMotionWithoutDevices()
    {
        var model = new X2GigaCrushControl();
        model.Begin((128.5, 100.25), false);
        for (int i = 0; i < 100; i++)
            model.Step(0);
        using var bytes = new MemoryStream();
        using var serializer = new BinarySerializer(bytes);
        serializer.WriteObject(model);
        bytes.Position = 0;
        var clone = (X2GigaCrushControl) serializer.ReadObject();
        for (int i = 0; i < 200; i++)
        {
            model.Step(0);
            clone.Step(0);
            Assert.Equal(model.Active, clone.Active);
            Assert.Equal(model.Phase, clone.Phase);
            Assert.Equal(model.Origin, clone.Origin);
            Assert.Equal(model.Remaining, clone.Remaining);
            Assert.Equal(model.SoundRequested, clone.SoundRequested);
            Assert.Equal(model.AmbientPairRequested, clone.AmbientPairRequested);
        }
        Assert.False(model.Active);
        Assert.Equal(new Vector(121, 85.25), model.Origin);
    }

    [Fact]
    public void FractionalProjectileEnergySaturatesOnceAndFailedAllocationDoesNotSpendIt()
    {
        var energy = new X2GigaCrushEnergy();
        energy.Absorb(1, false);
        Assert.Equal(0, energy.Energy);
        energy.Absorb(1, true);
        Assert.Equal(0x400, energy.Energy);
        Assert.False(energy.FullSoundRequested);
        energy.Restore(0x1B80);
        energy.Absorb(0x10, true);
        Assert.Equal(0x1C00, energy.Energy);
        Assert.True(energy.FullSoundRequested);
        energy.Absorb(1, true);
        Assert.False(energy.FullSoundRequested);
        Assert.False(energy.TrySpend(false));
        Assert.Equal(0x1C00, energy.Energy);
        Assert.True(energy.TrySpend(true));
        Assert.Equal(0, energy.Energy);
        energy.Restore(0x1BFF);
        Assert.False(energy.TrySpend(true));
        Assert.Equal(0x1BFF, energy.Energy);
        Assert.Throws<ArgumentOutOfRangeException>(() => energy.Restore(0x1C01));
        Assert.Equal(0x1BFF, energy.Energy);
    }

    [Fact]
    public void BlastInitializationDelayedByTheOwnerMatchesItsNativeLifetimeAndAlternatingDamageFlag()
    {
        var groups = File.ReadLines(Path.Combine(Root, "x2-giga-crush.csv")).Skip(1).Select(line => line.Split(','))
            .Where(row => row[18] == "15" && N(row, 19) != 0).GroupBy(row => row[0]);
        int count = 0;
        foreach (var group in groups)
        {
            var first = Convert.FromHexString(group.First()[22]);
            var blast = new X2GigaCrushBlastControl();
            blast.Allocate();
            int U(int at) => first[at] | first[at + 1] << 8;
            foreach (var row in group)
            {
                blast.Step(U(5) - 128, U(8) - 112, true);
                var bytes = Convert.FromHexString(row[22]);
                Assert.True(blast.Alive);
                Assert.Equal(bytes[55], blast.Remaining);
                Assert.Equal(bytes[48], blast.DamageFlags);
                Assert.Equal((bytes[48] & 1) != 0, blast.CanDamage);
                Assert.Equal(V(bytes[4] | bytes[5] << 8 | bytes[6] << 16, bytes[7] | bytes[8] << 8 | bytes[9] << 16), blast.Origin);
                count++;
            }
            blast.Step(0, 0, true);
            Assert.False(blast.Alive);
        }
        Assert.True(count >= 360);
        Assert.Equal(48, X2GigaCrushBlastControl.CommonDamage);
        var retained = new X2GigaCrushBlastControl();
        retained.Allocate((10.5, 20.25));
        retained.Step(0, 0, true);
        Assert.Equal(new Vector(128.5, 112.25), retained.Origin);
        Assert.Equal(254, retained.Hitbox.Width.Floor());
        retained.Step(0, 0, false);
        Assert.False(retained.Alive);
        Assert.False(retained.CanDamage);
    }
}
