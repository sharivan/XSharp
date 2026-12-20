using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Tools.Enemies;
using Xunit;

using Act = XSharp.Bosses.X2.MorphMothControl.Event;
using Shot = XSharp.Bosses.X2.MorphMothProjectile;

namespace XSharp.Tests;

public sealed class X2MorphMothProjectileTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the reviewed X2 source.";
        }
    }

    [SourceFact]
    public void ProjectileCodeAndReceiverThreeMatchTheSuppliedRevision()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("2DB82D90F6FEE74FB46247A6BEA76702F3CBDC506B74378D403624B95AD5B8DB", Digest(0x29C7BA, 0x29C95B));
        Assert.Equal("03BE4CA44024ED105BC24ED7B282448044491EE1CE2FE9C37E62BB913EFBB8CF", Digest(0x03AF39, 0x03AFE7));
        Assert.Equal("493EA70E66771CC2672AB538F5798582E038F49AF63FADB171B2621A06B81A3D", Digest(0x03B227, 0x03B298));
        Assert.Equal("8E199B00BF09EC9D3BF121BB36612E8CF1AE968D3B999E0EF208C7473598292A", Digest(0x03B2D1, 0x03B309));
        int row = 0x06F3A4 + rom.Number(0x06F3A4 + 3 * 2, 2);
        Assert.Equal(0x06F4C8, row);
        for (int column = 0; column < 38; column++)
            Assert.Equal(rom.Number(row + column), (int) Shot.Response(column));
        Assert.Equal(new byte[] { 0x73, 0x69, 1, 4 }, rom.Read(0x06E87B, 4));
        Assert.Equal(new byte[] { 0x4A, 0x4E, 4, 4 }, rom.Read(0x06ED3C, 4));

        string Digest(int start, int end) => Convert.ToHexString(SHA256.HashData(rom.Read(start, end - start)));
    }

    private static MorphMothControl Cocoon()
    {
        var body = new MorphMothControl();
        body.Initialize(128, 100, false, false);
        body.Advance(default);
        body.Advance(default);
        return body;
    }

    private static ushort NoDraw() => throw new InvalidOperationException("Unexpected random draw.");

    [Fact]
    public void ShedDrawsItsVariantAndVelocityOnSeparateVisitsAndGravityPrecedesMotion()
    {
        var body = Cocoon();
        var queue = new Queue<ushort>([0xFFFE, 0x400, 0x7FF]);
        var shot = new Shot(body, new(Act.Shed, -12));
        shot.Advance(body, 0, 0, queue.Dequeue);
        Assert.Equal(2, queue.Count);
        Assert.Equal((128, 88, 14, 14), (shot.X, shot.Y, shot.Script, shot.Pose));
        Assert.False(shot.Visible);
        Assert.False(shot.CheckWeapons);
        shot.Advance(body, 0, 0, queue.Dequeue);
        Assert.Empty(queue);
        Assert.Equal((128, 88, -512, 1535), (shot.X, shot.Y, shot.Horizontal, shot.Upward));
        Assert.Equal(2, shot.ContactDamage);
        Assert.True(shot.CheckWeapons);
        Assert.Equal(8, shot.Hitbox.Width.Floor());
        shot.Advance(body, 0, 0, NoDraw);
        Assert.Equal((126 << 8, (88 << 8) - 1471), (shot.XRaw, shot.YRaw));
        shot.AcceptHit(1);
        Assert.Equal(1, shot.Health);
        Assert.True(shot.Visible);
        shot.AcceptHit(0);
        Assert.False(shot.Visible);
        Assert.Equal(0, shot.ContactDamage);
        Assert.True(shot.Retiring);
        shot.Advance(body, 0, 0, NoDraw);
        Assert.False(shot.Active);
    }

    [Theory]
    [InlineData(0, 191, 0, -2048, 0)]
    [InlineData(16, 187, 37, -2004, 400)]
    [InlineData(128, 0, 191, 0, 2048)]
    [InlineData(144, -38, 187, 399, 2004)]
    [InlineData(256, -192, 0, 2047, 0)]
    [InlineData(384, 0, -192, 0, -2047)]
    public void SpinUsesWholePixelsForOffsetAndQ8ForInwardMotion(int angle, int dx, int dy, int vx, int up)
    {
        var body = Cocoon();
        var shot = new Shot(body, new(Act.SpinShot, angle, (angle + 256) & 511));
        Assert.Equal((128 + dx, 100 + dy, vx, up), (shot.X, shot.Y, shot.Horizontal, shot.Upward));
        shot.Advance(body, 0, 0, () => 3);
        Assert.Equal(15, shot.Script);
        shot.Advance(body, 0, 0, NoDraw);
        Assert.Equal(119, shot.Timer);
        Assert.True(shot.Visible);
    }

    [Theory]
    [InlineData(0xA00, -4)]
    [InlineData(0x9FF, 0)]
    public void SpinContactsTheCocoonBeforeMovingAndRetiresOneUpdateLater(int scale, int delta)
    {
        var body = Cocoon();
        body.AdjustScale(scale - body.Scale);
        var shot = new Shot(body, new(Act.SpinShot, 0, 256));
        shot.Advance(body, 0, 0, () => 0);
        for (int i = 0; i < 23; i++)
            shot.Advance(body, 0, 0, NoDraw);
        Assert.Equal(135, shot.X);
        Assert.False(shot.Retiring);
        var restored = BossSnapshot.Restore(shot);
        restored.Advance(body, 0, 0, NoDraw);
        Assert.Equal(135, restored.X);
        Assert.Equal(delta, restored.ScaleDelta);
        Assert.True(restored.CheckWeapons);
        Assert.True(restored.Retiring);
        restored.Advance(body, 0, 0, NoDraw);
        Assert.False(restored.Active);
        Assert.Equal(0, restored.ScaleDelta);
    }

    [Fact]
    public void SpinOutlivesTheCameraUntilItsLastMovementUpdate()
    {
        var body = Cocoon();
        var shot = new Shot(body, new(Act.SpinShot, 0, 256));
        shot.Advance(body, 0, 0, () => 0);
        // Move the owner to another room so the projectile misses its return.
        body.Initialize(1024, 512, false, false);
        for (int i = 0; i < 119; i++)
            shot.Advance(body, 0, 0, NoDraw);
        Assert.Equal(1, shot.Timer);
        Assert.False(shot.Retiring);
        shot.Advance(body, 0, 0, NoDraw);
        Assert.True(shot.CheckWeapons);
        Assert.True(shot.Retiring);
        Assert.Equal(0, shot.ScaleDelta);
        shot.Advance(body, 0, 0, NoDraw);
        Assert.False(shot.Active);
    }

    [Fact]
    public void ScatterEmitsDustBeforeMotionAndNeverScansWeapons()
    {
        var body = Cocoon();
        var shot = new Shot(body, new(Act.Scatter));
        shot.Advance(body, 0, 0, NoDraw);
        Assert.False(shot.Visible);
        for (int i = 1; i < 16; i++)
        {
            shot.Advance(body, 0, 0, NoDraw);
            Assert.False(shot.SpawnDust);
            Assert.False(shot.CheckWeapons);
            Assert.Equal(2, shot.ContactDamage);
        }
        shot.Advance(body, 0, 0, NoDraw);
        Assert.True(shot.SpawnDust);
        Assert.Equal((132, 10), (shot.Y, shot.Hitbox.Height.Floor()));
        var dust = shot.Dust();
        Assert.Equal((130, 1), (dust.Y, dust.Script));
        dust.Advance(body, 0, 0, NoDraw);
        Assert.False(dust.Visible);
        for (int i = 0; i < 12; i++)
            dust.Advance(body, 0, 0, NoDraw);
        Assert.True(dust.Visible);
        Assert.Equal((142, 4, 0), (dust.Y, dust.Pose, dust.ContactDamage));
        dust.Advance(body, 0, 0, NoDraw);
        Assert.False(dust.Active);
        shot.Advance(body, 0, 197, NoDraw);
        Assert.False(shot.Active);
    }

    [Fact]
    public void ShellHalvesSeparateUnderLowGravityWithOppositeSlotParity()
    {
        var body = Cocoon();
        var halves = new MorphMothControl.Signal(Act.SplitShell, -128, 128);
        var left = new Shot(body, halves, 0, 0);
        var right = new Shot(body, halves, 1, 1);
        for (int i = 0; i < 2; i++)
        {
            left.Advance(body, 0, 0, NoDraw);
            right.Advance(body, 0, 0, NoDraw);
        }
        Assert.True(left.Visible);
        Assert.False(right.Visible);
        Assert.False(left.FacingRight);
        Assert.True(right.FacingRight);
        Assert.Equal(((128 << 8) - 128, (128 << 8) + 128), (left.XRaw, right.XRaw));
        Assert.Equal(((100 << 8) + 8, 9, 0), (left.YRaw, left.Pose, left.ContactDamage));
        left.Advance(body, 0, 0, NoDraw);
        right.Advance(body, 0, 0, NoDraw);
        Assert.False(left.Visible);
        Assert.True(right.Visible);
        Assert.Equal((100 << 8) + 24, right.YRaw);
    }
}
