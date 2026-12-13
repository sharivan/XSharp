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
