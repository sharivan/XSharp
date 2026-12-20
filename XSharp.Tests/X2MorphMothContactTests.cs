using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using static XSharp.Bosses.X2.MorphMothContact;
using Body = XSharp.Bosses.X2.MorphMothControl;

namespace XSharp.Tests;

public sealed class X2MorphMothContactTests
{
    [Fact]
    public void CocoonGrowsThroughEightSizesButItsTerrainFeetStayAtTheOrigin()
    {
        Assert.Equal(4, ContactDamage(false));
        for (int shape = 0; shape < 8; shape++)
        {
            int radius = 10 + shape;
            int width = shape == 6 ? 18 : radius;
            AssertBounds(Hitbox(false, shape), 0, 0, radius, radius);
            AssertBounds(CollisionBox(false, shape), 0, -8 - shape, width, 8 + shape);
            Assert.Equal(Hitbox(false, shape), Hitbox(false, shape, true));
            Assert.Equal(CollisionBox(false, shape), CollisionBox(false, shape, true));
        }
        Assert.Throws<ArgumentOutOfRangeException>(() => Hitbox(false, 8));
        Assert.Throws<ArgumentOutOfRangeException>(() => CollisionBox(false, -1));
    }

    [Theory]
    [InlineData(0, -4, 7, 11, 22, 0, 7, 26, 22)]
    [InlineData(1, -4, 8, 11, 16, 0, 8, 26, 16)]
    [InlineData(2, 0, 7, 25, 10, 0, 16, 26, 42)]
    [InlineData(3, -4, 2, 14, 31, -4, 2, 14, 31)]
    public void AdultUsesIndependentMirroredContactAndTerrain(int shape, int x, int y, int rx, int ry,
        int tx, int ty, int trx, int terrainRadiusY)
    {
        Assert.Equal(8, ContactDamage(true));
        foreach (bool right in new[] { false, true })
        {
            int cx = right ? -x : x;
            AssertBounds(Hitbox(true, shape, right), cx, y, rx, ry);
            AssertBounds(CollisionBox(true, shape, right), right ? -tx : tx, ty, trx, terrainRadiusY);
            bool Touch(int dx, int dy) => Overlaps(true, shape, right, (5248.5, 1700.75),
                new Box(5248 + dx, 1700 + dy, 6, 6));
            Assert.True(Touch(cx - rx - 6, y - ry - 6));
            Assert.False(Touch(cx - rx - 7, y - ry - 6));
            Assert.True(Touch(cx + rx, y + ry));
            Assert.False(Touch(cx + rx, y + ry + 1));
        }
        Assert.False(Overlaps(true, shape, false, (5248, 1700), Box.EMPTY_BOX));
    }

    private static void AssertBounds(Box box, int x, int y, int rx, int ry)
    {
        Assert.Equal(new Vector(x - rx, y - ry), box.LeftTop);
        Assert.Equal(new Vector(x + rx, y + ry), box.RightBottom);
    }

    [Fact]
    public void OnlyAcceptedFireColumnsCauseBurnOrStun()
    {
        for (byte column = 0; column < ColumnCount; column++)
        {
            var hit = ResolveHit(0x16, column)!.Value;
            Assert.Equal(column is 0x0E or 0x17 or 0x23, hit.Weakness);
            Assert.Equal(column == 7, hit.Reflected);
            var closed = ResolveHit(0, column)!.Value;
            Assert.True(closed.Reflected);
            Assert.Equal(0, closed.Damage);
            Assert.False(closed.Weakness);
            var flashing = ResolveHit(5, column)!.Value;
            Assert.False(flashing.Weakness);
            Assert.Equal(column == 7, flashing.Reflected);
            Assert.Equal(column switch { 4 => 8, 0x1D => 1, _ => 0 }, (int)flashing.Damage);
        }
        Assert.Null(ResolveHit(0x16, 38));
        Assert.Null(ResolveHit(9, 4));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(3, 2)]
    [InlineData(4, 16)]
    [InlineData(7, 0)]
    [InlineData(0x0E, 3)]
    [InlineData(0x16, 2)]
    [InlineData(0x17, 6)]
    [InlineData(0x23, 3)]
    [InlineData(0x24, 7)]
    [InlineData(0x25, 127)]
    public void OrdinaryReceiverDecodesDamage(byte column, byte damage) =>
        Assert.Equal(damage, ResolveHit(0x16, column)!.Value.Damage);

    [Fact]
    public void WeaponChecksRequireAnActiveBodyAndUseIntegerShotDirection()
    {
        Assert.True(CanScanWeapons(true, false, 0x81));
        Assert.False(CanScanWeapons(true, false, 0x80));
        Assert.False(CanScanWeapons(true, true, 32));
        Assert.False(CanScanWeapons(false, false, 32));
        Assert.True(HitFacesRight(-256, 99, 100));
        Assert.False(HitFacesRight(256, 101, 100));
        Assert.True(HitFacesRight(0, 100, 100));
        Assert.False(HitFacesRight(0, 99, 100));
    }

    private static Body Cocoon()
    {
        var body = new Body();
        body.Initialize(0x1480, 0x710, false, false);
        for (int n = 0; n < 165; n++) body.Advance(default);
        Assert.Equal(Body.Phase.StartSwing, body.State);
        return body;
    }

    [Theory]
    [InlineData(false, 60)]
    [InlineData(true, 12)]
    public void OrdinaryRecoveryAndBurnSlicesRestoreTheReceiverBeforeTheNextScan(bool weakness, int duration)
    {
        var body = Cocoon();
        var observed = new List<int>();
        body.Advance(new Body.Inputs
        {
            ResolveHit = () =>
            {
                Assert.Equal(Body.Phase.Accelerate, body.State);
                observed.Add(body.WeaponDamageRow);
                return new Body.Hit(1, weakness);
            },
            ResolvePlayer = () => observed.Add(body.WeaponDamageRow)
        });
        Assert.Equal(new[] { 0x16, 5 }, observed);
        Assert.Equal(weakness, body.Burning);
        Assert.Equal(weakness ? 255 : 60, (int)body.Recovery);
        var watch = new Body.Inputs
        {
            ScriptEnded = true,
            ResolveHit = () =>
            {
                observed.Add(body.WeaponDamageRow);
                return null;
            }
        };
        for (int n = 1; n < duration; n++)
        {
            body.Advance(watch);
            Assert.Equal(5, observed[^1]);
        }
        body.Advance(watch);
        Assert.Equal(0x16, observed[^1]);
        Assert.False(body.Burning);
        Assert.Equal(0, body.Recovery);
    }

    [Fact]
    public void RollClosesTheCocoonUntilItCatchesTheThread()
    {
        var body = Cocoon();
        for (int n = 0; n < 2000 && body.State != Body.Phase.Drop; n++)
            body.Advance(default);
        Assert.Equal(Body.Phase.Drop, body.State);
        body.Advance(new Body.Inputs { Contacts = Body.Contact.Ground });
        for (int n = 0; n < 130 && body.State != Body.Phase.Roll; n++)
            body.Advance(default);
        Assert.Equal(Body.Phase.Roll, body.State);
        Assert.Equal(0, body.WeaponDamageRow);
        body.Advance(new Body.Inputs { Contacts = Body.Contact.Left, CorrectedX = 0x145800 });
        for (int n = 0; n < 100 && body.State != Body.Phase.Catch; n++)
            body.Advance(default);
        Assert.Equal(Body.Phase.Catch, body.State);
        Assert.Equal(0, body.WeaponDamageRow);
        body.Advance(default);
        Assert.Equal(Body.Phase.WaitForThread, body.State);
        Assert.Equal(0x16, body.WeaponDamageRow);
    }

    [SourceFact]
    public void AllTwelveRecordsAndAllThreeResponseRowsMatchTheSuppliedRevision()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);
        foreach (int row in new[] { 0x16, 5, 0 })
        {
            int table = 0x06F3A4 + rom.Number(0x06F3A4 + 2 * row, 2);
            for (int column = 0; column < ColumnCount; column++)
                Assert.Equal(rom.Number(table + column), (int)Response(row, column));
        }
        foreach (bool adult in new[] { false, true })
        {
            Assert.Equal(rom.Number(adult ? 0x29886D : 0x03AAF0), (int)ContactDamage(adult));
            for (int shape = 0; shape < (adult ? 4 : 8); shape++)
            {
                int record = (adult ? 0x06D5FD : 0x06D300) + shape * 10;
                Assert.Equal(adult ? 8 : 4, rom.Number(record + 9));
                Check(record, Hitbox(adult, shape));
                Check(record + 5, CollisionBox(adult, shape));
            }
        }

        void Check(int a, Box box) =>
            AssertBounds(box, unchecked((sbyte)rom.Number(a)), unchecked((sbyte)rom.Number(a + 1)),
                rom.Number(a + 2), rom.Number(a + 3));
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
