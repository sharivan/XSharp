using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using Contact = XSharp.Bosses.X3.NeonTigerContact;
using Kind = XSharp.Bosses.X3.NeonTigerProjectileKind;

namespace XSharp.Tests;

public sealed class X3NeonTigerContactTests
{
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, false, false)]
    [InlineData(true, true, true)]
    public void GuardRequiresBothBusterSelectionAndAnActiveChargedShot(bool buster, bool charged, bool guard) =>
        Assert.Equal(guard, Contact.GuardRequested(buster, charged));

    [Theory]
    [InlineData(0, 1, false)]
    [InlineData(1, 1, false)]
    [InlineData(2, 16, false)]
    [InlineData(3, 2, false)]
    [InlineData(4, 8, false)]
    [InlineData(5, 4, false)]
    [InlineData(0x0A, 2, true)]
    [InlineData(0x13, 4, true)]
    [InlineData(0x19, 2, false)]
    [InlineData(0x25, 0, false)]
    public void OrdinaryHitsKeepWeaponIdentityForRecoil(byte column, byte damage, bool recoil)
    {
        Assert.Equal(new Contact.ResolvedHit(column, damage, false), Contact.ResolveHit(0x19, column));
        Assert.Equal(recoil, Contact.IsWeakness(column));
    }

    [Fact]
    public void WeaponScanDistinguishesReflectionAbsorptionAndSkippedSlots()
    {
        foreach (int receiver in new[] { 1, 0x0D, 0x19 })
        {
            for (byte column = 0; column < Contact.ColumnCount; column++)
            {
                var hit = Contact.ResolveHit(receiver, column);
                bool stop = column is 0x0C or 0x15;
                Assert.Equal(stop, hit == null);
                Assert.Equal(stop || column == 0x12, Contact.ResolveHit(receiver, column, airborne: true) == null);
                if (stop) continue;
                bool expected = receiver switch
                {
                    1 => column == 4,
                    0x0D => column is not (8 or 0x1E),
                    _ => column is 0x0B or 0x0E or 0x14 or 0x17 or 0x1C or 0x1E
                };
                Assert.Equal(expected, hit.Value.Reflected);
                if (expected || receiver != 0x19)
                    Assert.Equal(0, hit.Value.Damage);
            }
        }
        Assert.Null(Contact.ResolveHit(0, 0));
        Assert.Null(Contact.ResolveHit(0x19, 38));
        Assert.Equal(0, Contact.Response(0x19, -1));
    }

    [Fact]
    public void BodyContactIsWiderThanTerrainAndIncludesWholePixelEdges()
    {
        Vector origin = (320.75, 280.5);
        bool Overlap(int x, int y) => Contact.Overlaps(origin, new Box(x, y, 8, 8));
        Assert.Equal(new Vector(-14, -24), Contact.CollisionBox.LeftTop);
        Assert.Equal(new Vector(14, 24), Contact.CollisionBox.RightBottom);
        Assert.True(Overlap(292, 248));
        Assert.False(Overlap(291, 248));
        Assert.False(Overlap(292, 247));
        Assert.True(Overlap(340, 304));
        Assert.False(Overlap(341, 304));
        Assert.False(Overlap(340, 305));
        Assert.False(Contact.Overlaps(origin, Box.EMPTY_BOX));
    }

    [Theory]
    [InlineData(Kind.Ray, -8, -8, 8, 8)]
    [InlineData(Kind.GroundClaw, -56, -42, 4, 38)]
    [InlineData(Kind.AirClaw, -54, -54, 2, 38)]
    public void MirroringATigerShotReflectsOnlyItsHorizontalOffset(Kind kind, int l, int t, int r, int b)
    {
        var left = Contact.ProjectileHitbox(kind);
        var right = Contact.ProjectileHitbox(kind, right: true);
        Assert.Equal(new Vector(l, t), left.LeftTop);
        Assert.Equal(new Vector(r, b), left.RightBottom);
        Assert.Equal(new Vector(-r, t), right.LeftTop);
        Assert.Equal(new Vector(-l, b), right.RightBottom);
        Assert.Equal(left, Contact.ProjectileCollisionBox(kind));
        Assert.Equal(right, Contact.ProjectileCollisionBox(kind, right: true));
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
    public void SourceMatchesAllThreeReceiversGuardAndPlayerContactOrder()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        Assert.Equal(0x19, rom.Number(0x06E43B));
        Assert.Equal(0x19, rom.Number(0x13DF3E));
        Assert.Equal(0x0D, rom.Number(0x13DF01));
        Assert.Equal(1, rom.Number(0x13E0E9));
        const int table = 0x06E4A5;
        foreach (int receiver in new[] { 1, 0x0D, 0x19 })
        {
            int row = table + rom.Number(table + 2 * receiver, 2);
            for (int column = 0; column < Contact.ColumnCount; column++)
                Assert.Equal(rom.Number(row + column), (int)Contact.Response(receiver, column));
        }
        for (int i = 0; i < Contact.ColumnCount; i++)
            Assert.Equal(i == rom.Number(0x13DE6A) || i == rom.Number(0x13DE6E), Contact.IsWeakness(i));

        // Menu selection, shot entry and removal, then the two idle guard branches.
        Assert.Equal(0x0A0B8D, rom.Number(0x00D65D, 3));
        Assert.Equal(0x0A55EE, rom.Number(0x01898B, 3));
        Assert.Equal(0x0A55CE, rom.Number(0x018AE1, 3));
        Assert.Equal(0x0A0BAD, rom.Number(0x13DEF2, 3));
        Assert.Equal(0xD0, rom.Number(0x13DEF5));
        Assert.Equal(0x0A55AD, rom.Number(0x13DEF7, 3));
        Assert.Equal(0xF0, rom.Number(0x13DEFA));
        Assert.Equal(0x04CB74, rom.Number(0x13DE4E, 3));
        Assert.Equal(0x74, rom.Number(0x13DE5D));
        Assert.Equal(0x04CB31, rom.Number(0x13DE61, 3));
        Assert.Equal(0x2F85, rom.Number(0x13E2CE, 2));
        Assert.Equal(0x2F64, rom.Number(0x13E2FF, 2));
        Assert.True(Contact.SkipsWeapon(rom.Number(0x04CB99)));
        Assert.True(Contact.StopsWeaponScan(rom.Number(0x04CBA3)));
        Assert.True(Contact.StopsWeaponScan(rom.Number(0x04CBA7)));
    }

    [SourceFact]
    public void SourceMatchesBodyRayAndBothClawDescriptors()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        int body = 0x060000 | rom.Number(0x13DD80, 2);
        Check(body, Contact.Hitbox);
        Check(body + 5, Contact.CollisionBox);
        CheckShot(Kind.Ray, 0x060000 | rom.Number(0x08AAFA, 2));
        int claws = 0x060000 | rom.Number(0x08AB1E, 2);
        CheckShot(Kind.GroundClaw, 0x060000 | rom.Number(claws, 2));
        CheckShot(Kind.AirClaw, 0x060000 | rom.Number(claws + 2, 2));
        Assert.Equal(0x40, rom.Number(0x08AB7C));
        Assert.Equal(0x04CB31, rom.Number(0x08AB88, 3));
        Assert.Equal(0x04CB31, rom.Number(0x08AB5D, 3));

        void CheckShot(Kind kind, int address)
        {
            Check(address, Contact.ProjectileHitbox(kind));
            Check(address + 5, Contact.ProjectileCollisionBox(kind));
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
