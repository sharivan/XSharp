using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using static XSharp.Bosses.X2.BubbleCrabContact;
using Receiver = XSharp.Bosses.X2.BubbleCrabControl.Receiver;

namespace XSharp.Tests;

public sealed class X2BubbleCrabContactTests
{
    [Theory]
    [InlineData(false, false, -2, 0, 16, 16)]
    [InlineData(false, true, -3, -13, 22, 29)]
    [InlineData(true, false, 0, 0, 28, 28)]
    [InlineData(true, true, 0, 0, 28, 28)]
    public void CombatMirrorsAndIncludesBothCornersAtIntegerOrigins(
        bool barrier, bool expanded, int x, int y, int rx, int ry)
    {
        foreach (bool right in new[] { false, true })
        {
            int cx = right ? -x : x;
            var receiver = new Receiver((4048 << 8) + 255, (687 << 8) + 127, barrier, expanded, right, 32, 8, 3);
            Check(Hitbox(receiver), cx, y, rx, ry);
            Check(CollisionBox(right), right ? 2 : -2, 0, 16, 16);
            bool Touch(int dx, int dy) => Overlaps(receiver, new Box(4048 + dx, 687 + dy, 6, 6));
            Assert.True(Touch(cx - rx - 6, y - ry - 6));
            Assert.False(Touch(cx - rx - 7, y - ry - 6));
            Assert.True(Touch(cx + rx, y + ry));
            Assert.False(Touch(cx + rx, y + ry + 1));
            Assert.False(Overlaps(receiver, Box.EMPTY_BOX));
        }
    }

    [Theory]
    [InlineData(9, 0, 0, 14, 9, 0, 3)]
    [InlineData(9, 4, -1, 8, 6, 3, 3)]
    [InlineData(9, 6, 0, 12, 12, 3, 3)]
    [InlineData(0x25, 0, -1, 8, 6, 3, 8)]
    public void SummonsAndTheirProtectiveBubblesUseSeparateReceivers(
        int id, int subtype, int y, int rx, int ry, int inset, int row)
    {
        Check(ChildHitbox(id, subtype), 0, y, rx, ry);
        Check(ChildCollisionBox(id, subtype, true), 0, y, rx, ry);
        Assert.Equal(inset, ChildInset(id, subtype));
        for (int i = 0; i < ColumnCount; i++)
            Assert.Equal(Response(row, i), ChildResponse(id, subtype, i));
    }

    private static void Check(Box box, int x, int y, int rx, int ry)
    {
        Assert.Equal(new Vector(x - rx, y - ry), box.LeftTop);
        Assert.Equal(new Vector(x + rx, y + ry), box.RightBottom);
    }

    [Fact]
    public void BothWheelColumnsBreakTheBarrierButBodyAndHurtRowsDiffer()
    {
        foreach (int row in new[] { 3, 5, 8, 11 })
        {
            Assert.Equal(Reflect, Response(row, 7));
            Assert.Equal(0, Response(row, -1));
            Assert.Equal(0, Response(row, ColumnCount));
        }
        Assert.Equal(3, Response(8, 10));
        Assert.Equal(4, Response(8, 19));
        Assert.Equal(127, Response(11, 10));
        Assert.Equal(127, Response(11, 19));
        Assert.Equal(7, Response(11, 35));
        Assert.Equal(127, Response(11, 36));
        Assert.Equal(Reflect, Response(11, 37));
        Assert.Equal(7, Response(8, 36));
        Assert.Equal(127, Response(8, 37));
        for (int i = 0; i < ColumnCount; i++)
            Assert.Equal(i switch { 4 => 8, 7 => Reflect, 29 => 1, _ => 0 }, (int)Response(5, i));
    }

    [Fact]
    public void DamageFlagIsSeparateFromHealthAndStationaryShotsUsePosition()
    {
        Assert.True(Defeated(0x80));
        Assert.False(Defeated(0x81));
        Assert.True(HitFacesRight(-1, 99, 100));
        Assert.False(HitFacesRight(1, 101, 100));
        Assert.True(HitFacesRight(0, 100, 100));
        Assert.False(HitFacesRight(0, 99, 100));
    }

    [SourceFact]
    public void AllRowsDescriptorsAndCueCallsMatchReviewedRevision()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);
        // $07:C2F9 increments +$38 only on a successful $08:D752 result.
        Assert.Equal(0x08D752, rom.Number(0x07C2FA, 3));
        Assert.Equal(0x02F0, rom.Number(0x07C2FD, 2)); // BEQ past INC $38
        Assert.Equal(0x38E6, rom.Number(0x07C2FF, 2));
        Assert.Equal(0x3864, rom.Number(0x07C684, 2)); // STZ $38 on guard entry
        Assert.Equal(0x38A5, rom.Number(0x07C69A, 2));
        Assert.Equal(0x0AF0, rom.Number(0x07C69C, 2)); // BEQ to the jump countdown
        Assert.Equal(0x11D0, rom.Number(0x08D764, 2)); // Player gates divert to vehicle.
        Assert.Equal(0x0CD0, rom.Number(0x08D769, 2));
        Assert.Equal(0x00A9, rom.Number(0x08D797, 2)); // Rejection returns zero.
        foreach (int row in new[] { 3, 5, 8, 11 })
        {
            int table = 0x06F3A4 + rom.Number(0x06F3A4 + 2 * row, 2);
            for (int i = 0; i < ColumnCount; i++)
                Assert.Equal(rom.Number(table + i), (int)Response(row, i));
        }
        Record(0x06C644, Hitbox(false, false), CollisionBox(false), 12);
        Record(0x06C64E, Hitbox(false, true), CollisionBox(false), 12);
        Record(0x06C6A0, Hitbox(true, false), Hitbox(true, false), 0);
        foreach (var (id, subtype, address) in new[]
            { (9, 0, 0x06DEB6), (9, 4, 0x06DEC0), (9, 6, 0x06DECA), (0x25, 0, 0x06C9F0) })
            Record(address, ChildHitbox(id, subtype), ChildCollisionBox(id, subtype), ChildInset(id, subtype));

        Assert.Equal(0x5DA9, rom.Number(0x07C0DA, 2));
        Assert.Equal(0x22, rom.Number(0x07C0DC));
        Assert.Equal(0x00849D, rom.Number(0x07C0DD, 3));
        foreach (var (call, command) in new[] { (0x07C21E, 0x75), (0x07C271, 0x15), (0x07C317, 0x21),
            (0x07C7EA, 0x3F), (0x07CA21, 0x71), (0x07CAF3, 0x72) })
        {
            Assert.Equal(0xA9 | command << 8, rom.Number(call - 2, 2));
            Assert.Equal(0x22, rom.Number(call));
            Assert.Equal(0x00851E, rom.Number(call + 1, 3));
        }

        void Record(int address, Box combat, Box terrain, int inset)
        {
            Match(address, combat);
            Match(address + 5, terrain);
            Assert.Equal(inset, rom.Number(address + 9));
        }

        void Match(int address, Box box) =>
            Check(box, unchecked((sbyte)rom.Number(address)), unchecked((sbyte)rom.Number(address + 1)),
                rom.Number(address + 2), rom.Number(address + 3));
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
