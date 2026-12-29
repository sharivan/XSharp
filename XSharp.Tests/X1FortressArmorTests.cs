using XSharp.Enemies.X1;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1FortressArmorTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void EntryChecksTheLiveCameraLimitBeforeTheWindowSign(byte progress)
    {
        var armor = new FortressArmorControl();
        var initial = armor.Initialize((2864, 1422), progress);
        Assert.Equal(progress != 3, initial.LockCamera);
        Assert.Equal(progress != 3, initial.Partner);
        Assert.Equal(progress == 2, initial.Challenger);
        Assert.Equal(progress < 2, initial.HoldPlayer);
        Assert.Equal(progress >= 2, armor.Retired);
        Assert.Equal(default, armor.Approach(2736, 2735, progress, false));
        if (armor.Retired)
        {
            Assert.Equal(default, armor.Approach(2736, 2736, progress, false));
            return;
        }
        Assert.Equal((26, 0), (armor.Action, armor.Step));
        Assert.Equal(new FortressArmorEntry(Talk: progress == 0), armor.Approach(2736, 2736, progress, false));
        Assert.Equal((26, 2), (armor.Action, armor.Step));
        Assert.Equal(default, armor.Approach(2736, 2736, progress, true));
        Assert.Equal(new FortressArmorEntry(ReleasePlayer: true), armor.Approach(2736, 2736, progress, false));
        Assert.Equal((0, 0), (armor.Action, armor.Step));
        Assert.Equal(default, armor.Approach(2736, 2736, progress, false));
    }

    [Fact]
    public void RangeAndMaskedHealthControlTheNumberOfArmorDraws()
    {
        foreach (int health in new[] { 0, 6, 7, 16, 134, 135 })
        for (int index = 0; index < 8; index++)
        {
            bool low = (health & 127) < 7;
            int jumpOrPunch = index is 0 or 3 or 4 ? 6 : low ? 20 : 4;
            int middle = index is 2 or 7 ? 2 : 10;
            foreach (int distance in new[] { 0, 31, 32, 159, 160 })
            {
                int calls = 0;
                int result = FortressArmorControl.Decide(distance, health, () => ++calls == 1 ? index : 7);
                int far = (index & 1) == 0 ? 10 : low ? 20 : 24;
                Assert.Equal(distance < 32 ? jumpOrPunch : distance < 160 ? middle : far, result);
                Assert.Equal(distance >= 160 && (index & 1) == 0 ? 2 : 1, calls);
            }
            int draws = 0;
            Assert.Equal(index is 2 or 7 ? 10 : 2,
                FortressArmorControl.Decide(160, health, () => ++draws == 1 ? 0 : index));
            Assert.Equal(2, draws);
        }
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void ArmorRetreatCompletesItsLastGroundedStepBeforeFiringAndTestingCapture(int direction)
    {
        var armor = new FortressArmorControl();
        armor.Initialize((2864, 1422), 1);
        armor.Approach(2736, 2736, 1, false);
        armor.Approach(2736, 2736, 1, false);
        int shots = 0, rolls = 0;
        for (int visit = 1; visit <= 55; visit++)
        {
            armor.Fight(2864 + direction * 24, 6, visit >= 54, () => { rolls++; return 1; },
                point => point.Y >= 1456 ? (byte)CollisionData.SOLID : (byte)0,
                (origin, right) =>
                {
                    shots++;
                    Assert.Equal(54, visit);
                    Assert.Equal(direction > 0, right);
                    Assert.Equal(new Vector(((733184 - direction * 16168) >> 8) + direction * 22, 1392), origin);
                }, null);
            var combat = armor.Combat;
            Assert.Equal(visit < 54 ? 20 : visit == 54 ? 0 : 22, armor.Action);
            Assert.Equal(visit is 1 or 54 or 55 ? 0 : visit < 45 ? 2 : 4, armor.Step);
            Assert.Equal(visit < 54 ? 0 : 1, shots);
            if (visit <= 54) Assert.Equal(visit == 1 ? 1 : 2, rolls);
            int steps = System.Math.Clamp(visit - 2, 0, 43);
            Assert.Equal(733184 - direction * steps * 376, combat.Position.X.RawValue >> 8);
            if (visit <= 54) Assert.Equal(visit == 1 ? 0 : 1363 - 64 * steps, combat.Upward);
            if (visit == 44) Assert.Equal(364066, combat.Position.Y.RawValue >> 8);
            if (visit >= 45) Assert.Equal(364175, combat.Position.Y.RawValue >> 8);
            if (visit <= 53) Assert.Equal(visit == 1 ? 0 : visit < 45 ? 12 : visit < 47 ? 42 :
                visit is 49 or 50 ? 44 : 43, combat.Image);
        }
    }
}
