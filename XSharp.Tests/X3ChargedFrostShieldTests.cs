using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ChargedFrostShieldTests
{
    private static readonly X3ChargedFrostShieldControl.Input Dry = new((100, 100), 13, true, 0, 0, 0);
    private static X3FrostShieldControl.Terrain Air(Vector p, Box _) => new(p, 0);
    private static X3FrostShieldControl.Terrain Floor(Vector p, Box _) => new(p, 4);
    private static X3ChargedFrostShieldControl Start(int? water = null)
    {
        var control = new X3ChargedFrostShieldControl();
        control.Begin((126.25, 94.5), true);
        var input = Dry with { WaterY = water };
        for (int i = 0; i < 10; i++) control.Step(input, Air);
        Assert.Equal(0, control.Phase);
        Assert.Equal(44, control.Image);
        Assert.Equal(2, control.Remaining);
        control.Step(input, Air);
        Assert.Equal(water <= 94 ? 6 : 2, control.Phase);
        Assert.Equal(water <= 94 ? 54 : 50, control.Image);
        for (int i = 0; i < 32; i++) control.Step(input, Air);
        Assert.False(control.CanDamage);
        control.Step(input, Air);
        Assert.False(control.CanDamage);
        return control;
    }

    [Theory]
    [InlineData(64, true)]
    [InlineData(160, false)]
    public void AttachmentPreservesSpeedWordsUntilTheWetSelector(int water, bool wet)
    {
        var carried = new X3ChargedFrostShieldControl();
        Vector residue = (-2.5, 1.125);
        carried.Begin((126.25, 94.5), true, false, residue);
        var input = Dry with { WaterY = water };
        for (int i = 0; i < 10; i++)
        {
            carried.Step(input, Air);
            Assert.Equal(residue, carried.Velocity);
        }
        var at = carried.Origin;
        carried.Step(input, Air);
        Assert.Equal(at, carried.Origin);
        Assert.Equal(wet ? 6 : 2, carried.Phase);
        Assert.Equal(wet ? Vector.NULL_VECTOR : residue, carried.Velocity);

        var child = new X3ChargedFrostShieldControl();
        child.Begin(at, false, true, residue);
        Assert.Equal(new Vector(-1, -3), child.Velocity);
    }

    [Theory]
    [InlineData(4, 0, true, 960)]
    [InlineData(11, 4095, true, 2096)]
    [InlineData(11, 4096, true, 512)]
    [InlineData(11, 4096, false, null)]
    [InlineData(5, 4096, true, null)]
    public void WaterThresholdUsesStageAndCamera(int stage, int scroll, bool enabled, int? expected)
        => Assert.Equal(expected, X3ChargedFrostShieldControl.WaterSurface(stage, scroll, enabled));

    [Fact]
    public void HeldShieldMirrorsTheGunAndReleasesOneChildAfter360Updates()
    {
        var shield = Start(95);
        Assert.Equal(4, shield.Phase);
        Assert.Equal(360, shield.Timer);
        for (int i = 1; i < 360; i++)
        {
            shield.Step(Dry with { Right = false }, Air);
            Assert.Equal(new Vector(74.25, 94.5), shield.Origin);
            Assert.True(shield.InterceptionRequested);
            Assert.True(shield.HoldArmRequested);
            Assert.False(shield.ChildRequested);
        }
        shield.Step(Dry, Air);
        Assert.True(shield.ChildRequested);
        Assert.Equal((byte)14, shield.FragmentImage);
        Assert.Equal((byte)0x2C, shield.SoundRequested);
        Assert.False(shield.HoldArmRequested);
        shield.Step(Dry with { HoldRemoval = true }, Air);
        Assert.False(shield.ChildRequested);
        Assert.Equal(0, shield.Phase);
        shield.Step(Dry, Air);
        Assert.True(shield.Alive);
        shield.Step(Dry, Air);
        Assert.False(shield.Alive);
    }

    [Fact]
    public void MissingArmPoseCancelsBeforeAndAfterFormationWithDifferentEffects()
    {
        var early = new X3ChargedFrostShieldControl();
        early.Begin((100, 100), true);
        early.Step(Dry with { Image = 0 }, Air);
        Assert.Equal(10, early.Routine);
        Assert.Null(early.FragmentImage);
        var shield = Start();
        shield.Step(Dry with { Image = 0 }, Air);
        Assert.Equal(10, shield.Routine);
        Assert.Equal((byte)14, shield.FragmentImage);
        Assert.False(shield.ChildRequested);
    }

    [Fact]
    public void WaterRiseStopsWhenTopCrossesSurfaceAndBobsOnGlobalClock()
    {
        var shield = Start(64);
        Assert.Equal(8, shield.Phase);
        var input = Dry with { WaterY = 64 };
        for (int i = 1; i <= 17; i++)
        {
            shield.Step(input, Air);
            Assert.Equal(-i * 16, shield.Velocity.Y.RawValue >> 8);
        }
        // At tick 17 the center is still 84.9375. Velocity is capped
        // before the acceleration update, so the next five steps each move 272/256.
        Assert.Equal(84.9375, (double)shield.Origin.Y);
        for (int i = 0; i < 5; i++)
        {
            shield.Step(input, Air);
            Assert.Equal(8, shield.Phase);
            Assert.Equal(-272, shield.Velocity.Y.RawValue >> 8);
        }
        Assert.Equal(79.625, (double)shield.Origin.Y);
        shield.Step(input, Air);
        Assert.Equal(10, shield.Phase);
        Assert.Equal(240, shield.Timer);
        for (int i = 1; i < 240; i++)
        {
            shield.Step(input with { GlobalFrame = i }, Air);
            int speed = ((i >> 5) & 3) switch { 1 => 32, 3 => -32, _ => 0 };
            Assert.Equal(speed, shield.Velocity.Y.RawValue >> 8);
        }
        shield.Step(input, Air);
        Assert.Equal((byte)17, shield.FragmentImage);
        Assert.Equal(10, shield.Routine);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ChildAcceleratesOnEighthGlobalTickAndBreaksAgainstWalls(bool right)
    {
        var child = new X3ChargedFrostShieldControl();
        child.Begin((100, 100), right, true);
        int sign = right ? 1 : -1;
        child.Step(Dry with { GlobalFrame = 7 }, Air);
        Assert.Equal(736, -(child.Velocity.Y.RawValue >> 8));
        Assert.Equal(sign, (int)child.Velocity.X);
        child.Step(Dry with { GlobalFrame = 8 }, Floor);
        Assert.Equal(100 + 2 * sign, (int)child.Origin.X);
        Assert.True(child.TrailRequested);
        Assert.Equal(3 * sign, (int)child.Velocity.X);
        child.Step(Dry, (p, _) => new(p, 3));
        Assert.False(child.TrailRequested);
        Assert.Equal(10, child.Routine);
        Assert.Equal((byte)14, child.FragmentImage);
    }

    [Theory]
    [InlineData(0, -1)] // The first overlapping non-destructible slot stops the scan.
    [InlineData(13, 3)] // Exempt projectile, continue.
    [InlineData(1, 2)]  // Consume exactly one projectile.
    public void InterceptionScansPriorArmPositionInSlotOrder(byte response, int expected)
    {
        var shield = Start();
        Box edge = new((140, 112), (-1, -1), (1, 1));
        Box outside = new((141, 112), (-1, -1), (1, 1));
        shield.Step(Dry with { Right = false }, Air,
            [new(outside, 1), new(edge, 1, true), new(edge, response), new(edge, 1)]);
        Assert.Equal(expected, shield.InterceptedSlot);
        Assert.Equal(74, shield.Origin.X.Floor());
        shield.Step(Dry, Air, [new(edge, 1)]);
        Assert.Equal(-1, shield.InterceptedSlot);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(8, 9)]
    [InlineData(180, 181)]
    [InlineData(255, 0)]
    public void FirstDryScanClearsTheInheritedReceiverLockAfterFormation(byte retained, byte expected)
    {
        var shield = new X3ChargedFrostShieldControl();
        shield.Begin((126.25, 94.5), true, false, Vector.NULL_VECTOR, retained);
        for (int t = 0; t < 44; t++) shield.Step(Dry, Air);
        Assert.Equal(4, shield.Phase);
        Assert.Equal(360, shield.Timer);
        Assert.Equal(expected, shield.ReceiverLock);
        Assert.Equal(expected == 0, shield.CanDamage);
        shield.Contact();
        Assert.Equal(expected == 0 ? 6 : 2, shield.Routine);
        shield.Step(Dry, Air);
        Assert.Equal(359, shield.Timer);
        Assert.Equal(0, shield.ReceiverLock);
        Assert.True(shield.CanDamage);
        Assert.True(shield.InterceptionRequested);
    }

    [Fact]
    public void RestoredShieldRetainsPendingReflectionAndContact()
    {
        var shield = Start();
        shield.Step(Dry, Air);
        shield.Reflect((130, 94));
        using var bytes = new MemoryStream();
        using var serializer = new BinarySerializer(bytes) { MemberMetadata = true };
        serializer.WriteObject(shield);
        bytes.Position = 0;
        var copy = Assert.IsType<X3ChargedFrostShieldControl>(serializer.ReadObject());
        copy.Step(Dry, Air);
        Assert.True(copy.ReflectionRequested);
        Assert.Equal(new Vector(130, 94), copy.ReflectionOrigin);
        Assert.Null(copy.FragmentImage);
        Assert.False(copy.ChildRequested);
    }

    [Fact]
    public void ContactResumesHeldIceAndBreaksDetachedIceButCannotActivateTheBubble()
    {
        var shield = Start();
        shield.Step(Dry, Air);
        shield.Contact();
        Assert.Equal(6, shield.Routine);
        shield.Step(Dry, Air);
        Assert.Equal(4, shield.Phase);
        Assert.Equal(358, shield.Timer);
        Assert.Null(shield.FragmentImage);

        var wet = Start(94);
        wet.Contact();
        Assert.Equal(2, wet.Routine);
        Assert.False(wet.CanDamage);
        wet.Step(Dry with { WaterY = 94 }, Air);
        Assert.Equal(10, wet.Phase);
        Assert.Equal(240, wet.Timer);
        Assert.False(wet.CanDamage);

        var child = new X3ChargedFrostShieldControl();
        child.Begin((100, 100), true, true);
        child.Contact();
        child.Step(Dry, Air);
        Assert.Equal(10, child.Routine);
        Assert.Equal((byte)14, child.FragmentImage);
    }
}
