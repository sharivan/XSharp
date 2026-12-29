using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ZeroSaberTests
{
    [Theory]
    [InlineData(false, 7, 44, 2)]
    [InlineData(true, 8, 45, 9)]
    public void TheActionResumesWithZerosPoseAndClock(bool air, int emit, int last, int image)
    {
        var action = new X3SaberActionControl();
        action.Begin(air, false, zero: true);
        for (int tick = 1; tick <= last; tick++)
        {
            var step = action.Step(false, !air, true);
            Assert.Equal(tick == emit, step.Emit);
            if (step.Emit) Assert.Equal(image, action.Image);
            Assert.Equal(tick == last, step.Complete);
            var restored = new X3SaberActionControl();
            restored.Restore(JsonSerializer.Deserialize<X3SaberActionControl.State>(JsonSerializer.Serialize(action.Snapshot)));
            Assert.Equal(action.Image, restored.Image);
            Assert.Equal(action.Snapshot, restored.Snapshot);
            action = restored;
        }
        Assert.False(action.Active);
    }

    [Theory]
    [InlineData(false, false, 0xB817)]
    [InlineData(false, true, 0xB827)]
    [InlineData(true, false, 0xB837)]
    [InlineData(true, true, 0xB84B)]
    public void TheLongerBladeHasFiveRectanglesAndNoBeamEvenWithArms(bool zero, bool air, int first)
    {
        var blade = new X3SaberMeleeControl();
        blade.Initialize((150, 146), true, air, default, zero: zero);
        int[] starts = zero ? [0, 2, 5, 8, 11, 18, 21] : [0, 1, 3, 5, 7, 9];
        int retire = zero ? 24 : 11;
        for (int age = 0; age <= retire; age++)
        {
            if (age != 0) blade.Step((150, 146), air, true, true);
            Assert.Equal(!zero && age == 8, blade.EmitBeam);
            Assert.Equal(age < retire, blade.Alive);
            if (!blade.Alive) break;

            int image = Array.FindLastIndex(starts, start => age >= start);
            Assert.Equal((air ? starts.Length : 0) + image, blade.Image);
            if (age < (zero ? 18 : 7))
            {
                Assert.True(blade.CanDamage);
                Assert.Equal((ushort)(first + 4 * image), blade.HitboxAddress);
                Assert.NotEqual(Box.EMPTY_BOX, blade.Hitbox);
            }
            else
            {
                Assert.False(blade.CanDamage);
                Assert.Null(blade.HitboxAddress);
                Assert.Equal(Box.EMPTY_BOX, blade.Hitbox);
            }
        }
        Assert.Equal(zero ? 0 : 1, blade.BeamAttempts);
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 0)]
    public void ATransitionCannotReplayTheEmissionMarker(bool leaveAfterEmission, int expected)
    {
        var action = new X3SaberActionControl();
        action.Begin(false, false, zero: true);
        for (int tick = 0; tick < (leaveAfterEmission ? 7 : 6); tick++)
            action.Step(false, true, true);
        Assert.True(action.Step(true, true, true).JumpImpulse);
        int emits = 0;
        for (int tick = 0; action.Active && tick < 60; tick++)
            if (action.Step(false, false, true).Emit) emits++;
        Assert.False(action.Active);
        Assert.Equal(expected, emits);
    }
}
