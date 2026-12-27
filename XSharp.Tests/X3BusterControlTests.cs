using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X3BusterControlTests
{
    private static Vector Position(int x, int y)
    {
        return new(FixedSingle.FromRawValue(x << 8), FixedSingle.FromRawValue(y << 8));
    }

    [Fact]
    public void ChargedReservationAndRetirementAreHiddenWithoutLosingTheFinalFlightPattern()
    {
        var shot = new X3BusterControl();
        shot.Initialize(3, true, (128, 96));
        Assert.True(shot.Alive);
        Assert.False(shot.DrawRequested);
        Assert.Equal(0, shot.OriginalState.AnimationScript);
        for (int i = 0; i < 6; i++)
        {
            shot.Step((128, 96), 34, 0, 0);
            Assert.True(shot.DrawRequested);
        }
        shot.Step((128, 96), 34, 512, 0);
        Assert.True(shot.Alive);
        Assert.False(shot.DrawRequested);
        Assert.False(shot.CanDamage);
        Assert.True(shot.OriginalState is { Routine: 8, State: 4, AnimationScript: > 0 });
        shot.Step((128, 96), 34, 512, 0);
        Assert.False(shot.Alive);
    }

    [Fact]
    public void IndependentCaptureRetainsItsRevisionAndTraceFingerprint()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor");
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "x3-basic-buster-capture.json")));
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", manifest.RootElement.GetProperty("romSha1").GetString());
        byte[] data = File.ReadAllBytes(Path.Combine(root, manifest.RootElement.GetProperty("trace").GetString()!));
        Assert.Equal(manifest.RootElement.GetProperty("traceSha256").GetString(), Convert.ToHexStringLower(SHA256.HashData(data)));
        Assert.Equal(158, manifest.RootElement.GetProperty("rows").GetInt32());
    }

    [Fact]
    public void FactoryCanInspectGeometryBeforeSpawnInitialization()
    {
        var model = new X3BusterControl();
        Assert.Equal(new Box((0, 0), (-4, -4), (4, 4)), model.Hitbox);
        Assert.False(model.CanDamage);
        Assert.False(model.Alive);
    }

    [Theory]
    [InlineData("x3-basic-buster.csv", 158)]
    [InlineData("x3-dash-buster.csv", 30)]
    public void FlightAndAnimationMatchOriginalX3BasicBusterCapture(string file, int count)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", file);
        string[] lines = File.ReadAllLines(path);
        var columns = lines[0].Split(',').Select((name, index) => (name, index)).ToDictionary(x => x.name, x => x.index);
        int I(string[] row, string name) => int.Parse(row[columns[name]], CultureInfo.InvariantCulture);
        var rows = lines.Skip(1).Select(line => line.Split(',')).ToArray();
        int compared = 0;
        foreach (var group in rows.GroupBy(row => (row[0], I(row, "slot"), I(row, "id"))))
        {
            var model = new X3BusterControl();
            bool first = true;
            foreach (string[] row in group)
            {
                byte id = (byte) I(row, "id");
                int frame = I(row, "frame");
                var parent = Position(I(row, "player_x"), I(row, "player_y"));
                if (first)
                {
                    model.Initialize(id, true, Position(I(row, "x"), I(row, "y")));
                    Assert.True(X3BusterControl.TryGunOrigin(parent, (byte) I(row, "player_image"), true, out var gun));
                    Assert.Equal(I(row, "x") >> 8, gun.X.Floor());
                    Assert.Equal(I(row, "y") >> 8, gun.Y.Floor());
                }
                else
                    model.Step(parent, (byte) I(row, "player_image"), I(row, "camera_x"), I(row, "camera_y"));
                Assert.True(Position(I(row, "x"), I(row, "y")) == model.Origin, $"{group.Key} frame {frame}: {model.Origin}");
                var actual = model.OriginalState;
                Assert.Equal(I(row, "routine"), actual.Routine);
                Assert.Equal(I(row, "state"), actual.State);
                Assert.Equal(I(row, "substate"), actual.Substate);
                // Full-charge initialization leaves velocity, image and collision fields from the old slot.
                if (!(first && id == 3))
                {
                    Assert.Equal(I(row, "vx"), model.Velocity.X.RawValue >> 8);
                    Assert.Equal(-I(row, "vy"), model.Velocity.Y.RawValue >> 8);
                    Assert.Equal(I(row, "flags"), actual.AnimationFlags);
                    Assert.Equal(I(row, "frame_id") & 127, actual.AnimationFrame);
                    Assert.Equal(I(row, "remaining"), actual.AnimationRemaining);
                    Assert.Equal(I(row, "script"), actual.AnimationScript);
                }
                if (!first)
                    Assert.Equal(I(row, "hitbox"), actual.HitboxAddress);
                Assert.Equal(I(row, "damage_flags") == 0 && model.Alive, actual.CanDamage);
                first = false;
                compared++;
            }
        }
        Assert.Equal(count, compared);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NormalAccelerationIsAppliedBeforeDisplacementAndStoredVelocityClamp(bool right)
    {
        var model = new X3BusterControl();
        model.Initialize(0, right, (128.5, 100));
        for (int i = 0; i < 8; i++)
            model.Step((128, 100), 49, 0, 0);
        var before = model.Origin;
        model.Step((128, 100), 49, 0, 0);
        Assert.Equal((FixedSingle) (right ? 6.25 : -6.25), model.Origin.X - before.X);
        Assert.Equal((FixedSingle) (right ? 6 : -6), model.Velocity.X);
    }

    [Theory]
    [InlineData((byte) 1, false)]
    [InlineData((byte) 3, true)]
    public void PreparationRetainsSlotFractionsAndOnlyFullChargeFollowsVerticalPlayerMotion(byte id, bool followsY)
    {
        var model = new X3BusterControl();
        model.Initialize(id, true, (114.5, 96.25));
        model.Step((102.75, 104.75), 49, 0, 0);
        Assert.Equal((FixedSingle) 116.5, model.Origin.X);
        Assert.Equal((FixedSingle) (followsY ? 100.25 : 96.25), model.Origin.Y);
    }

    [Theory]
    [InlineData((byte) 0)]
    [InlineData((byte) 1)]
    [InlineData((byte) 3)]
    [InlineData((byte) 6)]
    public void ControllerSerializationResumesTheSameNativeUpdates(byte id)
    {
        var original = new X3BusterControl();
        original.Initialize(id, false, (200.5, 100.25));
        original.Step((215, 104), 49, 0, 0);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(original);
        stream.Position = 0;
        var restored = (X3BusterControl) serializer.ReadObject();
        for (int i = 0; i < 30; i++)
        {
            original.Step((215, 104), 49, 0, 0);
            restored.Step((215, 104), 49, 0, 0);
            Assert.Equal(original.Origin, restored.Origin);
            Assert.Equal(original.Velocity, restored.Velocity);
            Assert.Equal(original.OriginalState, restored.OriginalState);
            Assert.Equal(original.Hitbox, restored.Hitbox);
        }
    }

    [Fact]
    public void NormalReflectionInitializesWithoutDisplacementThenMovesUpAtThreePixels()
    {
        var model = new X3BusterControl();
        model.Initialize(0, true, (100, 100));
        model.Step((0, 0), 49, 0, 0);
        var before = model.Origin;
        var vx = model.Velocity.X;
        Assert.True(model.Reflect());
        model.Step((0, 0), 49, 0, 0);
        Assert.Equal(before, model.Origin);
        Assert.False(model.Reflect());
        Assert.Equal(new Vector(-vx, -3), model.Velocity);
        model.Step((0, 0), 49, 0, 0);
        Assert.Equal(before + new Vector(-vx, -3), model.Origin);
    }

    [Fact]
    public void DashLemonReflectionAppliesNativeQuarterPixelGravityBeforeMovement()
    {
        var model = new X3BusterControl();
        model.Initialize(6, true, (200, 100));
        Assert.True(model.Reflect());
        model.Step((0, 0), 49, 0, 0);
        Assert.Equal(new Vector(200, 100), model.Origin);
        model.Step((0, 0), 49, 0, 0);
        Assert.Equal(new Vector(194, 97.25), model.Origin);
        Assert.Equal(new Vector(-6, -2.75), model.Velocity);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FullChargeRetainsFlightHitboxThroughAllNonlethalImpactCells(bool right)
    {
        var shot = new X3BusterControl();
        shot.Initialize(3, right, (128.5, 96.25));
        int sign = right ? 1 : -1;
        // Image 49 places the muzzle at (+/-14, -4). Flight initializes
        // on the fourth update and advances eight pixels on each later visit.
        for (int i = 0; i < 6; i++)
        {
            shot.Step((128, 100), 49, 0, 0);
            int distance = 14 + System.Math.Max(i - 3, 0) * 8;
            Assert.Equal(new Vector(128.5 + sign * distance, 96.25), shot.Origin);
            Assert.True(shot.CanDamage);
            Assert.Equal(0xB867, shot.OriginalState.HitboxAddress);
        }

        shot.Hit(false, (128 + sign * 42, 96));
        Assert.True(shot.OriginalState is { Routine: 8, State: 0, HitboxAddress: 0xB867 });
        // The impact script's low flag bit is set in all three cells.
        // It does not select a replacement collision box in routine 8.
        for (int i = 0; i < 6; i++)
        {
            shot.Step((128, 100), 49, 0, 0);
            var state = shot.OriginalState;
            Assert.True(shot.DrawRequested);
            Assert.False(shot.CanDamage);
            Assert.Equal(new Vector(128.5 + sign * 42, 96.25), shot.Origin);
            Assert.Equal(0xD3BB + 3 * (i / 2), state.AnimationScript);
            Assert.Equal(i < 4 ? 1 : 0x81, state.AnimationFlags);
            Assert.Equal(2 - i % 2, state.AnimationRemaining);
            Assert.Equal(0xB867, state.HitboxAddress);
        }
        shot.Step((128, 100), 49, 0, 0);
        Assert.False(shot.Alive);
    }

    [Theory]
    [InlineData((byte) 1)]
    [InlineData((byte) 3)]
    public void LethalHitContinuesFlightAndNonlethalHitFinishesItsOwnAnimation(byte id)
    {
        var model = new X3BusterControl();
        model.Initialize(id, true, (100.5, 100.25));
        for (int i = 0; i < 11; i++)
            model.Step((86, 104), 49, 0, 0);
        model.Hit(true, (140, 100));
        model.Step((86, 104), 49, 0, 0);
        Assert.True(model.CanDamage);
        Assert.Equal(2, model.OriginalState.Routine);
        model.Hit(false, (150, 101));
        model.Step((86, 104), 49, 0, 0);
        Assert.Equal(new Vector(150.5, 101.25), model.Origin);
        Assert.False(model.CanDamage);
        for (int i = 0; i < 30; i++)
            model.Step((86, 104), 49, 0, 0);
        Assert.False(model.Alive);
    }

    [Theory]
    [InlineData((byte) 1)]
    [InlineData((byte) 3)]
    public void ChargedReflectionExpandsWithoutFurtherMovementOrDamage(byte id)
    {
        var model = new X3BusterControl();
        model.Initialize(id, true, (100.5, 100.25));
        model.Step((86, 104), 49, 0, 0);
        Assert.True(model.Reflect());
        Vector origin = model.Origin;
        for (int frame = 0; frame < 30; frame++)
        {
            model.Step((86, 104), 49, 0, 0);
            Assert.Equal(origin, model.Origin);
            Assert.False(model.CanDamage);
        }
        Assert.False(model.Alive);
    }

    [Theory]
    [InlineData((byte) 0)]
    [InlineData((byte) 99)]
    [InlineData((byte) 127)]
    public void ImagesWithoutANativeGunEntryRejectPlacement(byte image)
    {
        Assert.False(X3BusterControl.TryGunOrigin((0, 0), image, true, out _));
    }

    [Fact]
    public void NativeImpactUsesHalfTheInclusiveOverlapAndSharedIntegerEdges()
    {
        Box enemy = new((128.5, 100.25), (-20, -13), (20, 13));
        Box shot = new((157.75, 100), (-13, -9), (13, 9));
        Assert.Equal(new Vector(146, 100), X3BusterControl.ContactPoint(enemy, shot, (160.5, 100)));
        Box edge = new((152.75, 100), (-4, -4), (4, 4));
        Assert.True(X3BusterControl.Intersects(enemy, edge));
        Assert.False(X3BusterControl.Intersects(enemy, edge + (1, 0)));
    }
}
