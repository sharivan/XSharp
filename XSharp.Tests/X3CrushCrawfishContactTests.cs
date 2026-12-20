using XSharp.Bosses.X3;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using Contact = XSharp.Bosses.X3.CrushCrawfishContact;
using Keys = XSharp.Engine.Keys;

namespace XSharp.Tests;

public sealed class X3CrushCrawfishContactTests
{
    [Theory]
    [InlineData(0x00, 1)]
    [InlineData(0x02, 16)]
    [InlineData(0x04, 8)]
    [InlineData(0x05, 4)]
    [InlineData(0x09, 3)]
    [InlineData(0x0F, 3)]
    [InlineData(0x12, 3)]
    [InlineData(0x1B, 2)]
    [InlineData(0x25, 0)]
    public void OrdinaryHitsRetainTheWeaponIdAndHpDebit(byte column, byte damage)
    {
        var hit = Contact.ResolveHit(0x17, column);
        Assert.Equal(new Contact.ResolvedHit(column, damage, false), hit);
        Assert.Equal(damage == 0, Contact.AllowsBodyContact(hit));
    }

    [Fact]
    public void ReflectionsStillPermitPlayerContactAndNeverDebitHp()
    {
        Assert.True(Contact.AllowsBodyContact(null));
        foreach (int receiver in new[] { 1, 0x0D, 0x17 })
        {
            for (byte column = 0; column < Contact.ColumnCount; column++)
            {
                var hit = Contact.ResolveHit(receiver, column);
                bool stop = column is 0x0C or 0x15;
                Assert.Equal(stop, hit == null);
                Assert.Equal(stop || column == 0x12, Contact.ResolveHit(receiver, column, airborne: true) == null);
                bool reflect = receiver switch
                {
                    1 => column == 4,
                    0x0D => column is not (8 or 0x0C or 0x15 or 0x1E),
                    _ => column is 8 or 10 or 0x0E or 0x11 or 0x13 or 0x17 or 0x1E
                };
                Assert.Equal(reflect, Contact.Response(receiver, column) == Contact.Reflect);
                if (reflect)
                {
                    Assert.Equal(new Contact.ResolvedHit(column, 0, true), hit);
                    Assert.True(Contact.AllowsBodyContact(hit));
                }
                else if (!stop && receiver != 0x17)
                    Assert.Equal(new Contact.ResolvedHit(column, 0, false), hit);
            }
        }
        Assert.Null(Contact.ResolveHit(0, 0));
        Assert.Null(Contact.ResolveHit(0x17, 38));
        Assert.Equal(0, Contact.Response(0x17, -1));
    }

    [Fact]
    public void ExactEdgesTouchAfterDroppingFractions()
    {
        Vector origin = (320.75, 280.5);
        bool Overlap(int x, int y) => Contact.Overlaps(origin, new Box(x, y, 8, 8));
        Assert.True(Overlap(278, 248));
        Assert.False(Overlap(277, 248));
        Assert.False(Overlap(278, 247));
        Assert.True(Overlap(354, 304));
        Assert.False(Overlap(355, 304));
        Assert.False(Overlap(354, 305));
        Assert.False(Contact.Overlaps(origin, Box.EMPTY_BOX));
    }

    [Theory]
    [InlineData(false, 8, false)]
    [InlineData(true, 1, false)]
    [InlineData(true, 7, false)]
    [InlineData(true, 8, true)]
    public void DashProbesBeforeWallResolutionAndEscapeCountsNewPresses(bool alive, int presses, bool escapes)
    {
        var body = new CrushCrawfishControl((540, 250));
        var room = new CrushCrawfishInput((512, 256), (663, 409)) { FloorY = 409, PlayerGrounded = true };
        for (int i = 0; i < 256; i++)
        {
            body.Advance(room);
            if (body.Mode == 2 && body.Step == 2 && body.Marker == 0x80)
                break;
        }
        Assert.Equal(2, body.Mode);
        Assert.Equal(1, body.Selector);
        Assert.Equal(0x80, body.Marker);
        Assert.Equal(new Vector(704, 409), body.Origin);
        var target = new Box(659, 405, 8, 8);
        Assert.False(Contact.Overlaps(body.Origin, target));
        body.Advance(room with
        {
            PlayerAlive = alive,
            Overlap = origin => Contact.Overlaps(origin, target),
            WallX = 702
        });
        Assert.Equal(alive, body.GrabStarted);
        Assert.Equal(new Vector(alive ? 701 : 702, 409), body.Origin);
        Assert.Equal(new Vector(-3, 3), body.Velocity);
        if (!alive)
        {
            Assert.Equal(8, body.State);
            return;
        }

        // A held direction plus a pair of simultaneous buttons. Each pair contributes just one edge.
        Keys previous = Keys.NONE;
        for (int i = 0; i < 30; i++)
        {
            Keys keys = Keys.LEFT;
            if (i % 2 == 0 && i / 2 < presses)
                keys |= Keys.JUMP | Keys.SHOT;
            body.Advance(room with { EscapeInput = Contact.EscapeInput(keys, previous) });
            previous = keys;
            Assert.Equal(i == 29 && escapes, body.ReleasePlayer);
        }
        Assert.Equal(escapes ? 8 : 0, body.State);
        Assert.Equal(escapes ? 0 : 5, body.Selector);
        Assert.Equal(escapes ? 4 : 1, body.ContactDamage);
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
    public void SourceChecksDescriptorsReceiversInputAndReleasePaths()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        Assert.Equal(0x17, rom.Number(0x06E431));
        Assert.Equal(0x0D, rom.Number(0x08A872));
        const int table = 0x06E4A5;
        foreach (int receiver in new[] { 1, 0x0D, 0x17 })
        {
            int row = table + rom.Number(table + 2 * receiver, 2);
            for (int column = 0; column < Contact.ColumnCount; column++)
                Assert.Equal(rom.Number(row + column), (int)Contact.Response(receiver, column));
        }
        for (int i = 0; i < Contact.ColumnCount; i++)
            Assert.Equal(Enumerable.Range(0, 4).Any(k => rom.Number(0x03D27B + k * 4) == i), Contact.IsWeakness(i));
        int descriptor = 0x060000 | rom.Number(0x03D127, 2);
        Check(descriptor, Contact.Hitbox);
        Check(descriptor + 5, Contact.CollisionBox);
        Assert.Equal(4, rom.Number(descriptor + 9));
        Assert.Equal(0x30, rom.Number(0x03D1F3)); // BMI
        Assert.Equal(0xD0, rom.Number(0x03D1F5)); // BNE
        Assert.Equal(0x04CC5C, rom.Number(0x03D30E, 3));
        Assert.Equal(0x04D034, rom.Number(0x03D31B, 3));
        Assert.Equal(0x04CD6A, rom.Number(0x03D395, 3));
        Assert.Equal(0x04D0C0, rom.Number(0x03D39A, 3));
        Assert.Equal(0x04D0C0, rom.Number(0x03D29E, 3));
        Assert.Equal(0x88, rom.Number(0x04D0CE));
        Assert.Equal(0x84DA, rom.Number(0x04824B + 8, 2));
        Assert.Equal(new byte[] { 0, 0, 0, 0, 0x40 }, rom.Read(0x06B272 + 8 * 3, 5));
        Assert.Equal(new byte[] { 0x45, 0xAA, 0x25, 0xA8, 0x85, 0xAC }, rom.Read(0x088602, 6));
        Assert.Equal(new byte[] { 0xAD, 0xAC, 0, 0x0D, 0xAD, 0 }, rom.Read(0x03D695, 6));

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
