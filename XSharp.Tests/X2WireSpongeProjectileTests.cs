using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using Body = XSharp.Bosses.X2.WireSpongeControl;
using Child = XSharp.Bosses.X2.WireSpongeControl.Child;
using Shot = XSharp.Bosses.X2.WireSpongeProjectile;

namespace XSharp.Tests;

public sealed class X2WireSpongeProjectileTests
{
    private static Shot.Input Room(Body owner) =>
        new(148, 128, 0, 0, 0, owner, () => throw new InvalidOperationException("Unexpected RNG draw"),
            (_, y) => (CollisionData)(y >= 160 ? 0x13 : 0));

    [Theory]
    [InlineData(0, 0, 18, 1535)]
    [InlineData(48, 0, 281, 1509)]
    [InlineData(-48, 0, -281, 1509)]
    [InlineData(-19, -60, -131, 1530)]
    [InlineData(100, 90, 463, 1464)]
    [InlineData(160, 0, 1086, 1086)]
    [InlineData(10, -300, 18, 1535)]
    [InlineData(50, 256, 281, 1509)]
    public void BallisticSearchUsesTheNativeHeightByteSwapAndQuadrant(int dx, int dy, int vx, int vy) =>
        Assert.Equal((vx, vy), Shot.Aim(dx, dy));

    [Fact]
    public void SeedMovesOnLaunchAndOnlyTheRootedTipAcceptsWeapons()
    {
        var input = Room(new Body());
        var seed = new Shot(new(Child.Seed, 100, 128), input.Owner);
        Assert.True(seed.CountsAsSeed);
        Assert.Equal(0x73, seed.Advance(input));
        Assert.Equal(94, WireSpongeAnimation.Pose(seed.Animation, seed.AnimationAge));
        Assert.Equal(100 * 256 + 281, seed.XRaw);
        Assert.Equal(128 * 256 - 1445, seed.YRaw);
        Assert.Equal(2, seed.ContactDamage);
        Assert.Equal(5, seed.Health);
        Assert.False(seed.CheckWeapons);
        seed.AcceptHit(0);
        Assert.True(seed.Active);
        for (int i = 0; i < 80 && seed.SegmentCount == 0; i++)
            Assert.Equal(0, seed.Advance(input));
        Assert.Equal(3, seed.SegmentCount);
        Assert.Equal(155, seed.Y);
        int x = seed.X;
        Assert.False(seed.Visible);
        Assert.False(seed.CheckPlayerContact);
        Assert.False(seed.CheckWeapons);
        var target = input with { PlayerX = x, PlayerY = 80 };
        for (int i = 1; i <= 3; i++)
        {
            seed.Advance(target);
            Assert.Equal(155 - i * 8, seed.Y);
            Assert.Equal(0x2F, seed.Animation);
            Assert.Equal(0x2A, seed.Segment(0).Animation);
            Assert.Equal(155, seed.Segment(2).Y);
        }
        Assert.True(seed.CheckWeapons);
        Assert.True(seed.CheckPlayerContact);
        Assert.Equal(3, seed.Receiver);
        Assert.Equal(0x80, Shot.Response(7));
        Assert.Equal(3, Shot.Response(0));
        seed.AcceptHit(seed.Health - Shot.Response(0));
        Assert.Equal(2, seed.Health);
        Assert.True(seed.CountsAsSeed);
        seed.AcceptHit(0x80);
        Assert.False(seed.CountsAsSeed);
        Assert.False(seed.Active);
        Assert.True(seed.BurstRequested);
        Assert.Equal(0, seed.SegmentCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void GrowthNeverReadsAnUnallocatedSupport(int capacity)
    {
        int used = 0;
        var input = Room(new Body()) with { TryAllocateSegment = Allocate };
        var seed = new Shot(new(Child.Seed, 100, 128), input.Owner);
        for (int i = 0; i < 90; i++) seed.Advance(input);
        Assert.Equal(capacity, used);
        Assert.Equal(capacity, seed.SegmentCount);
        Assert.Equal(capacity != 0, seed.Active);
        Assert.Throws<ArgumentOutOfRangeException>(() => seed.Segment(capacity));
        Assert.False(seed.BurstRequested);
        seed.Cancel();
        Assert.False(seed.CountsAsSeed);
        Assert.False(seed.CheckWeapons);

        bool Allocate()
        {
            if (used == capacity) return false;
            used++;
            return true;
        }
    }

    [Theory]
    [InlineData(Child.Storm)]
    [InlineData(Child.Lightning)]
    public void BoltChecksThePreAdvanceDescriptorAndAlternatesPalettes(Child role)
    {
        var input = Room(new Body());
        var bolt = new Shot(new(role, 160, 90), input.Owner);
        int[] radii = [16, 32, 48, 64, 80, 96, 80, 64, 48, 32];
        for (int i = 0; i < radii.Length; i++)
        {
            Assert.Equal(0, bolt.Advance(input));
            int center = -112 + 16 * i;
            Assert.Equal(new Vector(-8, center - radii[i]), bolt.Hitbox.LeftTop);
            Assert.Equal(new Vector(8, center + radii[i]), bolt.Hitbox.RightBottom);
            Assert.Equal(i + 1, bolt.AnimationAge);
            Assert.Equal((i & 1) == 1, bolt.Dark);
            Assert.Equal(2, bolt.ContactDamage);
            Assert.False(bolt.CheckWeapons);
        }
        bolt.Advance(input);
        Assert.False(bolt.Active);
        Assert.Equal(0, bolt.ContactDamage);
    }

    [Fact]
    public void FlashTerminatesBeforeDrawingAgainAndAuraRequiresBoost()
    {
        var input = Room(new Body());
        var flash = new Shot(new(Child.Flash, 110, 100), input.Owner);
        for (int i = 0; i < 26; i++)
        {
            flash.Advance(input);
            Assert.True(flash.Visible);
            Assert.Equal(0, flash.ContactDamage);
        }
        flash.Advance(input);
        Assert.False(flash.Active);
        var aura = new Shot(new(Child.Aura, 110, 100), input.Owner);
        aura.Advance(input);
        Assert.False(aura.Active);
    }

    [Fact]
    public void ChargingRemovesSeedsAndAuraFollowsUntilTheBoostFlagExpires()
    {
        var owner = new Body();
        var input = Room(owner);
        var body = new Body.Input(150);
        for (int i = 0; i < 22; i++) owner.Advance(body);
        owner.Advance(body with { Resolve = _ => new(Floor: true, CorrectedY: 160) });
        owner.Advance(body with { Marker = true });
        owner.Advance(body with { End = true });
        for (int i = 0; i < 80; i++) owner.Advance(body);
        owner.Advance(body with { Marker = true });
        for (int i = 0; i < 66; i++) owner.Advance(body);
        var seed = new Shot(new(Child.Seed, 100, 128), owner);
        seed.Advance(input);
        body = new Body.Input(400, NextRandom: () => 15);
        owner.Advance(body with { RemainingHealth = 9 });
        owner.Advance(body);
        seed.Advance(input);
        Assert.False(seed.CountsAsSeed);
        for (int i = 0; i < 61; i++) owner.Advance(body);
        Assert.Equal(Body.Phase.Flash, owner.State);
        owner.Advance(body with { End = true });
        owner.Advance(body with { End = true });
        for (int i = 0; i < 40; i++) owner.Advance(body);
        Assert.Equal(600, owner.BoostTime);
        var aura = new Shot(new(Child.Aura, 0, 0), owner);
        for (int i = 0; i < 600; i++)
        {
            owner.Advance(body);
            aura.Advance(input);
            Assert.True(aura.Active);
            Assert.Equal((owner.X, owner.Y), ((ushort)aura.X, (ushort)aura.Y));
            Assert.False(aura.CheckPlayerContact);
        }
        Assert.Equal(0, owner.BoostTime);
        owner.Advance(body);
        aura.Advance(input);
        Assert.False(aura.Active);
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
    public void SuppliedRevisionMatchesProjectilesGrowthAimingAndDamage()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);
        Check(0x03DA27, 801, "2C8AA29F0760E7EE16175A85116B2C63716D54B376BFD4EB2EFC60849ADD82FC");
        Check(0x03EFFC, 496, "F7EB3CC20F4087E12B016D39882A430BA61BE2D68ECF970DA0915F9987E66EA5");
        Check(0x0481C1, 369, "1E3FFEE959C88AD42CA5D718E4F856BAF66B5F563CC8D104D98B784AC44E685E");
        Check(0x06B332, 260, "1B79CFA12BFFB386474BEACF52072294569C809DBE04EFDA5BA98F70B1AC9F61");
        Check(0x06DF3D, 187, "7633B713B5D86AC5FE949FEF86DCCFB5DBD2ECA39545F6DA78FE359DA3D7CCFF");
        Check(0x06EA59, 128, "53AF360A50939703751231D0917B4E93B780F437EA5C9B2D05A6689D45C61993");
        int row = 0x06F3A4 + rom.Number(0x06F3AA, 2);
        for (int column = 0; column < 38; column++)
            Assert.Equal(rom.Number(row + column), (int)Shot.Response(column));
        var input = Room(new Body());
        var bolt = new Shot(new(Child.Lightning, 160, 90), input.Owner);
        for (int i = 0; i < 10; i++)
        {
            int addr = 0x06DF4C + i * 4;
            bolt.Advance(input);
            Assert.Equal(unchecked((sbyte)rom.Number(addr + 1)), bolt.Hitbox.Center.Y.Floor());
            Assert.Equal(rom.Number(addr + 2) * 2, bolt.Hitbox.Width.Floor());
            Assert.Equal(rom.Number(addr + 3) * 2, bolt.Hitbox.Height.Floor());
        }

        void Check(int address, int size, string hash) =>
            Assert.Equal(hash, Convert.ToHexString(SHA256.HashData(rom.Read(address, size))));
    }
}
