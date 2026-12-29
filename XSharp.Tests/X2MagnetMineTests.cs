using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2MagnetMineTests
{
    private static readonly Lazy<NativeSpecialWeaponArt> Source = new(() =>
    {
        using var stream = typeof(X2MagnetMineTests).Assembly.GetManifestResourceStream("Weapons/X2/MagnetMine.bin");
        Assert.NotNull(stream);
        return new NativeSpecialWeaponArt(stream, OriginalGame.X2, 14);
    });

    private static X2MagnetMineControl Start(bool charged, bool right = true)
    {
        X2MagnetMineControl s = new();
        s.Begin(Source.Value, (125, 94), right, charged, 0, 0);
        return s;
    }

    private static void Visit(ref X2MagnetMineControl s, int t, bool up = false, bool down = false,
        bool peer = false, bool absorb = false)
    {
        s.Step(Source.Value, 0, 0, t, up, down, _ => peer, (_, _) => 0, scan => scan && absorb);
    }

    [Theory]
    [InlineData(false, true, 512)]
    [InlineData(false, false, -512)]
    [InlineData(true, true, 128)]
    [InlineData(true, false, -128)]
    public void VerticalSteeringClampsInButtonOrderAndPersistsWithoutInput(bool charged, bool right, int vx)
    {
        var s = Start(charged, right);
        for (int t = 1; t <= 8; t++) Visit(ref s, t, up: true);
        Assert.Equal(FixedSingle.FromSubpixels(vx), s.Velocity.X);
        Assert.Equal(-4, s.Velocity.Y.Floor());
        Visit(ref s, 9, up: true, down: true);
        Assert.Equal(FixedSingle.FromSubpixels(-896), s.Velocity.Y);
        for (int t = 10; t <= 16; t++) Visit(ref s, t);
        Assert.Equal(FixedSingle.FromSubpixels(-896), s.Velocity.Y);
        Assert.Equal(charged ? 0x55 : 0x52, s.Cue);
        Visit(ref s, 17, down: true);
        Assert.Equal(0, s.Cue);
        Assert.Equal(-3, s.Velocity.Y.Floor());
    }

    [Fact]
    public void FirstPeerStopsFlightBeforeTerrainAndReleasesTheNextShotOnlyAfterTheMarker()
    {
        var s = Start(false);
        s.Step(Source.Value, 0, 0, 1, false, false, at => at.X.Floor() == 127,
            (_, _) => throw new InvalidOperationException("Terrain visited after a peer overlap."), _ => false);
        Assert.Equal(2, s.Phase);
        Assert.Equal(0, s.Attachment);
        Visit(ref s, 2);
        Assert.Equal(0x53, s.Cue);
        Assert.Equal(2, s.Attachment);
        for (int t = 3; t <= 12; t++) Visit(ref s, t);
        Assert.False(s.Released);
        Visit(ref s, 13);
        Assert.True(s.Released);
        Assert.Equal(60, s.Timer);
        for (int t = 14; t <= 72; t++) Visit(ref s, t);
        Assert.Equal(1, s.Timer);
        Visit(ref s, 73);
        Assert.Equal(new Vector(127, 94), s.Origin);
        Assert.Equal(8, s.Routine);
        Assert.False(s.Exploding);
        CheckBurst(ref s, 74, true);
    }

    [Fact]
    public void DirectHitAndAttachmentUseTheSameExplosionWithDifferentShotOwnership()
    {
        var s = Start(false);
        s.Contact();
        CheckBurst(ref s, 1, false);
    }

    private static void CheckBurst(ref X2MagnetMineControl s, int start, bool released)
    {
        for (int i = 0; i < 24; i++)
        {
            Visit(ref s, start + i);
            Assert.True(s.Alive);
            Assert.Equal(i == 23, s.Chain);
            Assert.Equal(released, s.Released);
            Assert.Equal(i == 0 ? 0x23 : 0, s.Cue);
            Assert.Equal(((start + i) & 1) != 0, s.ScanBlocked);
            Assert.Equal(34, s.Hitbox.Width.Floor());
            Assert.Equal(36, s.Hitbox.Height.Floor());
            Assert.InRange(s.Image, 28, 36);
        }
        Assert.Equal(10, s.Routine);
        Visit(ref s, start + 24);
        Assert.False(s.Alive);
        Assert.False(s.Chain);
    }

    [Theory]
    [InlineData(0, 8, 0)]
    [InlineData(15, 8, 0)]
    [InlineData(16, 16, 1)]
    [InlineData(17, 16, 1)]
    [InlineData(31, 16, 1)]
    [InlineData(32, 24, 2)]
    [InlineData(33, 24, 2)]
    public void OnlyAbsorptionVisitsExpandTheChargedBox(int count, int radius, int selector)
    {
        var s = Start(true);
        for (int i = 1; i <= 2 * count; i++)
        {
            Visit(ref s, i, absorb: true);
            Assert.Equal(i % 2 == 0, s.Absorbed);
            Assert.Equal(s.Absorbed, s.CanDamage);
        }
        Assert.Equal(count, s.Growth);
        Assert.Equal(2 * radius, s.Hitbox.Width.Floor());
        Assert.Equal(selector, s.Selector);
    }

    [Fact]
    public void ChargedHitRestartsTheScanInhibitInsteadOfDestroyingTheMine()
    {
        var s = Start(true);
        Visit(ref s, 1);
        s.Contact();
        Visit(ref s, 2, absorb: true);
        Assert.Equal(2, s.Routine);
        Assert.False(s.Absorbed);
        Visit(ref s, 3, absorb: true);
        Assert.True(s.Absorbed);
        Assert.Equal(1, s.Growth);
    }

    [Theory]
    [InlineData(124, 93, 5, 3)]
    [InlineData(125, 94, -5, -3)]
    [InlineData(127, 96, -5, -3)]
    [InlineData(-32643, -32674, 5, 3)]
    [InlineData(-32644, -32675, -5, -3)]
    public void AttractionChecksIntegersIncludingEquality(int x, int y, int dx, int dy)
    {
        var mine = new Vector(FixedSingle.FromPixelsAndSubPixels(125, 128), 94);
        var offset = X2MagnetMineControl.Attraction(mine, (x, y));
        Assert.Equal(new Vector(dx, dy), offset);
    }
}
