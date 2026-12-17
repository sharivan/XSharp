using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class RideArmorTests
{
    [Fact]
    public void RideArmorControlEmitsOneNativeJumpCommandOnStateEntry()
    {
        var c = Ready();
        c.Step(Keys.JUMP, Keys.JUMP, true, false, false);
        // State changes defer their entry code to the next update in the native controller.
        Assert.Empty(c.SoundCommands);
        c.Step(Keys.JUMP, Keys.NONE, false, false, false);
        Assert.Equal(new byte[] { 0x38 }, c.SoundCommands);
        c.Step(Keys.JUMP, Keys.NONE, false, false, false);
        Assert.Empty(c.SoundCommands);
    }
}

public sealed class NativeActorSoundTests
{
    [Fact]
    public void ConsumingSoundEventFlagsRetainsTheNativeAnimationEndMarker()
    {
        var animation = new XSharp.Enemies.Common.Native.NativeSpriteAnimation();
        // Relative script table -> duration 4, end marker + event 1, frame 3.
        byte[] bytes = [2, 0, 4, 0x81, 3];
        animation.Set(0xAF8000, 0, (address, single) => single ? bytes[address - 0xAF8000]
            : bytes[address - 0xAF8000] | bytes[address - 0xAF8000 + 1] << 8);
        Assert.Equal(1, animation.ConsumeEventFlags());
        Assert.Equal(0x80, animation.Flags);
        Assert.Equal(0, animation.ConsumeEventFlags());
        Assert.Equal(3, animation.Frame);
        Assert.Equal(4, animation.Remaining);
    }

    [Theory]
    [InlineData(AclandaProjectileKind.NarrowBody)]
    [InlineData(AclandaProjectileKind.WideBody)]
    public void AclandaBodyProjectileSoundsAtExpansionCompletionOnly(AclandaProjectileKind kind)
    {
        var control = new AclandaProjectileControl();
        control.Initialize(kind, (1000, 100), false, Vector.NULL_VECTOR);
        int commands = 0;
        for (int i = 0; i < 80; i++)
        {
            byte previous = control.Routine;
            var step = control.Step(true, 900, 0, (byte) i);
            if (step.SoundCommand is { } command)
            {
                Assert.Equal(0x2E, command);
                Assert.Equal(4, previous);
                Assert.Equal(6, control.Routine);
                commands++;
            }
        }
        Assert.Equal(1, commands);
    }

    [Fact]
    public void AclandaBallisticProjectileDoesNotEmitTheBodyExpansionCue()
    {
        var control = new AclandaProjectileControl();
        control.Initialize(AclandaProjectileKind.BallisticHead, (1000, 100), true, (4, -2));
        for (int i = 0; i < 30; i++)
            Assert.Null(control.Step(true, 900, 0, (byte) i).SoundCommand);
    }
}
