using XSharp.Engine;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Input = XSharp.Engine.Players.X3TriadNode.Input;

namespace XSharp.Tests;

public class TriadThunderTests
{
    private static readonly Input Start = new((128, 112), true);

    [Theory]
    [InlineData(0, 0, -4)]
    [InlineData(1, -4, 4)]
    [InlineData(2, 4, 4)]
    public void NodesKeepSlotFractionsAndFollowPlayerPixelMotion(int index, int dx, int dy)
    {
        var node = new X3TriadNode();
        var rng = new RNG();
        node.Begin(index, Start, new(0x10D8, 128, 64));
        Assert.Equal(index == 0 ? (byte?)0x3C : null, node.Sound);
        Assert.False(node.CanDamage);
        for (int i = 1; i <= 38; i++)
        {
            node.Step(Start with { Player = (128.875 + i, 112.5 - i) }, rng, () => throw new Exception());
            int travel = System.Math.Min(8, i);
            Assert.Equal(new Vector(128.5 + i + dx * travel, 104.25 - i + dy * travel), node.Origin);
            Assert.Equal(new Vector(dx, dy), node.Velocity);
            Assert.Equal(i >= 8, node.CanDamage);
            Assert.Equal(i < 8 ? 0 : i < 38 ? 2 : 4, node.Phase);
            Assert.Equal(i == 38 ? index : (int?)null, node.ArcRequested);
            if (i == 8) Assert.Equal(3, node.Image);
            Assert.Equal(i >= 12 && i < 38 ? 0xC0 : 0x80, node.SlotFlags);
        }
        Assert.Equal(38, node.Timer);
        Assert.Equal(RNG.INITIAL_SEED, rng.Value);
    }

    [Fact]
    public void ThreeReversalsShareOneDebitEachAndEndWithIndependentDelays()
    {
        var nodes = new[] { new X3TriadNode(), new X3TriadNode(), new X3TriadNode() };
        for (int i = 0; i < 3; i++) nodes[i].Begin(i, Start);
        var rng = new RNG();
        int debits = 0;
        for (int tick = 1; tick <= 328; tick++)
        {
            foreach (var node in nodes)
                node.Step(Start with { LeaderRestarted = nodes[0].Restarted }, rng, () => { debits++; return true; });
            if (tick is 76 or 160 or 244)
                Assert.All(nodes, node =>
                {
                    Assert.True(node.Restarted);
                    Assert.Equal(16, node.Timer);
                    Assert.Equal(tick != 160, node.Flipped);
                    Assert.False(node.CanDamage);
                });
            if (tick == 92)
            {
                Assert.Equal(new Vector(128, 152), nodes[0].Origin);
                Assert.Equal(new Vector(160, 88), nodes[1].Origin);
                Assert.Equal(new Vector(96, 88), nodes[2].Origin);
            }
        }
        Assert.Equal(3, debits);
        var expected = new RNG();
        foreach (var node in nodes)
        {
            Assert.Equal(6, node.Phase);
            Assert.Equal(16 + node.Index, node.ArcRequested);
            Assert.Equal(10 + (expected.NextValue() & 7), node.Timer);
            Assert.Equal(9, node.Image);
        }
        Assert.Equal(expected.Value, rng.Value);
    }

    [Theory]
    [InlineData(3, true, 0, false)]
    [InlineData(4, false, 1, false)]
    [InlineData(4, true, 1, true)]
    public void FourHeldTicksAndAmmoRequiredToRepeat(int held, bool ammo, int calls, bool restart)
    {
        var node = new X3TriadNode();
        var rng = new RNG();
        int charges = 0;
        node.Begin(0, Start);
        for (int i = 1; i <= 76; i++)
            node.Step(Start with { HoldingShot = i > 76 - held }, rng, () => { charges++; return ammo; });
        Assert.Equal(calls, charges);
        Assert.Equal(restart, node.Restarted);
        Assert.Equal(restart ? 0xC0 : 0x80, node.SlotFlags);
    }

    [Fact]
    public void BrokenLinkEndsContactAndSpentNodeDropsUntilHidden()
    {
        var node = new X3TriadNode();
        var rng = new RNG();
        node.Begin(0, Start);
        void Step(Input input) => node.Step(input, rng, () => throw new Exception());
        for (int i = 0; i < 8; i++) Step(Start);
        Step(Start with { Linked = false });
        Assert.Equal(16, node.ArcRequested);
        Assert.Equal(0, node.SlotFlags);
        Assert.False(node.CanDamage);
        while (node.Timer > 0) Step(Start);
        for (int i = 1; i <= 34; i++)
        {
            Step(Start);
            Assert.Equal(new Vector(0, System.Math.Min(i, 33) / 8.0), node.Velocity);
        }
        for (int i = 0; i < 60 && node.Visible; i++) Step(Start);
        Assert.False(node.Visible);
        Step(Start);
        Assert.Equal(10, node.Routine);
        Step(Start);
        Assert.Equal(0, node.Routine);
    }
}
