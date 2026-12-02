using System.Text.Json;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ArmorCapsulePulseTests
{
    [Fact]
    public void ParticleBurstUsesFourAllocationsAndRetainsTheOldIntervalAtGrowthChanges()
    {
        var control = new X3ArmorCapsulePulseControl();
        var emitted = new List<(int Tick, byte Stage)>();
        int allocations = 0, randomCalls = 0;
        for (int tick = 1; tick <= 93; tick++)
        {
            var particles = control.AdvanceParticles(false, () => { allocations++; return true; }, () => { randomCalls++; return 31; });
            if (particles.Count == 0)
                continue;
            Assert.Equal(4, particles.Count);
            Assert.All(particles, p => { Assert.Equal(15, p.OffsetX); Assert.Equal(-24, p.OffsetY); });
            emitted.Add((tick, particles[0].GrowthStage));
        }
        Assert.Equal(new[] { (8, (byte)1), (16, (byte)1), (24, (byte)1), (32, (byte)1), (40, (byte)1),
            (48, (byte)1), (56, (byte)1), (64, (byte)2), (72, (byte)2), (79, (byte)2), (86, (byte)3), (93, (byte)3) }, emitted);
        Assert.Equal(48, allocations);
        Assert.Equal(allocations, randomCalls);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void ExhaustedParticlePoolStopsTheBurstWithoutConsumingRandomness(int available)
    {
        var control = new X3ArmorCapsulePulseControl();
        int allocations = 0, randomCalls = 0;
        IReadOnlyList<X3ArmorCapsulePulseControl.Particle> result = [];
        for (int tick = 0; tick < 8; tick++)
            result = control.AdvanceParticles(false, () => ++allocations <= available, () => { randomCalls++; return 0xFFE0; });
        Assert.Equal(available, result.Count);
        Assert.Equal(available, randomCalls);
        Assert.Equal(available < 4 ? available + 1 : 4, allocations);
        Assert.All(result, p => Assert.Equal(-16, p.OffsetX));
        Assert.Equal((byte) 8, control.Snapshot.ParticleRemaining);
    }

    [Theory]
    [InlineData(false, 0x162)]
    [InlineData(true, 0xD6)]
    public void PaletteClockUsesNativeResourcesAndDefersANewPeriodUntilAfterTheReload(bool enhanced, int first)
    {
        var control = new X3ArmorCapsulePulseControl();
        var updates = new List<(int Tick, ushort Resource)>();
        for (int tick = 1; tick <= 53; tick++)
            if (control.AdvancePalette(false, enhanced) is { } resource)
                updates.Add((tick, resource));
        Assert.Equal(new[] { (8, (ushort)(first + 2)), (16, (ushort)(first + 4)), (24, (ushort)(first + 6)),
            (32, (ushort)first), (39, (ushort)(first + 2)), (46, (ushort)(first + 4)), (53, (ushort)(first + 6)) }, updates);
    }

    [Fact]
    public void RecedingClocksSaturateAndSnapshotsPreserveBothPartialIntervals()
    {
        var original = new X3ArmorCapsulePulseControl();
        for (int tick = 0; tick < 221; tick++)
        {
            original.AdvanceParticles(false, () => true, () => 23);
            original.AdvancePalette(false, true);
        }
        Assert.Equal((byte) 7, original.Snapshot.GrowthStage);
        Assert.Equal((byte) 1, original.Snapshot.PalettePeriod);
        var copy = new X3ArmorCapsulePulseControl();
        copy.Restore(JsonSerializer.Deserialize<X3ArmorCapsulePulseControl.State>(JsonSerializer.Serialize(original.Snapshot)));
        for (int tick = 0; tick < 600; tick++)
        {
            Assert.Equal(original.AdvanceParticles(true, () => true, () => 15), copy.AdvanceParticles(true, () => true, () => 15));
            Assert.Equal(original.AdvancePalette(true, true), copy.AdvancePalette(true, true));
            Assert.Equal(original.Snapshot, copy.Snapshot);
        }
        Assert.Equal((byte) 1, copy.Snapshot.GrowthStage);
        Assert.Equal((byte) 8, copy.Snapshot.PalettePeriod);
    }

    [Theory]
    [InlineData(0, 8, 8, 8, 8, 3, 0)]
    [InlineData(8, 8, 8, 8, 8, 3, 0)]
    [InlineData(1, 0, 8, 8, 8, 3, 0)]
    [InlineData(1, 8, 0, 8, 8, 3, 0)]
    [InlineData(1, 8, 8, 0, 8, 3, 0)]
    [InlineData(1, 8, 8, 8, 0, 3, 0)]
    [InlineData(1, 8, 8, 8, 8, 4, 0)]
    [InlineData(1, 8, 8, 8, 8, 3, 4)]
    public void InvalidSnapshotCannotReplaceTheCurrentClocks(byte stage, byte particles, byte growth, byte period, byte palette, byte cycle, byte frame)
    {
        var control = new X3ArmorCapsulePulseControl();
        var before = control.Snapshot;
        Assert.Throws<ArgumentException>(() => control.Restore(new(stage, particles, growth, period, palette, cycle, frame)));
        Assert.Equal(before, control.Snapshot);
    }
}
