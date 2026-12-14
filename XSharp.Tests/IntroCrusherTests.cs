using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class IntroCrusherTests
{
    [Fact]
    public void DrillTransfersVerticalMotionAndReturnSignalsOnTheNativeTicks()
    {
        var motion = new CrusherMotion((1968.25, 280.75), headSlot: (1968, 280.5));
        int floor = 368;
        byte Tile(Vector p) => (byte)(p.Y < floor ? 0 : floor == 368 ? 53 : 59);
        X1TerrainResult Resolve(CrusherTerrainQuery q) => X1EnemyTerrain.Resolve(q.Moved,
            (ushort)q.Previous.X.Floor(), (ushort)q.Previous.Y.Floor(), q.Upward, 64, q.Airborne, false,
            q.Head ? new(0, 8, 8, 8, 4) : new(0, -8, 15, 13, 0), p => Tile((p.X, p.Y)));
        int previous = 221;
        int frame = 1420;
        foreach (var line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "crusher.csv")).Skip(1))
        {
            int[] r = Array.ConvertAll(line.Split(','), int.Parse);
            Assert.Equal(frame++, r[0]);
            if (r[1] != previous)
            {
                motion.AdvanceHead(Resolve, Tile, () => (ushort)(floor == 384 ? 15 : 0),
                    () => true, _ => floor += 16, (_, _) => { });
                motion.CheckViewport(r[12], r[13], 256, 224);
                motion.AdvanceBody(Resolve, Tile, (_, _) => { }, _ => true, (r[1] & 1) != 0);
            }
            previous = r[1];
            int[] actual = [motion.BodyPhase, motion.BodyStep, motion.BodyOrigin.X.RawValue >> 8,
                motion.BodyOrigin.Y.RawValue >> 8, motion.BodyHorizontal, motion.BodyUpward, motion.BodyAnimation.Frame,
                motion.HeadPhase, motion.HeadOrigin.X.Floor(), motion.HeadOrigin.Y.Floor()];
            Assert.True(actual.SequenceEqual(r[2..12]) && motion.Retiring == (r[14] == 4), $"Expected {line}, actual {string.Join(',', actual)}");
        }
        Assert.Equal(1672, frame);
        Assert.True(motion.Retiring);
        motion.AdvanceHead(Resolve, Tile, () => 0, () => true, _ => { }, (_, _) => { });
        Assert.False(motion.HeadAlive);
        Assert.False(motion.BodyAlive);
        Assert.False(motion.ChainsPresent);
    }
}
