using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1FortressWindowTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void ArmorSelectsItsStillPoseOnAdmissionAndHoldsItThroughWindowRelease(byte progress)
    {
        var armor = new FortressArmorControl();
        armor.Initialize((2864, 1422), progress);
        void CheckPose() => Assert.Equal((0, 8), (armor.Combat.Image, armor.Combat.ImageTime));
        CheckPose();
        Assert.Equal(default, armor.Approach(2688, 2687, progress, false));
        CheckPose();
        var ready = armor.Approach(2688, 2688, progress, false);
        Assert.Equal(progress == 0, ready.Talk);
        CheckPose();
        if (progress == 0)
        {
            for (int i = 0; i < 15; i++)
            {
                Assert.Equal(default, armor.Approach(2688, 2688, progress, true));
                CheckPose();
            }
        }
        Assert.True(armor.Approach(2688, 2688, progress, false).ReleasePlayer);
        CheckPose();
    }

    [Theory]
    [InlineData(0, 0, 8)]
    [InlineData(1, 17, 2)]
    public void OnlyTheTalkPathReloadsThePoseOnCameraMatch(byte progress, int image, int remaining)
    {
        var armor = new FortressArmorControl();
        armor.Initialize((2864, 1422), progress);
        armor.Combat.Pose(17, 2);
        Assert.Equal(default, armor.Approach(2688, 2687, progress, false));
        Assert.Equal((17, 2), (armor.Combat.Image, armor.Combat.ImageTime));
        armor.Approach(2688, 2688, progress, false);
        Assert.Equal((image, remaining), (armor.Combat.Image, armor.Combat.ImageTime));
    }

    [Fact]
    public void PartnerTicksTheStandingLoopWhileWaitingForWindowFour()
    {
        var partner = new FortressAmbushControl();
        partner.Initialize((FixedSingle.FromPixelsAndSubPixels(0, 43),
            FixedSingle.FromPixelsAndSubPixels(0, 111)), 8, 0);
        partner.AdvancePartner(0, 0, false);
        Assert.Equal(new Vector(FixedSingle.FromPixelsAndSubPixels(2912, 43),
            FixedSingle.FromPixelsAndSubPixels(1422, 111)), partner.Origin);
        partner.AdvancePartner(0, 0, false);
        partner.AdvancePartner(0, 0, false);
        partner.AdvancePartner(0, 3, false);
        Assert.Equal((4, 32, 6), ((int)partner.Step, (int)partner.Image, (int)partner.Remaining));
        for (int i = 1; i <= 12; i++)
        {
            Assert.Equal(default, partner.AdvancePartner(0, 5, false));
            Assert.Equal(4, partner.Step);
            Assert.Equal(i is >= 6 and < 12 ? 33 : 32, partner.Image);
            Assert.Equal(6 - i % 6, partner.Remaining);
            Assert.Equal(i is >= 6 and < 12 ? 0xC932 : 0xC92F, partner.Cursor);
        }
        Assert.True(partner.AdvancePartner(0, 4, false).Stand);
        Assert.Equal((6, 32, 5), ((int)partner.Step, (int)partner.Image, (int)partner.Remaining));
        partner.AdvancePartner(1, 4, false);
        Assert.Equal(5, partner.Remaining);
        partner.AdvancePartner(1, 4, true);
        Assert.Equal(10, partner.Action);
        Assert.Equal(5, partner.Remaining);
    }
}
