using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Section = XSharp.Enemies.X1.HighwayCollapseSection;

namespace XSharp.Tests;

public sealed class HighwayCollapseMotionTests
{
    [Fact]
    public void DetachedSurfaceKeepsOriginalTileOffsetsAcrossFractionalMotion()
    {
        var anchor = new Vector(3984, 386.125);
        var corner = HighwayCollapse.SurfaceCorner(anchor);
        Assert.Equal(new Vector(3968, 351), corner);
        var cells = Enumerable.Range(0, 8).Select(i => corner + HighwayCollapse.CellOffset(i)).ToArray();
        Assert.Equal(8, cells.Distinct().Count());
        Assert.Equal(new[] { 2, 2, 2, 2, 4, 4, 4, 4 }, Enumerable.Range(0, 8).Select(i => HighwayCollapse.ChipCell(i, false)));
        Assert.Equal(new[] { 3, 3, 3, 3, 5, 5, 5, 5 }, Enumerable.Range(0, 8).Select(i => HighwayCollapse.ChipCell(i, true)));
        Assert.Equal(new Vector(3984, 399), cells[^1]);
        Assert.Equal(new Vector(3968, 352), (anchor + (0, 1)).RoundToFloor() + (corner - anchor.RoundToFloor()));
    }

    private static readonly Vector Start = (128.75, 162.5);

    // $86:A552 standing player with an integer center one pixel above the anchor.
    private static Box Player(Vector anchor) => new(anchor, (-6, -15), (6, 13));

    private sealed class Rig(Section section)
    {
        public readonly HighwayCollapseMotion Body = new(Start, section);
        public readonly List<string> Events = [];
        public readonly List<Vector> Patches = [];
        public Func<int, byte> Tile = _ => 0x34;

        public void Step(Box? player = null, bool landed = false)
        {
            Body.Advance(player, landed, p => Tile(p.X.Floor() - Start.X.Floor()),
                (right, initial) => Events.Add((right ? "R" : "L") + (initial ? "+" : "-")),
                (id, origin) =>
                {
                    Patches.Add(origin);
                    Events.Add(id.ToString());
                });
        }

        public void Activate() => Step(Player(Start - (0, 35)), true);

        public void WaitForRelease()
        {
            Assert.Equal(30, Body.Delay);
            for (int i = 29; i > 0; i--)
            {
                Step();
                Assert.Equal(i, Body.Delay);
                Assert.False(Body.Falling);
                Assert.Equal(Start, Body.Origin);
            }
            Step();
            Assert.True(Body.Falling);
            Assert.Equal(0, Body.Delay);
            Assert.Equal(Start, Body.Origin);
        }
    }

    [Theory]
    [InlineData(-16, -35, false)]
    [InlineData(-15, -35, true)]
    [InlineData(15, -35, true)]
    [InlineData(16, -35, false)]
    [InlineData(0, -42, false)]
    [InlineData(0, -41, true)]
    [InlineData(0, 2, false)]
    public void TriggerRequiresPreviousGroundContactAndInclusiveNativeBox(int dx, int dy, bool starts)
    {
        var rig = new Rig(Section.LowerLeft);
        var player = Player(Start + (dx, dy));
        rig.Step(player, false);
        Assert.Empty(rig.Events);
        rig.Step(player, true);
        Assert.Equal(starts ? 30 : 0, rig.Body.Delay);
        Assert.Equal(starts ? 1 : 0, rig.Events.Count);
    }

    [Theory]
    [InlineData(Section.LowerLeft, "L+,3,L-")]
    [InlineData(Section.UpperLeft, "L+,4,L-")]
    [InlineData(Section.UpperRight, "R+,5,R-")]
    public void SinglePlatePatchesBeforeSecondDebrisAndAcceleratesOnTheNextDispatch(Section section, string events)
    {
        var rig = new Rig(section);
        rig.Activate();
        rig.WaitForRelease();
        Assert.Equal(events, string.Join(",", rig.Events));
        Assert.Equal(new Vector(96, 130), Assert.Single(rig.Patches));
        Assert.Equal(4, rig.Body.Mode);
        Assert.Equal(0, rig.Body.Upward);
        Assert.False(rig.Body.CarryPlayer);
        rig.Step();
        Assert.Equal(-48, rig.Body.Upward);
        Assert.Equal(Start + (0, 0.1875), rig.Body.Origin);
        rig.Step();
        Assert.Equal(-96, rig.Body.Upward);
        Assert.Equal(Start + (0, 0.5625), rig.Body.Origin);
    }

    [Theory]
    [InlineData(Section.Center, 8, 64, "R+,L+,R-,L-,10")]
    [InlineData(Section.RightEnd, 12, 32, "R+,L+,R-,L-,11")]
    [InlineData(Section.LeftEnd, 16, 96, "R+,L+,L-,R-,8")]
    public void SharedRoadChoosesPatchFromItsOwnAnchorAndReleasesBothSides(
        Section section, int mode, int patchX, string events)
    {
        var rig = new Rig(section);
        rig.Activate();
        rig.WaitForRelease();
        Assert.Equal(events, string.Join(",", rig.Events));
        Assert.Equal(new Vector(patchX, 128), Assert.Single(rig.Patches));
        Assert.Equal(mode, rig.Body.Mode);
    }

    [Theory]
    [InlineData(Section.Center, 32, "R+,R-,7")]
    [InlineData(Section.Center, -32, "L+,L-,9")]
    [InlineData(Section.RightEnd, -32, "L+,R-,L-,6")]
    [InlineData(Section.RightEnd, -64, "R-,9")]
    [InlineData(Section.LeftEnd, 32, "R+,L-,R-,6")]
    [InlineData(Section.LeftEnd, 64, "L-,7")]
    public void NearSupportsEmitDebrisWhileFarSupportsOnlyChangeThePatch(Section section, int support, string events)
    {
        var rig = new Rig(section) { Tile = x => x == support || x == 0 ? (byte)0x34 : (byte)0x33 };
        rig.Activate();
        rig.WaitForRelease();
        Assert.Equal(events, string.Join(",", rig.Events));
    }

    [Fact]
    public void CenterDropsWithoutASecondEditWhenTheNeighborsOrCenterAreAlreadyGone()
    {
        var rig = new Rig(Section.Center) { Tile = _ => 0 };
        rig.Step();
        Assert.True(rig.Body.Falling);
        Assert.Empty(rig.Events);

        rig = new Rig(Section.Center);
        rig.Activate();
        rig.Tile = x => x == 0 ? (byte)0 : (byte)0x34;
        rig.Step();
        Assert.True(rig.Body.Falling);
        Assert.Equal("R+,L+", string.Join(",", rig.Events));
    }

    [Theory]
    [InlineData(Section.LowerLeft)]
    [InlineData(Section.UpperLeft)]
    [InlineData(Section.UpperRight)]
    public void SingleSlabDoesNotClaimSupportUntilTheFirstFallingUpdate(Section section)
    {
        var slab = new HighwayCollapseMotion((3984, 386), section);
        var box = Player((3984, 345)); // Inclusive top edge of the $86:DA55 descriptor.
        int bursts = 0, patches = 0;
        void Step() => slab.Advance(box, true, _ => 0, (_, _) => bursts++, (_, _) => patches++);

        // The first visit initializes the slab. The next arms its 30-tick delay.
        Step();
        Assert.Equal(30, slab.Delay);
        for (int visit = 3; visit <= 32; visit++) Step();
        Assert.True(slab.Falling);
        Assert.Equal(2, bursts);
        Assert.Equal(1, patches);
        Assert.Equal(new Vector(3984, 386), slab.Origin);
        Assert.False(slab.CarryPlayer);
        Assert.Equal(0, slab.PlayerContact);
        Assert.Equal(Vector.NULL_VECTOR, slab.PlayerDisplacement);
        Step();
        Assert.Equal(new Vector(3984, 386) + (0, FixedSingle.FromSubpixels(48)), slab.Origin);
        Assert.True(slab.CarryPlayer);
        Assert.Equal(4, slab.PlayerContact);
        Assert.Equal(Vector.NULL_VECTOR, slab.PlayerDisplacement);
    }

    [Fact]
    public void FirstFallingUpdateResolvesThePlayerAgainstTheNarrowPlatformBeforeTheWiderSideCheck()
    {
        var rig = new Rig(Section.Center) { Tile = _ => 0 };
        var rider = Player(Start - (0, 35));
        rig.Step(rider, true);
        Assert.True(rig.Body.CarryPlayer);
        Assert.Equal(4, rig.Body.PlayerContact);
        Assert.Equal(Vector.NULL_VECTOR, rig.Body.PlayerDisplacement);
        rig.Step(rider);
        Assert.True(rig.Body.CarryPlayer);
        Assert.Equal(new Vector(0, -6), rig.Body.PlayerDisplacement);
        Assert.Equal(4, rig.Body.PlayerContact);
        rig.Step();
        Assert.False(rig.Body.CarryPlayer);
        Assert.Equal(Vector.NULL_VECTOR, rig.Body.PlayerDisplacement);
    }

    [Fact]
    public void FallingSlabPushesAtMostEightPixelsAndDistinguishesTheSideProbe()
    {
        var rig = new Rig(Section.Center) { Tile = _ => 0 };
        rig.Step();
        rig.Step(Player(Start + (9, 0)));
        Assert.Equal(new Vector(8, 0), rig.Body.PlayerDisplacement);
        Assert.Equal(0xC1, rig.Body.PlayerContact);
        rig.Step(Player(Start - (25, 0)));
        Assert.Equal(Vector.NULL_VECTOR, rig.Body.PlayerDisplacement);
        Assert.Equal(0x80, rig.Body.PlayerContact);
    }
}
