using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class ChillPenguinAttackTests
{
    [Theory]
    [InlineData(ChillPenguinState.TAKING_DAMAGE, 0x68E2, ChillPenguinState.HANGING)]
    [InlineData(ChillPenguinState.TAKING_DAMAGE, 0x6216, ChillPenguinState.SLIDING)]
    [InlineData(ChillPenguinState.SLIDING, 0xB0C5, ChillPenguinState.HANGING)]
    [InlineData(ChillPenguinState.SLIDING, 0x5EF9, ChillPenguinState.BLOWING)]
    public void FightDrawsUseTheCurrentActionAndLowNibble(ChillPenguinState previous, int seed, ChillPenguinState expected)
        => Assert.Equal(expected, ChillPenguin.SelectAttack(previous, (ushort) seed));

    private sealed class SemiProbe : BusterSemiCharged
    {
        public bool Touches(Enemy target) => CheckTouching(target);
        public override Box Hitbox => new((7783, 330), (-13, -9), (25, 9));
    }

    private sealed class Target(int x) : Enemy
    {
        public override Box Hitbox => new((x, 309), (-10, -13), (10, 17));
    }

    [Fact]
    public void SemiShotTouchesSharedPixelOnlyInX1AndDoesNotBridgeAGap()
    {
        var shot = new SemiProbe();
        var target = new Target(7818);
        Assert.False(shot.Touches(target));
        shot.InitialX1GunPose = 0;
        Assert.True(shot.Touches(target));
        Assert.False(shot.Touches(new Target(7819)));
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 for the local original ROM.";
        }
    }

    [SourceFact]
    public void EveryDecisionMatchesTheOriginalActionTable()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        ChillPenguinState[] actions = [ChillPenguinState.SHOOTING_ICE, ChillPenguinState.HANGING,
            ChillPenguinState.SLIDING, ChillPenguinState.JUMPING, ChillPenguinState.BLOWING];
        for (int row = 0; row < actions.Length; row++)
        {
            byte[] choices = rom.Read(0x86C45B + 16 * row, 16);
            for (ushort roll = 0; roll < choices.Length; roll++)
            {
                Assert.Equal(choices[roll], 2 * Array.IndexOf(actions, ChillPenguin.SelectAttack(actions[row], roll)));
                if (row == 0)
                    Assert.Equal(ChillPenguin.SelectAttack(actions[row], roll),
                        ChillPenguin.SelectAttack(ChillPenguinState.TAKING_DAMAGE, roll));
            }
        }
    }
}
