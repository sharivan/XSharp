using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Gameplay.X3;
using Xunit;

namespace XSharp.Tests;

public sealed class X3HyperChargeTests
{
    [Fact]
    public void NativeActivationAndResourceDebitsMatchAllCapturedUpdates()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor");
        byte[] bytes = File.ReadAllBytes(Path.Combine(root, "x3-hyper-charge.csv"));
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "x3-hyper-charge-capture.json")));
        Assert.Equal(receipt.RootElement.GetProperty("traceSha256").GetString(), Convert.ToHexStringLower(SHA256.HashData(bytes)));
        var rows = System.Text.Encoding.UTF8.GetString(bytes).Split('\n').Skip(1).Where(s => s.Length > 0).Select(s => s.Split(',')).ToArray();
        int N(string[] row, int at) => int.Parse(row[at], CultureInfo.InvariantCulture);
        int count = 0, debits = 0;
        foreach (var group in rows.GroupBy(r => r[0]))
        {
            var model = new X3HyperChargeControl();
            var data = group.ToArray();
            Assert.Equal(241, data.Length);
            for (int i = 0; i < data.Length; i++)
            {
                var row = data[i];
                int energy = N(row, 3) & 0x3FFF, state = N(row, 5);
                Assert.True(model.Snapshot.Phase == N(row, 13), $"{row[0]} update{row[1]}: {model.Snapshot.Phase}/{row[13]}");
                bool canBegin = N(row, 15) == 0 && state is not (0x0E or 0x4A or 0x4C or 0x4E or 0x50 or 0x5C or 0x5E);
                model.Step(energy, true, (N(row, 7) & 0x4000) != 0, canBegin, (byte) N(row, 9), (byte) N(row, 10));
                if (i + 1 < data.Length)
                {
                    int next = N(data[i + 1], 3) & 0x3FFF;
                    // The drain case explicitly patches resource before update26.
                    if (next != energy && !(row[0] == "drain" && N(data[i + 1], 1) == 26))
                    {
                        Assert.Equal(X3HyperChargeControl.Spend(energy, row[0] is "full" or "hold" or "switch"), next);
                        debits++;
                    }
                }
                count++;
            }
        }
        Assert.Equal(1687, count);
        Assert.True(debits >= 10);
    }

    [Theory]
    [InlineData(0, 4, true, false, 256, 14)]
    [InlineData(7104, 1, true, false, 7168, 24)]
    [InlineData(7168, 4, true, false, 7168, -1)]
    [InlineData(0, 4, true, true, 0, -1)]
    [InlineData(0, 4, false, false, 0, -1)]
    [InlineData(0, 128, true, false, 0, -1)]
    public void RawDamageChargesBeforeMitigationAndSelectsItsOwnCue(int energy, int damage, bool chip, bool active, int expected, int cue)
    {
        var result = X3HyperChargeControl.Absorb(energy, damage, chip, active);
        Assert.Equal(expected, result.Energy);
        Assert.Equal(cue, result.Sound is { } sound ? sound : -1);
    }

    [Fact]
    public void ASpentActivationSurvivesUntilDeselectionAndAWholePointIsRequiredToContinue()
    {
        var model = new X3HyperChargeControl();
        Assert.True(model.Step(7168, true, false, true, 0, 0).Initialize);
        Assert.True(model.Step(1024, true, true, true, 0, 0).BeginPair);
        var saved = model.Snapshot;
        var restored = new X3HyperChargeControl();
        restored.Restore(saved);
        Assert.Equal(model.Step(512, true, false, true, 0, 0), restored.Step(512, true, false, true, 0, 0));
        Assert.True(restored.Step(255, true, false, true, 0, 0).Clear);
        Assert.False(restored.Step(7167, true, true, true, 0, 0).BeginPair);
        model.Cancel();
        Assert.False(model.Step(512, true, true, true, 0, 0).BeginPair);
        Assert.Throws<ArgumentException>(() => model.Restore(new(1)));
        Assert.Equal(0, X3HyperChargeControl.Spend(1, false));
    }

    [Theory]
    [InlineData(2, 2, 2)]
    [InlineData(0, 2, 4)]
    [InlineData(0, 0, 4)]
    public void NativeMenuRearmsItsPaletteAndKeepsStocksWithoutRefillingPartialEnergy(byte first, byte second, byte phase)
    {
        var model = new X3HyperChargeControl();
        model.Restore(new(4));
        model.ResumeMenu();
        Assert.Equal(6, model.Snapshot.Phase);
        Assert.Equal(default, model.Step(512, true, false, false, first, second, true));
        Assert.Equal(6, model.Snapshot.Phase);
        var action = model.Step(512, true, false, false, first, second);
        Assert.True(action.Initialize && action.ResumeStocks);
        Assert.Equal(phase, model.Snapshot.Phase);
    }
}
