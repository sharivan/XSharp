using XSharp.Engine;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Physics.Tests;

public sealed class VerticalPhysicsTests
{
    [Theory]
    [InlineData(-19, 45)]
    [InlineData(45, 109)]
    [InlineData(109, 173)]
    [InlineData(1453, 1472)]
    public void ControllerCanRetainTheApexRemainderAndStillCapFallSpeed(int before, int expected)
    {
        var step = VerticalPhysics.Step(FixedSingle.FromSubpixels(before), FixedSingle.FromSubpixels(64),
            FixedSingle.FromSubpixels(1472), false, false, false);
        Assert.Equal(FixedSingle.FromSubpixels(expected), step.Velocity);
    }

    [Theory]
    [InlineData(0, 64)]
    [InlineData(-1363, -1299)]
    [InlineData(-19, 45)]
    [InlineData(45, 64)]
    [InlineData(64, 128)]
    [InlineData(1408, 1472)]
    [InlineData(1472, 1472)]
    public void LegacyIntegrationNormalizesTheFirstDownwardRemainderAndCapsFallSpeed(int before, int after)
    {
        Assert.Equal(FixedSingle.FromSubpixels(after), VerticalPhysics.Integrate(FixedSingle.FromSubpixels(before),
            PlayerPhysicsProfile.MegaManX2.Gravity, PlayerPhysicsProfile.MegaManX2.MaximumFallSpeed));
    }

    [Theory]
    [InlineData(-100, true, false, -100)]
    [InlineData(100, true, false, 0)]
    [InlineData(-100, false, true, 0)]
    [InlineData(100, false, true, 164)]
    public void FloorAndCeilingOnlyCancelMotionIntoTheirSurface(int velocity, bool floor, bool ceiling, int expected)
    {
        Assert.Equal(FixedSingle.FromSubpixels(expected), VerticalPhysics.Integrate(FixedSingle.FromSubpixels(velocity),
            FixedSingle.FromSubpixels(64), 6, floor, ceiling));
    }

    [Fact]
    public void SuppressedGravityPreservesUnconstrainedMotion()
    {
        Assert.Equal((FixedSingle) 9, VerticalPhysics.Integrate(9, 0, 6));
    }

    [Theory]
    [InlineData(1408, 1472, 1408)]
    [InlineData(1472, 1472, 1536)]
    [InlineData(45, 64, 109)]
    public void ClampAndApexPreservePreviousAssignmentHistory(int before, int final, int previous)
    {
        var step = VerticalPhysics.Step(FixedSingle.FromSubpixels(before), FixedSingle.FromSubpixels(64), FixedSingle.FromSubpixels(1472));
        Assert.True(step.Updated);
        Assert.Equal(FixedSingle.FromSubpixels(final), step.Velocity);
        Assert.Equal(FixedSingle.FromSubpixels(previous), step.PreviousVelocity);
        Assert.False(VerticalPhysics.Step(9, 0, 6).Updated);
    }

    [Fact]
    public void ApexNormalizationKeepsStrictBoundaries()
    {
        foreach (var (before, after) in new[] { (0, 64), (1, 64), (63, 64), (64, 128) })
            Assert.Equal(FixedSingle.FromSubpixels(after), VerticalPhysics.Integrate(FixedSingle.FromSubpixels(before), FixedSingle.FromSubpixels(64), 6));
    }

    [Theory]
    [InlineData(1, true, true, GroundJumpAction.Prepare)]
    [InlineData(1, false, true, GroundJumpAction.Prepare)]
    [InlineData(2, false, true, GroundJumpAction.Release)]
    [InlineData(2, true, true, GroundJumpAction.Launch)]
    [InlineData(3, false, true, GroundJumpAction.Release)]
    [InlineData(3, true, true, GroundJumpAction.Wait)]
    [InlineData(1, true, false, GroundJumpAction.Wait)]
    [InlineData(2, false, false, GroundJumpAction.Launch)]
    public void GroundJumpDecisionPreservesLegacyAndAllowsX2PreparationCancellation(int age, bool held, bool prepared, GroundJumpAction expected)
    {
        Assert.Equal(expected, GroundJumpPhysics.GetAction(age, held, prepared));
    }

    [Theory]
    [InlineData(1, true, GroundJumpAction.Launch)]
    [InlineData(2, true, GroundJumpAction.Wait)]
    [InlineData(2, false, GroundJumpAction.Release)]
    [InlineData(3, true, GroundJumpAction.Wait)]
    public void ImmediateWalkingJumpLaunchesOnceAndAllowsRelease(int age, bool held, GroundJumpAction expected)
    {
        Assert.Equal(expected, GroundJumpPhysics.GetAction(age, held, true, immediateLaunch: true));
    }

    [Fact]
    public void InvalidJumpAgeFailsExplicitly()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => GroundJumpPhysics.GetAction(0, true, true));
    }

    [Fact]
    public void PhysicsAssemblyHasNoEngineRendererOrAudioReferences()
    {
        Assert.DoesNotContain(typeof(VerticalPhysics).Assembly.GetReferencedAssemblies(), assembly =>
            assembly.Name is "XSharp" || assembly.Name!.Contains("DX") || assembly.Name.Contains("Audio") || assembly.Name.Contains("SDL"));
    }
}
