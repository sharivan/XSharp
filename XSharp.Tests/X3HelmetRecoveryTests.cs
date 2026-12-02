using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X3HelmetRecoveryTests
{
    [Fact]
    public void NativeRecoveryFlashPreservesUndrawnBirthAndDrawnTerminalMarker()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor");
        byte[] bytes = File.ReadAllBytes(Path.Combine(root, "x3-head-recovery-effect.csv"));
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "x3-head-recovery-capture.json")));
        Assert.Equal(receipt.RootElement.GetProperty("effectTraceSha256").GetString(), Convert.ToHexStringLower(SHA256.HashData(bytes)));
        var control = new X3HelmetRecoveryFlashControl();
        int count = 0;
        foreach (var row in File.ReadLines(Path.Combine(root, "x3-head-recovery-effect.csv")).Skip(1).Select(l => l.Split(',')))
        {
            int N(int at) => int.Parse(row[at], System.Globalization.CultureInfo.InvariantCulture);
            if (N(5) == 0)
                control.Initialize();
            else
                control.Advance();
            Assert.True(control.Active);
            Assert.Equal(N(5) != 0, control.Visible);
            Assert.Equal(N(5), control.Image);
            Assert.Equal(N(6), control.Remaining);
            Assert.Equal(N(7), control.Script);
            Assert.Equal(N(8), control.Flags);
            if (N(5) == 21)
            {
                control.Advance();
                Assert.False(control.Active);
                Assert.False(control.Visible);
            }
            count++;
        }
        Assert.Equal(242, count);
    }
    [Fact]
    public void NativeHealthReserveAndInputInterruptionTracesMatchEveryRecoveryClock()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor");
        byte[] bytes = File.ReadAllBytes(Path.Combine(root, "x3-head-recovery.csv"));
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "x3-head-recovery-capture.json")));
        Assert.Equal(receipt.RootElement.GetProperty("traceSha256").GetString(), Convert.ToHexStringLower(SHA256.HashData(bytes)));
        int compared = 0, recovered = 0;
        foreach (var group in File.ReadLines(Path.Combine(root, "x3-head-recovery.csv")).Skip(1).Select(l => l.Split(',')).GroupBy(r => r[0]))
        {
            var control = new X3HelmetRecoveryControl();
            byte health = group.Key == "reserves" ? (byte) 28 : (byte) 20;
            byte[] reserves = [141, 128, 0, 142];
            foreach (var row in group)
            {
                int N(int at) => int.Parse(row[at], System.Globalization.CultureInfo.InvariantCulture);
                Assert.Equal(0, N(3));
                var result = control.Advance(group.Key != "no-chip", N(6) != 0, (byte) N(4), (ushort) N(5), health, 28, reserves);
                if (result.Kind == X3HelmetRecoveryControl.Recovery.Health)
                {
                    health++;
                    recovered++;
                }
                else if (result.Kind == X3HelmetRecoveryControl.Recovery.Reserve)
                {
                    reserves[result.ReserveIndex]++;
                    recovered++;
                }
                Assert.Equal(N(7) != 0, control.Snapshot.Initialized);
                Assert.Equal(N(8), control.Snapshot.Remaining);
                Assert.Equal(N(9), health);
                for (int i = 0; i < 4; i++)
                    Assert.Equal(N(11 + i), reserves[i]);
                // The optional save extension must preserve every point in the countdown.
                var clone = new X3HelmetRecoveryControl();
                clone.Restore(control.Snapshot);
                control = clone;
                compared++;
            }
        }
        Assert.Equal(3604, compared);
        Assert.Equal(11, recovered);
    }

    [Theory]
    [InlineData(false, false, 0, 0)]
    [InlineData(true, true, 0, 0)]
    [InlineData(true, false, 2, 0)]
    [InlineData(true, false, 0, 1)]
    public void EveryNativeAdmissionFailureDiscardsThePartialDelay(bool chip, bool zero, byte state, ushort held)
    {
        var control = new X3HelmetRecoveryControl();
        byte[] tanks = [128, 0, 0, 0];
        for (int i = 0; i < 307; i++)
            Assert.Equal(X3HelmetRecoveryControl.Recovery.None, control.Advance(true, false, 0, 0, 20, 28, tanks).Kind);
        Assert.Equal(1, control.Snapshot.Remaining);
        Assert.Equal(default, control.Advance(chip, zero, state, held, 20, 28, tanks));
        Assert.Equal(default, control.Snapshot);
        control.Advance(true, false, 0, 0, 20, 28, tanks);
        Assert.Equal(307, control.Snapshot.Remaining);
    }

    [Fact]
    public void EmptyFullAndUnownedReservesDoNotChangeCadenceOrReceiveEnergy()
    {
        var control = new X3HelmetRecoveryControl();
        byte[] tanks = [0, 142, 127, 255];
        for (int i = 0; i < 308; i++)
            Assert.Equal(default, control.Advance(true, false, 0, 0, 28, 28, tanks));
        Assert.Equal(180, control.Snapshot.Remaining);
        tanks[2] = 141;
        for (int i = 0; i < 179; i++)
            Assert.Equal(default, control.Advance(true, false, 0, 0, 28, 28, tanks));
        Assert.Equal(new(X3HelmetRecoveryControl.Recovery.Reserve, 2), control.Advance(true, false, 0, 0, 28, 28, tanks));
    }

    [Fact]
    public void MalformedSnapshotsAreRejectedBeforeReplacingLiveState()
    {
        var control = new X3HelmetRecoveryControl();
        control.Advance(true, false, 0, 0, 20, 28, new byte[4]);
        var expected = control.Snapshot;
        foreach (var bad in new[] { new X3HelmetRecoveryControl.State(false, 1), new(true, 0), new(true, 308) })
        {
            Assert.Throws<ArgumentException>(() => control.Restore(bad));
            Assert.Equal(expected, control.Snapshot);
        }
    }
}
