using XSharp.Engine;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public class ChimeraCombatTests
{
    [Fact]
    public void OverheatCopiesTheOldIntervalAndExpiresOnThe494thVehicleUpdate()
    {
        int countdown = 30, interval = 30;
        var flashes = new List<int>();
        for (int visit = 1; visit <= 494; visit++)
        {
            if (ChimeraRideArmor.AdvanceWarning(ref countdown, ref interval))
            {
                flashes.Add(visit);
                Assert.Equal(interval + 1, countdown);
            }
            Assert.Equal(visit < 494, interval > 0);
        }
        Assert.Equal([30, 60, 89, 117, 144, 170, 195, 219, 242, 264,
            285, 305, 324, 342, 359, 375, 390, 404, 417, 429,
            440, 450, 459, 467, 474, 480, 485, 489, 492, 494], flashes);
        Assert.False(ChimeraRideArmor.AdvanceWarning(ref countdown, ref interval));
        Assert.Equal((1, 0), (countdown, interval));
    }

    [Theory]
    [InlineData(ChimeraState.Punch, 12)]
    [InlineData(ChimeraState.AirPunch, 12)]
    [InlineData(ChimeraState.DashPunch, 9)]
    public void HitWindowsFollowPostAdvanceFlags(ChimeraState state, int end)
    {
        for (int tick = 0; tick <= 20; tick++)
        {
            int expected = tick == 0 || tick >= end ? -1 : tick < 3 ? 0 : tick < 6 ? 1 : 2;
            Assert.Equal(expected, ChimeraRideArmor.PunchStage(state, tick));
            Assert.Equal(-1, ChimeraRideArmor.PunchStage(ChimeraState.Walking, tick));
        }
    }

    [Fact]
    public void KangarooChargesAfterSixtyDecrementsAndClearsOnRelease()
    {
        int charge = 0;
        for (int i = 1; i <= 60; i++)
        {
            charge = ChimeraRideArmor.ChargeStep(charge, true);
            Assert.Equal(i, charge);
            Assert.Equal(0, ChimeraRideArmor.ChargeStep(charge, false));
        }
        charge = ChimeraRideArmor.ChargeStep(charge, true);
        Assert.Equal(61, charge);
        Assert.Equal(61, ChimeraRideArmor.ChargeStep(charge, true));
        Assert.Equal(0, ChimeraRideArmor.ChargeStep(charge, false));
    }

    [Fact]
    public void KangarooHandsOffTheLastPunchBoxToTheExtendingDrill()
    {
        Assert.Equal(-1, ChimeraRideArmor.PunchStage(ChimeraState.Drilling, 0));
        for (int tick = 0; tick <= 66; tick++)
        {
            Assert.Equal(3, ChimeraRideArmor.PunchStage(ChimeraState.Drilling, tick + 1));
            Assert.Equal(3, ChimeraRideArmor.PunchStage(ChimeraState.DrillDash, tick));
            Assert.Equal(tick < 3 ? 3 : tick < 7 ? 0 : -1,
                ChimeraRideArmor.PunchStage(ChimeraState.DrillRelease, tick));
            int length = X3KangarooDrill.Extension(tick - 7);
            int expected = tick < 8 || tick >= 51 ? -1 : tick <= 14 ? tick - 7 : tick <= 43 ? 7 : 50 - tick;
            Assert.Equal(expected, length);
        }
    }

    [Fact]
    public void FistChecksTheIndividualTerrainBoxesInOrder()
    {
        var target = new Breakable
        {
            Origin = (100, 100),
            Bounds = new Box(Vector.NULL_VECTOR, (0, -20), (16, 20)),
            SecondaryBounds = new Box(Vector.NULL_VECTOR, (64, -20), (80, 20)),
            SecondaryDamage = "ride_armor:punch=16"
        };
        int Hit(int x) => ChimeraRideArmor.ContactPart(ChimeraRideArmor.PunchBox(2, (x, 100), Direction.RIGHT), target);
        Assert.Equal(0, Hit(55));
        Assert.Equal(-1, Hit(100)); // The fist spans 119..161 in the gap.
        Assert.Equal(1, Hit(104));
        target.SecondaryBounds = new Box(Vector.NULL_VECTOR, (16, -20), (32, 20));
        Assert.Equal(0, Hit(97)); // The left edge still touches the primary at 116.
        Assert.Equal(1, Hit(98));
    }

    [Theory]
    [InlineData(0, 7, 7, 15)]
    [InlineData(1, 32, 2, 15)]
    [InlineData(2, 40, 4, 19)]
    [InlineData(3, 11, 8, 16)]
    public void FistCentersUseIntegerOriginAndMirrorOnlyHorizontally(int stage, int reach, int y, int height)
    {
        Vector origin = (100 + FixedSingle.FromSubpixels(255), 96 + FixedSingle.FromSubpixels(129));
        foreach (Direction facing in new[] { Direction.LEFT, Direction.RIGHT })
        {
            var box = ChimeraRideArmor.PunchBox(stage, origin, facing);
            int x = facing == Direction.LEFT ? 100 - reach : 100 + reach;
            Assert.Equal(new Vector(x, 96 + y), box.Center);
            int halfWidth = stage == 3 ? 27 : 21;
            Assert.Equal((FixedSingle)(x - halfWidth), box.Left);
            Assert.Equal((FixedSingle)(x + halfWidth), box.Right);
            Assert.Equal((FixedSingle)(96 + y - height), box.Top);
            Assert.Equal((FixedSingle)(96 + y + height), box.Bottom);
        }
    }
}
