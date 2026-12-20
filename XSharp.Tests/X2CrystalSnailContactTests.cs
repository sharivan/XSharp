using XSharp.Bosses.X2;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using static XSharp.Bosses.X2.CrystalSnailContact;
using static XSharp.Bosses.X2.CrystalSnailControl;

namespace XSharp.Tests;

public sealed class X2CrystalSnailContactTests
{
    [Theory]
    [InlineData(true, false, 6, -4, 11, 16)]
    [InlineData(true, true, 0, 0, 12, 16)]
    [InlineData(false, false, -3, 4, 12, 18)]
    public void ShellChoiceAndMirroringAreIndependent(bool armor, bool sheltered, int x, int y, int rx, int ry)
    {
        Assert.Equal(4, Damage(armor, sheltered));
        foreach (bool right in new[] { true, false })
        {
            var box = Hitbox(armor, sheltered, right);
            int cx = right ? -x : x;
            Assert.Equal(new Vector(cx - rx, y - ry), box.LeftTop);
            Assert.Equal(new Vector(cx + rx, y + ry), box.RightBottom);
        }
    }

    [Fact]
    public void SeparatedShellAndHiddenBodyAreNotReceivers()
    {
        var body = new CrystalSnailControl();
        var input = new Input(100, 100, 0, Grounded: true);
        for (int i = 0; i < 1000 && body.State != Phase.Idle; i++)
            body.Advance(input, () => 1);
        Assert.Equal(Phase.Idle, body.State);
        int x = body.Position.X >> 8, y = body.Position.Y >> 8;
        var center = new Box(x, y, 2, 2);
        Assert.True(Overlaps(body, true, new Box(x + 17, y + 12, 2, 2), false));
        Assert.False(Overlaps(body, true, new Box(x + 18, y + 12, 2, 2), false));
        Assert.False(Overlaps(body, true, new Box(x + 17, y + 12, 2, 2), true));
        Assert.True(Overlaps(body, false, new Box(x - 17, y - 16, 2, 2), false));
        Assert.False(Overlaps(body, false, new Box(x - 17, y - 17, 2, 2), false));
        Assert.False(Overlaps(body, false, Box.EMPTY_BOX));
        var ejected = BossSnapshot.Restore(body);
        ejected.Advance(input with { Damage = new Hit(3, true) }, () => 1);
        ejected.Advance(input, () => 1);
        Assert.True(ejected.Separated);
        Assert.False(Overlaps(ejected, true, center));
        Assert.True(Overlaps(ejected, false, center));
        body.Advance(input, () => 1);
        body.Advance(input with { WeaponSpawned = true }, () => 1);
        for (int i = 0; i < 24 && !body.Sheltered; i++)
            body.Advance(input, () => 1);
        Assert.True(body.Sheltered);
        Assert.True(Overlaps(body, true, center));
        Assert.False(Overlaps(body, false, center));
    }

    [Fact]
    public void MagnetWeaponsDislodgeOnlyAfterPassingTheArmorAndHurtRows()
    {
        Assert.Equal(3, Response(7, 13));
        Assert.Equal(4, Response(7, 22));
        foreach (int row in new[] { 0, 5, 7 })
        {
            Assert.Equal(Reflect, Response(row, 7));
            Assert.Equal(0, Response(row, -1));
            Assert.Equal(0, Response(row, ColumnCount));
        }
        for (int i = 0; i < ColumnCount; i++)
        {
            Assert.Equal(Reflect, Response(0, i));
            Assert.Equal(i switch { 4 => 8, 7 => Reflect, 29 => 1, _ => 0 }, (int)Response(5, i));
            Assert.Equal(i is 13 or 22, DislodgesShell(i));
        }
        Assert.False(DislodgesShell(9));
        Assert.Equal(3, Response(7, 9));
    }

    [Fact]
    public void EjectionAgainstWallUsesTwoHitPointsAndBypassesOrdinaryContacts()
    {
        var body = new CrystalSnailControl();
        var input = new Input(100, 100, 0, Grounded: true);
        for (int i = 0; i < 1000 && body.State != Phase.Idle; i++)
            body.Advance(input, () => 1);
        Assert.Equal(Phase.Idle, body.State);
        body.Advance(input, () => 1, () => new Contact(new Hit(Response(7, 13), DislodgesShell(13)), false));
        Assert.Equal(29, body.Health);
        Assert.Equal(119, body.HurtTicks);
        for (int i = 0; i < 110 && body.Step != 3; i++)
            body.Advance(input, () => 1);
        Assert.Equal(Phase.Eject, body.State);
        Assert.Equal(3, body.Step);

        var open = BossSnapshot.Restore(body);
        int checks = 0;
        Contact Shot()
        {
            checks++;
            return new Contact(new Hit(Response(5, 4)), false);
        }

        var impact = body.Advance(input with { Wall = true }, () => 1, Shot);
        Assert.True((impact.Requests & Request.WallImpact) != 0);
        Assert.Equal(0, checks);
        Assert.Equal(27, body.Health);
        Assert.Equal(59, body.HurtTicks);
        Assert.Equal(Phase.Recoil, body.State);
        open.Advance(input, () => 1, Shot);
        Assert.Equal(1, checks);
        Assert.Equal(21, open.Health);
        Assert.Equal(Phase.Recoil, open.State);
    }

    [SourceFact]
    public void AllWeaponColumnsAndReceiverSelectorsMatchTheUsaRevision()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);
        foreach (int row in new[] { 0, 5, 7 })
        {
            int table = 0x06F3A4 + rom.Number(0x06F3A4 + 2 * row, 2);
            for (int i = 0; i < ColumnCount; i++)
                Assert.Equal(rom.Number(table + i), (int)Response(row, i));
        }

        Assert.Equal(0x20C2, rom.Number(0x07B5E8, 2));
        Assert.Equal(0x3924, rom.Number(0x07B5ED, 2));
        Assert.Equal(0x2685, rom.Number(0x07B441, 2));
        Assert.Equal((int)Damage(false, false), rom.Number(0x07B440));
        Check(0x06C628, Hitbox(true, false));
        Check(0x06C614, Hitbox(true, true));
        Check(0x06C61E, Hitbox(false, false));
        foreach (int address in new[] { 0x06C60A, 0x06C614, 0x06C61E })
        {
            Assert.Equal(0, rom.Number(address + 5, 2));
            Assert.Equal(18, rom.Number(address + 7));
            Assert.Equal(address == 0x06C60A ? 17 : 22, rom.Number(address + 8));
            Assert.Equal(5, rom.Number(address + 9));
        }

        void Check(int address, Box box)
        {
            Assert.Equal(unchecked((sbyte)rom.Number(address)), box.Center.X.Floor());
            Assert.Equal(unchecked((sbyte)rom.Number(address + 1)), box.Center.Y.Floor());
            Assert.Equal(rom.Number(address + 2) * 2, box.Width.Floor());
            Assert.Equal(rom.Number(address + 3) * 2, box.Height.Floor());
        }
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the reviewed X2 image.";
        }
    }
}
