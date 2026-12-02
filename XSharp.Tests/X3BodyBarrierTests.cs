using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X3BodyBarrierTests
{
    [Fact]
    public void NativeCaptureMatchesRequestAllocationFormationLifetimeFlickerAndConsumedNormalBarrier()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor");
        var bytes = File.ReadAllBytes(Path.Combine(root, "x3-body-barrier.csv"));
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "x3-body-barrier-capture.json")));
        Assert.Equal(receipt.RootElement.GetProperty("traceSha256").GetString(), Convert.ToHexStringLower(SHA256.HashData(bytes)));
        int compared = 0;
        foreach (var group in File.ReadLines(Path.Combine(root, "x3-body-barrier.csv")).Skip(1).Select(s => s.Split(',')).GroupBy(r => r[0]))
        {
            var control = new X3BodyBarrierControl();
            bool enhanced = group.Key.StartsWith("enhanced");
            Assert.Equal(4, control.ApplyDamage(8, enhanced));
            foreach (var row in group)
            {
                int N(int at) => int.Parse(row[at], CultureInfo.InvariantCulture);
                int step = N(1);
                Assert.Equal(0, N(3));
                if (step == 21)
                    Assert.True(control.TryAllocate());
                if (step == 80 && group.Key == "normal-consumed")
                    Assert.Equal(3, control.ApplyDamage(8, false));
                control.Advance();
                var state = control.Snapshot;
                Assert.Equal(N(4), state.Flags);
                Assert.Equal(N(5) != 0, control.Active);
                Assert.Equal(N(7), state.Phase);
                Assert.Equal(N(8), state.Lifetime);
                Assert.Equal(N(9), state.Flicker);
                Assert.Equal(N(10), state.Remaining);
                Assert.Equal(N(12), state.Script);
                if (control.Active)
                {
                    Assert.Equal(N(11), control.Image | 128);
                    Assert.Equal(state.Phase == 0 || step == 29 || state.Flicker == 3, control.Visible);
                }
                var clone = new X3BodyBarrierControl();
                clone.Restore(state);
                Assert.Equal(state, clone.Snapshot);
                control = clone;
                compared++;
            }
        }
        Assert.Equal(1524, compared);
    }

    [Theory]
    [InlineData(false, 128, 192, 3)]
    [InlineData(true, 32, 48, 2)]
    public void PendingRequestDoesNotGrantActiveReductionAndMinimumDamageRemainsOne(bool enhanced, int request, int active, int reduced)
    {
        var control = new X3BodyBarrierControl();
        Assert.Equal(4, control.ApplyDamage(9, enhanced));
        Assert.Equal(request, control.Snapshot.Flags);
        Assert.Equal(4, control.ApplyDamage(9, enhanced)); // A request is not an allocated barrier.
        Assert.False(control.TryAllocate(false));
        Assert.True(control.Pending);
        Assert.False(control.Active);
        Assert.True(control.TryAllocate());
        Assert.Equal(active, control.Snapshot.Flags);
        Assert.Equal(reduced, control.ApplyDamage(9, enhanced));
        Assert.Equal(1, control.ApplyDamage(1, enhanced));
    }

    [Fact]
    public void EnhancedHurtRecoveryClearsItsRequestWithoutRestartingOrDestroyingTheEffect()
    {
        var control = new X3BodyBarrierControl();
        control.ApplyDamage(8, true);
        control.TryAllocate();
        for (int i = 0; i < 40; i++)
            control.Advance();
        ushort lifetime = control.Snapshot.Lifetime;
        Assert.Equal(2, control.ApplyDamage(8, true));
        Assert.Equal(0x30, control.Snapshot.Flags);
        Assert.False(control.TryAllocate());
        Assert.Equal(0x10, control.Snapshot.Flags);
        control.Advance();
        Assert.True(control.Active);
        Assert.Equal(lifetime - 1, control.Snapshot.Lifetime);
        Assert.Equal(4, control.ApplyDamage(8, true));
        Assert.Equal(0x30, control.Snapshot.Flags);
    }

    [Fact]
    public void CancellationAndCorruptSnapshotsCannotLeaveAHiddenDamageBonus()
    {
        var control = new X3BodyBarrierControl();
        control.ApplyDamage(8, false);
        control.TryAllocate();
        control.Advance();
        var state = control.Snapshot;
        foreach (var invalid in new[] { state with { Flags = 1 }, state with { Lifetime = 0 }, state with { Flicker = 4 },
            state with { Script = 1 }, state with { Remaining = 0 }, state with { Remaining = 99 },
            state with { Allocated = false }, state with { Flags = 0xF0 } })
        {
            Assert.Throws<ArgumentException>(() => control.Restore(invalid));
            Assert.Equal(state, control.Snapshot);
        }
        control.Advance(cancelled: true);
        Assert.Equal(default, control.Snapshot);
        Assert.Equal(4, control.ApplyDamage(8, false));
    }
}
