using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X2RideroidGPilotTests
{
    private sealed class PilotSourceFactAttribute : FactAttribute
    {
        public PilotSourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Requires a local X2 reference ROM.";
        }
    }

    [PilotSourceFact]
    public void NormalAndProtectedWeaponResponsesMatchBothSourceRows()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("x2", rom.Profile.Game);
        foreach (int selector in new[] { 3, 5 })
        {
            int row = 0x06F3A4 + rom.Number(0x06F3A4 + 2 * selector, 2);
            Assert.Equal(selector == 3 ? 0x06F4C8 : 0x06F430, row);
            for (int column = 0; column < 38; column++)
            {
                int value = rom.Number(row + column);
                Assert.Equal(column == 7, value == 0x80);
                Assert.Equal(value == 0x80 ? (int?) null : value, RideroidG.WeaponDamage(column, selector == 5));
            }
            Assert.Null(RideroidG.WeaponDamage(38, selector == 5));
        }
    }

    // tools/parity/test_x2_bank03_rideroid.py checks these same 534
    // positions against the three $03:9D5C descriptors and $06:A153.
    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void FistUsesBothIntegerEdgesBeforeMovement(int side)
    {
        Vector origin = (100.75, 100.25);
        foreach (int reach in new[] { 6, 35, 37 })
        {
            int radius = reach == 37 ? 19 : 15;
            void Check(int dx, int dy)
            {
                Vector player = (100.25 + side * reach + dx, 105.75 + dy);
                Assert.Equal(System.Math.Abs(dx) <= radius && System.Math.Abs(dy) <= 21,
                    RideroidG.FistTouches(origin, side * reach, player + Consts.HITBOX));
            }
            for (int x = -20; x <= 20; x++)
                Check(x, 0);
            for (int y = -22; y <= 22; y++)
                if (y != 0)
                    Check(0, y);
            foreach (int x in new[] { -radius, radius })
                foreach (int y in new[] { -21, 21 })
                    Check(x, y);
        }
    }

    [Theory]
    [InlineData(0x0341, 0x094A)]
    [InlineData(0x0641, 0x1253)]
    public void HeightForcesJumpBeforeShotButWallOnlyForcesWithoutShot(int first, int second)
    {
        foreach (int y in new[] { 76, 77 })
            foreach (bool wall in new[] { false, true })
                foreach (bool shot in new[] { false, true })
                {
                    var motion = new RideroidGMotion(true, false);
                    Vector origin = (100, 100);
                    int calls = 0;
                    ushort Draw() => (ushort) (++calls == 1 ? first : second);
                    void Tick(bool blocked, bool firing)
                    {
                        motion.Advance(origin, (178, y), 48, false, true, false, blocked, firing, Draw);
                        origin += motion.Delta;
                    }
                    Tick(false, false);
                    Assert.Equal(RideroidAction.Walk, motion.Action);
                    Tick(wall, shot);
                    bool jumps = y == 76 || wall || shot;
                    Assert.Equal(jumps ? RideroidAction.Jump : RideroidAction.Walk, motion.Action);
                    Assert.Equal(1, calls);
                    Tick(false, false);
                    bool choosesDirection = y == 77 && shot;
                    Assert.Equal(choosesDirection ? 2 : 1, calls);
                    int horizontal = choosesDirection && (second & 1) == 0 ? -376 : 376;
                    Assert.Equal(new Vector(FixedSingle.FromSubpixels(horizontal),
                        FixedSingle.FromSubpixels(jumps ? -1299 : 0)), motion.Delta);
                }
    }

    [Theory]
    [InlineData(-32, 94, 256, 832)]
    [InlineData(32, 96, -256, 960)]
    public void PlayerTakingTheArmorAtLandingStillAdvancesThePilotArc(int dx, int landing, int vx, int vy)
    {
        var motion = new RideroidGMotion(false, dx > 0);
        for (int visit = 1; visit <= landing; visit++)
            motion.Advance((592, 1871), (592 + dx, 1871), 3, visit == landing,
                visit <= 62 || visit == landing, false, false, false, () => throw new InvalidOperationException());
        Assert.Equal(RideroidAction.Shoot, motion.Action);
        Assert.False(motion.Mounted);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy)), motion.Delta);
    }
}
