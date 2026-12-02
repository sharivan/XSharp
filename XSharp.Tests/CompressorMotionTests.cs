using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class CompressorMotionTests
{
    private sealed class Rig
    {
        internal CompressorMotion Body = new((100.5, 100.25));
        internal ushort X = 100, Y = 200;
        internal bool Pressure;
        internal byte Below;
        internal int Contacts;
        internal List<CompressorTerrainQuery> Queries = [];
        internal void Step()
        {
            Body.Advance(X, Y, Pressure, q => { Queries.Add(q); return new(q.Moved, 0, Below, 0, 0, 80); }, () => Contacts++);
        }

        internal void Descend()
        {
            Step();
            for (int i = 0; i < 20; i++)
                Step();
            Assert.Equal(6, Body.Mode);
        }
    }
    [Fact]
    public void InitializerSeparatesPlacementLogicalOriginAndNativeHomeInteger()
    {
        var r = new Rig();
        Assert.Equal(new Vector(100.5, 83.25), r.Body.Origin);
        Assert.Equal(83, r.Body.HomeY);
        Assert.Equal(-512, r.Body.Upward);
        Assert.Equal(20, r.Body.ShakeClock);
        Assert.Equal(1, r.Body.MoveClock);
    }
    [Theory]
    [InlineData(131, 83, false, 4)]
    [InlineData(132, 83, false, 2)]
    [InlineData(69, 83, false, 4)]
    [InlineData(68, 83, false, 2)]
    [InlineData(100, 82, false, 2)]
    [InlineData(400, 0, true, 4)]
    public void ActivationUsesStrictThirtyTwoPixelGateAndPlayerBelowOrPressureActor(ushort x, ushort y, bool pressure, int mode)
    {
        var r = new Rig { X = x, Y = y, Pressure = pressure };
        r.Step();
        Assert.Equal(mode, r.Body.Mode);
        Assert.Equal(1, r.Contacts);
        Assert.Empty(r.Queries);
    }
    [Fact]
    public void TwentyShakeUpdatesPrecedeFirstAcceleratedDescentAndRestoreAnchorX()
    {
        var r = new Rig();
        r.Descend();
        Assert.Empty(r.Queries);
        r.Step();
        Assert.Equal(-592, r.Body.Upward);
        Assert.Equal(new Vector(100.5, 85.5625), r.Body.Origin);
        Assert.Single(r.Queries);
        Assert.False(r.Body.RequestsImpact);
    }
    [Fact]
    public void ShakeChangesOnlyTheLowIntegerXByte()
    {
        var r = new Rig { Body = new((1.5, 100.25)) };
        r.X = 1;
        r.Step();
        r.Step();
        Assert.Equal(255.5, (double) r.Body.Origin.X);
        r.Step();
        Assert.Equal(1.5, (double) r.Body.Origin.X);
    }
    [Fact]
    public void NonzeroNativeBelowTileQueuesOneImpactThenFortyFourTickHoldAndFixedReturn()
    {
        var r = new Rig();
        r.Descend();
        r.Below = 14;
        r.Step();
        Assert.True(r.Body.RequestsImpact);
        Assert.Equal(8, r.Body.Mode);
        Assert.Equal(44, r.Body.MoveClock);
        Assert.Equal(384, r.Body.Upward);
        Vector impact = r.Body.Origin;
        for (int i = 0; i < 43; i++)
        {
            r.Step();
            Assert.Equal(impact, r.Body.Origin);
            Assert.False(r.Body.RequestsImpact);
        }
        r.Step();
        Assert.Equal(impact - (0, 1.5), r.Body.Origin);
        Assert.False(r.Body.RequestsImpact);
    }
    [Fact]
    public void ReturnCrossesIntegerHomeAndKeepsNextDescentThirtyTwoTickMoveGate()
    {
        var r = new Rig();
        r.Descend();
        r.Below = 1;
        r.Step();
        for (int i = 0; i < 100 && r.Body.Mode != 2; i++)
            r.Step();
        Assert.Equal(2, r.Body.Mode);
        Assert.Equal(32, r.Body.MoveClock);
        Assert.Equal(-512, r.Body.Upward);
        r.Descend();
        int queries = r.Queries.Count;
        for (int i = 0; i < 31; i++)
            r.Step();
        Assert.Equal(queries, r.Queries.Count);
        r.Step();
        Assert.Equal(queries + 1, r.Queries.Count);
    }
    [Fact]
    public void SnapshotRetainsImpactAnimationHoldAndLaterMotion()
    {
        var r = new Rig();
        r.Descend();
        r.Below = 1;
        r.Step();
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(r.Body);
        var expected = Observe();
        stream.Position = 0;
        r.Body = (CompressorMotion) serializer.ReadObject();
        Assert.Equal(expected, Observe());
        string[] Observe()
        {
            var rows = new List<string>();
            for (int i = 0; i < 90; i++)
            {
                r.Step();
                rows.Add($"{r.Body.Origin}:{r.Body.Mode}:{r.Body.MoveClock}:{r.Body.Animation.Frame}:{r.Body.RequestsImpact}");
            }
            return rows.ToArray();
        }
    }
}
