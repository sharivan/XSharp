using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using Body = XSharp.Bosses.X3.BlastHornetControl;
using Contact = XSharp.Bosses.X3.BlastHornetContact;

namespace XSharp.Tests;

public sealed class X3BlastHornetContactTests
{
    [Theory]
    [InlineData(0x00, 1)]
    [InlineData(0x01, 1)]
    [InlineData(0x02, 16)]
    [InlineData(0x03, 2)]
    [InlineData(0x04, 8)]
    [InlineData(0x05, 4)]
    [InlineData(0x0E, 0x80)]
    [InlineData(0x17, 0x80)]
    [InlineData(0x1E, 0x80)]
    [InlineData(0x1F, 3)]
    [InlineData(0x25, 0)]
    public void NativeDamageAndReflectionRemainDistinct(int column, byte expected)
    {
        Assert.Equal(expected, Contact.Response(0x12, column));
    }

    [Fact]
    public void ProtectionOnlyReflectsColumnFourAndScanRulesPrecedeTableDamage()
    {
        Assert.Equal(38, Contact.ColumnCount);
        for (int column = 0; column < Contact.ColumnCount; column++)
        {
            Assert.Equal(column == 4 ? Contact.Reflect : (byte)0, Contact.Response(1, column));
            Assert.Equal(column is 0x0E or 0x17 or 0x1E, Contact.Response(0x12, column) == Contact.Reflect);
            Assert.Equal(column is 0x0C or 0x15, Contact.StopsWeaponScan(column));
            Assert.Equal(column == 0x12, Contact.SkipsWeapon(column));
        }
        Assert.Equal(3, Contact.Response(0x12, 0x0C));
        Assert.Equal(3, Contact.Response(0x12, 0x15));
        Assert.Equal(1, Contact.Response(0x12, 0x12));
        Assert.Equal(0, Contact.Response(0x12, -1));
        Assert.Equal(0, Contact.Response(0x12, 38));
        Assert.Equal(0, Contact.Response(0, 0));
    }

    [Theory]
    [InlineData(false, 2)]
    [InlineData(true, -2)]
    public void FlightTestsTheLowerPartOnlyAgainstThePlayer(bool right, int dx)
    {
        Vector origin = (100, 200);
        var upper = Contact.WeaponHitbox(true, right);
        Assert.Equal(new Vector(dx, -6), upper.Center);
        var edge = new Box(100 + dx + 18, 212, 1, 1);
        Assert.True(Contact.OverlapsWeapon(origin, true, right, edge));
        Assert.True(Contact.OverlapsPlayer(origin, 4, right, edge));
        var gap = new Box(100 + dx + 18, 213, 1, 1);
        Assert.False(Contact.OverlapsPlayer(origin, 4, right, gap));

        var tip = new Box(100 + dx + 10, 236, 1, 1);
        Assert.True(Contact.OverlapsPlayer(origin, 4, right, tip));
        Assert.False(Contact.OverlapsWeapon(origin, true, right, tip));
        Assert.False(Contact.OverlapsPlayer(origin, 4, right, new Box(100 + dx + 10, 237, 1, 1)));
        Assert.False(Contact.OverlapsPlayer(origin, 4, right, new Box(100 + dx + 11, 236, 1, 1)));
        Assert.True(Contact.OverlapsPlayer(origin, 4, right, new Box(100 + dx - 19, 175, 1, 1)));
    }

    [Theory]
    [InlineData(false, 120, 112)]
    [InlineData(true, 79, 87)]
    public void ChangingFacingMirrorsBothCentersOnce(bool right, int edgeX, int tipX)
    {
        Vector origin = (100, 200);
        var upperEdge = new Box(edgeX, 200, 1, 1);
        var lowerEdge = new Box(tipX, 230, 1, 1);
        Assert.True(Contact.OverlapsWeapon(origin, true, right, upperEdge));
        Assert.False(Contact.OverlapsWeapon(origin, true, !right, upperEdge));
        Assert.True(Contact.OverlapsPlayer(origin, 4, right, lowerEdge));
        Assert.False(Contact.OverlapsPlayer(origin, 4, !right, lowerEdge));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DiveUsesCenteredBodyWhileWeaponPointerCanStillReferToFlight(bool right)
    {
        Vector origin = (100, 200);
        var edge = new Box(new FixedSingle(114, 255), 224, 1, 1);
        Assert.True(Contact.OverlapsWeapon(origin, false, right, edge));
        Assert.False(Contact.OverlapsWeapon(origin, true, right, edge));
        Assert.True(Contact.OverlapsPlayer(origin, 6, right, edge));
        Assert.False(Contact.OverlapsPlayer(origin, 6, right, new Box(115, 224, 1, 1)));
        Assert.False(Contact.OverlapsPlayer(origin, 6, right, new Box(114, 225, 1, 1)));
        Assert.True(Contact.OverlapsPlayer(origin, 7, right, new Box(85, 175, 1, 1)));
        Assert.False(Contact.OverlapsPlayer(origin, 4, right, Box.EMPTY_BOX));
        Assert.False(Contact.OverlapsWeapon(origin, false, right, Box.EMPTY_BOX));
    }

    [Fact]
    public void FlightAndReturnUseSelectorFourWhileTheDiveKeepsSix()
    {
        var body = new Body((210, 320));
        var room = new Body.Input((0, 256), (197, 425), RandomByte: 1);
        void Reach(Body.Phase phase)
        {
            for (int i = 0; i < 400 && body.State != phase; i++)
                body.Advance(room);
            Assert.Equal(phase, body.State);
        }

        Reach(Body.Phase.Orbit);
        Assert.True(Contact.UsesSplitHitbox(body.Animation));
        Reach(Body.Phase.DiveWindup);
        Assert.False(Contact.UsesSplitHitbox(body.Animation));
        Reach(Body.Phase.Dive);
        Assert.Equal(6, body.Animation);
        Assert.False(Contact.UsesSplitHitbox(body.Animation));
        body.Advance(room with { Contact = true });
        Assert.Equal(Body.Phase.Pullback, body.State);
        Assert.False(Contact.UsesSplitHitbox(body.Animation));
        Reach(Body.Phase.Return);
        Assert.True(Contact.UsesSplitHitbox(body.Animation));
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supplied X3 USA image.";
        }
    }

    [SourceFact]
    public void SuppliedImageConfirmsBothRowsAndAllThreeBodyDescriptors()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        const int table = 0x06E4A5;
        foreach (int row in new[] { 1, 0x12 })
        {
            int entries = table + rom.Number(table + row * 2, 2);
            for (int column = 0; column < 38; column++)
                Assert.Equal(rom.Number(entries + column), (int)Contact.Response(row, column));
        }

        void Check(int address, Box local)
        {
            Assert.Equal((int)(sbyte)rom.Number(address), local.Center.X.Floor());
            Assert.Equal((int)(sbyte)rom.Number(address + 1), local.Center.Y.Floor());
            Assert.Equal(rom.Number(address + 2) * 2, local.Width.Floor());
            Assert.Equal(rom.Number(address + 3) * 2, local.Height.Floor());
        }

        int Descriptor(int lowByte) => 0x060000 | rom.Number(lowByte) | (rom.Number(lowByte + 4) << 8);
        Assert.Equal(0x060000 | rom.Number(0x399D0F, 2), Descriptor(0x399E2C));
        Assert.True(Contact.UsesSplitHitbox(rom.Number(0x399E12)));
        Check(Descriptor(0x399E2C), Contact.WeaponHitbox(false, false));
        Check(Descriptor(0x399E16), Contact.LowerHitbox(false));
        Check(Descriptor(0x399E22), Contact.WeaponHitbox(true, false));
    }
}
