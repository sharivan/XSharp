using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class IntroCrusherTests
{
    [Fact]
    public void RecycledHeadRetainsMotionUntilItsFallDispatchClearsIt()
    {
        var motion = new CrusherMotion((1664, 288));
        motion.RestoreHeadVelocity(64, -512);
        void Tick() => motion.AdvanceHead(_ => throw new InvalidOperationException(),
            _ => 0, () => 0, () => false, _ => { }, (_, _) => { });
        Tick();
        Tick();
        Assert.Equal(64, motion.HeadHorizontal);
        Assert.Equal(-512, motion.HeadUpward);
        Assert.Equal(new Vector(1664, 288), motion.HeadOrigin);
        motion.BodyHit(0);
        Tick();
        Assert.Equal(0, motion.HeadHorizontal);
        Assert.Equal(0, motion.HeadUpward);
    }

    [Fact]
    public void DetachedHeadDoesNotUseGroundedProbePaddingBeforeItsFirstLanding()
    {
        var motion = new CrusherMotion((1547, 344));
        int effects = 0;
        byte Tile(Vector p) => p.Y < 368 ? (byte)0 : (byte)53;
        X1TerrainResult Resolve(CrusherTerrainQuery q) => X1EnemyTerrain.Resolve(q.Moved,
            (ushort)q.Previous.X.Floor(), (ushort)q.Previous.Y.Floor(), q.Upward, 64, q.Airborne, false,
            new(0, 8, 8, 8, 4), p => Tile((p.X, p.Y)));
        void Tick() => motion.AdvanceHead(Resolve, Tile, () => 0, () => false, _ => { }, (_, _) => effects++);

        Tick();
        motion.BodyHit(0);
        Tick();
        motion.HeadHit(0);
        Assert.Equal(48, motion.HeadHealth);
        foreach (double y in new[] { 344.25, 344.75, 345.5, 346.5, 347.75, 349.25, 351.0 })
        {
            Tick();
            Assert.True(motion.HeadAlive);
            Assert.Equal(new Vector(1547, y), motion.HeadOrigin);
            Assert.Equal(0, effects);
        }
        Tick();
        Assert.False(motion.HeadAlive);
        Assert.Equal(0, motion.HeadHealth);
        Assert.Equal(new Vector(1547, 351), motion.HeadOrigin);
        Assert.Equal(1, effects);
    }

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
