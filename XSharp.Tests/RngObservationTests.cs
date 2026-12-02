using Moq;
using XSharp.Engine;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class RngObservationTests
{
    [Fact]
    public void ObservesEachCommittedStepWithoutChangingTheSequence()
    {
        var measured = new RNG(24449);
        var plain = new RNG(24449);
        var transitions = new List<(ushort Previous, ushort Next)>();
        measured.Advanced += (previous, next) =>
        {
            Assert.Equal(next, measured.Value);
            transitions.Add((previous, next));
        };
        ushort last = measured.Value;
        for (int step = 0; step < 1024; step++)
        {
            Assert.Equal(plain.NextValue(), measured.NextValue());
            Assert.Equal((last, measured.Value), transitions[step]);
            last = measured.Value;
        }
        Assert.Equal(1024, transitions.Count);
    }

    [Fact]
    public void CurrentRangedReadsAndSeedRestorationDoNotClaimGeneratorSteps()
    {
        var rng = new RNG();
        int calls = 0;
        rng.Advanced += (_, _) => calls++;
        // The existing ushort-range helpers read the current value; this test documents their current contract.
        rng.NextValue(16);
        rng.NextValue(2, 8);
        rng.NextFloat();
        rng.UpdateSeed(24449);
        var reader = new Mock<ISerializer>();
        reader.Setup(value => value.ReadUShort()).Returns((ushort) 24449);
        rng.Deserialize(reader.Object);
        Assert.Equal(0, calls);
        Assert.Equal(24449, rng.Value);
        Assert.Equal(7839, rng.NextValue());
        Assert.Equal(1, calls);
    }

    [Fact]
    public void CompositeDrawReportsItsActualInternalAdvance()
    {
        var rng = new RNG(24449);
        var transitions = new List<(ushort, ushort)>();
        rng.Advanced += (previous, next) => transitions.Add((previous, next));
        Assert.Equal((24449u << 16) | 7839u, rng.NextInt());
        Assert.Equal((ushort) 7839, rng.Value);
        Assert.Equal(((ushort) 24449, (ushort) 7839), Assert.Single(transitions));
    }
}
