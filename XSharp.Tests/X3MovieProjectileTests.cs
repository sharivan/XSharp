using System;
using System.IO;
using System.Linq;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public class X3MovieProjectileTests
{
    [Theory]
    [InlineData(291)]
    [InlineData(3166)]
    public void FrostShatterUsesRecordedSpeedPairsAndAlternatingSlots(int start)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "frost-fragments.csv");
        var shards = File.ReadLines(path).Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray())
            .Where(row => row[0] == start).GroupBy(row => row[1]).ToArray();
        Assert.Equal(4, shards.Length);
        // $06:DAE6 and $06:DAF6. Recover the masked draws, not the global RNG state.
        int[] horizontal = [-512, -256, 128, 384, -640, -384, 256, 512];
        int[] vertical = [768, 1024, 1408, 640, 896, 1152, 1280, 512];
        foreach (var shard in shards)
        {
            var first = shard.First();
            var control = new XSharp.Gameplay.X2.X2CrystalHunterFragmentControl();
            control.Begin(new(FixedSingle.FromSubpixels(first[6]), FixedSingle.FromSubpixels(first[7])), false,
                (uint)(Array.IndexOf(horizontal, first[8]) * 2), (uint)(Array.IndexOf(vertical, first[9]) * 2));
            int age = 0;
            Assert.Equal(6, shard.Count());
            foreach (var row in shard)
            {
                while (age < row[2])
                {
                    control.Step((first[6] >> 8) - 128, (first[7] >> 8) - 112, (shard.Key & 1) != 0);
                    age++;
                }
                Assert.True(control.Alive);
                Assert.Equal(row[4], X3FrostShieldData.Get((byte)row[3]).Entries[0].Frame);
                Assert.Equal(row[5] != 0, control.Visible);
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(row[6]), FixedSingle.FromSubpixels(row[7])), control.Origin);
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(row[8]), FixedSingle.FromSubpixels(-row[9])), control.Velocity);
            }
        }
    }

    [Theory]
    [InlineData(168, 0, 341)]
    [InlineData(573, 0, 719)]
    [InlineData(583, 1, 785)]
    [InlineData(276, 0, 396)]
    [InlineData(467, 1, 589)]
    [InlineData(467, 2, 589)]
    [InlineData(643, 0, 740)]
    [InlineData(1343, 0, 1372)]
    public void ReplayOrdinaryProjectile(int start, int slot, int end)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "projectiles.csv");
        var samples = File.ReadLines(path).Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray())
            .Where(row => row[0] == start && row[1] == slot).ToArray();
        Assert.Equal(end - start + 1, samples.Length);
        var first = samples[0];
        var gun = new Vector(FixedSingle.FromSubpixels(first[7]), FixedSingle.FromSubpixels(first[8]));
        var ice = new X3FrostShieldControl();
        var drill = new X3TornadoFangControl();
        bool frost = first[4] == 13;
        if (frost) ice.Begin(gun, first[6] != 0, 0, start != 168);
        else drill.Begin(gun, first[6] != 0, first[5] != 0, first[5] == 129);
        for (int i = start; i <= end; i++)
        {
            // Inject only the observed contact, never the next pose or speed.
            if (i == 291) ice.Contact();
            if (i == 1343) drill.DrillContact();
            if (i > start && samples[i - start][3] == 0)
            {
                if (frost) ice.Step(new(0, 0, Width: 4096, Height: 4096), (p, _) => new(p, 0));
                else drill.Step(0, 0, 4096, 4096);
            }
            int[] actual = frost
                ? [ice.Snapshot.X, ice.Snapshot.Y, ice.Snapshot.Vx, ice.Snapshot.NativeVy, ice.Snapshot.Phase, ice.Image, ice.Snapshot.Disabled]
                : [drill.Snapshot.X, drill.Snapshot.Y, drill.Snapshot.Vx, drill.Snapshot.NativeVy, drill.Snapshot.Phase, drill.Image, drill.Snapshot.Disabled];
            var row = samples[i - start];
            Assert.Equal(i, row[2]);
            Assert.True(actual.SequenceEqual(row[7..]), $"Frame {i} slot {slot}: expected {string.Join(',', row[7..])}, got {string.Join(',', actual)}");
        }
    }
}
