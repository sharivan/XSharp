using XSharp.Enemies.X2;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class PararoidS38OpeningTests
{
    [Fact]
    public void OpeningMatchesTheCapturedActorUpdates()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", "pararoid-s38-opening.csv");
        var rows = File.ReadLines(path).Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).ToArray();
        Assert.Equal(338, rows.Length);
        var opening = new PararoidS38Opening((2976, 352));
        int frame = 2198;
        int tick = 100;
        foreach (var row in rows)
        {
            byte cue = opening.Advance(2890, 2816, point => point.Y >= 448 ? CollisionData.SOLID : CollisionData.NONE);
            int[] actual =
            [
                frame++, unchecked((byte)tick++), (int)opening.Phase * 2,
                ToSubpixels(opening.Origin.X), ToSubpixels(opening.Origin.Y),
                ToSubpixels(opening.Velocity.X), unchecked((ushort)-ToSubpixels(opening.Velocity.Y)),
                opening.Animation.Flags, opening.Animation.Remaining, opening.Animation.ScriptAddress,
                opening.Animation.Frame, cue
            ];
            row[10] &= 127; // The original pose byte also carries a renderer attribute.
            Assert.True(row.SequenceEqual(actual),
                $"Frame {row[0]} expected [{string.Join(", ", row)}], actual [{string.Join(", ", actual)}]");
        }
        Assert.Equal(PararoidS38OpeningPhase.Handoff, opening.Phase);
    }

    private static int ToSubpixels(FixedSingle value)
    {
        return value.RawValue >> (FixedSingle.FIXED_BITS_COUNT - 8);
    }

    private static PararoidS38Opening Before(int frame)
    {
        var opening = new PararoidS38Opening((2976, 352));
        for (int i = 2198; i < frame; i++)
            opening.Advance(2890, 2816, p => p.Y >= 448 ? CollisionData.SOLID : CollisionData.NONE);
        return opening;
    }

    private static CollisionData Cells(Vector point, int left, int top, int mask)
    {
        int x = point.X.Floor() - left, y = point.Y.Floor() - top;
        return x is >= 0 and < 32 && y is >= 0 and < 16 && (mask & (1 << (x >> 4))) != 0
            ? CollisionData.SOLID : CollisionData.NONE;
    }

    // $01:C8D2, isolated two-cell replacements on the first moving visit.
    [Theory]
    [InlineData(0, 753984, 89136, -976, 2958)]
    [InlineData(1, 753984, 91440, 0, 2940)]
    [InlineData(2, 750144, 89136, -976, 2943)]
    [InlineData(3, 750144, 91440, 0, 2934)]
    public void SideCorrectionPrecedesCeilingAndTheLastProbeSurvivesIntoDescent(
        int mask, int x, int y, int vy, int lastX)
    {
        var opening = Before(2417);
        Assert.Equal(PararoidS38OpeningPhase.Rising, opening.Phase);
        var probes = new List<Vector>();
        Assert.Equal(0, opening.Advance(2890, 2816, p =>
        {
            probes.Add(p);
            return Cells(p, 2928, 336, mask);
        }));
        Assert.Equal(new Vector(2958, 348), probes[0]);
        Assert.Equal(new Vector(lastX, 343), probes[^1]);
        Assert.Equal((x, y, 320, vy), (ToSubpixels(opening.Origin.X), ToSubpixels(opening.Origin.Y),
            ToSubpixels(opening.Velocity.X), ToSubpixels(opening.Velocity.Y)));
        Assert.Equal(vy == 0 ? PararoidS38OpeningPhase.Falling : PararoidS38OpeningPhase.Rising, opening.Phase);
        Assert.Equal(46, opening.Animation.Frame);
        Assert.Equal(3, opening.Animation.Remaining);
        if (vy != 0)
            return;

        opening = BossSnapshot.Restore(opening, named: true);
        probes.Clear();
        opening.Advance(2890, 2816, p => { probes.Add(p); return CollisionData.NONE; });
        Assert.Equal(new Vector(lastX + 1, 352), Assert.Single(probes));
        Assert.Equal(48, ToSubpixels(opening.Velocity.Y));
        Assert.Equal(2, opening.Animation.Remaining);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void FallingRetainsTheRightApexProbeAndOnlyMaterial3BStartsSixtyVisits(int mask)
    {
        var opening = Before(2438);
        var probes = new List<Vector>();
        opening.Advance(2890, 2816, p => { probes.Add(p); return CollisionData.NONE; });
        Assert.Equal(PararoidS38OpeningPhase.Falling, opening.Phase);
        Assert.Equal(new Vector(2984, 316), probes[^1]);
        Assert.Equal(0, ToSubpixels(opening.Velocity.Y));
        if (mask == 3)
            opening = BossSnapshot.Restore(opening, named: false);
        for (int i = 2439; i < 2475; i++)
            opening.Advance(2890, 2816, _ => CollisionData.SOLID2);
        Assert.Equal(PararoidS38OpeningPhase.Falling, opening.Phase);
        probes.Clear();
        opening.Advance(2890, 2816, p =>
        {
            probes.Add(p);
            return Cells(p, 3008, 448, mask);
        });
        Assert.Equal(new Vector(3030, 448), Assert.Single(probes));
        Assert.Equal((772544, 113472, 320, 1776), (ToSubpixels(opening.Origin.X), ToSubpixels(opening.Origin.Y),
            ToSubpixels(opening.Velocity.X), ToSubpixels(opening.Velocity.Y)));
        if ((mask & 2) == 0)
        {
            Assert.Equal(PararoidS38OpeningPhase.Falling, opening.Phase);
            opening.Advance(2890, 2816, _ => CollisionData.SOLID);
            Assert.Equal(1824, ToSubpixels(opening.Velocity.Y));
        }
        for (int i = 0; i < 60; i++)
        {
            Assert.Equal(PararoidS38OpeningPhase.Settling, opening.Phase);
            opening.Advance(2890, 2816, _ => throw new InvalidOperationException("Unexpected settling probe."));
        }
        Assert.Equal(PararoidS38OpeningPhase.Handoff, opening.Phase);
    }

    [Fact]
    public void PlayerThresholdAndCameraBothGateAssembly()
    {
        var opening = new PararoidS38Opening((2976, 352));
        static CollisionData NoTerrain(Vector _) => CollisionData.NONE;
        Assert.Equal(0, opening.Advance(null, 2816, NoTerrain));
        Assert.Equal(0, opening.Advance(2848, 2816, NoTerrain));
        Assert.Equal(0, opening.Advance(2849, 2815, NoTerrain));
        Assert.Equal(PararoidS38OpeningPhase.Waiting, opening.Phase);
        Assert.Equal(0x75, opening.Advance(2849, 2816, NoTerrain));
        Assert.Equal(PararoidS38OpeningPhase.Assembling, opening.Phase);
    }

    [Fact]
    public void DefeatEffectOnlyDrawsRandomValuesOnTheSixteenUpdateGate()
    {
        static ushort UnexpectedDraw() => throw new InvalidOperationException("An off-gate update consumed RNG.");
        for (int tick = 0; tick < 256; tick++)
        {
            if ((tick & 15) == 0)
                continue;
            var update = PararoidS38Arena.DefeatEffect((3000, 440), (byte) tick, UnexpectedDraw);
            Assert.Equal(0, update.Sound);
            Assert.Null(update.Flash);
        }
    }

    [Theory]
    [InlineData(0, 0x23)]
    [InlineData(1, 0x26)]
    public void DefeatEffectDrawsCueBeforeTheTwoIndependentOffsets(ushort firstDraw, byte expectedCue)
    {
        var values = new Queue<ushort>([firstDraw, 0x10, 0x0020]);
        var update = PararoidS38Arena.DefeatEffect((3000.75, 440.25), 16, values.Dequeue);
        Assert.Equal(expectedCue, update.Sound);
        Assert.Equal(new Vector(3012, 440), update.Flash);
        Assert.Empty(values);
    }
}
