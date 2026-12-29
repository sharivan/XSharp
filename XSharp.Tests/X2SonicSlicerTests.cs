using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SonicSlicerTests
{
    private static readonly Lazy<NativeSpecialWeaponArt> Source = new(() =>
    {
        using var stream = typeof(X2SonicSlicerTests).Assembly.GetManifestResourceStream("Weapons/X2/SonicSlicer.bin");
        Assert.NotNull(stream);
        return new NativeSpecialWeaponArt(stream, OriginalGame.X2, 10);
    });

    private static NativeSpecialWeaponArt Art => Source.Value;
    private static Vector Sub(int x, int y) => (FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));

    private static X2SonicSlicerControl Start(bool charged, byte member = 0, bool right = true)
    {
        X2SonicSlicerControl s = new();
        s.Begin(Art, (right ? 125 : 75, 94), right, charged, member, 0, 0);
        return s;
    }

    private static void Visit(ref X2SonicSlicerControl s, int count = 1)
    {
        for (int i = 0; i < count; i++) s.Step(Art, 0, 0, (_, _) => 0);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SplitUsesThePreviousFlagAndNewSlotsDoNotAdvanceUntilTheirNextVisit(bool charged)
    {
        var s = Start(charged);
        int when = charged ? 11 : 25;
        Visit(ref s, when - 1);
        Assert.Equal((0, 128, 0), ((int)s.Phase, (int)s.Flags, (int)s.Split));
        Visit(ref s);
        Assert.Equal(new Vector(125, 94), s.Origin);
        Assert.Equal((2, 0, charged ? 4 : 1), ((int)s.Phase, (int)s.Flags, (int)s.Split));
        var child = Start(charged, s.Split);
        Assert.Equal(child.Image, s.Image);
        Assert.Equal(s.Remaining + 1, child.Remaining);
        Visit(ref child);
        Visit(ref s);
        Assert.Equal(0, s.Split);
        Assert.Equal(charged ? Sub(32000, 21840) : Sub(32768, 24188), s.Origin);
        Assert.Equal(charged ? Sub(31213, 21974) : Sub(32896, 24184), child.Origin);
        Assert.Equal(charged ? Sub(-787, -2090) : Sub(896, 120), child.Velocity);
    }

    [Theory]
    [InlineData(0, 0, -2304, 80)]
    [InlineData(1, 400, -2269, 78)]
    [InlineData(2, -400, -2269, 78)]
    [InlineData(3, 787, -2165, 75)]
    [InlineData(4, -787, -2165, 75)]
    public void ChargedFanUsesWorldAxes(int member, int vx, int vy, int gravity)
    {
        foreach (bool right in new[] { true, false })
        {
            var s = Start(true, (byte)member, right);
            if (member == 0) Visit(ref s, 11);
            Vector pivot = s.Origin;
            Assert.Equal(Sub(vx, vy), s.Velocity);
            Visit(ref s);
            Assert.Equal(pivot + Sub(vx, vy + gravity), s.Origin);
        }
    }

    [Theory]
    [InlineData(39, 2, -7968, -64, false)]
    [InlineData(40, 4, -7952, 16, false)]
    [InlineData(41, 4, -7840, 112, false)]
    [InlineData(64, 4, 20720, 1808, true)]
    [InlineData(65, 4, 22624, 1904, true)]
    [InlineData(85, 4, 62944, 2032, false)]
    [InlineData(86, 4, 62944, 2032, false)]
    public void ChargedReturnPreservesTheLowByteAndSurvivesAboveTheCamera(int t, int phase, int y, int vy, bool visible)
    {
        var s = Start(true);
        Visit(ref s, t);
        Assert.Equal(Sub(32000, y), s.Origin);
        Assert.Equal(Sub(0, vy), s.Velocity);
        Assert.Equal(phase, s.Phase);
        Assert.Equal(visible, s.Visible);
        Assert.Equal(t == 86 ? 10 : 2, s.Routine);
        Visit(ref s, 87 - t);
        Assert.False(s.Alive);
    }

    [Theory]
    [InlineData(false, 29)]
    [InlineData(true, 33)]
    public void FollowersSampleTheFourthAndEighthMostRecentIntegerCoordinates(bool far, int first)
    {
        var s = Start(false);
        Visit(ref s, first - 1);
        Assert.True(s.Follow(far, out var blank));
        Assert.Equal(new Vector(0x7F00, 0x7F00), blank);
        Visit(ref s);
        Assert.True(s.Follow(far, out var firstPoint));
        Assert.Equal(new Vector(128, 94), firstPoint);
        Visit(ref s, 32);
        Assert.True(s.Follow(far, out var wrapped));
        Assert.Equal(new Vector(224, 101), wrapped);
    }

    [Fact]
    public void OffscreenDrainMarksTheEndOnceAndReleasesAfterThirtyMoreVisits()
    {
        var s = Start(false);
        Visit(ref s, 80);
        Assert.Equal(Sub(74240, 24944), s.Origin);
        Assert.False(s.Visible);
        Assert.Equal(2, s.Routine);
        Visit(ref s, 2);
        Assert.Equal((10, 1, 92), ((int)s.Routine, (int)s.Phase, s.Cursor));
        Visit(ref s, 4);
        Assert.False(s.Follow(false, out _));
        Visit(ref s, 4);
        Assert.False(s.Follow(true, out _));
        Visit(ref s, 21);
        Assert.True(s.Alive);
        Visit(ref s);
        Assert.False(s.Alive);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HitUsesSeparateBlockingAndDrainSchedules(bool charged)
    {
        var s = Start(charged, right: false);
        Visit(ref s, 27);
        var origin = s.Origin;
        s.Contact();
        Visit(ref s);
        Assert.Equal(charged ? 0x3E : 0x3D, s.Cue);
        Assert.Equal(charged ? 0 : 8, s.ScanBlock);
        Assert.Equal(charged, s.CanDamage);
        Visit(ref s);
        Assert.Equal(0, s.Cue);
        Assert.Equal(charged ? 1 : 8, s.ScanBlock);
        Assert.False(s.CanDamage);
        Visit(ref s);
        Assert.Equal(charged, s.CanDamage);
        Visit(ref s, charged ? 15 : 22);
        Assert.Equal(origin, s.Origin);
        Assert.Equal(10, s.Routine);
        Visit(ref s, charged ? 1 : 31);
        Assert.False(s.Alive);
    }

    [Fact]
    public void SideContactReversesOnTheFollowingVisitWithoutClippingTheFraction()
    {
        var s = Start(false, 1);
        CollisionData Wall(int x, int y) => x >= 144 ? (CollisionData)0x33 : 0;
        for (int i = 0; i < 3; i++) s.Step(Art, 0, 0, Wall);
        Assert.True(s.Right);
        Assert.False(s.WallSpark);
        Assert.Equal(FixedSingle.FromPixelsAndSubPixels(134, 128), s.Origin.X);
        s.Step(Art, 0, 0, Wall);
        Assert.False(s.Right);
        Assert.True(s.WallSpark);
        Assert.Equal(131, s.Origin.X.Floor());
    }

    [Fact]
    public void AThirdVerticalBounceDefersTheHistoryMarkerWithoutMovingAgain()
    {
        var s = Start(false, 1);
        for (int n = 0; n < 4; n++)
        {
            Vector start = s.Origin;
            s.Step(Art, 0, 0, (_, _) => (CollisionData)0x33);
            Assert.Equal(n != 0, s.VerticalBounce);
            if (n < 3) Assert.Equal(2, s.Routine);
            else
            {
                Assert.Equal(start, s.Origin);
                Assert.Equal(10, s.Routine);
                Assert.Equal(0, s.Phase);
            }
        }
    }
}
