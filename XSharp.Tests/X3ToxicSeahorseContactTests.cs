using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using Body = XSharp.Bosses.X3.ToxicSeahorseControl;
using Contact = XSharp.Bosses.X3.ToxicSeahorseContact;

namespace XSharp.Tests;

public sealed class X3ToxicSeahorseContactTests
{
    [Theory]
    [InlineData(0x00, 1)]
    [InlineData(0x01, 1)]
    [InlineData(0x02, 16)]
    [InlineData(0x03, 2)]
    [InlineData(0x04, 8)]
    [InlineData(0x05, 4)]
    [InlineData(0x08, 1)]
    [InlineData(0x13, 1)]
    [InlineData(0x25, 0)]
    public void OrdinaryResponsePreservesColumnAndDistinguishesHarmlessImpact(byte column, byte damage)
    {
        var hit = Contact.ResolveHit(0x15, column);
        Assert.Equal(new Contact.ResolvedHit(column, damage, false), hit);
        Assert.Equal(damage == 0, Contact.AllowsBodyContact(hit));
    }

    [Fact]
    public void ScanTerminationAndFlightSkipPrecedeReceiverDispatch()
    {
        foreach (int row in new[] { 1, 0x0D, 0x15 })
        {
            for (byte column = 0; column < Contact.ColumnCount; column++)
            {
                bool stop = column is 0x0C or 0x15;
                Assert.Equal(stop, Contact.ResolveHit(row, column) == null);
                Assert.Equal(stop || column == 0x12, Contact.ResolveHit(row, column, airborne: true) == null);
            }
        }
        Assert.True(Contact.AllowsBodyContact(null));
        Assert.Null(Contact.ResolveHit(0, 0));
        Assert.Null(Contact.ResolveHit(0x15, 38));
        Assert.Equal(0, Contact.Response(0x15, -1));
        Assert.Equal(0, Contact.Response(0x15, 38));
    }

    [Fact]
    public void FlashAndLiquidNeverDebitHpAndReflectionStillPermitsContact()
    {
        for (byte column = 0; column < Contact.ColumnCount; column++)
        {
            bool liquid = column is not (0x08 or 0x0C or 0x15 or 0x1E);
            Assert.Equal(column == 4 ? Contact.Reflect : 0, Contact.Response(1, column));
            Assert.Equal(liquid ? Contact.Reflect : 0, Contact.Response(0x0D, column));
            Assert.Equal(column is 0x0E or 0x17 or 0x1E, Contact.Response(0x15, column) == Contact.Reflect);
            if (Contact.StopsWeaponScan(column))
                continue;
            var flashHit = Contact.ResolveHit(1, column);
            var liquidHit = Contact.ResolveHit(0x0D, column);
            Assert.Equal(new Contact.ResolvedHit(column, 0, column == 4), flashHit);
            Assert.Equal(new Contact.ResolvedHit(column, 0, liquid), liquidHit);
            Assert.True(Contact.AllowsBodyContact(flashHit));
            Assert.True(Contact.AllowsBodyContact(liquidHit));
        }
    }

    [Theory]
    [InlineData(0x0D, 3)]
    [InlineData(0x16, 5)]
    [InlineData(0x21, 1)]
    public void StaggerNeedsAcceptedDamageAndCannotPierceLiquid(byte column, byte damage)
    {
        var room = new Body.Input(72, (0, 0), EntryReady: true, Contact: 4);
        var body = new Body((80, 80));
        for (int i = 0; i < 256 && body.Mode != 2; i++)
            body.Step(room, () => 0);
        Assert.Equal(32, body.Health);
        var hit = Contact.ResolveHit(body.Receiver, column);
        Assert.Equal(new Contact.ResolvedHit(column, damage, false), hit);
        var accepted = hit.GetValueOrDefault();
        body.Step(room with { AcceptedDamage = accepted.Damage, WeaponColumn = accepted.Weapon }, () => 0);
        Assert.Equal(Body.Move.Stagger, body.CurrentMove);
        Assert.Equal(32 - damage, body.Health);
        Assert.Equal(1, body.Receiver);
        Assert.Equal(60, body.FlashTime);
        Assert.Equal(new Contact.ResolvedHit(column, 0, true), Contact.ResolveHit(0x0D, column));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(256)]
    public void GeometryUsesTheCurrentPageAndIncludesExactIntegerEdges(int page)
    {
        Assert.Equal(Contact.Hitbox, Contact.CollisionBox);
        Assert.Equal(new Vector(-30, -29), Contact.Hitbox.LeftTop);
        Assert.Equal(new Vector(30, 25), Contact.Hitbox.RightBottom);
        Vector origin = (6304.75, 1190.5 + page);
        bool Overlap(int x, int y) => Contact.Overlaps(origin, new Box(x, y + page, 8, 8));
        Assert.True(Overlap(6266, 1153));
        Assert.False(Overlap(6265, 1153));
        Assert.False(Overlap(6266, 1152));
        Assert.True(Overlap(6334, 1215));
        Assert.False(Overlap(6335, 1215));
        Assert.False(Overlap(6334, 1216));
        Assert.Equal(page == 0, Contact.Overlaps(origin, new Box(6304, 1190, 8, 8)));
        Assert.False(Contact.Overlaps(origin, Box.EMPTY_BOX));
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supplied X3 image.";
        }
    }

    [SourceFact]
    public void OriginalImageConfirmsBothDescriptorsAllResponsesAndTheContactBranch()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        Assert.Equal(0x15, rom.Number(0x06E440));
        const int table = 0x06E4A5;
        foreach (int receiver in new[] { 1, 0x0D, 0x15 })
        {
            int row = table + rom.Number(table + 2 * receiver, 2);
            for (int column = 0; column < Contact.ColumnCount; column++)
                Assert.Equal(rom.Number(row + column), (int)Contact.Response(receiver, column));
        }

        int descriptor = 0x060000 | rom.Number(0x13E571, 2);
        Check(descriptor, Contact.Hitbox);
        Check(descriptor + 5, Contact.CollisionBox);
        var weakness = new[] { rom.Number(0x13E66A), rom.Number(0x13E66E), rom.Number(0x13E672) };
        for (int i = 0; i < Contact.ColumnCount; i++)
            Assert.Equal(weakness.Contains(i), Contact.IsWeakness(i));
        Assert.Equal(0x12, rom.Number(0x04CB99));
        Assert.Equal(0x0C, rom.Number(0x04CBA3));
        Assert.Equal(0x15, rom.Number(0x04CBA7));
        Assert.Equal(0x30, rom.Number(0x13E652)); // BMI defeat
        Assert.Equal(0xD0, rom.Number(0x13E654)); // BNE damage
        Assert.Equal(0x9C, rom.Number(0x04D007)); // STZ $0004
        Assert.Equal(4, rom.Number(0x04D008, 2));

        void Check(int address, Box box)
        {
            int x = unchecked((sbyte)rom.Number(address));
            int y = unchecked((sbyte)rom.Number(address + 1));
            int width = rom.Number(address + 2), height = rom.Number(address + 3);
            Assert.Equal(new Vector(x - width, y - height), box.LeftTop);
            Assert.Equal(new Vector(x + width, y + height), box.RightBottom);
        }
    }
}
