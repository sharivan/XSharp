using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ArmOrbTests
{
    [Theory]
    [InlineData(2)]
    [InlineData(6)]
    public void TheLastMovingOrbiterStillUsesTheListWrittenBeforeDrain(byte queue)
    {
        var shot = default(X3ArmOrbState) with
        {
            Routine = 10, State = 0, Variant = 2, Sheet = 58, AnimationFrame = 7, RenderClass = queue
        };
        Assert.Equal(7, XSharp.Engine.Entities.Weapons.X3ArmOrbWeapon.NativePresentationImage(shot));
        Assert.Equal(-1, XSharp.Engine.Entities.Weapons.X3ArmOrbWeapon.NativePresentationImage(shot with { State = 1 }));
    }

    [Fact]
    public void NativePresentationHidesTheCarrierAndDrainedOrbitersAndReadsTheFusionClock()
    {
        var state = default(X3ArmOrbState) with
        {
            Routine = 2,
            Sheet = 58,
            RenderClass = 12
        };
        Assert.Equal(-1, XSharp.Engine.Entities.Weapons.X3ArmOrbWeapon.NativePresentationImage(state));
        for (byte variant = 1; variant <= 3; variant++)
        {
            var orb = state with
            {
                Variant = variant,
                AnimationFrame = 7
            };
            Assert.Equal(5 + variant, XSharp.Engine.Entities.Weapons.X3ArmOrbWeapon.NativePresentationImage(orb));
            Assert.Equal(-1, XSharp.Engine.Entities.Weapons.X3ArmOrbWeapon.NativePresentationImage(orb with
            {
                Routine = 10
            }));
            Assert.Null(XSharp.Engine.Entities.Weapons.X3ArmOrbWeapon.NativePresentationImage(orb with
            {
                Routine = 4
            }));
        }
        for (byte image = 0; image < 6; image++)
            Assert.Equal(image, XSharp.Engine.Entities.Weapons.X3ArmOrbWeapon.NativePresentationImage(
                state with
                {
                    State = 1,
                    Sheet = 84,
                    AnimationFrame = image
                }));
        Assert.Null(XSharp.Engine.Entities.Weapons.X3ArmOrbWeapon.NativePresentationImage(state with
        {
            Routine = 4,
            State = 1
        }));
    }

    [Fact]
    public void MaxChargePaletteProjectsNativeColorsIntoTheAuthoredAtlasIndexOrder()
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "Armor", "x3-arm-weapon-sprites.json")));
        Assert.False(receipt.RootElement.GetProperty("flyingCoreVisible").GetBoolean());
        Assert.Equal(9, receipt.RootElement.GetProperty("frames").GetArrayLength());
        Assert.Equal(receipt.RootElement.GetProperty("pngSha256").GetString(),
            Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,
                "Fixtures", "Armor", "x3-arm-native.png")))).ToLowerInvariant());
        var normal = Convert.FromHexString(receipt.RootElement.GetProperty("normalPlayerPaletteBytes").GetString()!);
        var max = Convert.FromHexString(receipt.RootElement.GetProperty("maxChargePaletteBytes").GetString()!);
        XSharp.Graphics.Color Color(byte[] data, int index)
        {
            int value = data[index * 2] | data[index * 2 + 1] << 8;
            return new((value & 31) * 8, (value >> 5 & 31) * 8, (value >> 10 & 31) * 8, 255);
        }
        for (int atlas = 1; atlas < 16; atlas++)
        {
            int native = Enumerable.Range(1, 15).Single(index => Color(normal, index) == XSharp.Engine.Entities.Player.PALETTE[atlas]);
            Assert.Equal(Color(max, native), XSharp.Engine.Entities.Effects.ChargingEffect.CHARGE_LEVEL_4_PALETTE[atlas]);
        }
    }

    private static Vector Position(int x, int y)
    {
        return new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    }

    [Fact]
    public void EquippedArmCaptureRetainsItsRawFingerprintAndNativeSlotExtent()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor");
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "x3-arm-orbs-capture.json")));
        var data = manifest.RootElement;
        Assert.Equal(9, data.GetProperty("weaponSlots").GetInt32());
        Assert.Equal(2, data.GetProperty("armorBits").GetInt32());
        Assert.Equal(0, data.GetProperty("chipBits").GetInt32());
        Assert.Equal(data.GetProperty("traceSha256").GetString(), Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Path.Combine(root, "x3-arm-orbs.csv")))));
    }

    [Fact]
    public void FusionRequiresTheOriginalFullShotIdentityFlightStateAndContact()
    {
        var core = new X3ArmOrbControl();
        core.InitializeCore(true, (128, 100), 0, 0);
        var full = new X3BusterState(3, 2, 2, 1, true, 0, 0, 0, 0, 0);
        Box box = new((-5, 0), (-20, -16), (20, 16));
        Assert.True(core.CanFuse(full, (128, 100), box));
        Assert.False(core.CanFuse(full with
        {
            Id = 1
        }, (128, 100), box));
        Assert.False(core.CanFuse(full with
        {
            State = 0
        }, (128, 100), box));
        Assert.False(core.CanFuse(full with
        {
            Routine = 8
        }, (128, 100), box));
        Assert.False(core.CanFuse(full, (256, 100), box));
    }

    [Theory]
    [InlineData((byte) 1, false)]
    [InlineData((byte) 2, true)]
    [InlineData((byte) 3, true)]
    public void NonlethalCoreHitDetachesOnlyTheTwoSourceOrbiterVariants(byte variant, bool detached)
    {
        var core = new X3ArmOrbControl();
        core.InitializeCore(true, (128.5, 100), 0, 0);
        var child = new X3ArmOrbControl();
        child.InitializeOrbiter(variant, true, (128, 100), 0, 0);
        core.Hit(false);
        core.Step(0, 0);
        child.Step(0, 0, core);
        Assert.Equal(detached ? (byte) 2 : (byte) 0, child.OriginalState.State);
        Assert.Equal(detached ? (byte) 2 : (byte) 10, child.OriginalState.Routine);
        Assert.Equal(detached, child.CanDamage);
        if (detached)
        {
            Assert.Equal(new Vector(-2, 0), child.Velocity);
            child.Step(0, 0, core);
            Assert.Equal((FixedSingle) (-1.875), child.Velocity.X);
        }
    }

    [Theory]
    [InlineData((byte) 0, false)]
    [InlineData((byte) 2, true)]
    public void CrossShotSnapshotPreservesSignedAccelerationAndItsAnimation(byte variant, bool right)
    {
        var model = new X3CrossShotControl();
        model.Initialize(variant, right, (128.5, 100.25));
        model.Step(0, 0, 40);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(model);
        stream.Position = 0;
        var restored = (X3CrossShotControl) serializer.ReadObject();
        for (byte counter = 41; counter < 60; counter++)
        {
            model.Step(0, 0, counter);
            restored.Step(0, 0, counter);
            Assert.Equal(model.Origin, restored.Origin);
            Assert.Equal(model.Velocity, restored.Velocity);
            Assert.Equal(model.OriginalState, restored.OriginalState);
        }
    }

    [Fact]
    public void CoreOrbitersFusionAndDrainLifetimeMatchOriginalEquippedArmStates()
    {
        string[] lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x3-arm-orbs.csv"));
        var columns = lines[0].Split(',').Select((name, index) => (name, index)).ToDictionary(x => x.name, x => x.index);
        int N(string[] row, string name) => int.Parse(row[columns[name]], CultureInfo.InvariantCulture);
        int compared = 0, fusions = 0, emissions = 0;
        foreach (var group in lines.Skip(1).Select(line => line.Split(',')).GroupBy(row => row[0]))
        {
            var parts = new Dictionary<int, X3ArmOrbControl>();
            string[] previousFull = null!;
            foreach (var tick in group.GroupBy(row => N(row, "step")))
            {
                var expectedParts = tick.Where(row => N(row, "id") == 29).ToDictionary(row => N(row, "variant"));
                if (expectedParts.Count == 0 && parts.Count == 0)
                {
                    previousFull = tick.FirstOrDefault(row => N(row, "id") == 3)!;
                    continue;
                }
                foreach (int variant in new[] { 0, 3, 2, 1 })
                {
                    if (!parts.TryGetValue(variant, out var model))
                    {
                        var initial = expectedParts[variant];
                        model = new();
                        parts.Add(variant, model);
                        if (variant == 0)
                        {
                            var parent = Position(N(initial, "player_x"), N(initial, "player_y"));
                            Assert.True(X3BusterControl.TryGunOrigin(parent, (byte) N(initial, "player_image"), true, out var gun));
                            Assert.Equal(N(initial, "x") >> 8, gun.X.Floor());
                            Assert.Equal(N(initial, "y") >> 8, gun.Y.Floor());
                            model.InitializeCore(true, Position(N(initial, "x"), N(initial, "y")), N(initial, "camera_x"), N(initial, "camera_y"));
                        }
                        else
                        {
                            var core = parts[0].Origin;
                            model.InitializeOrbiter((byte) variant, true,
                                Position((core.X.Floor() << 8) | (N(initial, "x") & 255), (core.Y.Floor() << 8) | (N(initial, "y") & 255)),
                                N(initial, "camera_x"), N(initial, "camera_y"));
                        }
                    }
                    else
                    {
                        var source = tick.First();
                        X3BusterState? full = null;
                        Vector fullOrigin = default;
                        Box fullBox = default;
                        if (previousFull != null)
                        {
                            full = new(3, (byte) N(previousFull, "routine"), (byte) N(previousFull, "state"), (byte) N(previousFull, "substate"), true, 0, 0, 0, 0, 0);
                            fullOrigin = Position(N(previousFull, "x"), N(previousFull, "y"));
                            fullBox = new((-5, 0), (-20, -16), (20, 16)); // X3 basic full shot $06:B867, facing right.
                        }
                        model.Step(N(source, "camera_x"), N(source, "camera_y"), variant == 0 ? null : parts[0], full, fullOrigin, fullBox);
                    }
                    if (model.ConsumedFullShot)
                        fusions++;
                    if (model.EmittedCrossParts)
                        emissions++;
                    if (!expectedParts.TryGetValue(variant, out var row))
                    {
                        Assert.False(model.Alive);
                        continue;
                    }
                    Assert.True(model.Alive, $"{group.Key} step {tick.Key} variant {variant} unexpectedly dead");
                    Assert.True(Position(N(row, "x"), N(row, "y")) == model.Origin, $"{group.Key} step {tick.Key} variant {variant}: {model.Origin}");
                    Assert.Equal(Position(N(row, "vx"), -N(row, "vy")), model.Velocity);
                    var state = model.OriginalState;
                    byte[] bytes = Convert.FromHexString(row[columns["bytes"]]);
                    Assert.True(state.Routine == N(row, "routine") && state.State == N(row, "state") && state.Substate == N(row, "substate"), $"{group.Key}/{tick.Key}/{variant}: {state}");
                    Assert.Equal(bytes[0x12], state.RenderClass);
                    Assert.Equal(bytes[0x37], state.PatternIndex);
                    if (variant == 0)
                        Assert.Equal(bytes[0x38], state.AccelerationTimer);
                    else
                        Assert.Equal(bytes[0x38], state.PatternTimer);
                    Assert.Equal(bytes[0x30], state.DamageFlags);
                    Assert.Equal(N(row, "sheet"), state.Sheet);
                    // Core animation bytes are intentionally untouched until fusion/impact.
                    if (variant != 0 || state.State != 0)
                    {
                        Assert.Equal(N(row, "remaining"), state.AnimationRemaining);
                        Assert.Equal(N(row, "flags"), state.AnimationFlags);
                        Assert.Equal(N(row, "image") & 127, state.AnimationFrame);
                        Assert.Equal(N(row, "script"), state.AnimationScript);
                    }
                    compared++;
                }
                previousFull = tick.FirstOrDefault(row => N(row, "id") == 3)!;
            }
        }
        Assert.Equal(819, compared);
        Assert.Equal(1, fusions);
        Assert.Equal(1, emissions);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NativeCoreAccelerationAndOrbiterSerializationDoNotRequireDevices(bool right)
    {
        var core = new X3ArmOrbControl();
        core.InitializeCore(right, (128.5, 100), 0, 0);
        var orbiter = new X3ArmOrbControl();
        orbiter.InitializeOrbiter(2, right, (128, 100), 0, 0);
        for (int i = 0; i < 20; i++)
        {
            core.Step(0, 0);
            orbiter.Step(0, 0, core);
            using var stream = new MemoryStream();
            using var serializer = new BinarySerializer(stream);
            serializer.WriteObject(orbiter);
            stream.Position = 0;
            var restored = (X3ArmOrbControl) serializer.ReadObject();
            Assert.Equal(orbiter.Origin, restored.Origin);
            Assert.Equal(orbiter.OriginalState, restored.OriginalState);
            core.Step(0, 0);
            orbiter.Step(0, 0, core);
            restored.Step(0, 0, core);
            Assert.Equal(orbiter.Origin, restored.Origin);
            Assert.Equal(orbiter.OriginalState, restored.OriginalState);
        }
    }

    [Fact]
    public void AllFiveCrossPiecesMatchTheOriginalNineSlotWeaponPoolCapture()
    {
        string[] lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x3-arm-orbs.csv"));
        var columns = lines[0].Split(',').Select((name, index) => (name, index)).ToDictionary(x => x.name, x => x.index);
        int N(string[] row, string name) => int.Parse(row[columns[name]], CultureInfo.InvariantCulture);
        var groups = lines.Skip(1).Select(line => line.Split(',')).Where(row => N(row, "id") is 31 or 32)
            .GroupBy(row => N(row, "variant"));
        int compared = 0;
        foreach (var group in groups)
        {
            var model = new X3CrossShotControl();
            bool first = true;
            foreach (var row in group)
            {
                if (first)
                    model.Initialize((byte) group.Key, true, Position(N(row, "x"), N(row, "y")));
                else
                    model.Step(N(row, "camera_x"), N(row, "camera_y"), unchecked((byte) (38 + N(row, "step") + 1)));
                string context = $"cross step {N(row, "step")} variant {group.Key}";
                Assert.True(Position(N(row, "x"), N(row, "y")) == model.Origin, $"{context}: {model.Origin}");
                Assert.Equal(Position(N(row, "vx"), -N(row, "vy")), model.Velocity);
                var state = model.OriginalState;
                Assert.Equal(N(row, "routine"), state.Routine);
                Assert.Equal(N(row, "state"), state.State);
                Assert.Equal(N(row, "damage_flags"), state.DamageFlags);
                Assert.Equal(N(row, "timer"), state.Timer);
                Assert.Equal(N(row, "sheet"), state.Sheet);
                Assert.Equal(N(row, "remaining"), state.AnimationRemaining);
                Assert.Equal(N(row, "flags"), state.AnimationFlags);
                Assert.Equal(N(row, "image") & 127, state.AnimationFrame);
                Assert.Equal(N(row, "script"), state.AnimationScript);
                first = false;
                compared++;
            }
            // The retained rows include the entire ten-update trail-drain interval.
            model.Step(2560, 1024, 0);
            Assert.False(model.Alive);
        }
        Assert.Equal(325, compared);
    }
}
