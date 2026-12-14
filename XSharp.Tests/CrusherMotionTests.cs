using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class CrusherMotionTests
{
    private sealed class Rig
    {
        internal CrusherMotion Body = new((128.5, 128.25));
        internal bool Allocates = true;
        internal int Allocations, Bursts, RandomCalls, Breaks;
        internal byte BodyContact;
        internal int FloorY = 224;
        internal List<(Vector Origin, int Drop)> Effects = [];
        internal List<CrusherTerrainQuery> Queries = [];
        internal byte Tile(Vector p)
        {
            return p.Y >= FloorY ? (byte) 53 : (byte) 0;
        }

        internal X1TerrainResult Terrain(CrusherTerrainQuery q)
        {
            Queries.Add(q);
            if (q.Head && q.Moved.Y >= FloorY)
                return new((q.Moved.X, FloorY), 4, 53, 0, 0, 64);
            return new(q.Moved, q.Head ? (byte) 0 : BodyContact, 0, 0, q.Airborne, 64);
        }
        internal void Parent()
        {
            Body.AdvanceBody(Terrain, Tile, (p, row) => Effects.Add((p, row)), p => { Bursts++; return false; });
        }

        internal void Head()
        {
            Body.AdvanceHead(Terrain, Tile, () => { RandomCalls++; return 15; }, () => { Allocations++; return Allocates; }, p => { Breaks++; FloorY += 16; }, (p, row) => Effects.Add((p, row)));
        }

        internal void Step()
        {
            Parent();
            Head();
        }
        internal void Until(Func<bool> done)
        {
            for (int i = 0; i < 2000 && !done(); i++)
                Step();
            Assert.True(done());
        }
        internal void Extend()
        {
            Until(() => Body.ChainsPresent);
        }
    }
    [Fact]
    public void ParentPatrolMovesThreeQuartersPixelOnlyAfterInitializerAndReversesAtAnchorBounds()
    {
        var r = new Rig();
        r.Parent();
        Assert.Equal(new Vector(128.5, 128.25), r.Body.BodyOrigin);
        r.Parent();
        Assert.Equal(new Vector(127.75, 128.25), r.Body.BodyOrigin);
        Assert.Equal(new Vector(127.5, 128.25), r.Body.HeadOrigin); // Integer copy retains the child's own fractions.
        // No dig targets: use an explicit empty point service for this patrol-only branch.
        for (int i = 0; i < 100; i++)
            r.Body.AdvanceBody(r.Terrain, _ => 0, (p, row) => { }, p => false);
        Assert.True(r.Body.BodyHorizontal > 0);
        Assert.Equal(XSharp.Engine.Direction.RIGHT, r.Body.Facing);
    }
    [Fact]
    public void BodyWallContactReversesWithoutASecondPhysicsTick()
    {
        var r = new Rig();
        r.Parent();
        r.BodyContact = 2;
        r.Parent();
        Assert.Equal(192, r.Body.BodyHorizontal);
        Assert.Equal(127.75, (double) r.Body.BodyOrigin.X);
    }
    [Fact]
    public void DigTargetOpensTheNativePreparationThenEmitsSilentBurstAndAllocatesSevenLinks()
    {
        var r = new Rig();
        r.Extend();
        Assert.Equal(4, r.Body.BodyPhase);
        Assert.Equal(4, r.Body.HeadPhase);
        Assert.Equal(1, r.Bursts);
        Assert.Equal(1, r.Allocations);
        Assert.Equal(7, r.Body.ChainOrigins.Length);
        Assert.Empty(r.Effects);
        Assert.Equal(0, r.RandomCalls);
        Assert.Equal(15, r.Body.HeadAnimation.Frame);
    }
    [Fact]
    public void FailedChainAllocationReturnsBothPartsToPatrolWithoutGenericShots()
    {
        var r = new Rig { Allocates = false };
        r.Until(() => r.Allocations == 1);
        Assert.False(r.Body.ChainsPresent);
        Assert.Equal(0, r.Body.BodyPhase);
        Assert.Equal(0, r.Body.HeadPhase);
    }
    [Fact]
    public void LinkInterpolationKeepsSevenOrderedIntegerMidpointsBetweenCarrierAndHead()
    {
        var r = new Rig();
        r.Extend();
        for (int i = 0; i < 12; i++)
            r.Step();
        Assert.True(r.Body.HeadOrigin.Y > r.Body.BodyOrigin.Y);
        var y = r.Body.ChainOrigins.Select(p => p.Y.Floor()).ToArray();
        Assert.Equal(y.Order().ToArray(), y);
        Assert.All(r.Body.ChainOrigins, p => Assert.Equal(r.Body.HeadOrigin.X.Floor(), p.X.Floor()));
        Assert.InRange(y[0], r.Body.BodyOrigin.Y.Floor(), r.Body.HeadOrigin.Y.Floor());
        Assert.InRange(y[6], r.Body.BodyOrigin.Y.Floor(), r.Body.HeadOrigin.Y.Floor());
    }
    [Fact]
    public void DrillingBreaksGroundAndEventuallySignalsReturnWithoutInfiniteFloorBounces()
    {
        var r = new Rig();
        r.Extend();
        r.Until(() => r.Body.HeadStep == 8);
        Assert.True(r.Breaks > 0);
        Assert.InRange(r.RandomCalls, 0, 2);
        r.Until(() => r.Body.HeadStep == 12);
        Assert.False(r.Body.ChainsPresent);
    }
    [Fact]
    public void DetachedDrillFallsOnceWithoutRestartingOrPullingItsDeadCarrier()
    {
        var r = new Rig();
        r.Step();
        r.Body.BodyHit(0);
        r.Step();
        Assert.Equal(4, r.Body.HeadStep);
        var start = r.Body.HeadOrigin;
        r.Step();
        Assert.True(r.Body.HeadOrigin.Y > start.Y);
        r.Until(() => !r.Body.HeadAlive);
        Assert.Equal(0, r.Allocations);
        Assert.Equal(0, r.RandomCalls);
        Assert.Equal(1, r.Breaks);
        Assert.Equal(new[] { 3, 0 }, r.Effects.Select(e => e.Drop));
    }

    [Fact]
    public void DetachedOffscreenHeadRetiresWithoutTerrainOrExplosion()
    {
        var r = new Rig();
        r.Step();
        r.Body.BodyHit(0);
        r.Step();
        r.Body.AdvanceHead(r.Terrain, r.Tile, () => 0, () => false,
            _ => throw new InvalidOperationException(), (_, _) => throw new InvalidOperationException(), visible: false);
        Assert.False(r.Body.HeadAlive);
        Assert.Empty(r.Queries);
    }

    [Fact]
    public void DetachedExtendedDrillReleasesLinksInOrderAndRetiresOnContact()
    {
        var r = new Rig();
        r.Extend();
        r.Body.BodyHit(0);
        r.Step();
        Assert.Equal(2, r.Body.HeadStep);
        for (int index = 0; index < 7; index++)
        {
            r.Step();
            Assert.False(r.Body.ChainExploding[index]);
            r.Step();
            Assert.True(r.Body.ChainExploding[index]);
        }
        r.Until(() => !r.Body.HeadAlive);
        Assert.False(r.Body.ChainsPresent);
        Assert.Equal(1, r.Allocations);
        Assert.Equal(0, r.RandomCalls);
    }

    [Fact]
    public void CarrierDeathDropsRowThreeAndLeavesItsIndependentHeadAlive()
    {
        var r = new Rig();
        r.Step();
        r.Body.BodyHit(0);
        r.Step();
        Assert.False(r.Body.BodyAlive);
        Assert.True(r.Body.HeadAlive);
        Assert.Equal(8, r.Body.HeadPhase);
        Assert.Equal(3, Assert.Single(r.Effects).Drop);
        r.Body.HeadHit(0);
        Assert.Equal(48, r.Body.HeadHealth);
        Assert.True(r.Body.HeadAlive);
    }
    [Fact]
    public void HeadDestroyedBeforeExtensionExplodesOnNextDispatchWithoutFalling()
    {
        var r = new Rig();
        r.Step();
        r.Body.HeadHit(0);
        r.Step();
        Assert.False(r.Body.BodyAlive);
        Assert.Equal(6, r.Body.HeadPhase);
        Assert.False(r.Body.HeadAlive);
        Assert.Empty(r.Queries);
        Assert.Equal(new[] { 3, 0 }, r.Effects.Select(e => e.Drop));
    }
    [Fact]
    public void DestroyedExtendedHeadExplodesLinksFromBottomToTopThenCleansUp()
    {
        var r = new Rig();
        r.Extend();
        r.Body.HeadHit(0);
        r.Step();
        Assert.Equal(14, r.Body.HeadStep);
        Assert.Equal(0, Assert.Single(r.Effects).Drop);
        r.Step();
        r.Step();
        Assert.True(r.Body.ChainExploding[6]);
        Assert.False(r.Body.ChainExploding[0]);
        r.Until(() => !r.Body.HeadAlive);
        Assert.False(r.Body.ChainsPresent);
        Assert.False(r.Body.BodyAlive);
        Assert.Equal(new[] { 0, 3 }, r.Effects.Select(e => e.Drop));
    }
    [Fact]
    public void SnapshotKeepsTheSharedSignalsClocksAndLinkCoordinatesDeterministic()
    {
        var r = new Rig();
        r.Extend();
        for (int i = 0; i < 12; i++)
            r.Step();
        int floor = r.FloorY;
        using var buffer = new MemoryStream();
        using var serializer = new BinarySerializer(buffer);
        serializer.WriteObject(r.Body);
        var expected = Observe();
        buffer.Position = 0;
        r.Body = (CrusherMotion) serializer.ReadObject();
        r.FloorY = floor;
        Assert.Equal(expected, Observe());
        string[] Observe()
        {
            var rows = new List<string>();
            for (int i = 0; i < 200; i++)
            {
                r.Step();
                rows.Add($"{r.Body.BodyOrigin}:{r.Body.HeadOrigin}:{r.Body.BodyPhase}:{r.Body.HeadStep}:{r.Body.ChainsPresent}:{string.Join(';', r.Body.ChainOrigins)}");
            }
            return rows.ToArray();
        }
    }
}
