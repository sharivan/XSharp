using System.Reflection;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1LadderYadderControlTests
{
    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to the pinned source.";
        }
    }

    [SourceRomFact]
    public void NativeAnimationSidecarAndRuntimeTablesRegenerateFromThePinnedRom()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", rom.Sha1);
        var a = XSharp.Tools.Enemies.NativeAnimationExtractor.Extract(rom, 0x78, 4);
        var art = XSharp.Enemies.X1.LadderYadder.Data.Art;
        Assert.Equal(9, art.Frames.Length);
        Assert.Equal(a.Table, art.OriginalAnimation.Table);
        foreach (var segment in a.Segments)
            for (int i = 0; i < segment.Bytes.Length; i++)
            {
                Assert.Equal(segment.Bytes[i], X1LadderYadderData.Read(segment.Address + i, true));
                Assert.Equal(segment.Bytes[i], art.OriginalAnimation.Read(segment.Address + i, true));
            }
        foreach (var range in new[] { (0x86D16F, 7), (0x86EFD7, 30) })
            for (int i = 0; i < range.Item2; i++)
                Assert.Equal(rom.Read(range.Item1 + i, 1)[0], X1LadderYadderData.Read(range.Item1 + i, true));
    }

    [Fact]
    public void NativeClimbWaitsThirtyTwoUpdatesThenMovesThirtyOneBeforeTurning()
    {
        var c = New(); int probes = 0;
        byte Ladder(ushort x, ushort y) { probes++; return 0x12; }
        for (int i = 0; i < 32; i++) c.Advance(Ladder);
        Assert.Equal(new Vector(100, 100), c.Origin);
        Assert.Equal(0, probes); Assert.Equal(4, c.Subphase);
        for (int i = 0; i < 31; i++) c.Advance(Ladder);
        Assert.Equal(new Vector(100, 69), c.Origin);
        Assert.Equal(31, probes);
        c.Advance(Ladder);
        Assert.Equal(32, c.HoldWait); Assert.Equal(-256, c.Upward);
        Assert.Equal(31, probes);
        for (int i = 0; i < 32; i++) c.Advance(Ladder);
        Assert.Equal(new Vector(100, 69), c.Origin);
        for (int i = 0; i < 31; i++) c.Advance(Ladder);
        Assert.Equal(new Vector(100, 100), c.Origin);
        Assert.Equal(0, c.Phase); // No invented autonomous transition to dormant extension branches.
    }

    [Theory]
    [InlineData(0)] [InlineData(0x11)] [InlineData(0x13)]
    public void OnlyRawLadder12AllowsMotionTowardTheProbe(int terrain)
    {
        var c = New(); for (int i = 0; i < 32; i++) c.Advance((_, _) => 0x12);
        var points = new List<(ushort, ushort)>();
        c.Advance((x, y) => { points.Add((x, y)); return (byte)terrain; });
        Assert.Equal(new[] { ((ushort)100, (ushort)84) }, points);
        Assert.Equal(new Vector(100, 101), c.Origin);
        Assert.Equal(-256, c.Upward); Assert.Equal(32, c.TurnWait);
        c.Advance((x, y) => { points.Add((x, y)); return 0x12; });
        Assert.Equal(((ushort)100, (ushort)117), points[1]);
        Assert.Equal(new Vector(100, 102), c.Origin);
    }

    [Fact]
    public void SubpixelCoordinatesSurviveClimbAndBothIntegerExtensionAssignments()
    {
        var c = new X1LadderYadderControl();
        c.Initialize(new(FixedSingle.FromSubpixels(100 * 256 + 91), FixedSingle.FromSubpixels(100 * 256 + 173)));
        for (int i = 0; i < 37; i++) c.Advance((_, _) => 0x12);
        Assert.Equal(91, c.Origin.X.RawValue >> 8 & 255); Assert.Equal(173, c.Origin.Y.RawValue >> 8 & 255);
        SetPhase(c, 2); c.Advance((_, _) => throw new Exception("Extension must not probe terrain"));
        Assert.Equal(FixedSingle.FromSubpixels(110 * 256 + 91), c.Origin.X);
        Assert.Equal(173, c.Origin.Y.RawValue >> 8 & 255);
        for (int i = 1; i < 30; i++) c.Advance((_, _) => 0x12);
        Assert.Equal(4, c.Phase);
        c.Advance((_, _) => 0x12);
        Assert.Equal(FixedSingle.FromSubpixels(100 * 256 + 91), c.Origin.X);
    }

    [Fact]
    public void NativeExtensionUsesAnimationFlagsForOffsetsAndCollisionAdmission()
    {
        var c = New(); SetPhase(c, 2);
        for (int i = 0; i < 9; i++) c.Advance((_, _) => throw new Exception());
        Assert.Equal(110, c.Origin.X.Floor()); Assert.True(c.Interactive); Assert.Equal(3, c.Animation.Frame);
        c.Advance((_, _) => throw new Exception());
        Assert.Equal(115, c.Origin.X.Floor()); Assert.False(c.Interactive); Assert.Equal(4, c.Animation.Frame);
        for (int i = 0; i < 10; i++) c.Advance((_, _) => throw new Exception());
        Assert.Equal(114, c.Origin.X.Floor()); Assert.False(c.Interactive); Assert.Equal(0, c.Attributes);
        for (int i = 0; i < 10; i++) c.Advance((_, _) => throw new Exception());
        Assert.Equal(4, c.Phase);
        c.Advance((_, _) => 0x12);
        Assert.True(c.Right); Assert.Equal(100, c.Origin.X.Floor()); Assert.False(c.Interactive);
    }

    [Fact]
    public void ReturnBranchCountsOnlyActiveMotionAndRetractsToItsOtherSide()
    {
        var c = New();
        for (int i = 0; i < 32; i++) c.Advance((_, _) => 0x12);
        SetPhase(c, 4);
        for (int i = 0; i < 32; i++) c.Advance((_, _) => 0x12);
        Assert.Equal(60, c.ReturnWait);
        for (int i = 0; i < 32; i++) c.Advance((_, _) => 0x12);
        Assert.Equal(28, c.ReturnWait); Assert.Equal(2, c.Subphase);
        for (int i = 0; i < 32; i++) c.Advance((_, _) => 0x12);
        Assert.Equal(28, c.ReturnWait);
        for (int i = 0; i < 28; i++) c.Advance((_, _) => 0x12);
        Assert.Equal(6, c.Phase);
        c.Advance((_, _) => throw new Exception());
        Assert.Equal(86, c.Origin.X.Floor());
        for (int i = 1; i < 20; i++) c.Advance((_, _) => throw new Exception());
        Assert.Equal(90, c.Origin.X.Floor()); Assert.Equal(0x70, c.Attributes); Assert.True(c.Interactive);
        for (int i = 20; i < 30; i++) c.Advance((_, _) => throw new Exception());
        Assert.Equal(0, c.Phase);
        c.Advance((_, _) => 0x12);
        Assert.Equal(100, c.Origin.X.Floor()); Assert.False(c.Right);
    }

    [Fact]
    public void AnimationProgramsGeometryAndDamageRowsRetainTheirNativeIdentity()
    {
        var c = New(); Assert.Equal(new Box(-7, -12, 14, 24), c.Hitbox);
        Assert.Equal(1, X1LadderYadderData.Read(0x86EFD7, true));
        Assert.Equal(2, X1LadderYadderData.Read(0x86EFD8, true));
        Assert.Equal(4, X1LadderYadderData.Read(0x86EFDA, true));
        for (int i = 0; i < 1024; i++)
        {
            c.Advance((_, _) => 0x12);
            Assert.Equal(0, c.Phase); Assert.InRange(c.Animation.Frame, (byte)0, (byte)2);
            Assert.InRange(c.Origin.Y.Floor(), 69, 100);
        }
    }

    private static X1LadderYadderControl New() { var c = new X1LadderYadderControl(); c.Initialize((100, 100)); return c; }
    [Theory]
    [InlineData(164, 100, false, false)]
    [InlineData(165, 100, true, false)]
    [InlineData(132, 100, false, true)]
    [InlineData(133, 100, false, false)]
    [InlineData(100, 116, false, true)]
    [InlineData(100, 117, false, false)]
    [InlineData(100, 164, false, false)]
    [InlineData(100, 165, true, false)]
    public void NativeDrawWindowAndRetirementMarginsAreIndependent(int cameraX, int cameraY, bool outside, bool visible)
    {
        var c = New();
        Assert.Equal(outside, c.OutsideCamera(cameraX, cameraY));
        Assert.Equal(visible, c.VisibleInCamera(cameraX, cameraY));
    }

    private static void SetPhase(X1LadderYadderControl c, byte phase)
        {
        typeof(X1LadderYadderControl).GetProperty(nameof(c.Phase))!.SetValue(c, phase);
        typeof(X1LadderYadderControl).GetProperty(nameof(c.Subphase))!.SetValue(c, (byte)0);
    }
}
