using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1FireWaveTests
{
    private static readonly X1ShotgunIceControl.View View = new(0, 0);
    private static readonly Lazy<NativeSpecialWeaponArt> Source = new(() =>
    {
        using var stream = typeof(X1FireWaveTests).Assembly.GetManifestResourceStream("Weapons/X1/FireWave.bin");
        Assert.NotNull(stream);
        return new NativeSpecialWeaponArt(stream, OriginalGame.X1, 8);
    });
    private static byte Wall(Vector p) => p.Y >= 128 || p.X >= 176 ? (byte)0x34 : (byte)0;

    [Fact]
    public void HoldingFireRepeatsAfterFourEligibleVisitsThenEveryTwo()
    {
        byte counter = 4;
        Assert.False(X1FireWaveControl.Repeat(ref counter, true, false, 0));
        Assert.False(X1FireWaveControl.Repeat(ref counter, true, false, 0));
        Assert.False(X1FireWaveControl.Repeat(ref counter, true, false, 2));
        Assert.False(X1FireWaveControl.Repeat(ref counter, false, false, 0));
        Assert.False(X1FireWaveControl.Repeat(ref counter, true, true, 0));
        Assert.False(X1FireWaveControl.Repeat(ref counter, true, false, 1));
        Assert.Equal(1, counter);
        Assert.True(X1FireWaveControl.Repeat(ref counter, true, false, 0));
        Assert.False(X1FireWaveControl.Repeat(ref counter, true, false, 0));
        Assert.True(X1FireWaveControl.Repeat(ref counter, true, false, 0));
        counter = 0;
        Assert.False(X1FireWaveControl.Repeat(ref counter, true, false, 0));
        Assert.Equal(255, counter);
    }

    [Theory]
    [InlineData(true, false, 0)]
    [InlineData(true, true, 1)]
    [InlineData(false, false, 2)]
    [InlineData(false, true, 15)]
    [InlineData(true, false, 16)]
    public void OrdinaryShotsHaveFiveSevenPixelMovesAndAlternateCollisionScans(bool right, bool wet, byte clock)
    {
        var shot = new X1FireWaveControl();
        int sign = right ? 1 : -1;
        shot.Begin((128 + sign * 16, 109), right, false, false, wet, clock, Wall);
        Assert.Equal((clock & 14) == 0, shot.Cue);
        Assert.False(shot.Visible || shot.CanDamage);
        int end = wet ? 4 : 10;
        for (int tick = 1; tick <= end; tick++)
        {
            shot.Step(Source.Value, View, wet, Wall);
            Assert.False(shot.Cue || shot.Smoke || shot.Seed);
            Assert.Equal(tick < end, shot.Alive);
            Assert.Equal(tick < end, shot.Visible);
            Assert.Equal(!wet && tick < end && tick % 2 == 0, shot.CanDamage);
            int moves = wet ? 0 : System.Math.Clamp(tick-1, 0, 5);
            Assert.Equal(new Vector(128 + sign * (16 + 7 * moves), 109), shot.Origin);
            Assert.Equal(wet || tick >= 6 ? 2 : 0, shot.Phase);
        }
    }

    [Theory]
    [InlineData(12, true, false)]
    [InlineData(13, false, true)]
    [InlineData(14, false, true)]
    [InlineData(15, true, false)]
    [InlineData(51, true, false)]
    [InlineData(52, false, false)]
    [InlineData(52, true, true)]
    [InlineData(77, false, true)]
    [InlineData(142, false, true)]
    [InlineData(255, true, true)]
    public void ExtinguishingTestsTheCellAboveTheChargedLaunch(byte material, bool wet, bool extinguished)
    {
        var shot = new X1FireWaveControl();
        shot.Begin((144, 109), true, true, false, wet, 0, p => p.Y == 93 ? material : (byte)0);
        Assert.Equal(extinguished, shot.Smoke);
        Assert.Equal(extinguished ? 4 : 0, shot.Phase);
        if (extinguished) Assert.Equal(shot.Origin, shot.RequestOrigin);
        shot.Step(Source.Value, View, wet, Wall);
        Assert.False(shot.Smoke);
        Assert.Equal(!extinguished, shot.Alive);
    }

    [Fact]
    public void WallEndsTheGroundSourceAfterTwoRequestsBeforeTheMove()
    {
        var shot = new X1FireWaveControl();
        shot.Begin((144, 109), true, true, false, false, 0, Wall);
        for (int tick = 1; tick <= 21; ++tick)
        {
            shot.Step(Source.Value, View, false, Wall);
            Assert.Equal(tick < 21, shot.Alive);
            // $83:9E4D skips drawing only while phase 6 remains active.
            // On wall contact, phase 4 submits one last seed image.
            Assert.Equal(tick < 8 || tick == 20, shot.Visible);
            Assert.Equal(tick is 9 or 19, shot.Seed);
            if (tick is 9 or 19) Assert.Equal(tick == 9 ? new Vector(154,119) : new Vector(169,117), shot.RequestOrigin);
            if (tick == 7) Assert.Equal(new Vector(153, FixedSingle.FromPixelsAndSubPixels(114,64)), shot.Origin);
            if (tick == 8) Assert.Equal(new Vector(FixedSingle.FromPixelsAndSubPixels(154,128),119), shot.Origin);
            if (tick == 9) Assert.Equal(new Vector(156,117), shot.Origin);
            if (tick == 19) Assert.Equal(new Vector(171,117), shot.Origin);
            if (tick == 20) Assert.Equal(new Vector(FixedSingle.FromPixelsAndSubPixels(171,128),117), shot.Origin);
            if (tick >= 8) Assert.Equal(FixedSingle.FromSubpixels(448), shot.Velocity.Y);
            if (tick >= 8) Assert.False(shot.CanDamage);
            Assert.Equal(tick < 8 ? 0 : tick < 20 ? 6 : 4, shot.Phase);
        }
    }

    [Fact]
    public void ChildRemainsStationaryUntilTheVisitAfterItsTerminalFlag()
    {
        var flame = new X1FireWaveControl();
        flame.Begin((154,119), true, true, true, false, 0, Wall);
        var shapes = new HashSet<int>();
        for (int tick = 1; tick <= 40; tick++)
        {
            flame.Step(Source.Value, View, false, Wall);
            Assert.Equal(tick == 1, flame.Cue);
            Assert.Equal(tick < 40, flame.Alive);
            Assert.Equal(tick < 40 && tick % 2 == 0, flame.CanDamage);
            Assert.Equal(tick < 39 ? 2 : 4, flame.Phase);
            Assert.Equal(new Vector(154,119), flame.Origin);
            shapes.Add(flame.Shape);
        }
        Assert.Equal(new[] { 0, 1, 2, 3, 4 }, shapes.Order());
    }
}
