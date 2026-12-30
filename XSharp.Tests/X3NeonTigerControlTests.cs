using XSharp.Bosses.X3;
using XSharp.Math.Fixed;
using Vector = XSharp.Math.Fixed.Geometry.Vector;
using Xunit;

namespace XSharp.Tests;

public class X3NeonTigerControlTests
{
    private static readonly NeonTigerInput Room = new((128, 280), (0, 128)) { PlayerGrounded = true };

    private static void Run(NeonTigerControl tiger, int count, NeonTigerInput input)
    {
        for (int tick = 0; tick < count; tick++)
            tiger.Advance(input);
    }

    private static NeonTigerControl Drop()
    {
        var tiger = new NeonTigerControl();
        tiger.Advance(Room);
        tiger.Advance(Room);
        tiger.Advance(Room);
        return tiger;
    }

    private static NeonTigerControl Combat()
    {
        var tiger = Drop();
        Run(tiger, 61, Room);
        tiger.Advance(Room with { Floor = true, CorrectedOrigin = (208, 280) });
        Run(tiger, 10 + 50 + 66, Room);
        Assert.Equal(NeonTigerPhase.Combat, tiger.Phase);
        Assert.Equal(32, tiger.Health);
        return tiger;
    }

    private static NeonTigerControl Choose(byte random, byte damage = 0)
    {
        var tiger = Combat();
        tiger.Advance(Room with { Damage = damage });
        Run(tiger, 59, Room);
        Assert.Equal(1, tiger.Timer);
        Assert.True(tiger.Advance(Room with { Random = random }).ConsumedRandom);
        return tiger;
    }

    [Fact]
    public void ChargeRecolorsTheBodyBankAndAlternatesWithTheBackupOnlyDuringWindup()
    {
        var tiger = Choose(2, 23);
        string normal = NeonTigerPalette.Body(tiger, 0);
        for (int visit = 0; visit <= 40; ++visit)
        {
            tiger.Advance(Room);
            int level = visit / 10;
            Assert.Equal(level, tiger.ChargeLevel);
            Assert.Equal(visit == 40 ? 4 : 2, tiger.Step);
            string primary = level == 0 ? normal : $"{normal}.Charge{System.Math.Min(level, 3)}";
            // $13:E0F1 returns before the selector. At $13:E10D the body
            // returns to row 4 while the last charge colors are still there.
            string backup = level == 0 ? $"{normal}.ChargeBlack" : normal;
            for (int phase = 0; phase < 4; ++phase)
            {
                bool alternate = phase >= 2 && visit is > 0 and < 40;
                Assert.Equal(alternate ? backup : primary, NeonTigerPalette.Body(tiger, phase));
            }
        }
    }

    [Fact]
    public void SelectionConsumesOneDrawAndHitResolutionSeesTheMovedBody()
    {
        var tiger = Combat();
        int draws = 0;
        var input = Room with { NextRandom = () => { draws++; return 2; } };
        Run(tiger, 60, input);
        Assert.Equal(0, draws);
        Run(tiger, 2, input);
        Assert.Equal(1, draws);
        for (int i = 0; i < 30 && !tiger.Flight; i++)
            tiger.Advance(input);
        Assert.True(tiger.Flight);
        var start = tiger.Origin;
        Vector sampled = default;
        tiger.Advance(input with { ResolveHit = () => { sampled = tiger.Origin; return (0, 1); } });
        Assert.NotEqual(start, tiger.Origin);
        Assert.Equal(tiger.Origin, sampled);
        Assert.Equal(31, tiger.Health);
        Assert.Equal(1, draws);
    }

    [Fact]
    public void RoomGatesAndFirstMotionHaveSeparateUpdates()
    {
        var rejected = new NeonTigerControl();
        rejected.Advance(Room with { Rematch = true });
        Assert.Equal(NeonTigerPhase.Removed, rejected.Phase);

        var tiger = new NeonTigerControl();
        tiger.Advance(Room with { Rematch = true, RematchSelected = true, PlayerBusy = true });
        Assert.Equal(NeonTigerPhase.Waiting, tiger.Phase);
        tiger.Advance(Room with { Rematch = true, RematchSelected = true });
        tiger.Advance(Room with { IntroBusy = true });
        tiger.Advance(Room with { PlayerGrounded = false });
        Assert.Equal(NeonTigerPhase.Preparing, tiger.Phase);
        tiger.Advance(Room);
        Assert.Equal(new Vector(208, 96), tiger.Origin);
        Assert.Equal(new Vector(0, 3), tiger.Velocity);
        Assert.True(tiger.Right); // Faces from placement before the camera-relative relocation.
        tiger.Advance(Room);
        Assert.Equal(11, tiger.Script);
        Assert.Equal(new Vector(208, 96), tiger.Origin);
        tiger.Advance(Room);
        Assert.Equal(new Vector(208, 99), tiger.Origin);
    }

    [Fact]
    public void FallProbeAndIntroMarkersPrecedeTheTwoUpdateHealthClock()
    {
        var tiger = Drop();
        Run(tiger, 61, Room with { Floor = true });
        Assert.Equal(new Vector(208, 279), tiger.Origin);
        Assert.Equal(NeonTigerPhase.Falling, tiger.Phase);
        tiger.Advance(Room with { Floor = true });
        Assert.Equal(new Vector(208, 282), tiger.Origin);
        Assert.Equal(12, tiger.Script);
        Run(tiger, 9, Room);
        Assert.True(tiger.Terminal);
        Assert.Equal(NeonTigerPhase.Landing, tiger.Phase);
        tiger.Advance(Room);
        Assert.Equal(2, tiger.Script);
        Assert.False(tiger.Terminal);
        Run(tiger, 49, Room);
        Assert.True(tiger.Terminal);
        tiger.Advance(Room);
        Assert.Equal(NeonTigerPhase.Filling, tiger.Phase);
        tiger.Advance(Room);
        Assert.Equal(0, tiger.Health);
        Assert.Equal(0x15, tiger.Advance(Room).Sound);
        Assert.Equal(1, tiger.Health);
        Run(tiger, 63, Room);
        Assert.Equal(32, tiger.Health);
        Assert.Equal(NeonTigerPhase.Filling, tiger.Phase);
        tiger.Advance(Room);
        Assert.Equal(NeonTigerPhase.Combat, tiger.Phase);
    }

    [Theory]
    [InlineData(0, 22, NeonTigerAction.Traverse)]
    [InlineData(1, 22, NeonTigerAction.Volley)]
    [InlineData(2, 22, NeonTigerAction.ToWall)]
    [InlineData(3, 22, NeonTigerAction.Volley)]
    [InlineData(2, 23, NeonTigerAction.Charge)]
    [InlineData(255, 23, NeonTigerAction.Charge)]
    public void DecisionUsesTheLowTwoBitsAndStrictTenHealthThreshold(byte random, byte damage, NeonTigerAction expected)
    {
        var tiger = Choose(random, damage);
        Assert.Equal(expected, tiger.Action);
        Assert.Equal(0, tiger.Step);
        Assert.False(tiger.Right);
        Assert.Equal(0x19, tiger.Receiver);
    }

    [Fact]
    public void GuardLocksFacingAndRestartsTheSixtyUpdateDecisionClock()
    {
        var tiger = Combat();
        tiger.Advance(Room);
        tiger.Advance(Room with { GuardRequested = true });
        Assert.Equal(17, tiger.Script);
        Assert.Equal(0x0D, tiger.Receiver);
        var otherSide = Room with { Player = (240, 280) };
        Run(tiger, 59, otherSide);
        Assert.False(tiger.Right);
        Assert.Equal(1, tiger.Timer);
        Assert.True(tiger.Advance(otherSide).ConsumedRandom);
        Assert.Equal(0x19, tiger.Receiver);
    }

    [Fact]
    public void FiveRayMarkersKeepTheOriginalAimAndConsumeMissedAllocations()
    {
        var tiger = Choose(1);
        tiger.Advance(Room);
        Assert.Equal(13, tiger.Script);
        var moved = Room with { Player = (240, 280) };
        Run(tiger, 12, moved);
        Assert.False(tiger.AttackMarker);
        Assert.False(tiger.Advance(moved).Attempted);
        Assert.True(tiger.AttackMarker);
        int[] expected = [25, 23, 24, 27, 21];
        NeonTigerProjectile? first = null;
        for (int i = 0; i < expected.Length; i++)
        {
            if (i != 0)
                Run(tiger, 25, moved);
            var release = tiger.Advance(moved with { PoolFull = i == 1 });
            Assert.True(release.Attempted);
            Assert.Equal(0x72, release.Sound);
            if (i == 1)
            {
                Assert.Null(release.Projectile);
                continue;
            }
            var ray = Assert.IsType<NeonTigerProjectile>(release.Projectile);
            Assert.Equal(new Vector(160, 288), ray.Origin);
            Assert.Equal(expected[i], ray.Angle);
            first ??= ray;
        }
        Run(tiger, 8, moved);
        Assert.Equal(NeonTigerAction.Idle, tiger.Action);
        Assert.NotNull(first);
        first.Advance(Room.Camera, tiger);
        Assert.Equal(new Vector(160, 288), first.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(-992), FixedSingle.FromSubpixels(-248)), first.Velocity);
        first.Advance(Room.Camera, tiger);
        Assert.Equal(new Vector(160, 288) + first.Velocity, first.Origin);
        first.Advance((512, 128), tiger);
        Assert.True(first.Retiring);
        first.Advance(Room.Camera, tiger);
        Assert.True(first.Removed);
    }

    [Fact]
    public void WallRouteWaitsForTheTurnThenChoosesBetweenWallShotsAndDive()
    {
        var tiger = Choose(2);
        tiger.Advance(Room);
        Assert.Equal(new Vector(-4, -2), tiger.Velocity);
        Run(tiger, 5, Room);
        Assert.True(tiger.Terminal);
        tiger.Advance(Room);
        Assert.Equal(5, tiger.Script);
        Assert.Equal(new Vector(208, 280), tiger.Origin);
        tiger.Advance(Room with { Floor = true });
        Assert.Equal(new Vector(204, 278), tiger.Origin);
        tiger.Advance(Room with { Wall = true });
        Assert.Equal(new Vector(200, 276), tiger.Origin);
        Assert.Equal(7, tiger.Script);
        Run(tiger, 11, Room);
        Assert.False(tiger.Right);
        tiger.Advance(Room);
        Assert.True(tiger.Right);
        Assert.Equal(8, tiger.Script);
        tiger.Advance(Room);
        Assert.Equal(NeonTigerAction.WallChoice, tiger.Action);
        Run(tiger, 29, Room);
        Assert.Equal(1, tiger.Timer);
        tiger.Advance(Room with { Random = 2 });
        Assert.Equal(NeonTigerAction.Dive, tiger.Action);
        tiger.Advance(Room);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(-576), 2), tiger.Velocity);
        var output = tiger.Advance(Room with { Floor = true });
        Assert.Equal(0x73, output.Sound);
        var claw = Assert.IsType<NeonTigerProjectile>(output.Projectile);
        Assert.Equal(NeonTigerProjectileKind.GroundClaw, claw.Kind);
        claw.Advance(Room.Camera, tiger);
        Run(tiger, 5, Room);
        claw.Advance(Room.Camera, tiger);
        Assert.True(claw.Contact);
        Run(tiger, 10, Room);
        claw.Advance(Room.Camera, tiger);
        Assert.False(claw.Contact);
        Assert.True(claw.Retiring);
    }

    [Fact]
    public void ChargeCommitsAfterFourTenUpdateIntervalsAndChecksProximityBeforeMoving()
    {
        var tiger = Choose(2, 23);
        tiger.Advance(Room);
        Run(tiger, 39, Room);
        Assert.Equal(3, tiger.ChargeLevel);
        Assert.Equal(19, tiger.Script);
        tiger.Advance(Room);
        Assert.Equal(4, tiger.ChargeLevel);
        Assert.Equal(3, tiger.Script);
        Assert.Equal(-4, (int) tiger.Velocity.X);
        Run(tiger, 6, Room);
        Assert.Equal(4, tiger.Script);
        tiger.Advance(Room with { Player = (159, 280) });
        Assert.Equal(new Vector(204, 280), tiger.Origin);
        var slash = tiger.Advance(Room with { Player = (156, 280) }); // -48 included.
        Assert.Equal(0x73, slash.Sound);
        Assert.Equal(new Vector(204, 280), tiger.Origin);
        Assert.Equal(15, tiger.Script);
    }

    [Fact]
    public void TraversalUsesAlternatingContactAxesAndFinishesAfterTheFourthLeg()
    {
        var tiger = Choose(0);
        Run(tiger, 7, Room);
        tiger.Advance(Room with { Wall = true });
        Run(tiger, 13, Room);
        Assert.Equal(1, tiger.Leg);
        Assert.Equal(new Vector(2, -4), tiger.Velocity);
        tiger.Advance(Room);
        tiger.Advance(Room with { Wall = true });
        Assert.Equal(5, tiger.Script);
        tiger.Advance(Room with { Ceiling = true });
        Assert.Equal(10, tiger.Script);
        tiger.Advance(Room);
        Assert.Equal(2, tiger.Leg);
        Assert.Equal(10, tiger.Script); // Zero startup selector keeps the previous script.
        Assert.Equal(new Vector(4, 2), tiger.Velocity);
        tiger.Advance(Room);
        tiger.Advance(Room with { Wall = true });
        Run(tiger, 13, Room);
        Assert.Equal(3, tiger.Leg);
        Assert.Equal(new Vector(-2, 4), tiger.Velocity);
        tiger.Advance(Room);
        Assert.Equal(0x70, tiger.Advance(Room with { Floor = true }).Sound);
        Run(tiger, 9, Room);
        Assert.Equal(NeonTigerAction.Traverse, tiger.Action);
        tiger.Advance(Room);
        Assert.Equal(NeonTigerAction.Idle, tiger.Action);
        Assert.Equal(0, tiger.Script);
    }

    [Fact]
    public void ChargeJumpSlashesAfterMovementAndCoolsDownInFourIntervals()
    {
        var tiger = Choose(2, 23);
        Run(tiger, 47, Room);
        tiger.Advance(Room with { Wall = true });
        Assert.Equal(12, tiger.Step);
        Run(tiger, 6, Room);
        Assert.Equal(14, tiger.Step);
        Assert.Equal(new Vector(0, -8), tiger.Velocity);
        var output = tiger.Advance(Room with { Player = (204, 249) });
        var slash = Assert.IsType<NeonTigerProjectile>(output.Projectile);
        Assert.Equal(NeonTigerProjectileKind.AirClaw, slash.Kind);
        Assert.Equal(new Vector(204, 272), slash.Origin);
        Assert.Equal(16, tiger.Script);
        Run(tiger, 15, Room);
        Assert.Equal(20, tiger.Step);
        Run(tiger, 46, Room);
        Assert.True(tiger.Origin.Y < 280);
        tiger.Advance(Room with { Floor = true });
        Assert.Equal(new Vector(204, 280), tiger.Origin);
        Assert.Equal(12, tiger.Script);
        const string normal = "X3.NeonTiger";
        Run(tiger, 10, Room);
        for (int tick = 0; tick < 39; ++tick)
        {
            int level = System.Math.Min(3, 4 - tick / 10);
            Assert.Equal($"{normal}.Charge{level}", NeonTigerPalette.Body(tiger, tick));
            tiger.Advance(Room);
        }
        Assert.Equal(1, tiger.ChargeLevel);
        Assert.Equal(1, tiger.Receiver);
        tiger.Advance(Room);
        Assert.Equal(0, tiger.ChargeLevel);
        Assert.Equal(0x19, tiger.Receiver);
        Assert.Equal(NeonTigerAction.Idle, tiger.Action);
        Assert.Equal(normal, NeonTigerPalette.Body(tiger, 2));

        // $13:E26F has now restored row 4 and loaded $0124 into row 6.
        // A later charge inherits that backup through the next nine visits.
        tiger = BossSnapshot.Restore(tiger);
        Run(tiger, 61, Room with { Random = 2 });
        Assert.Equal(NeonTigerAction.Charge, tiger.Action);
        tiger.Advance(Room);
        Assert.Equal(normal, NeonTigerPalette.Body(tiger, 2));
        for (int visit = 1; visit < 10; ++visit)
        {
            tiger.Advance(Room);
            Assert.Equal(normal + ".Charge1", NeonTigerPalette.Body(tiger, 2));
            Assert.Equal(normal, NeonTigerPalette.Body(tiger, 1));
        }
        tiger.Advance(Room);
        Assert.Equal(normal, NeonTigerPalette.Body(tiger, 2));
        Assert.Equal(normal + ".Charge1", NeonTigerPalette.Body(tiger, 1));
    }

    [Fact]
    public void SaveAndResumeKeepsTheWallMuzzleAndRemainingVolleyMarkers()
    {
        var tiger = Choose(2);
        Run(tiger, 7, Room);
        tiger.Advance(Room with { Wall = true });
        Run(tiger, 13, Room);
        Run(tiger, 30, Room with { Random = 1 });
        Run(tiger, 14, Room);
        Assert.Equal(14, tiger.Script);
        Assert.True(tiger.AttackMarker);
        var copy = BossSnapshot.Restore(tiger);
        int shots = 0;
        for (int tick = 0; tick < 113; tick++)
        {
            var a = tiger.Advance(Room);
            var b = copy.Advance(Room);
            Assert.Equal((tiger.Origin, tiger.Velocity, tiger.Action, tiger.Step, tiger.Script, tiger.ScriptAge),
                (copy.Origin, copy.Velocity, copy.Action, copy.Step, copy.Script, copy.ScriptAge));
            Assert.Equal(a.Projectile?.Angle, b.Projectile?.Angle);
            if (b.Projectile != null)
            {
                shots++;
                Assert.Equal(new Vector(240, 270), b.Projectile.Origin);
            }
        }
        Assert.Equal(5, shots);
        Assert.Equal(NeonTigerAction.WallChoice, copy.Action);
    }

    [Fact]
    public void RecoilIntegratesGravityThenStopsAtWallAndDefersDeathToTheHost()
    {
        var tiger = Combat();
        Assert.Equal(0x21, tiger.Advance(Room with { Damage = 1, WeaponId = 10 }).HitSound);
        Assert.Equal(NeonTigerAction.Recoil, tiger.Action);
        Assert.Equal(18, tiger.Script);
        tiger.Advance(Room);
        Assert.Equal(240, tiger.Invulnerability);
        Assert.Equal(new Vector(-1, -2), tiger.Velocity);
        tiger.Advance(Room with { Wall = true });
        Assert.Equal(new Vector(207, FixedSingle.FromSubpixels(280 * 256 - 448)), tiger.Origin);
        Assert.Equal(0, (int) tiger.Velocity.X);
        tiger.Advance(Room with { Floor = true });
        Assert.Equal(90, tiger.Invulnerability);
        Assert.Equal(NeonTigerAction.ToWall, tiger.Action);
        Run(tiger, 90, Room);
        tiger.Advance(Room with { Damage = 31 });
        Assert.Equal(NeonTigerPhase.Defeat, tiger.Phase);
        Assert.Equal(0, tiger.Health);
    }
}
