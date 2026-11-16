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
        var c = Ready(); c.Step(Keys.JUMP, Keys.JUMP, true, false, false);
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
    [Theory]
    [InlineData((byte)0)] [InlineData((byte)2)]
    public void AclandaBodyProjectileSoundsAtExpansionCompletionOnly(byte subtype)
    {
        var control = new AclandaProjectileControl(); control.Initialize(subtype, (1000, 100), false, Vector.NULL_VECTOR);
        int commands = 0;
        for (int i = 0; i < 80; i++)
        {
            byte previous = control.Routine;
            var step = control.Step(true, 900, 0, (byte)i);
            if (step.SoundCommand is { } command)
            {
                Assert.Equal(0x2E, command); Assert.Equal(4, previous); Assert.Equal(6, control.Routine);
                commands++;
            }
        }
        Assert.Equal(1, commands);
    }

    [Fact]
    public void AclandaBallisticProjectileDoesNotEmitTheBodyExpansionCue()
    {
        var control = new AclandaProjectileControl(); control.Initialize(4, (1000, 100), true, (4, -2));
        for (int i = 0; i < 30; i++) Assert.Null(control.Step(true, 900, 0, (byte)i).SoundCommand);
    }
}
