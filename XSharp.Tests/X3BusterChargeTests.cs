using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X3BusterChargeTests
{
    [Theory]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void StoredSecondShotBlinksAndRequestsItsSourceSoundEverySixteenUpdates(OriginalGame game)
    {
        SnesBusterChargeControl control = game == OriginalGame.X2 ? new X2BusterChargeControl() : new X3BusterChargeControl();
        control.Restore(new(200, 0, 1, 2, 4, 0, 2));
        int sounds = 0;
        var highlights = new HashSet<bool>();
        for (int frame = 0; frame < 48; frame++)
        {
            var result = control.Step(false, false, false, true, true, false, (byte) frame);
            Assert.Equal((frame & 15) == 0, result.StoredSound);
            if (result.StoredSound)
                sounds++;
            highlights.Add(control.HighlightPalette);
            Assert.Equal(game == OriginalGame.X3 ? 4 : 2, control.PlayerPaletteLevel);
        }
        Assert.Equal(3, sounds);
        Assert.Equal(2, highlights.Count);
        control.Restore(new(200, 0, 1, 2, 4, 1, 2));
        Assert.False(control.Step(false, false, false, true, true, false, 0).StoredSound);
        control.Restore(new(200, 0, 1, 2, 4, 0, 0));
        Assert.False(control.Step(false, false, false, true, true, false, 0).StoredSound);
    }

    [Theory]
    [InlineData(OriginalGame.X2, 1)]
    [InlineData(OriginalGame.X2, 2)]
    [InlineData(OriginalGame.X3, 1)]
    [InlineData(OriginalGame.X3, 2)]
    public void ConsumingSecondStockOrCancellingEndsItsBlinkAndPeriodicSound(OriginalGame game, byte tier)
    {
        SnesBusterChargeControl control = game == OriginalGame.X2 ? new X2BusterChargeControl() : new X3BusterChargeControl();
        // Immediately after the bright request the next selector points at normal colors.
        control.Restore(new(200, 0, 1, 2, tier == 1 && game == OriginalGame.X3 ? (byte) 14 : (byte) 6, 0, tier));
        Assert.True(control.HighlightPalette);
        Assert.True(control.Step(false, false, false, true, true, false, 0).StoredSound);
        Assert.Equal(tier, control.ConsumeStored(true));
        Assert.False(control.HighlightPalette);
        Assert.False(control.VisibleCharge);
        Assert.False(control.Step(false, false, false, true, true, false, 16).StoredSound);
        control.Restore(new(200, 0, 1, 2, 4, 0, tier));
        control.Cancel();
        Assert.False(control.VisibleCharge);
        Assert.False(control.Step(false, false, false, true, true, false, 32).StoredSound);
    }

    [Fact]
    public void EquippedArmChargeAndFiringMarkerMatchTheRetainedOriginalStates()
    {
        string[] lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x3-buster-charge.csv"));
        var columns = lines[0].Split(',').Select((name, index) => (name, index)).ToDictionary(x => x.name, x => x.index);
        int N(string[] row, string name) => int.Parse(row[columns[name]], CultureInfo.InvariantCulture);
        int compared = 0, emitted = 0;
        foreach (var group in lines.Skip(1).Select(line => line.Split(',')).Where(row => N(row, "armor") == 2).GroupBy(row => row[0]))
        {
            var model = new X3BusterChargeControl();
            var firing = new X3ArmFiringControl();
            bool lastHeld = false;
            foreach (var row in group)
            {
                bool held = N(row, "held") != 0, pressed = held && !lastHeld;
                var result = model.Step(held, pressed, N(row, "before_7d") != 0 || N(row, "before_6e") != 0, true, true, firing.Active);
                if (result.ArmRequest != 0)
                    firing.Begin(result.ArmRequest == 2, false);
                var action = firing.Step(pressed, false, true);
                if (action.Emit != 0)
                {
                    Assert.Equal(1, action.Emit);
                    model.ConsumeStored(false);
                    emitted++;
                }
                var expected = new X3BusterChargeControl.State((byte) N(row, "counter"), (byte) N(row, "phase"),
                    (byte) N(row, "palette_level"), (byte) N(row, "palette_timer"), (byte) N(row, "palette"),
                    (byte) N(row, "stored_first"), (byte) N(row, "stored_second"));
                Assert.True(expected == model.Snapshot, $"{group.Key}/{N(row, "step")}: expected {expected}, actual {model.Snapshot}");
                lastHeld = held;
                compared++;
            }
        }
        Assert.Equal(605, compared);
        Assert.Equal(2, emitted);
    }
    [Fact]
    public void CaptureFingerprintsAndEquippedArmExperimentCasesStayExplicit()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor");
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "x3-buster-input-captures.json")));
        foreach (var trace in manifest.RootElement.GetProperty("traces").EnumerateArray())
        {
            string path = Path.Combine(root, trace.GetProperty("trace").GetString()!);
            Assert.Equal(trace.GetProperty("traceSha256").GetString(), Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path))));
            Assert.Equal(trace.GetProperty("rows").GetInt32(), File.ReadLines(path).Count() - 1);
        }
        var rows = File.ReadLines(Path.Combine(root, "x3-buster-charge.csv")).Skip(1).Select(line => line.Split(','));
        foreach (var row in rows)
            Assert.Equal(row[0].StartsWith("arms", StringComparison.Ordinal) ? "2" : "0", row[5]);
    }

    [Fact]
    public void BuiltInAndAssetX3ProfilesDeclareTheOriginalCounterThresholds()
    {
        Assert.Equal(20, BusterProfile.X3.MinimumChargeFrames);
        Assert.Equal(80, BusterProfile.X3.FullChargeFrames);
        using var asset = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x3-buster-profile.json")));
        Assert.Equal(20, asset.RootElement.GetProperty("minimumChargeFrames").GetInt32());
        Assert.Equal(80, asset.RootElement.GetProperty("fullChargeFrames").GetInt32());
    }
    [Fact]
    public void BasicChargeAndPaletteStatesMatchEveryOriginalBoundaryCaptureUpdate()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x3-buster-charge.csv");
        var lines = File.ReadAllLines(path);
        var columns = lines[0].Split(',').Select((name, index) => (name, index)).ToDictionary(x => x.name, x => x.index);
        int N(string[] row, string name) => int.Parse(row[columns[name]], CultureInfo.InvariantCulture);
        var groups = lines.Skip(1).Select(line => line.Split(',')).Where(row => N(row, "armor") == 0).GroupBy(row => row[0]);
        int compared = 0, fired = 0;
        foreach (var group in groups)
        {
            var model = new X3BusterChargeControl();
            bool priorHeld = false;
            var priorWeapons = new HashSet<string>();
            foreach (var row in group)
            {
                bool held = N(row, "held") != 0;
                bool frozen = N(row, "before_7d") != 0 || N(row, "before_6e") != 0 || N(row, "before_a3") == 0x8E;
                var result = model.Step(held, held && !priorHeld, frozen, true);
                var expected = new X3BusterChargeControl.State((byte) N(row, "counter"), (byte) N(row, "phase"),
                    (byte) N(row, "palette_level"), (byte) N(row, "palette_timer"), (byte) N(row, "palette"));
                Assert.True(expected == model.Snapshot, $"{group.Key} step {N(row, "step")}: expected {expected}, actual {model.Snapshot}");
                var weapons = row[columns["weapons"]].Split('|', StringSplitOptions.RemoveEmptyEntries).ToHashSet();
                var created = weapons.Except(priorWeapons).ToArray();
                if (created.Length == 0)
                    Assert.Null(result.Shot);
                else
                {
                    string createdWeapon = Assert.Single(created);
                    var kind = createdWeapon.Split(':')[1] switch
                    {
                        "0" => PlayerWeaponKind.Lemon,
                        "1" => PlayerWeaponKind.SemiCharged,
                        "3" => PlayerWeaponKind.Charged,
                        _ => throw new InvalidDataException(createdWeapon)
                    };
                    Assert.Equal(kind, result.Shot);
                    fired++;
                }
                var restored = new X3BusterChargeControl();
                restored.Restore(JsonSerializer.Deserialize<X3BusterChargeControl.State>(JsonSerializer.Serialize(model.Snapshot)));
                Assert.Equal(model.Snapshot, restored.Snapshot);
                model = restored;
                priorWeapons = weapons;
                priorHeld = held;
                compared++;
            }
        }
        Assert.Equal(957, compared);
        Assert.Equal(15, fired);
    }

    [Theory]
    [InlineData(20, null)]
    [InlineData(21, PlayerWeaponKind.SemiCharged)]
    [InlineData(80, PlayerWeaponKind.SemiCharged)]
    [InlineData(81, PlayerWeaponKind.Charged)]
    public void ReleaseClassificationUsesNativeHeldDurationInsteadOfTheShotAnimation(int heldFrames, PlayerWeaponKind? expected)
    {
        var model = new X3BusterChargeControl();
        for (int frame = 0; frame < heldFrames; frame++)
            model.Step(true, frame == 0, false, true);
        Assert.Equal(expected, model.Step(false, false, false, true).Shot);
    }

    [Fact]
    public void ChargedProjectileFreezesChargeDispatchWhilePaletteKeepsAdvancing()
    {
        var model = new X3BusterChargeControl();
        model.Restore(new(80, 6, 2, 1, 0));
        Assert.Null(model.Step(true, false, true, true).Shot);
        Assert.Equal(new X3BusterChargeControl.State(80, 6, 2, 2, 2), model.Snapshot);
    }

    [Fact]
    public void RejectedReleaseClearsChargeWithoutProducingADeferredShot()
    {
        var model = new X3BusterChargeControl();
        model.Restore(new(80, 6, 2, 1, 0));
        var result = model.Step(false, false, false, false);
        Assert.Null(result.Shot);
        Assert.True(result.StopSound);
        Assert.False(model.Charging);
        Assert.Null(model.Step(false, false, false, true).Shot);
    }

    [Fact]
    public void LongBasicHoldRetainsFullChargeAcrossNativeByteOverflow()
    {
        var model = new X3BusterChargeControl();
        for (int frame = 0; frame < 300; frame++)
            model.Step(true, frame == 0, false, true);
        Assert.Equal((byte) 43, model.Snapshot.Counter);
        Assert.Equal(6, model.Snapshot.Phase);
        Assert.Equal(PlayerWeaponKind.Charged, model.Step(false, false, false, true).Shot);
    }

    [Fact]
    public void InvalidSnapshotIsRejectedBeforeMutatingTheController()
    {
        var model = new X3BusterChargeControl();
        model.Step(true, true, false, true);
        var before = model.Snapshot;
        Assert.Throws<ArgumentException>(() => model.Restore(new(0, 8, 0, 0, 0)));
        Assert.Throws<ArgumentException>(() => model.Restore(new(20, 2, 0, 0, 0)));
        Assert.Throws<ArgumentException>(() => model.Restore(new(80, 4, 4, 4, 0)));
        Assert.Equal(before, model.Snapshot);
    }
}
