using XSharp.Bosses.X2;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using static XSharp.Bosses.X2.WireSpongeContact;
using Body = XSharp.Bosses.X2.WireSpongeControl;

namespace XSharp.Tests;

public sealed class X2WireSpongeContactTests
{
    [Theory]
    [InlineData(Shape.Standing, false, -17, -25, 17, 25)]
    [InlineData(Shape.Standing, true, -17, -25, 17, 25)]
    [InlineData(Shape.Pull, false, -22, -27, 6, 19)]
    [InlineData(Shape.Pull, true, -6, -27, 22, 19)]
    [InlineData(Shape.Ceiling, false, -15, -32, 13, 26)]
    [InlineData(Shape.Ceiling, true, -13, -32, 15, 26)]
    public void MirroringAffectsTheOffsetAndPullOnlyNarrowsCombat(Shape shape, bool right,
        int left, int top, int edge, int bottom)
    {
        var box = Hitbox(shape, right);
        Assert.Equal(new Vector(left, top), box.LeftTop);
        Assert.Equal(new Vector(edge, bottom), box.RightBottom);
        Assert.Equal(shape == Shape.Pull ? Hitbox(Shape.Standing) : box, CollisionBox(shape, right));
        bool Touch(int dx, int dy) => Overlaps(shape, right, (6300.75, 166.5), new Box(6300 + dx, 166 + dy, 6, 6));
        Assert.True(Touch(left - 6, top - 6));
        Assert.False(Touch(left - 7, top - 6));
        Assert.True(Touch(edge, bottom));
        Assert.False(Touch(edge, bottom + 1));
        Assert.False(Overlaps(shape, right, (6300, 166), Box.EMPTY_BOX));
    }

    [Fact]
    public void ChargeReflectsEveryNativeColumnIncludingBothWeaknesses()
    {
        Assert.Equal(9, Receiver(0, false));
        Assert.Equal(5, Receiver(1, false));
        Assert.Equal(0, Receiver(1, true));
        Assert.Equal(0, Receiver(0, true));
        for (byte column = 0; column < ColumnCount; column++)
        {
            Assert.Equal(new ResolvedHit(column, 0, true), ResolveHit(0, column)!.Value);
            Assert.Equal(column is 0x0B or 0x14, IsWeakness(column));
        }
        Assert.Null(ResolveHit(0, 38));
        Assert.Null(ResolveHit(9, 255));
        Assert.Null(ResolveHit(14, 4));
    }

    private static Body Ready()
    {
        var body = new Body();
        var input = new Body.Input(150, Marker: true, End: true, Resolve: _ => new(Floor: true, CorrectedY: 160));
        for (int i = 0; i < 240 && body.State != Body.Phase.Choose; i++)
            body.Advance(input);
        Assert.Equal(Body.Phase.Choose, body.State);
        return body;
    }

    [Fact]
    public void WeaponScanSeesShapeChangesOnPullAndReversalTicks()
    {
        var body = Ready();
        var seen = new List<Shape>();
        var input = new Body.Input(400, NextRandom: () => 3, ResolveHit: () =>
        {
            seen.Add(body.CurrentShape);
            return null;
        });
        body.Advance(input);
        body.Advance(input with { NextRandom = () => 0 });
        Assert.Equal(Body.Phase.Cast, body.State);
        Assert.True(body.Flight);
        body.Advance(input with { Marker = true });
        body.Advance(input with { LinkSignal = 1 });
        body.Advance(input with { Resolve = _ => new(Wall: true) });
        body.Advance(input with { End = true });
        Assert.Equal(Body.Phase.Reverse, body.State);
        body.Advance(input with { End = true });
        Assert.Equal(Body.Phase.Rebound, body.State);
        Assert.Equal(new[] { Shape.Standing, Shape.Standing, Shape.Standing, Shape.Pull,
            Shape.Pull, Shape.Pull, Shape.Standing }, seen);
    }

    [Fact]
    public void ShieldStartsAtInitializationAndEndsOnTheRecoveryScan()
    {
        var body = Ready();
        int receiver = -1;
        var input = new Body.Input(400, NextRandom: () => 15, ResolveHit: () =>
        {
            receiver = body.WeaponDamageRow;
            return null;
        });
        body.Advance(input with { RemainingHealth = 9 });
        Assert.Equal(9, receiver);
        Assert.Equal(59, body.HitTime);
        body.Advance(input);
        Assert.Equal(Body.Phase.Charge, body.State);
        Assert.Equal(5, receiver);
        body.Advance(input);
        Assert.Equal(0, receiver);
        for (int i = 0; i < 160 && body.State != Body.Phase.Recover; i++)
        {
            body.Advance(input with { End = true });
            Assert.Equal(0, receiver);
        }
        Assert.Equal(Body.Phase.Recover, body.State);
        body.Advance(input with { End = true });
        Assert.Equal(Body.Phase.Choose, body.State);
        Assert.Equal(9, receiver);
    }

    [Theory]
    [InlineData(0, 1, 0)]
    [InlineData(1, 1, 0)]
    [InlineData(3, 2, 0)]
    [InlineData(4, 16, 8)]
    [InlineData(7, 128, 128)]
    [InlineData(0x0B, 2, 0)]
    [InlineData(0x14, 5, 0)]
    [InlineData(0x1D, 2, 1)]
    [InlineData(0x25, 127, 0)]
    public void DistinguishDamageAbsorptionAndReflection(byte weapon, byte ordinary, byte flashing)
    {
        Assert.Equal(ordinary, Response(9, weapon));
        Assert.Equal(flashing, Response(5, weapon));
        Assert.Equal(flashing == Reflect, ResolveHit(5, weapon)!.Value.Reflected);
        Assert.Equal(flashing == Reflect ? 0 : flashing, (int)ResolveHit(5, weapon)!.Value.Damage);
    }

    [Fact]
    public void ScanRequiresLiveSlotsAndStationaryHitsUseIntegerSide()
    {
        Assert.True(CanScanWeapons(true, false, 0x81));
        Assert.False(CanScanWeapons(true, false, 0x80));
        Assert.False(CanScanWeapons(false, false, 1));
        Assert.False(CanScanWeapons(true, true, 1));
        Assert.False(HitFacesRight(1, 102, 100));
        Assert.True(HitFacesRight(-1, 99, 100));
        Assert.True(HitFacesRight(0, 100, 100));
        Assert.False(HitFacesRight(0, 99, 100));
    }

    [SourceFact]
    public void AllBodyRowsAndMirroredDescriptorsMatchTheUsaImage()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);
        foreach (int row in new[] { 9, 5, 0 })
        {
            int table = 0x06F3A4 + rom.Number(0x06F3A4 + 2 * row, 2);
            for (int i = 0; i < ColumnCount; i++)
                Assert.Equal(rom.Number(table + i), (int)Response(row, i));
        }
        foreach (var shape in Enum.GetValues<Shape>())
        {
            int address = 0x06C989 + 10 * (int)shape;
            foreach (bool right in new[] { false, true })
            {
                Check(address, Hitbox(shape, right), right);
                Check(address + 5, CollisionBox(shape, right), right);
            }
            Assert.Equal(4, rom.Number(address + 9));
        }

        void Check(int address, Box box, bool right)
        {
            int x = unchecked((sbyte)rom.Number(address));
            Assert.Equal(right ? -x : x, box.Center.X.Floor());
            Assert.Equal((int)unchecked((sbyte)rom.Number(address + 1)), box.Center.Y.Floor());
            Assert.Equal(rom.Number(address + 2) * 2, box.Width.Floor());
            Assert.Equal(rom.Number(address + 3) * 2, box.Height.Floor());
        }
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the supplied X2 image.";
        }
    }
}
