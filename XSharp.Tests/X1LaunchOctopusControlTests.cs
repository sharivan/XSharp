using Xunit;
using static XSharp.Bosses.X1.LaunchOctopusControl;
using Boss = XSharp.Bosses.X1.LaunchOctopusControl;

namespace XSharp.Tests;

public sealed class X1LaunchOctopusControlTests
{
    private static Terrain Ground(Boss _) => new(Floor: true);

    private static Boss Enter()
    {
        var boss = new Boss(256, 192);
        for (int i = 0; i < 60 + 1 + 40 + 63; i++)
            boss.Advance(new(320), Ground);
        Assert.Equal(Phase.Entrance, boss.State);
        Assert.Equal(6, boss.Step);
        Assert.True(boss.Advance(new(320, Marker: 128)).HasFlag(Effects.UnlockPlayer));
        Assert.Equal(Phase.Battle, boss.State);
        return boss;
    }

    private static Boss AfterJump(byte choice)
    {
        var boss = Enter();
        boss.Advance(new(320));
        boss.Advance(new(320, Marker: 1));
        boss.Advance(new(320, Marker: 128, NewPose: true));
        boss.Advance(new(320), Ground);
        Assert.Equal(30, boss.Timer);
        for (int i = 0; i < 29; i++)
            Assert.False(boss.Advance(new(320)).HasFlag(Effects.UseRandom));
        Assert.True(boss.Advance(new(320, Random: choice)).HasFlag(Effects.UseRandom));
        Assert.Equal(0, boss.Step);
        return boss;
    }

    [Fact]
    public void FirstAdmissionCountsAndTheFortiethDescentCanLand()
    {
        var boss = new Boss(256, 192);
        Assert.True(boss.Advance(new(320)).HasFlag(Effects.LockPlayer));
        Assert.Equal(59, boss.Timer);
        for (int i = 1; i < 60; i++)
            boss.Advance(new(320));
        Assert.Equal(Phase.Entrance, boss.State);
        boss.Advance(new(320));
        Assert.Equal(176, boss.Y);
        Assert.Equal(-256, boss.Upward);
        Assert.Equal(15, boss.Selector);
        for (int i = 0; i < 39; i++)
            boss.Advance(new(320), _ => throw new InvalidOperationException("Early terrain query."));
        Assert.Equal(1, boss.Timer);
        boss.Advance(new(320), Ground);
        Assert.Equal(216, boss.Y);
        Assert.Equal(2, boss.Selector);
        for (int i = 1; i <= 63; i++)
        {
            var effects = boss.Advance(new(320, Marker: 128));
            Assert.Equal((i + 1) / 2, boss.Health);
            Assert.Equal(i % 2 == 1, effects.HasFlag(Effects.FillHealth));
        }
        boss.Advance(new(320, Marker: 127));
        Assert.Equal(Phase.Entrance, boss.State);
        boss.Advance(new(320, Marker: 128));
        Assert.Equal(Phase.Battle, boss.State);
    }

    [Theory]
    [InlineData(false, Phase.Removed)]
    [InlineData(true, Phase.Admission)]
    public void ClearedStageOnlySkipsTheNormalEncounter(bool rematch, Phase expected)
    {
        var boss = new Boss(256, 192);
        boss.Advance(new(0, AlreadyCleared: true, Rematch: rematch));
        Assert.Equal(expected, boss.State);
    }

    [Theory]
    [InlineData(79, false, 5, Attack.JumpVolley)]
    [InlineData(79, false, 6, Attack.Whirlpool)]
    [InlineData(79, false, 10, Attack.Homing)]
    [InlineData(79, false, 24, Attack.StandingVolley)]
    [InlineData(80, false, 13, Attack.JumpVolley)]
    [InlineData(80, false, 14, Attack.Whirlpool)]
    [InlineData(127, false, 20, Attack.Homing)]
    [InlineData(127, false, 27, Attack.Homing)]
    [InlineData(128, false, 19, Attack.Whirlpool)]
    [InlineData(128, false, 26, Attack.StandingVolley)]
    [InlineData(79, true, 11, Attack.StandingVolley)]
    [InlineData(80, true, 11, Attack.JumpVolley)]
    [InlineData(127, true, 20, Attack.JumpVolley)]
    [InlineData(127, true, 21, Attack.StandingVolley)]
    [InlineData(127, true, 22, Attack.StandingVolley)]
    [InlineData(128, true, 13, Attack.JumpVolley)]
    [InlineData(128, true, 14, Attack.StandingVolley)]
    [InlineData(128, true, 16, Attack.StandingVolley)]
    [InlineData(128, true, 45, Attack.JumpVolley)]
    [InlineData(128, true, 47, Attack.StandingVolley)]
    public void AttackRowsRespectBothDistanceEdgesAndLowFiveBits(int distance, bool disarmed, byte roll, Attack expected)
        => Assert.Equal(expected, Boss.Choose(distance, disarmed, roll));

    [Theory]
    [InlineData(0, 1222)]
    [InlineData(1, 1365)]
    [InlineData(2, 1493)]
    [InlineData(7, 1611)]
    public void FirstJumpKeepsLaunchDirectionAndOnlyFiresAgainOnNewPoses(byte roll, short speed)
    {
        var boss = Enter();
        boss.Advance(new(320, Random: roll));
        Assert.Equal(speed, boss.Upward);
        Assert.Equal(-384, boss.Horizontal);
        Assert.Equal(10, boss.Selector);
        List<Child> requests = [];
        bool Admit(Child child)
        {
            requests.Add(child);
            return child.Index != 1;
        }
        boss.Advance(new(320, Marker: 1), allocate: Admit);
        Assert.True(boss.Right);
        Assert.Equal(new Child(ChildKind.Torpedo, 2, 267, 209, true), requests[0]);
        Assert.Equal(2, requests.Count);
        boss.Advance(new(320, Marker: 1), allocate: Admit);
        Assert.Equal(2, requests.Count);
        Assert.Equal(speed - 44, boss.Upward);
        Assert.Equal(256 * 256 - 384, boss.XSubpixels);
        Assert.Equal(216 * 256 - speed + 44, boss.YSubpixels);
        boss.Advance(new(320, Marker: 2, NewPose: true), allocate: Admit);
        Assert.Equal(4, requests.Count);
        Assert.Equal(boss.X - 6, requests[2].X);
    }

    [Fact]
    public void HomingAttackAllocatesFourIndependentOriginsThenWaitsForEnd()
    {
        var boss = AfterJump(10);
        boss.Advance(new(320));
        Assert.Equal(3, boss.Selector);
        List<Child> children = [];
        boss.Advance(new(320, Marker: 1), allocate: child => { children.Add(child); return true; });
        Assert.Equal(new[] { 3, 2, 1, 0 }, children.Select(c => c.Index));
        Assert.Equal(new[] { 35, -34, 53, -54 }, children.Select(c => c.X - boss.X));
        Assert.Equal(new[] { 13, 13, -2, -2 }, children.Select(c => c.Y!.Value - boss.Y));
        boss.Advance(new(320, Marker: 1));
        Assert.Equal(Attack.Homing, boss.Action);
        boss.Advance(new(320, Marker: 128, Random: 31));
        Assert.Equal(Attack.StandingVolley, boss.Action);
    }

    internal static Boss Descend()
    {
        var boss = AfterJump(6);
        Assert.Equal(Attack.Whirlpool, boss.Action);
        ushort target = (ushort) (boss.X + 42);
        boss.Advance(new(target));
        Assert.Equal(256, boss.Horizontal);
        for (int i = 0; i < 41; i++)
            boss.Advance(new(target));
        Assert.Equal(20, boss.Upward);
        Assert.False(boss.VortexActive);
        Child? spawn = null;
        boss.Advance(new(target), allocate: c => { spawn = c; return false; });
        Assert.Equal(new Child(ChildKind.Vortex, 0, target, null, true), spawn);
        Assert.True(boss.VortexActive);
        Assert.Equal(-256, boss.Upward);
        Assert.Equal(0, boss.Resistance);
        return boss;
    }

    [SourceFact]
    public void EveryDecisionRowAndWeaponColumnMatchesTheReviewedTables()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        int[] distances = [79, 128, 80];
        for (int row = 0; row < 6; row++)
            for (byte roll = 0; roll < 32; roll++)
                Assert.Equal(rom.Number(0x86C625 + row * 32 + roll), 2 * (int)Boss.Choose(distances[row % 3], row >= 3, roll));

        var normal = Enter();
        var recovering = Enter();
        recovering.Advance(new(300, WeaponIndex: 0));
        var extended = Descend();
        for (byte column = 0; column < 30; column++)
        {
            Assert.Equal(rom.Number(0x86F0C7 + column), normal.WeaponDamage(column));
            Assert.Equal(rom.Number(0x86EF9B + column), recovering.WeaponDamage(column));
            Assert.Equal(rom.Number(0x86EFB9 + column) & 127, extended.WeaponDamage(column));
        }
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to the reviewed image.";
        }
    }

    [Fact]
    public void LosingCaptureOwnershipOnTheDrainTickCancelsBothSides()
    {
        var boss = Descend();
        boss.Advance(new(300, 400, CanCapture: true));
        for (int i = 0; i < 31; i++) boss.Advance(new(300, 400));
        var before = boss.YSubpixels;
        var effects = boss.Advance(new(300, 400, PlayerHealth: 1, CancelCapture: true));
        Assert.True(effects.HasFlag(Effects.Release));
        Assert.Equal(Effects.None, effects & (Effects.HoldPlayer | Effects.FinishingHit | Effects.DrainOne));
        Assert.Equal(before, boss.YSubpixels);
        Assert.Equal(0, boss.DrainClock);
        Assert.Equal(8, boss.Step);
    }

    [Fact]
    public void SlotFractionsSurviveTheFirstTorpedoUpdateAndRestore()
    {
        var shot = new Projectile(new(ChildKind.Torpedo, 1, 200, 120, true), 251, 5);
        var copy = BossSnapshot.Restore(shot);
        Assert.Equal(Projectile.Outcome.Alive, copy.Advance(0, 0, false, true, _ => new(false, false, true)));
        Assert.Equal(200 * 256 + 251 + 528, copy.XSubpixels);
        Assert.Equal(120 * 256 + 5 - 66, copy.YSubpixels);
    }

    [Fact]
    public void CustomDamageUsesOneDebitAndHonorsRecoveryAndTheExtendedShield()
    {
        var boss = Enter();
        var hurt = boss.Advance(new(300, CustomDamage: 7));
        Assert.Equal(25, boss.Health);
        Assert.True(hurt.HasFlag(Effects.SaveAnimation));
        boss.Advance(new(300, Marker: 128, CustomDamage: 7));
        Assert.Equal(25, boss.Health);
        Assert.Equal(Attack.JumpVolley, boss.Action);
        var vortex = Descend();
        Assert.True(vortex.Advance(new(300, CustomDamage: 7)).HasFlag(Effects.ReflectWeapon));
        Assert.Equal(32, vortex.Health);
    }

    [Fact]
    public void LandingBeatsCaptureAndTheCeilingRestoresTheOrdinaryCollider()
    {
        var boss = Descend();
        var effects = boss.Advance(new(300, 400, CanCapture: true, WeaponIndex: 1), Ground);
        Assert.False(effects.HasFlag(Effects.Capture));
        Assert.True(effects.HasFlag(Effects.ReflectWeapon));
        Assert.Equal(8, boss.Step);
        Assert.Equal(512, boss.Upward);
        Assert.True(boss.VortexActive);
        boss.Advance(new(300), _ => new(Ceiling: true));
        Assert.False(boss.VortexActive);
        Assert.Equal(12, boss.Resistance);
        Assert.Equal(0, boss.Upward);
        boss.Advance(new(300), Ground);
        Assert.Equal(-44, boss.Upward);
        Assert.Equal(0, boss.Step);
    }

    [Fact]
    public void CaptureDrainsOnUpdate32AndRestoresTheSameContinuation()
    {
        var boss = Descend();
        Assert.False(boss.Advance(new(300, boss.Y, CanCapture: true)).HasFlag(Effects.Capture));
        Assert.True(boss.Advance(new(300, 400, CanCapture: true)).HasFlag(Effects.Capture));
        Assert.False(boss.VortexActive);
        for (int i = 1; i < 32; i++)
            Assert.False(boss.Advance(new(300, 400)).HasFlag(Effects.DrainOne));
        Assert.Equal(1, boss.DrainClock);
        var copy = BossSnapshot.Restore(boss);
        Assert.Equal(boss.Advance(new(300, 400)), copy.Advance(new(300, 400)));
        Assert.Equal(32, copy.DrainClock);
        Assert.Equal(32, copy.Health);
        Assert.Equal(449, copy.Timer);
        ushort y = copy.Y;
        for (int i = 0; i < 26; i++)
            Assert.Equal(boss.Advance(new(300, EscapeInput: true)), copy.Advance(new(300, EscapeInput: true)));
        Assert.Equal(7, copy.Timer);
        Assert.True(copy.Advance(new(300, EscapeInput: true)).HasFlag(Effects.Release));
        Assert.Equal(y - 8, copy.Y);
        Assert.Equal(8, copy.Step);
        Assert.Equal(512, copy.Upward);
    }

    [Fact]
    public void ThreeAcceptedCutterHitsInterruptTheVolleyAndForceDisarmedFall()
    {
        var boss = AfterJump(31);
        for (int n = 0; n < 3; n++)
        {
            var effects = boss.Advance(new(320, WeaponIndex: 13));
            Assert.Equal(Attack.Hurt, boss.Action);
            Assert.Equal(59, boss.Recovery);
            Assert.Equal(n == 2, effects.HasFlag(Effects.LoseArms));
            Assert.Equal(31 - n, boss.Health);
            Assert.Equal(2 - n, boss.CutterHitsLeft);
            Assert.True(boss.Advance(new(320, Marker: 128, WeaponIndex: 13)).HasFlag(Effects.ResumeAnimation));
            Assert.Equal(31 - n, boss.Health);
            if (n < 2)
            {
                Assert.Equal(Attack.StandingVolley, boss.Action);
                Assert.Equal(4, boss.Selector);
                for (int i = 0; i < 58; i++)
                    boss.Advance(new(320));
                Assert.Equal(0, boss.Recovery);
            }
        }
        Assert.True(boss.Disarmed);
        Assert.Equal(Attack.DisarmedFall, boss.Action);
        boss.Advance(new(320));
        Assert.Equal(19, boss.Selector);
        Assert.Equal(0, boss.Horizontal);
        Assert.Equal(-44, boss.Upward);
    }

    [Fact]
    public void LethalHitHandsOffToCommonDefeatWithoutCheckingContact()
    {
        var boss = Enter();
        var effects = boss.Advance(new(320, WeaponIndex: 4));
        Assert.True(effects.HasFlag(Effects.StartDefeat));
        Assert.False(effects.HasFlag(Effects.CheckContact));
        Assert.Equal(Phase.Defeat, boss.State);
        Assert.Equal(0, boss.Health);
        Assert.Equal(Effects.Draw, boss.Advance(new(320, Defeat: new(false, false, true))));
        Assert.Equal(Effects.None, boss.Advance(new(320, Defeat: new(true, false, true))));
        Assert.Equal(Phase.Removed, boss.State);
    }

    [Fact]
    public void EscapeSubtractionAtExactlySixteenWrapsOnTheFinalDecrement()
    {
        var boss = Descend();
        boss.Advance(new(300, 400, CanCapture: true));
        for (int i = 0; i < 27; i++)
            boss.Advance(new(300, EscapeInput: true));
        for (int i = 0; i < 6; i++)
            boss.Advance(new(300));
        Assert.Equal(16, boss.Timer);
        Assert.False(boss.Advance(new(300, EscapeInput: true)).HasFlag(Effects.Release));
        Assert.Equal(ushort.MaxValue, boss.Timer);
    }

    [Fact]
    public void LastPlayerHealthTriggersTheSeparateFinishingHitWithoutRaisingTheBodyEightPixels()
    {
        var boss = Descend();
        boss.Advance(new(300, 400, PlayerHealth: 1, CanCapture: true));
        ushort y = boss.Y;
        for (int i = 0; i < 31; i++)
            boss.Advance(new(300, PlayerHealth: 1));
        var effects = boss.Advance(new(300, PlayerHealth: 1));
        Assert.True(effects.HasFlag(Effects.FinishingHit));
        Assert.False(effects.HasFlag(Effects.Release));
        Assert.Equal(8, boss.Step);
        Assert.Equal(y, boss.Y);
        Assert.Equal(0, boss.DrainClock);
    }

    [Theory]
    [InlineData(0, 511, 127)]
    [InlineData(1, 528, 66)]
    [InlineData(2, 511, -127)]
    public void TorpedoesAccelerateBeforeMotionAndOutliveTheParent(int slot, int vx, int vy)
    {
        var shot = new Projectile(new(ChildKind.Torpedo, slot, 200, 120, true));
        var outcome = shot.Advance(0, 0, false, false, _ => new(true, false, true));
        Assert.Equal(Projectile.Outcome.Exploded, outcome);
        Assert.Equal(vx, shot.Horizontal);
        Assert.Equal(vy, shot.Upward);
        Assert.Equal(200 * 256 + vx, shot.XSubpixels);
        Assert.Equal(120 * 256 - vy, shot.YSubpixels);
    }

    [Fact]
    public void VortexPullsBeforeCheckingTheOwnerAndRetiresOnItsEndMarker()
    {
        var vortex = new Vortex(256, 128);
        Assert.Equal(208, vortex.Y);
        Assert.Equal(new Vortex.Update(0, false), vortex.Advance(192, false, true, true));
        Assert.Equal(new Vortex.Update(0, true), vortex.Advance(192, true, true, true));
        Assert.Equal(1, vortex.Selector);
        Assert.Equal(30, vortex.PulseClock);
        Assert.Equal(384, vortex.Advance(192, false, true, true).Pull);
        Assert.Equal(0, vortex.Advance(256, false, true, true).Pull);
        Assert.Equal(-384, vortex.Advance(300, false, true, false).Pull);
        Assert.Equal(2, vortex.Selector);
        Assert.False(vortex.Finished);
        Assert.Equal(0, vortex.Advance(192, true, true, false).Pull);
        Assert.True(vortex.Finished);
    }

    [Fact]
    public void HomingShotChecksParityThenLocksAndAcceleratesOnTheFollowingUpdate()
    {
        var shot = new Projectile(new(ChildKind.HomingMissile, 3, 200, 120, true));
        shot.Advance(240, 120, true, true, _ => new(false, false, true));
        Assert.False(shot.Locked);
        shot.Advance(240, 120, false, true, _ => new(false, false, true));
        Assert.True(shot.Locked);
        Assert.Equal(512, shot.Horizontal);
        shot.Advance(240, 80, true, true, _ => new(false, false, true));
        Assert.Equal(544, shot.Horizontal);
        Assert.Equal(0, shot.Upward);
        Assert.Equal(Projectile.Outcome.Retired, shot.Advance(240, 80, false, false,
            _ => throw new InvalidOperationException("Parent died before motion.")));
    }

    [Fact]
    public void HomingTurnChangesTheNextVelocityAfterMovingAlongTheOldHeading()
    {
        var shot = new Projectile(new(ChildKind.HomingMissile, 0, 200, 120, false));
        shot.Advance(198, 80, true, true, _ => new(false, false, true));
        Assert.Equal(198 * 256, shot.XSubpixels);
        Assert.Equal(25, shot.Heading);
        Assert.Equal(-496, shot.Horizontal);
        Assert.Equal(124, shot.Upward);
        Assert.Equal(24, shot.Selector);
    }
}
