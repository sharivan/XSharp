using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1HomingTorpedoTests
{
    private static readonly X1ShotgunIceControl.View View = new(0, 0);
    private static readonly Lazy<X1HomingTorpedoProgram> Source = new(() =>
    {
        using var stream = typeof(X1HomingTorpedoTests).Assembly.GetManifestResourceStream("Weapons/X1/HomingTorpedo.bin");
        Assert.NotNull(stream);
        return new X1HomingTorpedoProgram(stream);
    });

    [Theory]
    [InlineData(16, -9, 18)]
    [InlineData(-16, 9, 18)]
    [InlineData(76, -34, 83)]
    [InlineData(108, -34, 113)]
    public void AcquisitionUsesTheScaledIntegerLength(int x, int y, int expected) =>
        Assert.Equal(expected, X1Targeting.Distance(x, y));

    private static int[] State(X1HomingTorpedoControl shot) =>
    [
        shot.Origin.X.Floor(), shot.Origin.Y.Floor(),
        (shot.Origin.X.RawValue >> 8) & 255, (shot.Origin.Y.RawValue >> 8) & 255,
        shot.Velocity.X.RawValue >> 8, shot.Velocity.Y.RawValue >> 8,
        shot.Heading, shot.Thrust, shot.Selector
    ];

    [Theory]
    [InlineData(false, 6, 154,109,128,0,480,0,8,8,12)]
    [InlineData(false, 7, 156,108,124,242,508,-14,7,6,12)]
    [InlineData(false, 8, 158,108,148,214,536,-28,6,6,13)]
    [InlineData(false, 36, 220,73,202,248,0,-692,0,0,0)]
    [InlineData(true, 14, 189,109,0,0,1216,0,8,8,12)]
    [InlineData(true, 15, 193,108,254,241,1278,-15,7,7,12)]
    [InlineData(true, 16, 199,108,53,198,1335,-43,6,6,13)]
    [InlineData(true, 40, 215,50,2,216,-422,15,23,23,4)]
    public void BothSidesOfSteeringAndTheLateTurnKeepFractions(bool charged, int end, params int[] expected)
    {
        var shot = new X1HomingTorpedoControl();
        shot.Begin(Source.Value, (144,109), true, charged, 0);
        for (int i = 0; i <= end; i++)
        {
            Assert.Equal(i >= (charged ? 15 : 7), shot.Steering);
            shot.Step(Source.Value, View, true, new Vector(220,75));
            Assert.True(shot.Alive);
        }
        Assert.Equal(expected, State(shot));
    }

    [Theory]
    [InlineData(0, 145,109,64,0,320,0,8,8,12)]
    [InlineData(2, 144,111,0,64,0,576,10,16,11)]
    [InlineData(-2, 144,106,0,192,0,-576,6,0,13)]
    [InlineData(1, 145,110,150,150,406,372,9,12,12)]
    [InlineData(-1, 145,107,150,106,406,-372,7,4,12)]
    public void EveryChargedMemberMovesOnItsCreationVisit(int spread, params int[] expected)
    {
        var shot = new X1HomingTorpedoControl();
        shot.Begin(Source.Value, (144,109), true, true, spread);
        shot.Step(Source.Value, View, false, null);
        Assert.Equal(expected, State(shot));
        for (int t = 2; t <= 10; t++)
        {
            shot.Step(Source.Value, View, false, null);
            Assert.Equal(t >= 5 + spread && (t - 5 - spread) % 3 == 0, shot.Trail);
        }
    }

    [Fact]
    public void AcquisitionAfterLossDoesNotImmediatelySteer()
    {
        var shot = new X1HomingTorpedoControl();
        shot.Begin(Source.Value, (144,109), true, false, 0);
        for (int i = 0; i <= 8; i++)
            shot.Step(Source.Value, View, true, new Vector(160,100));
        shot.Step(Source.Value, View, true, null);
        Assert.Equal(new[] {160,108,131,97,527,-81,6,2,13}, State(shot));
        shot.Step(Source.Value, View, false, new Vector(175,96));
        Assert.Equal(new[] {162,107,160,244,541,-109,6,2,13}, State(shot));
        shot.Step(Source.Value, View, true, new Vector(175,96));
        Assert.Equal(new[] {164,107,214,116,566,-128,5,5,13}, State(shot));
    }

    [Theory]
    [InlineData(true, 142)]
    [InlineData(false, 113)]
    public void ExhaustUsesThePreviousSelectorAndIntegerPosition(bool right, int x)
    {
        var shot = new X1HomingTorpedoControl();
        shot.Begin(Source.Value, (right ? 144 : 112,109), right, false, 0);
        for (int tick = 0; tick < 3; tick++)
        {
            shot.Step(Source.Value, View, false, null);
            Assert.Equal(tick == 2, shot.Trail);
        }
        Assert.Equal(new Vector(x,109), shot.TrailOrigin);
        Assert.Equal(4, Source.Value.Exhaust.Frames.Length);
        Assert.All(Source.Value.Exhaust.Frames, frame =>
        {
            // NativeObjectArt stores the pivot of the 8x8 cell at (-4,-4).
            Assert.Equal((4,4,8,8), (frame.X, frame.Y, frame.Width, frame.Height));
            Assert.Contains(frame.Pixels, pixel => pixel != 0);
        });
    }
}
