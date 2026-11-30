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
