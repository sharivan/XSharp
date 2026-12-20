using XSharp.Bosses.X3;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using Contact = XSharp.Bosses.X3.VoltCatfishContact;
using Phase = XSharp.Bosses.X3.VoltCatfishPhase;
using Shot = XSharp.Bosses.X3.VoltCatfishProjectile;

namespace XSharp.Tests;

public sealed class X3VoltCatfishContactTests
{
    [Theory]
    [InlineData(0x00, 1)]
    [InlineData(0x01, 1)]
    [InlineData(0x02, 16)]
    [InlineData(0x03, 2)]
    [InlineData(0x04, 8)]
    [InlineData(0x05, 4)]
    [InlineData(0x08, 1)]
    [InlineData(0x25, 0)]
    public void BusterAndSaberColumnsPreserveRawDamageAndHarmlessHits(byte column, byte damage)
    {
        var hit = Contact.ResolveHit(0x16, column);
        Assert.Equal(new Contact.ResolvedHit(column, damage, false), hit);
        Assert.Equal(damage == 0, Contact.AllowsBodyContact(hit));
    }

    [Fact]
    public void ScanAndReflectionDetermineWhetherToCheckThePlayer()
    {
        foreach (int receiver in new[] { 1, 0x0D, 0x16 })
        {
            for (byte column = 0; column < Contact.ColumnCount; column++)
            {
                bool stop = column is 0x0C or 0x15;
                var hit = Contact.ResolveHit(receiver, column);
                Assert.Equal(stop, hit == null);
                Assert.Equal(stop || column == 0x12, Contact.ResolveHit(receiver, column, airborne: true) == null);
                bool reflect = receiver switch
                {
                    1 => column == 4,
                    0x0D => column is not (8 or 0x0C or 0x15 or 0x1E),
                    _ => column is 9 or 0x0B or 0x0F or 0x1B or 0x1E
                };
                Assert.Equal(reflect, Contact.Response(receiver, column) == Contact.Reflect);
                if (reflect)
                {
                    Assert.Equal(new Contact.ResolvedHit(column, 0, true), hit);
                    Assert.False(Contact.AllowsBodyContact(hit));
                }
                else if (receiver != 0x16)
                    Assert.True(Contact.AllowsBodyContact(hit));
            }
        }
        Assert.True(Contact.AllowsBodyContact(null));
        Assert.Null(Contact.ResolveHit(0, 0));
        Assert.Null(Contact.ResolveHit(0x16, 38));
        Assert.Equal(0, Contact.Response(0x16, -1));
    }

    private static readonly VoltCatfishInput Room = new((256, 128), 320) { FloorY = 280 };

    private static VoltCatfishControl ReachDash()
    {
        var body = new VoltCatfishControl();
        for (int i = 0; i < 256 && body.Phase != Phase.JumpStart; i++)
            body.Step(Room);
        Assert.Equal(Phase.JumpStart, body.Phase);
        body.Step(Room with { Damage = 17 });
        for (int i = 0; i < 800 && body.Phase != Phase.Dash; i++)
            body.Step(Room);
        Assert.Equal(Phase.Dash, body.Phase);
        Assert.Equal(6, body.ContactDamage);
        Assert.Equal(0x0D, body.Receiver);
        Assert.Equal(15, body.Health);
        return body;
    }

    [Theory]
    [InlineData(0x0E, false, 2)]
    [InlineData(0x17, false, 2)]
    [InlineData(0x0E, true, 2)]
    [InlineData(0x17, true, 3)]
    public void TornadoFangUsesThePostActionReceiverAndCannotRetriggerDuringRecovery(
        byte column, bool wall, int debit)
    {
        var body = ReachDash();
        body.Step(Room, () => Contact.ResolveHit(body.Receiver, 0));
        Assert.Equal(15, body.Health);
        Assert.Equal(Phase.Dash, body.Phase);

        body.Step(Room with { WallX = wall ? 376 : null }, () =>
        {
            Assert.Equal(wall ? 0x16 : 0x0D, body.Receiver);
            Assert.Equal(wall ? 2 : 6, body.ContactDamage);
            var hit = Contact.ResolveHit(body.Receiver, column);
            Assert.Equal(new Contact.ResolvedHit(column, wall ? (byte) debit : (byte)0, !wall), hit);
            return hit;
        });
        Assert.Equal(15 - debit, body.Health);
        Assert.Equal(Phase.StunStart, body.Phase);
        Assert.Equal(16, body.Animation);
        Assert.Equal(1, body.Receiver);
        body.Step(Room, () => Contact.ResolveHit(body.Receiver, column));
        Assert.Equal(15 - debit, body.Health);
        Assert.Equal(Phase.Stunned, body.Phase);
    }

    [Fact]
    public void BodyUsesInclusiveIntegerEdges()
    {
        Assert.Equal(Contact.Hitbox, Contact.CollisionBox);
        Vector origin = (320.75, 280.5);
        bool Overlap(int x, int y) => Contact.Overlaps(origin, new Box(x, y, 8, 8));
        Assert.True(Overlap(288, 248));
        Assert.False(Overlap(287, 248));
        Assert.False(Overlap(288, 247));
        Assert.True(Overlap(344, 304));
        Assert.False(Overlap(345, 304));
        Assert.False(Overlap(344, 305));
        Assert.False(Contact.Overlaps(origin, Box.EMPTY_BOX));
    }

    [Theory]
    [InlineData(Shot.Single, 6, 2)]
    [InlineData(Shot.FirstVolley, 6, 2)]
    [InlineData(Shot.SecondVolley, 6, 2)]
    [InlineData(Shot.Pulse, 6, 2)]
    [InlineData(Shot.Finisher, 24, 6)]
    [InlineData(Shot.ChargePair, 24, 4)]
    public void ChildContactsDistinguishTheTallFormsAndUsePlayerDamage(Shot kind, int y, byte damage)
    {
        Assert.Equal(damage, Contact.ProjectileDamage(kind));
        Vector origin = (100.5, 100.75);
        bool Overlap(int x, int top) => Contact.ProjectileOverlaps(kind, origin, new Box(x, top, 8, 8));
        Assert.True(Overlap(106, 100 + y));
        Assert.False(Overlap(107, 100 + y));
        Assert.False(Overlap(106, 101 + y));
        Assert.True(Overlap(86, 92 - y));
        Assert.False(Overlap(85, 92 - y));
        Assert.False(Overlap(86, 91 - y));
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
    public void SourceChecksAllColumnsDescriptorsPlayerDamageAndBranchOrder()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        Assert.Equal(0x16, rom.Number(0x06E445));
        const int table = 0x06E4A5;
        foreach (int receiver in new[] { 1, 0x0D, 0x16 })
        {
            int row = table + rom.Number(table + 2 * receiver, 2);
            for (int column = 0; column < Contact.ColumnCount; column++)
                Assert.Equal(rom.Number(row + column), (int)Contact.Response(receiver, column));
        }
        int descriptor = 0x060000 | rom.Number(0x13EB31, 2);
        Check(descriptor, Contact.Hitbox);
        Check(descriptor + 5, Contact.CollisionBox);
        foreach (var kind in new[] { Shot.Single, Shot.FirstVolley, Shot.SecondVolley })
            Child(kind, rom.Number(0x08AEFE, 2), 0x08AF05);
        Child(Shot.Finisher, rom.Number(0x08AF34, 2), 0x08AF3B);
        Child(Shot.Pulse, rom.Number(0x08AF5D, 2), 0x08AF7E);
        Child(Shot.ChargePair, rom.Number(0x08AF9A) | rom.Number(0x08AF9E) << 8, 0x08AF92);
        Assert.Equal(32, rom.Number(0x08AF96));
        Assert.Equal(0x16, rom.Number(0x13F1CD));
        Assert.Equal(0x30, rom.Number(0x08B141)); // BMI retires the charge on a lethal hit.
        Assert.Equal(0x30, rom.Number(0x13EBFD));
        Assert.Equal(0x70, rom.Number(0x13EBFF));
        Assert.Equal(0xD0, rom.Number(0x13EC01));
        for (int i = 0; i < Contact.ColumnCount; i++)
            Assert.Equal(i == rom.Number(0x13EC83) || i == rom.Number(0x13EC87), Contact.IsWeakness(i));

        void Child(Shot kind, int pointer, int damage)
        {
            Check(0x060000 | pointer, Contact.ProjectileHitbox(kind));
            Assert.Equal(rom.Number(damage), (int)Contact.ProjectileDamage(kind));
            Assert.Equal(0x26, rom.Number(damage + 2));
        }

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
