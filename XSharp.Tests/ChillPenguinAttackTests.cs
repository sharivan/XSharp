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

    private sealed class BodySheet : XSharp.Engine.Graphics.SpriteSheet
    {
        public override Frame AddFrame(Box box, Box hitbox)
        {
            var frame = CreateFrame(frames.Count, box, hitbox, null!, true);
            frames.Add(frame);
            return frame;
        }
    }

    [Theory]
    [InlineData("Idle", 116, 0)]
    [InlineData("ShootingIce", 55, 0)]
    [InlineData("Blowing", 52, 44)]
    [InlineData("Introducing", 75, 27)]
    [InlineData("Sliding", 22, 6)]
    [InlineData("Jumping", 12, 5)]
    [InlineData("Hanging", 56, 24)]
    [InlineData("PreSliding", 50, -1)]
    [InlineData("PreJumping", 31, -1)]
    [InlineData("TakingDamage", 32, 16)]
    public void BodySequencesFollowNativePoseClocks(string name, int ticks, int loop)
    {
        using var sheet = new BodySheet();
        ChillPenguin.ConfigureBodyAnimations(sheet);
        var sequence = sheet.GetFrameSequence(name);
        Assert.Equal(ticks, sequence.Count);
        Assert.Equal(loop, sequence.LoopFromFrame);
    }

    [Theory]
    [InlineData(0, true, true, true)]
    [InlineData(0, true, false, true)]
    [InlineData(0, false, true, true)]
    [InlineData(0, false, false, false)]
    [InlineData(105, true, true, false)]
    public void ExistingSculptureRejectsOnlyTheNextBreath(int tick, bool left, bool right, bool expected)
        => Assert.Equal(expected, ChillPenguin.RejectBreath(tick, left, right));

    [Fact]
    public void JumpLocksIntegerDisplacementInSixtyFourths()
    {
        Assert.Equal(-696, ChillPenguin.JumpVelocityX(7710.875, 7884.5).RawValue >> 8);
        Assert.Equal(696, ChillPenguin.JumpVelocityX(7884.5, 7710.875).RawValue >> 8);
    }

    [SourceFact]
    public void EachBodyPoseDurationMatchesAssembly67()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        int table = rom.Number(0xAFA000 + 3 * 0x67, 3);
        using var sheet = new BodySheet();
        ChillPenguin.ConfigureBodyAnimations(sheet);
        void Check(string name, int script, int poses, int start = 0, int firstPose = 0)
        {
            int address = table + rom.Number(table + 2 * script, 2);
            var sequence = sheet.GetFrameSequence(name);
            int tick = start;
            for (int i = 0; i < poses; i++)
            {
                int duration = rom.Number(address + 3 * (i + firstPose), 1);
                var frame = sequence[tick];
                if (tick > 0)
                    Assert.NotSame(sequence[tick - 1], frame);
                for (int offset = 0; offset < duration; offset++)
                    Assert.Same(frame, sequence[tick++]);
            }
            if (name != "Blowing" || start != 0)
                Assert.Equal(sequence.Count, tick);
        }
        Check("Idle", 0, 12);
        Check("ShootingIce", 1, 6);
        Check("PreSliding", 2, 5);
        Check("Sliding", 2, 2, firstPose: 5);
        Check("Jumping", 5, 2, firstPose: 4);
        Check("Hanging", 9, 4);
        Check("Introducing", 16, 6);
        Check("TakingDamage", 4, 2);
        Check("PreJumping", 5, 4);
        Check("Landing", 8, 2);
        Check("Blowing", 1, 4);
        Check("Blowing", 14, 2, 44);
    }

    [SourceFact]
    public void FullVolleyFollowsTheImageMarkersAndTracksDuringRecovery()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        int table = rom.Number(0xAFA000 + 3 * 0x67, 3);
        int script = table + rom.Number(table + 2, 2);
        int count = rom.Number(0x81B70B, 1);
        int recovery = rom.Number(0x81B778, 1);
        Assert.Equal(4, count);
        Assert.Equal(120, recovery);
        int tick = 0;
        for (int shot = 0; shot < count; shot++)
        {
            for (int pose = 0; pose < 6; pose++)
            {
                int duration = rom.Number(script + 3 * pose, 1);
                int marker = rom.Number(script + 3 * pose + 1, 1);
                if (shot == count - 1 && marker == 128)
                    break;
                for (int j = 0; j < duration; j++, tick++)
                {
                    var step = ChillPenguin.IceVolley(tick);
                    Assert.Equal(j == 0 && marker == 1, step.Fire);
                    Assert.Equal(tick == 0 || marker == 128, step.Face);
                    Assert.False(step.Idle || step.Select);
                }
            }
        }
        for (int j = 0; j <= recovery; j++)
        {
            var step = ChillPenguin.IceVolley(tick + j);
            Assert.True(step.Face);
            Assert.False(step.Fire);
            Assert.Equal(j == 0, step.Idle);
            Assert.Equal(j == recovery, step.Select);
        }
    }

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

    [Theory]
    [InlineData(23, true)]
    [InlineData(24, false)]
    public void FullShotUsesSharedEdgeForActorOwnedCollision(int centerDistance, bool hit)
    {
        // Relative to the X1 full charge at age zero (radius 9), the target
        // has a 10 pixel radius. Fractions are discarded before the test.
        var shot = new X1FullCharge { Damage = 3 };
        var target = new Target(centerDistance);
        shot.Origin = (4, 309);
        Assert.Equal(hit, shot.CanHit(target));
    }

    [Fact]
    public void IceBreakUsesBothAccumulatorBytesForEachFragment()
    {
        var rng = new Engine.RNG(26758);
        (int X, int Y)[] expected = [(319, -364), (-244, -141), (601, -447), (-499, -400)];
        for (int i = 0; i < expected.Length; i++)
        {
            var velocity = PenguinIce.FragmentVelocity(rng, i);
            Assert.Equal(expected[i].X, velocity.X.RawValue >> (XSharp.Math.Fixed.FixedSingle.FIXED_BITS_COUNT - 8));
            Assert.Equal(expected[i].Y, velocity.Y.RawValue >> (XSharp.Math.Fixed.FixedSingle.FIXED_BITS_COUNT - 8));
        }
        Assert.Equal(7568, rng.Value);
    }

    [Fact]
    public void FrozenTimerCountsFreshHighByteEdgesOnceAndExpiresWithoutInput()
    {
        const Engine.Keys combo = Engine.Keys.LEFT | Engine.Keys.JUMP;
        Assert.Equal(288, PenguinFrozenBlock.AdvanceTimer(299, combo, Engine.Keys.NONE));
        Assert.Equal(287, PenguinFrozenBlock.AdvanceTimer(288, combo, combo));
        Assert.Equal(286, PenguinFrozenBlock.AdvanceTimer(287, Engine.Keys.NONE, combo));
        Assert.Equal(285, PenguinFrozenBlock.AdvanceTimer(286, Engine.Keys.DASH | Engine.Keys.RWS, Engine.Keys.NONE));
        Assert.Equal(0, PenguinFrozenBlock.AdvanceTimer(1, Engine.Keys.NONE, Engine.Keys.NONE));
        Assert.Equal(0, PenguinFrozenBlock.AdvanceTimer(5, Engine.Keys.JUMP, Engine.Keys.NONE));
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
