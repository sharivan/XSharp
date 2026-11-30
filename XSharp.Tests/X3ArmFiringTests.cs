using System.Globalization;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ArmFiringTests
{
    [Fact]
    public void JumpAfterTheAirTransitionMissesTheNativeGroundChargeAdmissionWindow()
    {
        var firing = new X3ArmFiringControl();
        firing.Begin(false, false);
        var release = firing.Step(false, false, false);
        Assert.True(release.ClearVertical);
        Assert.True(release.DeferredMotion);
        Assert.False(release.JumpImpulse);
        var next = firing.Step(false, true, false);
        Assert.False(next.JumpImpulse);
        Assert.False(next.DeferredMotion);
        Assert.True(firing.Air);
    }

    [Theory]
    [InlineData("x2")]
    [InlineData("x3")]
    public void NeonFixtureFingerprintAndMatchingArmsBootsRemainPinned(string game)
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor");
        using var manifest = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(root, game + "-neon-jump-capture.json")));
        var data = manifest.RootElement;
        Assert.Equal(10, data.GetProperty("armorBits").GetInt32());
        Assert.Equal(0, data.GetProperty("chipBits").GetInt32());
        string hash = Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(Path.Combine(root, game + "-neon-jump.csv"))));
        Assert.Equal(data.GetProperty("traceSha256").GetString(), hash);
        Assert.Equal(data.GetProperty("rows").GetInt32(), File.ReadLines(Path.Combine(root, game + "-neon-jump.csv")).Count() - 1);
    }

    [Fact]
    public void OriginalEquippedArmTraceMatchesBothStoredShotsAndTheirFiringImages()
    {
        var lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x3-arm-orbs.csv"));
        var columns = lines[0].Split(',').Select((name, index) => (name, index)).ToDictionary(x => x.name, x => x.index);
        int N(string[] row, string name) => int.Parse(row[columns[name]], CultureInfo.InvariantCulture);
        int compared = 0, emitted = 0;
        foreach (var group in lines.Skip(1).Select(line => line.Split(',')).GroupBy(row => row[0]))
        {
            var states = group.GroupBy(row => N(row, "step")).ToDictionary(rows => rows.Key, rows => rows.First());
            int hold = group.Key == "cross" ? 201 : 141;
            int secondPress = group.Key == "cross" ? 224 : group.Key == "double" ? 171 : -1;
            var charge = new X3BusterChargeControl();
            var firing = new X3ArmFiringControl();
            bool wasHeld = false;
            for (int step = 0; step <= states.Keys.Max(); step++)
            {
                bool held = step >= 10 && step < 10 + hold || step == secondPress;
                var request = charge.Step(held, held && !wasHeld, false, true, true, firing.Active);
                if (request.ArmRequest != 0)
                    firing.Begin(request.ArmRequest == 2, false);
                var action = firing.Step(held && !wasHeld, false, true);
                if (action.Emit != 0)
                {
                    charge.ConsumeStored(action.Emit == 2);
                    emitted++;
                }
                if (states.TryGetValue(step, out var row))
                {
                    Assert.True(charge.Snapshot.FirstStored == N(row, "stored_first"), $"{group.Key}/{step}: first stored shot");
                    Assert.True(charge.Snapshot.SecondStored == N(row, "stored_second"), $"{group.Key}/{step}: second stored shot");
                    if (firing.Active)
                    {
                        Assert.True((firing.Image & 127) == (N(row, "player_image") & 127), $"{group.Key}/{step}: image {firing.Image} != {N(row, "player_image")}");
                        Assert.Equal(firing.Second ? 76 : 74, N(row, "player_state"));
                    }
                    compared++;
                }
                wasHeld = held;
            }
        }
        Assert.Equal(368, compared);
        Assert.Equal(5, emitted);
    }
}
