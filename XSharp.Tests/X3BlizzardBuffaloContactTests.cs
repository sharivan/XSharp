using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using Body = XSharp.Bosses.X3.BlizzardBuffaloControl;
using Contact = XSharp.Bosses.X3.BlizzardBuffaloContact;

namespace XSharp.Tests;

public sealed class X3BlizzardBuffaloContactTests
{
    [Theory]
    [InlineData(0x00, 1)]
    [InlineData(0x02, 16)]
    [InlineData(0x03, 2)]
    [InlineData(0x04, 8)]
    [InlineData(0x05, 4)]
    [InlineData(0x08, 3)]
    [InlineData(0x0B, 0x80)]
    [InlineData(0x0E, 0x80)]
    [InlineData(0x11, 3)]
    [InlineData(0x17, 0x80)]
    [InlineData(0x1C, 0x80)]
    [InlineData(0x1E, 4)]
    [InlineData(0x25, 0)]
    public void NormalReceiverKeepsZeroAndReflectionDistinct(byte column, byte response)
    {
        Assert.Equal(response, Contact.Response(0x13, column));
        var hit = Contact.ResolveHit(32, 0x13, column);
        if (response is 0 or 0x80)
            Assert.Null(hit);
        else
            Assert.Equal(new Body.AcceptedHit(32 - response, column), hit);
    }

    [Fact]
    public void BeamAndFlashHaveIndependentReflectionMasksAndNeverReduceHealth()
    {
        Assert.Equal(38, Contact.ColumnCount);
        for (byte column = 0; column < Contact.ColumnCount; column++)
        {
            Assert.Equal(column == 4 ? 0x80 : 0, (int)Contact.Response(1, column));
            Assert.Equal(column is 8 or 0x0C or 0x15 or 0x1E ? 0 : 0x80, (int)Contact.Response(0x0D, column));
            Assert.Null(Contact.ResolveHit(32, 1, column));
            Assert.Null(Contact.ResolveHit(32, 0x0D, column));
            Assert.Equal(column is 0x0C or 0x15, Contact.StopsWeaponScan(column));
        }
        Assert.False(Contact.StopsWeaponScan(0x25));
        Assert.Null(Contact.ResolveHit(0, 0x13, 8));
        Assert.Null(Contact.ResolveHit(32, 0, 8));
        Assert.Null(Contact.ResolveHit(32, 0x13, 38));
        Assert.Equal(0, Contact.Response(0x13, -1));
    }

    [Theory]
    [InlineData(0x08, 29, true)]
    [InlineData(0x11, 29, true)]
    [InlineData(0x1E, 28, true)]
    [InlineData(0x1A, 29, false)]
    [InlineData(0x05, 28, false)]
    public void OnlyWeaknessColumnsInterruptTheBodyOnASurvivingHit(byte column, int expectedHealth, bool stagger)
    {
        var body = new Body((6048, 880));
        var room = new Body.Input((5888, 768), (6000, 910));
        static byte NoDraw() => throw new InvalidOperationException();
        for (int i = 0; i < 300 && body.State != Body.Phase.WaitingForAction; i++)
            body.Advance(room, NoDraw);
        Assert.Equal(Body.Phase.WaitingForAction, body.State);
        var hit = Contact.ResolveHit(body.Health, body.Receiver, column);
        var result = body.Advance(room with { Hit = hit }, NoDraw);
        Assert.Equal(expectedHealth, body.Health);
        Assert.Equal(stagger, Contact.Staggers(column));
        Assert.Equal(stagger ? Body.Phase.Stagger : Body.Phase.WaitingForAction, body.State);
        Assert.Equal(stagger, result.Release);
        Assert.Equal(1, body.Receiver);
        Assert.Equal(60, body.FlashTicks);
        Assert.Null(Contact.ResolveHit(body.Health, body.Receiver, column));
    }

    [Theory]
    [InlineData(4)]
    [InlineData(3)]
    public void LethalAndExcessDamageBothDeliverZeroHealth(int health)
    {
        Assert.Equal(new Body.AcceptedHit(0, 0x1E), Contact.ResolveHit(health, 0x13, 0x1E));
    }

    [Theory]
    [InlineData(134, 232, true)]
    [InlineData(135, 232, false)]
    [InlineData(134, 233, false)]
    [InlineData(58, 160, true)]
    [InlineData(57, 160, false)]
    [InlineData(58, 159, false)]
    public void ExactCornerContactCountsForGrabUnlessPlayerIsDefeated(int left, int top, bool touches)
    {
        Vector origin = (100, 200);
        var player = new Box(left, top, 8, 8);
        Assert.Equal(touches, Contact.Overlaps(origin, player));
        Assert.Equal(touches, Contact.CanGrab(origin, player, false));
        Assert.False(Contact.CanGrab(origin, player, true));
    }

    [Fact]
    public void GrabUsesTheMovedBodyAndIntegerCoordinates()
    {
        Assert.Equal(new Vector(-34, -32), Contact.Hitbox.LeftTop);
        Assert.Equal(new Vector(34, 32), Contact.Hitbox.RightBottom);
        var player = new Box(new FixedSingle(134, 255), 200, 8, 8);
        Assert.False(Contact.CanGrab((97, 200), player, false));
        Assert.True(Contact.CanGrab((100, 200), player, false));
        Assert.True(Contact.Overlaps(new Vector(new FixedSingle(100, 255), 200), new Box(58, 200, 8, 8)));
        Assert.False(Contact.Overlaps((0, 0), Box.EMPTY_BOX));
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
    public void SuppliedImageConfirmsEveryResponseAndTheContactDescriptor()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        const int table = 0x06E4A5;
        foreach (int row in new[] { 0x01, 0x0D, 0x13 })
        {
            int entries = table + rom.Number(table + row * 2, 2);
            for (int column = 0; column < 38; column++)
                Assert.Equal(rom.Number(entries + column), (int)Contact.Response(row, column));
        }
        int descriptor = 0x060000 | rom.Number(0x03C93F, 2);
        Assert.Equal(0x06EA8D, descriptor);
        Assert.Equal(rom.Number(descriptor), Contact.Hitbox.Center.X.Floor());
        Assert.Equal(rom.Number(descriptor + 1), Contact.Hitbox.Center.Y.Floor());
        Assert.Equal(rom.Number(descriptor + 2) * 2, Contact.Hitbox.Width.Floor());
        Assert.Equal(rom.Number(descriptor + 3) * 2, Contact.Hitbox.Height.Floor());
        var weakness = new[] { rom.Number(0x03CA69), rom.Number(0x03CA6D), rom.Number(0x03CA71) };
        for (int i = 0; i < 38; i++)
            Assert.Equal(weakness.Contains(i), Contact.Staggers(i));
    }
}
