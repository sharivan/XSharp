using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public sealed class OriginalRngTests
{
    [Fact]
    public void AlgorithmMatchesAllRecordedOriginalCallsIncludingExtraCallsAndSkippedUpdate()
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-rng.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).ToArray();
        Assert.Equal(4187, rows.Length);
        var rng = new RNG((ushort) rows[0][1]);
        int calls = 0;
        for (int frame = 1; frame < rows.Length; frame++)
        {
            Assert.Equal(frame, rows[frame][0]);
            // This validates the algorithm against measured call counts, not the engine's call scheduling.
            for (int call = 0; call < rows[frame][2]; call++)
            {
                rng.NextValue();
                calls++;
            }
            Assert.True(rng.Value == rows[frame][1], $"Source RNG frame {frame}: expected {rows[frame][1]}, got {rng.Value}.");
        }
        Assert.Equal(8458, calls);
        Assert.Equal(0, rows[2185][2]);
        Assert.Equal(23, rows[1333][2]);
    }
}
