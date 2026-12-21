using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ArmBusterTests
{
    [Fact]
    public void SecondArmRequestStartsChargingBeforeTheProjectileFreezesTheCounter()
    {
        var charge = new XSharp.Engine.Players.X2BusterChargeControl();
        charge.Restore(new(200, 0, 1, 2, 12, SecondStored: 2));
        Assert.Equal(2, charge.Step(true, true, false, true, arms: true).ArmRequest);
        Assert.Equal(2, charge.Snapshot.Phase);
        Assert.Equal(0, charge.Snapshot.Counter);
        for (int i = 1; i <= 9; i++)
        {
            charge.Step(true, false, false, true, arms: true, firing: true);
            Assert.Equal(i, charge.Snapshot.Counter);
        }
        Assert.Equal(2, charge.ConsumeStored(true));
        charge.Step(true, false, true, true, arms: true, firing: true);
        Assert.Equal(9, charge.Snapshot.Counter);
    }

    private static Vector Position(int x, int y)
    {
        return new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    }

    [Fact]
    public void NativePurpleCoreSatellitesAndDrainMatchAllCapturedWeaponRows()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor");
        byte[] bytes = File.ReadAllBytes(Path.Combine(root, "x2-arm-buster.csv"));
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "x2-arm-buster-capture.json")));
        Assert.Equal(receipt.RootElement.GetProperty("traceSha256").GetString(), Convert.ToHexStringLower(SHA256.HashData(bytes)));
        var source = File.ReadLines(Path.Combine(root, "x2-arm-buster.csv")).Skip(1).Select(s => s.Split(',')).Where(r => r[5] == "29");
        int compared = 0;
        foreach (var sample in source.GroupBy(row => row[0]))
        {
            var models = new Dictionary<int, X2ArmBusterControl>();
            foreach (var update in sample.GroupBy(row => int.Parse(row[1], CultureInfo.InvariantCulture)))
            {
                var rows = update.ToDictionary(row => int.Parse(row[6], CultureInfo.InvariantCulture));
                var any = rows.Values.First();
                int cameraX = int.Parse(any[30]), cameraY = int.Parse(any[31]);
                for (int variant = 0; variant <= 2; variant++)
                {
                    bool exists = models.TryGetValue(variant, out var control);
                    if (!exists && rows.TryGetValue(variant, out var first))
                    {
                        control = new();
                        models.Add(variant, control);
                        if (variant == 0)
                            control.InitializeCore(true, Position(int.Parse(first[10]), int.Parse(first[11])), cameraX, cameraY);
                        else
                            control.InitializeSatellite((byte) variant, true, models[0].Origin.RoundToFloor(), cameraX, cameraY);
                    }
                    else if (exists)
                        control!.Step(cameraX, cameraY, models[0]);
                    if (!rows.TryGetValue(variant, out var row))
                    {
                        Assert.False(control?.Alive ?? false);
                        continue;
                    }
                    int N(int i) => int.Parse(row[i], CultureInfo.InvariantCulture);
                    Assert.Equal(0, N(3));
                    Assert.True(control!.Alive);
                    var state = control.OriginalState;
                    Assert.Equal(Position(N(10), N(11)), control.Origin);
                    Assert.Equal(Position(N(12), -N(13)), control.Velocity);
                    Assert.Equal(N(7), state.Routine);
                    Assert.Equal(N(8), state.State);
                    Assert.Equal(N(16), state.AnimationRemaining);
                    Assert.Equal(N(15), state.AnimationFlags);
                    Assert.Equal(N(17) & 127, state.AnimationFrame);
                    Assert.Equal(N(18), state.AnimationScript);
                    Assert.Equal(N(20), state.DamageFlags);
                    var raw = Convert.FromHexString(row[32]);
                    Assert.Equal(raw[18], state.RenderClass);
                    Assert.Equal(raw[55], state.PatternIndex);
                    Assert.Equal(raw[56], state.PatternTimer);
                    Assert.Equal(raw[61], state.TrailIndex);
                    compared++;
                }
            }
        }
        Assert.Equal(292, compared);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void GunOffsetsIncludeSecondAirPoseAndRetainFractionsWithoutMirroringTheOrbit(bool right)
    {
        var gun = X2ArmBusterControl.GunOrigin((100.75, 200.5), 132, right, Position(37, 91));
        Assert.Equal(Position((100 + (right ? 24 : -24)) * 256 + 37, 197 * 256 + 91), gun);
        var child = new X2ArmBusterControl();
        child.InitializeSatellite(1, right, gun, 0, 100);
        Assert.Equal(gun + new Vector(8, -21), child.Origin);
        Assert.Equal(Position(-1024, 256), child.Velocity);
        Assert.Throws<ArgumentOutOfRangeException>(() => X2ArmBusterControl.GunOrigin(default, 146, true));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2ArmBusterControl.GunOrigin(default, 131, true));
    }

    [Fact]
    public void RootCapsStoredSpeedAfterMovementAndUsesSeparateLethalNonlethalAndReflectionPaths()
    {
        var root = new X2ArmBusterControl();
        root.InitializeCore(true, (64, 100), 0, 0);
        for (int i = 0; i < 24; i++)
            root.Step(0, 0);
        Assert.Equal((FixedSingle) 8, root.Velocity.X);
        var before = root.Origin;
        root.Step(0, 0);
        Assert.Equal(before + new Vector(8.25, 0), root.Origin);
        Assert.Equal((FixedSingle) 8, root.Velocity.X);
        root.Hit(true);
        Assert.False(root.CanDamage);
        root.Step(0, 0);
        Assert.True(root.CanDamage);
        Assert.Equal(2, root.OriginalState.Routine);
        root.Reflect();
        Assert.False(root.CanDamage);
        for (int i = 0; i < 10; i++)
            root.Step(0, 0);
        Assert.Equal(10, root.OriginalState.Routine);
        root.Step(0, 0);
        Assert.False(root.Alive);
        root.InitializeCore(true, (64, 100), 0, 0);
        root.Hit(false);
        root.Step(0, 0);
        Assert.Equal(10, root.OriginalState.Routine);
        root.Step(0, 0);
        Assert.False(root.Alive);
    }

    [Fact]
    public void SatelliteReflectionDrainsThirtyFollowingUpdatesAndSnapshotRetainsThePatternClock()
    {
        var core = new X2ArmBusterControl();
        core.InitializeCore(false, (180.5, 100.25), 0, 0);
        var child = new X2ArmBusterControl();
        child.InitializeSatellite(2, false, (180.125, 100.75), 0, 0);
        for (int i = 0; i < 8; i++)
        {
            core.Step(0, 0);
            child.Step(0, 0, core);
        }
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(child);
        stream.Position = 0;
        var clone = (X2ArmBusterControl) serializer.ReadObject();
        for (int i = 0; i < 4; i++)
        {
            core.Step(0, 0);
            child.Step(0, 0, core);
            clone.Step(0, 0, core);
            Assert.Equal(child.Origin, clone.Origin);
            Assert.Equal(child.Velocity, clone.Velocity);
            Assert.Equal(child.OriginalState, clone.OriginalState);
        }
        child.Reflect();
        child.Step(0, 0, core);
        Assert.Equal(10, child.OriginalState.Routine);
        child.Step(0, 0, core);
        Assert.Equal(30, child.OriginalState.PatternTimer);
        Assert.False(child.CanDamage);
        for (int i = 0; i < 29; i++)
        {
            child.Step(0, 0, core);
            Assert.True(child.Alive);
        }
        child.Step(0, 0, core);
        Assert.False(child.Alive);
    }

    [Theory]
    [InlineData((byte) 1)]
    [InlineData((byte) 3)]
    public void FirstShotPreparationTracksHorizontalMotionOnly(byte id)
    {
        var model = new X2BusterControl();
        model.Initialize(id, 82, true, (152.25, 940.5));
        model.Step((140.75, 930.25), 0, 784);
        Assert.Equal((FixedSingle) 164.25, model.Origin.X);
        Assert.Equal((FixedSingle) 940.5, model.Origin.Y);
    }

    [Theory]
    [InlineData((byte) 1)]
    [InlineData((byte) 3)]
    public void FirstChargedShotReflectionUsesAnAnchoredBurstAndNeverContinuesFlight(byte id)
    {
        var model = new X2BusterControl();
        model.Initialize(id, 82, true, (128.5, 100.25));
        model.Step((128, 100), 0, 0);
        Assert.True(model.Reflect((140.75, 90.875)));
        model.Step((128, 100), 0, 0);
        var origin = model.Origin;
        Assert.Equal((FixedSingle) 140.5, origin.X);
        Assert.Equal((FixedSingle) 90.25, origin.Y);
        Assert.False(model.CanDamage);
        Assert.Equal(4, model.OriginalState.Routine);
        for (int i = 0; i < 30; i++)
        {
            model.Step((128, 100), 0, 0);
            Assert.Equal(origin, model.Origin);
            Assert.False(model.CanDamage);
        }
        Assert.False(model.Alive);
    }

    [Fact]
    public void UnspentSatelliteCanSeverSupportWhileItsTrailIsRetiring()
    {
        // Moth: child 1 leaves the screen, then the next hanging support
        // enters its hitbox while the trail is still in the weapon pool.
        var child = new X2ArmBusterControl();
        child.InitializeSatellite(1, true, (934, 835), 654, 682);
        child.Step(658, 682);
        Assert.Equal(10, child.OriginalState.Routine);
        child.Step(661, 682);
        for (int n = 0; n < 6; n++)
            child.Step(682, 682);
        Assert.True(child.CanDamage);
        Assert.Equal(24, child.OriginalState.PatternTimer);
        child.Hit(true);
        Assert.Equal(6, child.OriginalState.Routine);
        Assert.False(child.CanDamage);
        child.Step(686, 682);
        Assert.Equal(10, child.OriginalState.Routine);
        Assert.Equal(0, child.OriginalState.State);
        Assert.Equal(new Vector(942, 814), child.Origin);
        child.Step(690, 682);
        Assert.Equal(30, child.OriginalState.PatternTimer);
        for (int n = 0; n < 30; n++)
            child.Step(697, 661);
        Assert.False(child.Alive);
        Assert.False(child.CanDamage);
    }

    [Fact]
    public void DetachedSatelliteRetainsVerticalSpeedButMovesOnlyHorizontally()
    {
        var child = new X2ArmBusterControl();
        child.InitializeSatellite(2, false, (128, 100), 0, 0);
        var initial = child.Origin;
        var initialVy = child.Velocity.Y;
        child.Step(0, 0);
        Assert.Equal(initial, child.Origin);
        Assert.Equal(2, child.OriginalState.State);
        child.Step(0, 0);
        Assert.Equal(initial - new Vector(8, 0), child.Origin);
        Assert.Equal(initialVy, child.Velocity.Y);
    }
}
