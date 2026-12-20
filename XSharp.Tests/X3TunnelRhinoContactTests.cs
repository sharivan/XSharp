using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using Contact = XSharp.Bosses.X3.TunnelRhinoContact;
using static XSharp.Bosses.X3.TunnelRhinoControl;

namespace XSharp.Tests;

public sealed class X3TunnelRhinoContactTests
{
    [Theory]
    [InlineData(0, 1, false)]
    [InlineData(2, 16, false)]
    [InlineData(3, 2, false)]
    [InlineData(4, 8, false)]
    [InlineData(5, 4, false)]
    [InlineData(7, 3, true)]
    [InlineData(0x10, 5, true)]
    [InlineData(0x18, 2, true)]
    [InlineData(0x1A, 3, false)]
    [InlineData(0x21, 1, true)]
    [InlineData(0x25, 0, false)]
    public void OrdinaryReceiverPreservesWeaponIdentityAndStaggerDecision(byte column, byte damage, bool weakness)
    {
        Assert.Equal(new Contact.ResolvedHit(column, damage, false), Contact.ResolveHit(0x18, column));
        Assert.Equal(weakness, Contact.IsWeakness(column));
    }

    [Fact]
    public void SlotFiltersDoNotConflateBlockedAndReflectedWeapons()
    {
        foreach (int receiver in new[] { 1, 0x0D, 0x18 })
        {
            for (byte column = 0; column < Contact.ColumnCount; column++)
            {
                var hit = Contact.ResolveHit(receiver, column);
                bool stop = column is 0x0C or 0x15;
                Assert.Equal(stop, hit == null);
                Assert.Equal(stop || column == 0x12, Contact.ResolveHit(receiver, column, airborne: true) == null);
                if (stop)
                    continue;

                bool reflects = receiver switch
                {
                    1 => column == 4,
                    0x0D => column is not (8 or 0x1E),
                    _ => column is 8 or 9 or 0x0E or 0x0F or 0x17 or 0x1B or 0x1E
                };
                Assert.Equal(reflects, hit.Value.Reflected);
                if (reflects || receiver != 0x18)
                    Assert.Equal(0, hit.Value.Damage);
            }
        }

        Assert.Null(Contact.ResolveHit(0, 0));
        Assert.Null(Contact.ResolveHit(0x18, 38));
        Assert.Equal(0, Contact.Response(0x18, -1));
    }

    [Fact]
    public void RushUsesTheOffsetBodyAtInclusiveIntegerEdgesBeforeWallCorrection()
    {
        Vector origin = (320.75, 280.5);
        bool Overlap(int x, int y) => Contact.Overlaps(origin, new Box(x, y, 8, 8));
        Assert.True(Overlap(282, 243));
        Assert.False(Overlap(281, 243));
        Assert.False(Overlap(282, 242));
        Assert.True(Overlap(350, 303));
        Assert.False(Overlap(351, 303));
        Assert.False(Overlap(350, 304));
        Assert.False(Contact.Overlaps(origin, Box.EMPTY_BOX));

        var target = new Box(355, 280, 8, 8);
        Assert.True(Contact.Overlaps(origin + (5, 0), target));
        Assert.False(Contact.Overlaps(origin + (4, 0), target));
    }

    [Fact]
    public void OrdinaryPlayerContactChecksRemainingHealthAndPlayerFlags()
    {
        var hit = Contact.ResolveHit(0x18, 2).Value;
        Assert.True(Contact.AllowsBodyContact(17 - hit.Damage, 0, false));
        Assert.False(Contact.AllowsBodyContact(16 - hit.Damage, 0, false));
        Assert.False(Contact.AllowsBodyContact(32, 0x74, false));
        Assert.False(Contact.AllowsBodyContact(32, 0, true));
    }

    [Theory]
    [InlineData(DrillKind.Line, 3, 12, 8)]
    [InlineData(DrillKind.Spread, 1, 12, 8)]
    [InlineData(DrillKind.Spread, 2, 8, 8)]
    [InlineData(DrillKind.Spread, 3, 8, 8)]
    [InlineData(DrillKind.Carry, 0, 8, 16)]
    public void CarryUsesOnlyTerrainAndTheHorizontalDrillsShareABox(DrillKind kind, int number, int w, int h)
    {
        var drill = new Drill(kind, number, (300, 200), false);
        Assert.Equal(0, drill.ContactDamage);
        drill.Tick();
        Assert.Equal(0, drill.ContactDamage);
        drill.Tick();
        Assert.Equal(kind == DrillKind.Carry ? 0 : 4, drill.ContactDamage);
        Assert.Equal(new Vector(-w, -h), Contact.DrillHitbox(drill).LeftTop);
        Assert.Equal(new Vector(w, h), Contact.DrillHitbox(drill).RightBottom);
        Assert.Equal(Contact.DrillHitbox(drill), Contact.DrillCollisionBox(drill));
        if (kind != DrillKind.Carry)
            Assert.Equal(new Contact.ResolvedHit(0, 0, true), Contact.ResolveHit(drill.Receiver, 0));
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
    public void SourceChecksDescriptorsReceiversAndPlayerContactOrder()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        Assert.Equal(0x18, rom.Number(0x06E436));
        Assert.Equal(0x0D, rom.Number(0x08AC57));
        Assert.Equal(0x0D, rom.Number(0x08ADC2));
        const int table = 0x06E4A5;
        foreach (int receiver in new[] { 1, 0x0D, 0x18 })
        {
            int row = table + rom.Number(table + 2 * receiver, 2);
            for (int column = 0; column < Contact.ColumnCount; column++)
                Assert.Equal(rom.Number(row + column), (int)Contact.Response(receiver, column));
        }
        for (int i = 0; i < Contact.ColumnCount; i++)
            Assert.Equal(Enumerable.Range(0, 4).Any(k => rom.Number(0x3FE83C + k * 4) == i), Contact.IsWeakness(i));

        int body = 0x060000 | rom.Number(0x3FE6D4, 2);
        Check(body, Contact.Hitbox);
        Check(body + 5, Contact.CollisionBox);
        CheckDrill(DrillKind.Line, 3, 0x060000 | rom.Number(0x08AC17, 2));
        CheckDrill(DrillKind.Spread, 1, 0x06EFC2);
        CheckDrill(DrillKind.Spread, 2, 0x06EFB8);
        CheckDrill(DrillKind.Carry, 0, 0x060000 | rom.Number(0x08ACF9, 2));

        Assert.Equal(0x04CB74, rom.Number(0x3FE7A8, 3));
        Assert.Equal(0x74, rom.Number(0x3FE7BA));
        Assert.Equal(0x0A43, rom.Number(0x3FE7BE, 2));
        Assert.Equal(0x04CB31, rom.Number(0x3FE7C3, 3));
        Assert.Equal(0x02D7F3, rom.Number(0x3FE981, 3));
        Assert.Equal(0x04CC5C, rom.Number(0x3FE98D, 3));
        Assert.Equal(0xEBE1, rom.Number(0x3FE995, 2));
        Assert.Equal(0x04C0F7, rom.Number(0x3FE998, 3));
        Assert.Equal(0x12, rom.Number(0x3FEB7C));
        Assert.Equal(0x04D1CA, rom.Number(0x3FEB84, 3));
        Assert.Equal(0x1E, rom.Number(0x3FEB8C));
        Assert.Equal(0x04D1EF, rom.Number(0x3FEB90, 3));

        void CheckDrill(DrillKind kind, int number, int address)
        {
            var drill = new Drill(kind, number, Vector.NULL_VECTOR, true);
            Check(address, Contact.DrillHitbox(drill));
            Check(address + 5, Contact.DrillCollisionBox(drill));
        }

        void Check(int address, Box box)
        {
            int x = unchecked((sbyte)rom.Number(address));
            int y = unchecked((sbyte)rom.Number(address + 1));
            int w = rom.Number(address + 2), h = rom.Number(address + 3);
            Assert.Equal(new Vector(x - w, y - h), box.LeftTop);
            Assert.Equal(new Vector(x + w, y + h), box.RightBottom);
        }
    }
}
