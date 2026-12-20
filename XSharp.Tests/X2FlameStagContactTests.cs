using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using Contact = XSharp.Bosses.X2.FlameStagContact;
using Shape = XSharp.Bosses.X2.FlameStagControl.Shape;

namespace XSharp.Tests;

public sealed class X2FlameStagContactTests
{
    [Theory]
    [InlineData(Shape.Standing, -17, -17, 17, 27)]
    [InlineData(Shape.Air, -13, -15, 13, 9)]
    [InlineData(Shape.Dash, -13, -4, 13, 20)]
    [InlineData(Shape.Carry, -25, -31, 25, 27)]
    public void ShapeChangesContactButKeepsTerrainAndIncludesIntegerEdges(Shape shape, int left, int top, int right, int bottom)
    {
        Assert.Equal(new Vector(left, top), Contact.Hitbox(shape).LeftTop);
        Assert.Equal(new Vector(right, bottom), Contact.Hitbox(shape).RightBottom);
        Assert.Equal(new Vector(-10, -14), Contact.CollisionBox(shape).LeftTop);
        Assert.Equal(new Vector(10, 24), Contact.CollisionBox(shape).RightBottom);
        Vector origin = (3400.75, 570.5);
        bool Overlap(int x, int y) => Contact.Overlaps(shape, origin, new Box(3400 + x, 570 + y, 8, 8));
        Assert.True(Overlap(left - 8, top - 8));
        Assert.False(Overlap(left - 9, top - 8));
        Assert.False(Overlap(left - 8, top - 9));
        Assert.True(Overlap(right, bottom));
        Assert.False(Overlap(right + 1, bottom));
        Assert.False(Overlap(right, bottom + 1));
        Assert.False(Contact.Overlaps(shape, origin, Box.EMPTY_BOX));
    }

    [Fact]
    public void GrabUsesThePreviousLatchAndPostMoveSideIncludingTheLeftwardTie()
    {
        Assert.True(Contact.CanGrab(true, true, false));
        Assert.False(Contact.CanGrab(false, true, false));
        Assert.False(Contact.CanGrab(true, false, false));
        Assert.False(Contact.CanGrab(true, true, true));
        Assert.False(Contact.CanCatch(false, true, 99, 100));
        Assert.True(Contact.CanCatch(true, true, 99, 100));
        Assert.False(Contact.CanCatch(true, true, 100, 100));
        Assert.True(Contact.CanCatch(true, false, 100, 100));
        Assert.True(Contact.CanCatch(true, false, 101, 100));
        Assert.False(Contact.CanCatch(true, false, 99, 100));
    }

    [Fact]
    public void DamageDirectionAndDeathMaskUseTheNativeHitFlags()
    {
        Assert.True(Contact.HitFacesRight(-1, 99, 100));
        Assert.False(Contact.HitFacesRight(1, 101, 100));
        Assert.False(Contact.HitFacesRight(0, 99, 100));
        Assert.True(Contact.HitFacesRight(0, 100, 100));
        Assert.True(Contact.HitFacesRight(0, 101, 100));
        Assert.True(Contact.Defeated(0));
        Assert.True(Contact.Defeated(0x80));
        Assert.False(Contact.Defeated(0x81));
        Assert.True(Contact.CanScanWeapons(true, false, 0x81));
        Assert.False(Contact.CanScanWeapons(true, false, 0x80));
        Assert.False(Contact.CanScanWeapons(false, false, 1));
        Assert.False(Contact.CanScanWeapons(true, true, 1));
    }

    [Theory]
    [InlineData(0, 1, 0)]
    [InlineData(1, 1, 0)]
    [InlineData(3, 2, 0)]
    [InlineData(4, 8, 8)]
    [InlineData(6, 2, 0)]
    [InlineData(0x08, 2, 0)]
    [InlineData(0x11, 2, 0)]
    [InlineData(0x1D, 2, 1)]
    [InlineData(0x25, 127, 0)]
    public void LastFlashTickStillAppliesTheSpecialReceiver(byte column, byte ordinary, byte flashing)
    {
        Assert.Equal(new Contact.ResolvedHit(column, ordinary, false), Contact.ResolveHit(Contact.Receiver(0), column));
        Assert.Equal(new Contact.ResolvedHit(column, flashing, false), Contact.ResolveHit(Contact.Receiver(1), column));
        Assert.Equal(new Contact.ResolvedHit(column, flashing, false), Contact.ResolveHit(Contact.Receiver(59), column));
    }

    [Fact]
    public void BothRowsReflectCrystalAndOnlyBubbleColumnsSelectRecoil()
    {
        foreach (int row in new[] { 5, 14 })
        for (byte column = 0; column < Contact.ColumnCount; column++)
        {
            var result = Contact.ResolveHit(row, column).Value;
            Assert.Equal(column == 7, result.Reflected);
            if (result.Reflected) Assert.Equal(0, result.Damage);
            Assert.Equal(column is 8 or 0x11, Contact.IsWeakness(column));
        }
        Assert.Null(Contact.ResolveHit(0, 0));
        Assert.Null(Contact.ResolveHit(14, Contact.ColumnCount));
        Assert.Equal(0, Contact.Response(14, -1));
    }

    [Fact]
    public void X3SaberUsesBossDamageRatherThanAliasingX2Columns()
    {
        var boss = new FlameStag();
        var wave = new X3SaberWeapon { Wave = true };
        Assert.Equal(16, boss.ResolvePersistentWeaponDamage(new X3SaberWeapon(), 10));
        Assert.Equal(8, boss.ResolvePersistentWeaponDamage(wave, 48));
        var attached = new X3SaberBeamControl();
        attached.Initialize((0, 0), true);
        attached.Hit(false);
        typeof(X3SaberWeapon).GetField("beam", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(wave, attached);
        Assert.Equal(4, boss.ResolvePersistentWeaponDamage(wave, 4));
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the supplied X2 image.";
        }
    }

    [SourceFact]
    public void SourceConfirmsBothVerticalShakesAndTheNormalDefeatTaskWaits()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);
        foreach (int trigger in new[] { 0x04C860, 0x04C8A2 })
        {
            Assert.Equal(32, rom.Number(trigger + 1));
            Assert.Equal(2, rom.Number(trigger + 3));
            Assert.Equal(1, rom.Number(trigger + 5));
            Assert.Equal(0x08DFB2, rom.Number(trigger + 7, 3));
        }
        Assert.Equal(0x93A8, (rom.Number(0x2AC017) << 8) | rom.Number(0x2AC01A));
        Assert.Equal(0x20, rom.Number(0x2AC01C));
        Assert.Equal(5, rom.Number(0x2AC030));
        Assert.Equal(0x29, rom.Number(0x2AC046));
        int ticks = 0;
        foreach (int ramp in new[] { 0x0093CA, 0x009400, 0x009428, 0x00946B })
            ticks += rom.Number(ramp) * rom.Number(ramp + 5);
        foreach (int flash in new[] { 0x0093FD, 0x009425 })
        {
            Assert.Equal(0x95FA, rom.Number(flash, 2));
            ticks += rom.Number(0x0095FB) * (rom.Number(0x009603) + rom.Number(0x009624));
        }
        ticks += rom.Number(0x009466) + rom.Number(0x009498);
        Assert.Equal(488, ticks);
        int initial = rom.Number(0x0094A2, 2);
        int step = rom.Number(0x0094D0, 2);
        Assert.Equal(520, ticks + initial / step + 1);
        Assert.Equal(0xFF, rom.Number(0x0094DA));
    }

    [SourceFact]
    public void SourceConfirmsBothRowsDescriptorsContactOrderAndAudio()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);
        foreach (Shape shape in Enum.GetValues<Shape>())
        {
            int address = 0x06D044 + (int)shape * 10;
            Check(address, Contact.Hitbox(shape));
            Check(address + 5, Contact.CollisionBox(shape));
            Assert.Equal(6, rom.Number(address + 9));
        }
        foreach (int flash in new[] { 0, 1 })
        {
            int row = Contact.Receiver(flash);
            Assert.Equal(rom.Number(flash == 0 ? 0x04C0AB : 0x04C0B1), row);
            int start = 0x06F3A4 + rom.Number(0x06F3A4 + 2 * row, 2);
            for (int col = 0; col < Contact.ColumnCount; col++)
                Assert.Equal(rom.Number(start + col), (int)Contact.Response(row, col));
        }
        Assert.Equal(0x08D752, rom.Number(0x04C0B7, 3));
        Assert.Equal(0x09FFAD, rom.Number(0x04C0BE, 3));
        Assert.Equal(0x09FF0C, rom.Number(0x08D9FF, 3));
        Assert.Equal(0x08D79A, rom.Number(0x04C0C7, 3));
        Assert.Equal(0x7F29, rom.Number(0x04C0D4, 2));
        Assert.True(Contact.IsWeakness(rom.Number(0x04C0E0)));
        Assert.True(Contact.IsWeakness(rom.Number(0x04C0E4)));
        Assert.Equal(0x00D9AF, rom.Number(0x04C786, 3));
        Assert.Equal(0x3AA5, rom.Number(0x04C789, 2));
        Assert.Equal(0x08F625, rom.Number(0x04C78E, 3));
        Assert.Equal(0xFF, rom.Number(0x04C79E));
        Assert.Equal(0x59, rom.Number(0x04BED7));
        Assert.Equal(0x00849D, rom.Number(0x04BED9, 3));
        Assert.Equal(0x20, rom.Number(0x08DB0C));
        Assert.Equal(0x21, rom.Number(0x04C0CD));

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
