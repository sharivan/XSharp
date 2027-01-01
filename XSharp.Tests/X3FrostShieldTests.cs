using XSharp.Engine.Players;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X3FrostShieldTests
{
    private static readonly X3FrostShieldControl.Input Open = new(0, 0, Width: 4096, Height: 4096);
    private static X3FrostShieldControl.Terrain Air(Vector p, Box _) => new(p, 0);
    private static X3FrostShieldControl.Terrain Floor(Vector p, Box _) => new(p, 4);
    private static X3FrostShieldControl Begin(bool right, byte material = 0, bool resident = true)
    {
        var control = new X3FrostShieldControl();
        control.Begin((1000.25, 1000.5), right, material, resident);
        return control;
    }
    [Theory]
    [InlineData(0, 992, 93)]
    [InlineData(1, 1024, 0)]
    [InlineData(2, 992, -93)]
    [InlineData(3, 914, -171)]
    public void BubbleUsesFacingSpecificLaunchAndIntegratesBeforeClamping(int index, int speed, int vertical)
    {
        foreach (int sign in new[] { -1, 1 })
        {
            var (vx, vy, drag) = X3FrostBubble.Launch(sign < 0, index);
            Assert.Equal((sign * speed, sign * vertical, sign * 16), (vx, vy, drag));
            int lift = 16;
            var delta = XSharp.Engine.X3Water.StepBubble(ref vx, ref vy, ref drag, ref lift);
            Assert.Equal(sign * (speed - 16), delta.X.RawValue >> 8);
            Assert.Equal(-sign * vertical - 16, delta.Y.RawValue >> 8);
            for (int i = 0; i < 80; i++) XSharp.Engine.X3Water.StepBubble(ref vx, ref vy, ref drag, ref lift);
            int terminal = 512 + ((sign * vertical) & 15);
            Assert.Equal((0, terminal, 0), (vx, vy, drag));
        }
    }

    private static void Fly(X3FrostShieldControl control)
    {
        for (int i = 0; i < 300 && control.Snapshot.Phase == 0; i++)
            control.Step(Open, Air);
        Assert.Equal(2, control.Snapshot.Phase);
    }

    [Fact]
    public void IceGrowthKeepsTheCueBeforeRebindingAndOnlySoundsOnEntry()
    {
        foreach (bool right in new[] { false, true })
        {
            var control = Begin(right);
            Fly(control);
            control.Step(Open, Air);
            control.Contact();
            control.Step(Open, Air);
            for (int i = 0; i < 100 && control.Snapshot.Phase != 8; ++i)
                control.Step(Open, Floor);
            Assert.Equal(8, control.Snapshot.Phase);
            Assert.Equal(128, control.AnimationCueFlags);
            Assert.Equal(0, control.Snapshot.PreviousFlags);

            control.Step(Open, Floor);
            Assert.Equal(0, control.AnimationCueFlags);
            control.Step(Open, Floor);
            Assert.Equal(1, control.AnimationCueFlags);
            Assert.Equal((byte)0x40, control.SoundRequested);
            control.Step(Open, Floor);
            Assert.Equal(1, control.AnimationCueFlags);
            Assert.Null(control.SoundRequested);

            for (int i = 0; i < 100 && control.Snapshot.Phase != 10; ++i)
                control.Step(Open, Floor);
            Assert.Equal(10, control.Snapshot.Phase);
            Assert.Equal(128, control.AnimationCueFlags);
            control.Step(Open, Floor);
            Assert.Equal(0, control.AnimationCueFlags);
        }
    }

    [Theory]
    [InlineData(false, 0)] [InlineData(true, 0)]
    [InlineData(false, 13)] [InlineData(true, 13)]
    [InlineData(false, 14)] [InlineData(true, 14)]
    public void NativeStartupKeepsVariantAndResidentUploadClock(bool right, byte material)
    {
        var control = Begin(right, material, false);
        Assert.Equal((byte)0x66, control.GraphicsRequested);
        Assert.Equal(material == 0 ? 0 : 1, control.Snapshot.Variant);
        Assert.Equal(material == 0 ? 0 : 2, control.Snapshot.Selector);
        Assert.Equal((short)(right ? 16 : -16), control.Snapshot.Vx);
        Assert.Equal(4, control.Snapshot.Disabled);
        control.Step(Open, Air);
        Assert.Equal((byte)0x64, control.GraphicsRequested);
        Assert.Equal(3, control.Snapshot.Disabled);
        control.Step(Open, Air);
        Assert.Equal((byte)0x62, control.GraphicsRequested);
        Assert.Equal(0, control.Snapshot.Disabled);
        Assert.True(control.CanDamage);
        Assert.Equal((FixedSingle)(1000.25 + (right ? .125 : -.125)), control.Origin.X);
    }

    [Theory]
    [InlineData(false, 0, 16, 1024)] [InlineData(true, 0, 16, 1024)]
    [InlineData(false, 13, 8, 768)] [InlineData(true, 13, 8, 768)]
    public void SourceMovementAcceleratesBeforeMovingAndCapsAfterMoving(bool right, byte material, int increment, int maximum)
    {
        var control = Begin(right, material);
        Fly(control);
        Assert.Equal((short)(right ? maximum : -maximum), control.Snapshot.Limit);
        int expectedSpeed = right ? 16 : -16, sign = right ? 1 : -1;
        int expectedX = control.Snapshot.X;
        for (int i = 0; i < 140; i++)
        {
            expectedSpeed += increment * sign;
            expectedX = (expectedX + expectedSpeed) & 0xFFFFFF;
            expectedSpeed = sign * System.Math.Min(System.Math.Abs(expectedSpeed), maximum);
            control.Step(Open, Air);
            Assert.Equal(expectedX, control.Snapshot.X);
            Assert.Equal(expectedSpeed, control.Snapshot.Vx);
            Assert.Equal(1000.5, (double)control.Origin.Y);
        }
    }

    [Fact]
    public void DpadInfluencesOnlyEachEighthFlyingUpdateAndWaterRequestsBubblesOnGlobalClock()
    {
        var control = Begin(true, 13); Fly(control);
        for (int i = 1; i <= 16; i++)
        {
            control.Step(Open with { Dpad = 8, GlobalFrame = i }, Air);
            Assert.Equal(i % 8 == 0, control.BubbleRequested);
            Assert.Equal(i % 8 == 0 ? 256 : 0, control.Snapshot.NativeVy);
        }
        Assert.Equal(998.5, (double)control.Origin.Y);
    }

    [Theory]
    [InlineData(false, 0)] [InlineData(true, 0)]
    [InlineData(false, 13)] [InlineData(true, 13)]
    public void FirstImpactReboundsGrowsAndSecondImpactRemovesWithoutAnotherDebrisBurst(bool right, byte material)
    {
        var control = Begin(right, material); Fly(control);
        control.Step(Open, Air);
        short incoming = control.Snapshot.Vx;
        control.Contact();
        // $04:CF5C retains the phase and the open gate until $01:A80E.
        Assert.Equal(6, control.Snapshot.Routine);
        Assert.Equal(2, control.Snapshot.Phase);
        Assert.True(control.CanDamage);
        control.Step(Open, Air);
        Assert.Equal(8, control.Snapshot.Disabled);
        Assert.True(control.DebrisRequested);
        Assert.Equal((byte)0x2C, control.SoundRequested);
        Assert.Equal(4, control.Snapshot.Phase);
        Assert.Equal((short)(-incoming >> 2), control.Snapshot.Vx);
        Assert.Equal(material == 0 ? 768 : 512, control.Snapshot.NativeVy);
        for (int i = 0; i < 300 && control.Snapshot.Phase != 10; i++)
            control.Step(Open, Floor);
        Assert.Equal(10, control.Snapshot.Phase);
        Assert.Equal(240, control.Snapshot.Timer);
        Assert.Equal(material == 0 ? 30 : 40, control.Snapshot.Shape);
        Assert.True(control.CanDamage);
        control.Contact();
        control.Step(Open, Floor);
        Assert.False(control.DebrisRequested);
        Assert.Equal(10, control.Snapshot.Routine);
        Assert.False(control.Visible);
        Assert.True(control.Alive);
        control.Step(Open, Floor);
        Assert.False(control.Alive);
    }

    [Theory]
    [InlineData(false, 0)] [InlineData(true, 0)]
    [InlineData(false, 13)] [InlineData(true, 13)]
    public void OrdinaryFrostShieldTerrainStaysCompactAfterTheDamageBoxGrows(bool right, byte material)
    {
        var control = Begin(right, material);
        Box sampled = Box.EMPTY_BOX;
        X3FrostShieldControl.Terrain Supported(Vector p, Box box)
        {
            sampled = box;
            return new(p, 4);
        }

        // $06:B9EA has seven pixels of damage reach, but only five for terrain.
        control.Step(Open, Supported);
        Assert.Equal(new Box(-5, -5, 10, 10), sampled);
        Assert.Equal(14, control.Hitbox.Height.Floor());

        Fly(control);
        control.Step(Open, Supported);
        int offset = (right ? 1 : -1) * (material == 0 ? 7 : 13);
        Assert.Equal(new Vector(offset, 0), sampled.Center);
        Assert.Equal(material == 0 ? 28 : 34, sampled.Width.Floor());
        Assert.Equal(material == 0 ? 14 : 18, sampled.Height.Floor());

        control.Contact();
        control.Step(Open, Supported);
        for (int i = 0; i < 300 && control.Snapshot.Phase != 10; i++)
            control.Step(Open, Supported);
        Assert.Equal(10, control.Snapshot.Phase);
        control.Step(Open, Supported);
        Assert.Equal(new Box(-5, -5, 10, 10), sampled);
        Assert.Equal(material == 0 ? 30 : 46, control.Hitbox.Width.Floor());
        Assert.Equal(material == 0 ? -7 : -12, control.Hitbox.Center.Y.Floor());
    }

    [Fact]
    public void OffscreenRemovalDefersToTheNextObjectUpdate()
    {
        var control = Begin(true);
        control.Step(new(0, 0), Air);
        Assert.False(control.Visible);
        Assert.True(control.Alive);
        Assert.Equal(10, control.Snapshot.Routine);
        control.Step(new(0, 0), Air);
        Assert.False(control.Alive);
    }

    [Theory]
    [InlineData(0x9B, false)]
    [InlineData(0xFF, true)]
    public void OrdinaryShieldKeepsTheSlotTimerUntilFlightOrRecoil(byte retained, bool recoil)
    {
        var control = new X3FrostShieldControl();
        control.Begin((1000.25, 1000.5), true, 0, true, retained);
        for (int age = 0; age < 70; age++)
        {
            Assert.Equal(0, control.Snapshot.Phase);
            Assert.Equal(retained, control.Snapshot.Timer);
            Assert.Null(control.SlotCounter);
            control.Step(recoil && age == 69 ? Open with { Material = 0x33 } : Open, Air);
        }
        Assert.Equal(recoil ? 12 : 2, control.Snapshot.Phase);
        Assert.Equal(recoil ? 120 : 0, control.Snapshot.Timer);
        Assert.Equal((byte?)control.Snapshot.Timer, control.SlotCounter);
        control.Step(Open, Air);
        Assert.Equal(recoil ? 119 : 1, control.Snapshot.Timer);

        // An independent launch without a native slot starts fresh.
        control.Begin((1000.25, 1000.5), false, 0, true);
        Assert.Equal(0, control.Snapshot.Timer);
    }

    [Theory]
    [InlineData(0, 30, true, 256, true)]
    [InlineData(0, 31, true, 256, false)]
    [InlineData(1, 31, true, 256, true)]
    [InlineData(0, 0, true, 256, true)]
    [InlineData(-30, 0, true, 256, true)]
    [InlineData(-31, 0, true, 256, false)]
    [InlineData(285, 0, false, 256, true)]
    [InlineData(286, 0, false, 256, false)]
    [InlineData(349, 0, false, 320, true)]
    [InlineData(350, 0, false, 320, false)]
    public void MaterialRecoilChecksTheWrappedWordAgainstTheCamera(int x, int camera, bool right,
        int width, bool submitted)
    {
        foreach (byte material in new byte[] { 0, 13 })
        {
            var control = new X3FrostShieldControl();
            control.Begin((x, 64), right, material, true);
            var input = new X3FrostShieldControl.Input(camera, 0, Material: 0x33, Width: width);
            control.Step(input, Air);
            Assert.True(control.Visible);
            Assert.Equal(12, control.Snapshot.Phase);
            control.Step(input, Air);
            Assert.Equal((x + (right ? -2 : 2)) & 65535, control.Snapshot.X >> 8);
            Assert.Equal(submitted, control.Visible);
            Assert.Equal(submitted ? 2 : 10, control.Snapshot.Routine);
            Assert.Equal(119, control.Snapshot.Timer);
            Assert.True(control.Alive);
            control.Step(input, Air);
            Assert.Equal(submitted, control.Alive);
            if (!submitted) continue;
            Assert.True(control.Visible);
            Assert.Equal(x & 65535, control.Snapshot.X >> 8);
            Assert.Equal(118, control.Snapshot.Timer);
        }
    }

    [Fact]
    public void MaterialRecoilAlternatesPositionForTheNative120UpdateTimer()
    {
        var control = Begin(true);
        control.Step(Open with { Material = 0x33 }, Air);
        Assert.Equal(12, control.Snapshot.Phase);
        int x = control.Snapshot.X;
        for (int i = 1; i < 120; i++)
        {
            control.Step(Open, Air);
            Assert.Equal(i % 2 == 0 ? x : x - 512, control.Snapshot.X);
        }
        control.Step(Open, Air);
        Assert.Equal(10, control.Snapshot.Routine);
        control.Step(Open, Air);
        Assert.False(control.Alive);
    }

    [Fact]
    public void OrdinaryControllerRoundTripsWithoutLosingMotionOrAnimation()
    {
        var source = Begin(true, 13);
        for (int i = 0; i < 17; i++) source.Step(Open, Air);
        using var bytes = new MemoryStream();
        using var serializer = new BinarySerializer(bytes) { MemberMetadata = true };
        serializer.WriteObject(source);
        bytes.Position = 0;
        var restored = Assert.IsType<X3FrostShieldControl>(serializer.ReadObject());
        for (int i = 0; i < 100; i++)
        {
            Assert.Equal(source.Snapshot, restored.Snapshot);
            source.Step(Open, Air);
            restored.Step(Open, Air);
        }
    }

    [Theory]
    [InlineData(6)]
    [InlineData(8)]
    [InlineData(10)]
    public void LosingSupportBreaksIceOnceInEveryGroundPhase(int phase)
    {
        var control = Begin(true);
        Fly(control);
        control.Contact();
        for (int i = 0; i < 300 && control.Snapshot.Phase != phase; i++)
            control.Step(Open, Floor);
        Assert.Equal(phase, control.Snapshot.Phase);
        control.Step(Open, Air);
        Assert.Equal(10, control.Snapshot.Routine);
        Assert.True(control.DebrisRequested);
        Assert.Equal((byte)0x2C, control.SoundRequested);
        control.Step(Open, Air);
        Assert.False(control.Alive);
        Assert.False(control.DebrisRequested);
        Assert.Null(control.SoundRequested);
    }

    [Fact]
    public void ReflectionUsesSavedContactWithoutIceDebrisOrBreakSound()
    {
        var control = Begin(false);
        Fly(control);
        Vector contact = (987, 991);
        control.Reflect(contact);
        control.Contact();
        Assert.False(control.CanDamage);
        Assert.False(control.ReflectionRequested);
        Assert.Equal(8, control.Snapshot.Routine);
        control.Step(Open, Air);
        Assert.True(control.ReflectionRequested);
        Assert.Equal(contact, control.ReflectionOrigin);
        Assert.Equal(8, control.Snapshot.Disabled);
        Assert.False(control.DebrisRequested);
        Assert.Null(control.SoundRequested);
        Assert.Equal(10, control.Snapshot.Routine);
        control.Step(Open, Air);
        Assert.False(control.Alive);
        Assert.False(control.ReflectionRequested);
    }

    [Fact]
    public void GroundTimerRunsFor240UpdatesBeforeBreakingOnTheNextOne()
    {
        var control = Begin(true);
        Fly(control);
        control.Contact();
        for (int i = 0; i < 300 && control.Snapshot.Phase != 10; i++)
            control.Step(Open, Floor);
        Assert.Equal(240, control.Snapshot.Timer);
        for (int i = 0; i < 240; i++)
        {
            control.Step(Open, Floor);
            Assert.False(control.DebrisRequested);
            Assert.Equal(239 - i, control.Snapshot.Timer);
        }
        control.Step(Open, Floor);
        Assert.True(control.DebrisRequested);
        Assert.Equal((byte)0x2C, control.SoundRequested);
        Assert.Equal(10, control.Snapshot.Routine);
        Assert.False(control.Visible);
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the local X3 USA ROM.";
        }
    }

    [SourceFact]
    public void CompiledAnimationsFollowAllTwentyNativeSelectorsAndRelativeLoops()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(rom.Read(0x06B9EA, 72), X3FrostShieldData.CollisionAndMotion);
        Assert.Equal(rom.Read(0x06BACA, 36), X3FrostShieldData.Charged);
        Assert.Equal(rom.Read(0x399000, 100), X3BusterAnimationData.GunImages);
        Assert.Equal(rom.Read(0x399064, 60), X3BusterAnimationData.GunOffsets);
        const int table = 0x3F8B07;
        for (byte selector = 0; selector < 20; selector++)
        {
            var animation = new X3WeaponAnimation();
            animation.Set(0x10, selector);
            int pc = table + rom.Number(table + 2 * selector, 2);
            int loops = 0;
            for (int i = 0; i < 512 && loops < 2; i++)
            {
                int flags = rom.Number(pc + 1);
                for (int tick = rom.Number(pc); tick > 0; tick--)
                {
                    Assert.Equal(pc & 65535, animation.Address);
                    Assert.Equal(tick, animation.Remaining);
                    Assert.Equal(flags, animation.Flags);
                    Assert.Equal(rom.Number(pc + 2), animation.Frame);
                    animation.Advance();
                }
                pc += 3;
                if ((flags & 128) == 0) continue;
                pc += (short)rom.Number(pc, 2);
                loops++;
            }
            Assert.Equal(2, loops);
            Assert.Equal(pc & 65535, animation.Address);
        }
    }
}
