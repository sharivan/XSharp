using XSharp.Bosses.X3;
using XSharp.Math.Fixed;
using XSharp.Tools.Enemies;
using Xunit;
using Vector = XSharp.Math.Fixed.Geometry.Vector;
using Kind = XSharp.Bosses.X3.NeonTigerProjectileKind;

namespace XSharp.Tests;

public sealed class X3NeonTigerProjectileTests
{
    private static readonly NeonTigerInput Room = new((128, 280), (0, 128)) { PlayerGrounded = true };

    private static NeonTigerControl Combat()
    {
        var tiger = new NeonTigerControl();
        for (int i = 0; i < 240 && tiger.Phase != NeonTigerPhase.Combat; i++)
            tiger.Advance(Room with { Floor = true, CorrectedOrigin = (208, 280) });
        Assert.Equal(NeonTigerPhase.Combat, tiger.Phase);
        return tiger;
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
    public void EachRayDoublesTheSignedVelocityPairAndConvertsPositiveUpToPositiveDown()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        var tiger = new NeonTigerControl();
        for (int angle = 0; angle < 32; angle++)
        {
            var ray = new NeonTigerProjectile(Kind.Ray, (144, 224), angle);
            ray.Advance(Room.Camera, tiger);
            int row = 0x06E18E + angle * 4;
            int x = unchecked((short)rom.Number(row, 2));
            int y = unchecked((short)rom.Number(row + 2, 2));
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(x * 2), FixedSingle.FromSubpixels(-y * 2)), ray.Velocity);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RayInitializesHiddenThenAdvancesItsPoseAndSubpixelsAcrossRestore(bool named)
    {
        var tiger = new NeonTigerControl();
        var ray = new NeonTigerProjectile(Kind.Ray, (144, 224), 7, true);
        ray.Advance(Room.Camera, tiger);
        Assert.True(ray.Initialized);
        Assert.False(ray.Visible);
        Assert.False(ray.Contact);
        Assert.Equal(2, ray.ContactDamage);
        Assert.Equal(0, ray.Pose);
        Vector expected = (144, 224);
        Assert.Equal(expected, ray.Origin);
        for (int update = 1; update <= 12; update++)
        {
            if (update == 4) ray = BossSnapshot.Restore(ray, named);
            ray.Advance(Room.Camera, tiger);
            expected += (FixedSingle.FromSubpixels(992), FixedSingle.FromSubpixels(-248));
            Assert.True(ray.Visible && ray.Contact && ray.Right);
            Assert.Equal(expected, ray.Origin);
            Assert.Equal(update % 6, ray.ScriptAge);
            Assert.Equal(update / 2 % 3, ray.Pose);
        }
    }

    [Theory]
    [InlineData(-32, 0, true)]
    [InlineData(-33, 0, false)]
    [InlineData(287, 0, true)]
    [InlineData(288, 0, false)]
    [InlineData(0, -32, true)]
    [InlineData(0, -33, false)]
    [InlineData(0, 255, true)]
    [InlineData(0, 256, false)]
    public void RayTestsExpandedViewportAfterMovingAndRetiresInTwoSteps(int x, int y, bool inside)
    {
        var tiger = new NeonTigerControl();
        Vector camera = (7424, 1280);
        Vector target = camera + (x, y);
        var ray = new NeonTigerProjectile(Kind.Ray, target - (4, 0), 8);
        ray.Advance(camera, tiger);
        ray.Advance(camera, tiger);
        Assert.Equal(target, ray.Origin);
        Assert.Equal(inside, ray.Visible);
        Assert.Equal(inside, ray.Contact);
        Assert.Equal(!inside, ray.Retiring);
        Assert.False(ray.Removed);
        Assert.Equal(inside ? 1 : 0, ray.ScriptAge);
        if (inside) return;
        ray.Advance(camera, tiger);
        Assert.True(ray.Removed);
        Assert.Equal(target, ray.Origin);
    }

    [Fact]
    public void DefeatRetiresFlyingRayBeforeItCanMoveOrDamageAgain()
    {
        var tiger = Combat();
        var ray = new NeonTigerProjectile(Kind.Ray, (144, 224), 8);
        ray.Advance(Room.Camera, tiger);
        ray.Advance(Room.Camera, tiger);
        Assert.True(ray.Contact);
        tiger.Advance(Room with { Damage = 32 });
        Assert.Equal(NeonTigerPhase.Defeat, tiger.Phase);
        ray.Advance(Room.Camera, tiger);
        Assert.False(ray.Contact);
        Assert.True(ray.Retiring);
        Assert.Equal(new Vector(148, 224), ray.Origin);
        Assert.Equal(1, ray.ScriptAge);
    }

    [Theory]
    [InlineData(false, 6, 16)]
    [InlineData(true, 3, 15)]
    public void ClawReadsPreviousBodyMarkerAndCopiesOnlyLowBytes(bool aerial, int firstAge, int stopAge)
    {
        var tiger = Combat();
        tiger.Advance(Room with { Damage = 23 });
        for (int i = 0; i < 60; i++) tiger.Advance(Room with { Random = 2 });
        Assert.Equal(NeonTigerAction.Charge, tiger.Action);
        var approach = Room with { Player = aerial ? (128, 280) : (232, 280) };
        for (int i = 0; i < 47; i++) tiger.Advance(approach);
        if (aerial)
        {
            tiger.Advance(Room with { Wall = true });
            for (int i = 0; i < 6; i++) tiger.Advance(Room);
            approach = Room with { Player = (204, 249) };
        }
        var claw = Assert.IsType<NeonTigerProjectile>(tiger.Advance(approach).Projectile);
        Assert.Equal(aerial ? Kind.AirClaw : Kind.GroundClaw, claw.Kind);
        Assert.Equal(!aerial, claw.Right);
        Assert.Equal(8, claw.ContactDamage);
        for (int age = 1; age <= stopAge; age++)
        {
            Assert.Equal(age, tiger.ScriptAge);
            if (age == firstAge + 1) claw = BossSnapshot.Restore(claw);
            claw.Advance(Room.Camera, tiger);
            Assert.False(claw.Visible);
            Assert.Equal(age >= firstAge && age < stopAge, claw.Contact);
            Assert.Equal(age == stopAge, claw.Retiring);
            Assert.Equal(256 | (tiger.Origin.Y.Floor() & 255), claw.Origin.Y.Floor());
            Assert.Equal(tiger.Origin.X.Floor() & 255, claw.Origin.X.Floor());
            tiger.Advance(Room);
        }
        Assert.False(claw.Removed);
        claw.Advance(Room.Camera, tiger);
        Assert.True(claw.Removed);
    }
}
