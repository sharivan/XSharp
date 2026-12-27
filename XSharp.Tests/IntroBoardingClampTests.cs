using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class IntroBoardingClampTests
{
    [Fact]
    public void EarlierPassengerSlotSamplesTheMovingClampsCountdownAfterDelayedAdmission()
    {
        var passenger = new RoadAttackerArrival((7400, 256)) { AwaitingInitialization = true };
        var clamp = new IntroBoardingClampControl();
        void Tick()
        {
            passenger.Advance(_ => 0, clamp.Remaining);
            clamp.Advance();
        }
        for (int i = 0; i < 85; i++)
            Tick();
        Assert.Equal(2, passenger.Phase);
        Assert.Equal(3, clamp.Remaining);
        Tick();
        Tick();
        Assert.Equal(298, passenger.Position.Y);
        Assert.Equal(1, clamp.Remaining);
        Tick();
        Assert.Equal(302, passenger.Position.Y);
        Assert.Equal(4, clamp.Remaining);
    }

    [Fact]
    public void OpeningHoldsTheLastPoseUntilItsOwnCountdownClosesIt()
    {
        var clamp = new IntroBoardingClampControl();
        int y = 0;
        for (int tick = 1; tick <= 230; tick++)
        {
            y += clamp.Advance();
            int expected = tick < 84 ? 0 : tick < 111 ? 2 : tick < 171 ? 4 : tick < 188 ? 6 : 8;
            Assert.Equal(expected, clamp.Phase);
            if (tick < 111 || tick > 170)
                Assert.False(clamp.RequestClosure());
            Assert.Equal(tick == 230, clamp.Finished);
            if (tick == 84)
                Assert.Equal((42 * 256, 0, 4, 0xB796), (y, clamp.Timer, clamp.Remaining, clamp.Cursor));
            if (tick == 110)
                Assert.Equal((5, 2, 0xB7AE, 128), (clamp.Image, clamp.Remaining, clamp.Cursor, clamp.Flags));
            if (tick >= 111 && tick < 171)
                Assert.Equal((171 - tick, 5, 1, 128), (clamp.Timer, clamp.Image, clamp.Remaining, clamp.Flags));
            if (tick == 171)
                Assert.Equal((3, 4, 0xB7C7), (clamp.Image, clamp.Remaining, clamp.Cursor));
            if (tick == 188)
                Assert.Equal((42 * 256, 42, 3, 0xB7D3, 131), (y, clamp.Timer, clamp.Remaining, clamp.Cursor, clamp.Flags));
        }
        Assert.Equal(0, y);
    }

    [Fact]
    public void BoardingWaitsForTheLinkedClampAndSamplesItsClockBeforeEachLift()
    {
        var clamp = new IntroBoardingClampControl();
        var armor = new IntroArmorCombat(new RoadAttackerArrival((7400, 310)));
        var rescue = new IntroRescueMotion(armor, (7300, 431), 7200, Vector.NULL_VECTOR);
        armor.Phase = 0x20;
        armor.Step = 0;
        armor.Pose(31, 2);
        for (int i = 0; i < 110; i++)
            clamp.Advance();

        // The final opening image has arrived, but +$02 is still 2.
        rescue.AdvanceBoarding(armor, clamp);
        Assert.Equal(0, armor.Step);
        Assert.Equal(1, armor.ImageTime);
        clamp.Advance();
        Assert.Equal((4, 60), (clamp.Phase, clamp.Timer));
        rescue.AdvanceBoarding(armor, clamp);
        Assert.Equal(2, armor.Step);
        Assert.Equal(1, clamp.Timer);
        clamp.Advance();
        Assert.Equal((6, 4), (clamp.Phase, clamp.Remaining));

        // A stalled owner cannot be replaced by counting armor updates.
        for (int i = 0; i < 9; i++)
            rescue.AdvanceBoarding(armor, clamp);
        Assert.Equal(4, armor.Step);
        Assert.Equal(310, armor.Position.Y);
        for (int i = 1; i <= 16; i++)
        {
            rescue.AdvanceBoarding(armor, clamp);
            Assert.Equal(i switch { < 4 => 310, < 8 => 305, < 12 => 301, _ => 297 }, armor.Position.Y);
            Assert.Equal(i == 16 ? 0x22 : 0x20, armor.Phase);
            clamp.Advance();
        }
        Assert.Equal((6, 0, 4, 131), (clamp.Phase, clamp.Image, clamp.Remaining, clamp.Flags));
    }
}
