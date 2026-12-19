using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using Body = XSharp.Bosses.X3.GravityBeetleControl;
using Contact = XSharp.Bosses.X3.GravityBeetleContact;
using Phase = XSharp.Bosses.X3.GravityBeetleControl.Phase;

namespace XSharp.Tests;

public sealed class X3GravityBeetleContactTests
{
    [Theory]
    [InlineData(0x00, 1)]
    [InlineData(0x01, 1)]
    [InlineData(0x02, 16)]
    [InlineData(0x03, 2)]
    [InlineData(0x04, 8)]
    [InlineData(0x05, 4)]
    [InlineData(0x08, 2)]
    [InlineData(0x13, 1)]
    [InlineData(0x1A, 3)]
    [InlineData(0x25, 0)]
    public void StandardReceiverPreservesTheNativeColumn(int column, int damage)
    {
        var hit = Contact.ResolveHit(0x14, (byte)column);
        Assert.Equal(new Body.ResolvedHit((byte)column, damage), hit);
        Assert.Equal(damage == 0, Contact.AllowsBodyContact(hit));
    }

    [Fact]
    public void StopSkipAndZeroImpactAreDifferentOutcomes()
    {
        for (byte column = 0; column < Contact.ColumnCount; column++)
        {
            Assert.Equal(column == 0x12, Contact.SkipsWeapon(column));
            Assert.Equal(column is 0x0C or 0x15, Contact.StopsWeaponScan(column));
            Assert.Equal(column is 0x0B or 0x14 or 0x1C, Contact.IsWeakness(column));
            bool stop = Contact.StopsWeaponScan(column);
            Assert.Equal(stop, Contact.ResolveHit(0x14, column) == null);
            Assert.Equal(stop, Contact.ResolveHit(1, column) == null);
            Assert.Equal(stop, Contact.ResolveHit(0x0D, column) == null);
        }
        Assert.True(Contact.AllowsBodyContact(null));
        Assert.Equal(new Body.ResolvedHit(0x12, 1), Contact.ResolveHit(0x14, 0x12));
        Assert.Equal(new Body.ResolvedHit(0x25, 0), Contact.ResolveHit(0x14, 0x25));
        Assert.Null(Contact.ResolveHit(0, 0x05));
        Assert.Null(Contact.ResolveHit(0x14, 38));
        Assert.Equal(0, Contact.Response(0x14, -1));
    }

    [Fact]
    public void AllThreeReceiversDistinguishReflectionFromAHarmlessImpact()
    {
        for (byte column = 0; column < Contact.ColumnCount; column++)
        {
            bool normal = column is 0x0E or 0x17 or 0x1E;
            bool dash = column is not (0x08 or 0x0C or 0x15 or 0x1E);
            Assert.Equal(normal, Contact.Response(0x14, column) == Contact.Reflect);
            Assert.Equal(column == 4 ? Contact.Reflect : 0, Contact.Response(1, column));
            Assert.Equal(dash ? Contact.Reflect : 0, Contact.Response(0x0D, column));
            if (!normal) continue;
            var hit = Contact.ResolveHit(0x14, column);
            Assert.Equal(new Body.ResolvedHit(column, 0, true), hit);
            Assert.False(Contact.AllowsBodyContact(hit));
        }
    }

    private static readonly Body.Input Room = new((16, 152), PlayerGrounded: true, Grounded: true,
        ResolvedOrigin: new Vector(128, 152));

    private static Body Reach(Phase phase)
    {
        var body = new Body((192, 152)) { RandomSeed = 0 };
        for (int remaining = 600; body.State != phase && remaining > 0; remaining--)
            body.Tick(Room);
        Assert.Equal(phase, body.State);
        return body;
    }

    [Theory]
    [InlineData(0x0B, 2)]
    [InlineData(0x14, 5)]
    [InlineData(0x1C, 3)]
    public void WeaknessDamagesNormallyButInterruptsTheDashWithoutHpLoss(int weapon, int damage)
    {
        var normal = Reach(Phase.Ready);
        var hit = Contact.ResolveHit(normal.Receiver, (byte)weapon);
        Assert.Equal(new Body.ResolvedHit((byte)weapon, damage), hit);
        normal.Tick(Room with { Hit = hit });
        Assert.Equal((32 - damage, 1, 60), (normal.Health, normal.Receiver, normal.RecoveryTicks));
        Assert.Equal(Phase.Stunned, normal.State);

        var dash = Reach(Phase.Dashing);
        Assert.True(dash.DashShape);
        var alternate = Contact.ResolveHit(dash.Receiver, (byte)weapon);
        Assert.Equal(new Body.ResolvedHit((byte)weapon, 0, true), alternate);
        Assert.False(Contact.AllowsBodyContact(alternate));
        dash.Tick(Room with { Hit = alternate });
        Assert.Equal(Phase.Interrupted, dash.State);
        Assert.True(dash.DashShape);
        Assert.False(dash.CheckPlayerContact);
        Assert.Equal(32, dash.Health);
        dash.Tick(Room);
        Assert.Equal(Phase.Ready, dash.State);
        Assert.False(dash.DashShape);
        Assert.Equal((0x14, 3), (dash.Receiver, dash.ContactDamage));
    }

    [Fact]
    public void WindupSwitchesReceiverBeforeGeometryAndOnlyZeroAllowsPassiveContact()
    {
        var body = Reach(Phase.DashWindup);
        Assert.Equal(0x0D, body.Receiver);
        Assert.False(body.DashShape);
        body.Tick(Room with { Hit = Contact.ResolveHit(body.Receiver, 0x08) });
        Assert.True(body.CheckPlayerContact);
        body.Tick(Room with { Hit = Contact.ResolveHit(body.Receiver, 0) });
        Assert.False(body.CheckPlayerContact);
        Assert.Equal(Phase.DashWindup, body.State);
        Assert.Equal(32, body.Health);
    }

    [Fact]
    public void DashLowersTheCombatBoxButLeavesTheTerrainCenterOnTheOrigin()
    {
        Assert.Equal(Contact.Hitbox(false), Contact.CollisionBox(false));
        Assert.Equal(new Vector(-22, -24), Contact.Hitbox(false).LeftTop);
        Assert.Equal(new Vector(22, 24), Contact.Hitbox(false).RightBottom);
        Assert.Equal(new Vector(-22, -16), Contact.Hitbox(true).LeftTop);
        Assert.Equal(new Vector(22, 24), Contact.Hitbox(true).RightBottom);
        Assert.Equal(new Vector(-22, -20), Contact.CollisionBox(true).LeftTop);
        Assert.Equal(new Vector(22, 20), Contact.CollisionBox(true).RightBottom);

        Vector origin = (100.75, 200.5);
        var corner = new Box(122, 168, 8, 8);
        Assert.True(Contact.Overlaps(origin, false, corner));
        Assert.False(Contact.Overlaps(origin, true, corner));
        Assert.True(Contact.Overlaps(origin, true, new Box(70, 224, 8, 8)));
        Assert.False(Contact.Overlaps(origin, true, new Box(69, 224, 8, 8)));
        Assert.False(Contact.Overlaps(origin, true, Box.EMPTY_BOX));
    }

    [Theory]
    [InlineData(false, 46, 45)]
    [InlineData(true, 146, 147)]
    public void DashCaptureUsesTheLeadingProbeUnlessTheWallAlreadyWon(bool right, int edge, int beyond)
    {
        Vector origin = (100, 200);
        var player = new Box(edge, 224, 8, 8);
        Assert.False(Contact.Overlaps(origin, true, player));
        Assert.True(Contact.CanDashCapture(origin, right, player, false));
        Assert.False(Contact.CanDashCapture(origin, !right, player, false));
        Assert.False(Contact.CanDashCapture(origin, right, player, true));
        Assert.False(Contact.CanDashCapture(origin, right, new Box(beyond, 224, 8, 8), false));
        Assert.False(Contact.CanDashCapture(origin, right, new Box(edge, 225, 8, 8), false));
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
    public void LocalImageConfirmsEveryColumnAndTheFiveDescriptors()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        Assert.Equal(0x14, rom.Number(0x06E44A));
        const int table = 0x06E4A5;
        foreach (int receiver in new[] { 1, 0x0D, 0x14 })
        {
            int row = table + rom.Number(table + 2 * receiver, 2);
            for (int column = 0; column < Contact.ColumnCount; column++)
                Assert.Equal(rom.Number(row + column), (int)Contact.Response(receiver, column));
        }

        void Check(int address, Box shape)
        {
            int x = unchecked((sbyte)rom.Number(address));
            int y = unchecked((sbyte)rom.Number(address + 1));
            int width = rom.Number(address + 2), height = rom.Number(address + 3);
            Assert.Equal(new Vector(x - width, y - height), shape.LeftTop);
            Assert.Equal(new Vector(x + width, y + height), shape.RightBottom);
        }

        int normal = 0x060000 | rom.Number(0x13F31D, 2);
        int dash = 0x060000 | rom.Number(0x13F5F0, 2);
        int probe = 0x060000 | rom.Number(0x13F63A, 2);
        Check(normal, Contact.Hitbox(false));
        Check(normal + 5, Contact.CollisionBox(false));
        Check(dash, Contact.Hitbox(true));
        Check(dash + 5, Contact.CollisionBox(true));
        Check(probe, Contact.DashProbe(false));
        var weakness = new[] { rom.Number(0x13F486), rom.Number(0x13F48A), rom.Number(0x13F48E) };
        for (int i = 0; i < Contact.ColumnCount; i++)
            Assert.Equal(weakness.Contains(i), Contact.IsWeakness(i));
    }
}
