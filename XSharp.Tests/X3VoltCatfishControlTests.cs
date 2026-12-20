using XSharp.Bosses.X3;
using XSharp.Math.Fixed;
using Vector = XSharp.Math.Fixed.Geometry.Vector;
using Phase = XSharp.Bosses.X3.VoltCatfishPhase;
using Shot = XSharp.Bosses.X3.VoltCatfishProjectile;
using Xunit;

namespace XSharp.Tests;

public class X3VoltCatfishControlTests
{
    private static readonly VoltCatfishInput Room = new(new Vector(256, 128), 320);

    private static void Tick(VoltCatfishControl body, int count)
    {
        for (int i = 0; i < count; i++)
            body.Step(Room);
    }

    [Fact]
    public void RoomGatesAndDropThresholdPrecedeTheTwentyTickLandingWait()
    {
        var cleared = new VoltCatfishControl();
        cleared.Step(Room with { AlreadyCleared = true });
        Assert.Equal(Phase.Skipped, cleared.Phase);

        var body = new VoltCatfishControl(new Vector(320, 128));
        body.Step(Room with { Rematch = true, PlayerState = 1 });
        Assert.Equal(Phase.WaitForRoom, body.Phase);
        body.Step(Room with { Rematch = true });
        Assert.Equal(Phase.WaitForTransition, body.Phase);
        body.Step(Room with { TransitionBusy = true });
        Assert.Equal(new Vector(320, 128), body.Origin);
        body.Step(Room);
        Assert.True(body.FacingRight); // Tied at the original placement, before relocation.
        Assert.Equal(new Vector(464, 96), body.Origin);
        Assert.Equal(new Vector(0, 3), body.Velocity);
        Assert.Equal(4, body.Animation);
        Tick(body, 60);
        body.Step(Room with { FloorY = 280 });
        Assert.Equal(279, body.Origin.Y.Floor());
        Assert.Equal(Phase.Drop, body.Phase);
        body.Step(Room with { FloorY = 280 });
        Assert.Equal(new Vector(464, 280), body.Origin);
        Assert.Equal(Phase.Landing, body.Phase);
        Assert.Equal(7, body.Animation);
        Tick(body, 20);
        Assert.Equal(0, body.Timer);
        Assert.Equal(Phase.Landing, body.Phase);
        body.Step(Room);
        Assert.Equal(Phase.Intro, body.Phase);
        Assert.Equal(2, body.Animation);
        Tick(body, 19);
        Assert.Equal(Phase.Intro, body.Phase);
        body.Step(Room);
        Assert.Equal(Phase.Fill, body.Phase);
        body.Step(Room);
        Assert.Equal(0, body.Health);
        body.Step(Room);
        Assert.Equal(1, body.Health);
        Assert.Equal(0x15, body.Sound);
        Tick(body, 62);
        Assert.Equal(32, body.Health);
        Assert.Equal(0x15, body.Sound);
        body.Step(Room);
        Assert.Equal(Phase.Fill, body.Phase);
        body.Step(Room);
        Assert.Equal(Phase.JumpStart, body.Phase);
        Assert.Equal(0, body.Sound);
    }

    [Fact]
    public void PlacementRetainsSubpixelsAndOrdinaryTakeoffSkipsTheProbe()
    {
        Vector fraction = (FixedSingle.FromSubpixels(32), FixedSingle.FromSubpixels(64));
        var body = new VoltCatfishControl(fraction);
        Tick(body, 2);
        Assert.Equal(fraction + (464, 96), body.Origin);
        Assert.Equal(8, body.Pose);
        Assert.Equal(7, body.FrameTime);
        int probes = 0, scans = 0;
        var input = Room with
        {
            Terrain = (position, movement, airborne) =>
            {
                probes++;
                if (probes == 1)
                {
                    Assert.False(airborne);
                    Assert.Equal(fraction + (464, 282), position);
                    return new(position - (0, 2), 4);
                }
                Assert.True(airborne);
                Assert.Equal(body.Velocity, movement);
                return new(position + (1, 0), 2);
            }
        };
        for (int i = 0; i < 62 + 21 + 20 + 66 + 9; i++)
            body.Step(input, () => { scans++; return null; });
        Assert.Equal(Phase.Jump, body.Phase);
        Assert.Equal(1, probes);
        Assert.Equal(9, scans);
        Assert.False(body.Airborne);
        body.Step(input, () =>
        {
            Assert.Equal(2, probes);
            Assert.True(body.Airborne);
            Assert.Equal(461, body.Origin.X.Floor());
            Assert.Equal(0, body.Velocity.X.Floor());
            return VoltCatfishContact.ResolveHit(body.Receiver, 0x17);
        });
        Assert.Equal(29, body.Health);
        Assert.Equal(Phase.StunStart, body.Phase);
        Assert.Equal(42, body.Pose);
        Assert.Equal(0x21, body.HitSound);
        body.Step(Room);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        Assert.Equal(180, body.FlashTime);
        Assert.Equal(0, body.HitSound);
        body.Step(Room with { Terrain = (position, _, airborne) => new(position, 4) });
        Assert.False(body.Airborne);
        Assert.Equal(60, body.Timer);
        body.Step(Room);
        Assert.Equal(59, body.Timer);
    }

    private static VoltCatfishControl AtFirstLanding()
    {
        var body = new VoltCatfishControl();
        Tick(body, 2 + 61);
        body.Step(Room with { FloorY = 280 });
        Tick(body, 21 + 20 + 66);
        Assert.Equal(Phase.JumpStart, body.Phase);
        body.Step(Room);
        Assert.Equal(new Vector(-2, -6), body.Velocity);
        Tick(body, 7);
        Assert.Equal(new Vector(464, 280), body.Origin);
        body.Step(Room);
        Assert.Equal(new Vector(-2, FixedSingle.FromSubpixels(-1472)), body.Velocity);
        Assert.Equal(new Vector(462, FixedSingle.FromSubpixels(280 * 256 - 1472)), body.Origin);
        Assert.Equal(Phase.Jump, body.Phase);
        Tick(body, 46);
        body.Step(Room with { FloorY = 280 });
        Assert.True(body.LandingEffects);
        Assert.Equal(new Vector(368, 280), body.Origin);
        Assert.Equal(new Vector(-2, -3), body.Velocity);
        Assert.Equal(6, body.Animation);
        return body;
    }

    private static VoltCatfishControl AfterBounce(bool volley = false, int playerX = 320)
    {
        var body = AtFirstLanding();
        Tick(body, 23);
        body.Step(Room with { FloorY = 280 });
        Assert.Equal(new Vector(320, 280), body.Origin);
        Assert.Equal(Phase.JumpLanding, body.Phase);
        Tick(body, 7);
        Assert.Equal(Phase.JumpLanding, body.Phase);
        body.Step(Room with { RandomBit = volley, PlayerX = playerX });
        Assert.Equal(0, body.Animation);
        return body;
    }

    [Fact]
    public void SideContactStopsHorizontalMotionAndGroundTakesPriorityAtTheCorner()
    {
        var body = AtFirstLanding();
        body.Step(Room with { WallX = 367 });
        Assert.False(body.LandingEffects);
        Assert.Equal(0, body.Velocity.X.Floor());
        Assert.Equal(367, body.Origin.X.Floor());
        body.Step(Room with { WallX = 366, FloorY = 278 });
        Assert.True(body.LandingEffects);
        Assert.Equal(Phase.JumpLanding, body.Phase);
        Assert.Equal(366, body.Origin.X.Floor());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void SingleShotConsumesTheMarkerEvenWhenAllocationFails(byte slots)
    {
        var body = AfterBounce();
        Assert.Equal(Phase.SingleStart, body.Phase);
        Tick(body, 8);
        Assert.Equal(Shot.None, body.Projectile);
        body.Step(Room with { FreeProjectileSlots = slots });
        Assert.Equal(Shot.Single, body.Projectile);
        Assert.Equal((int) slots, body.ProjectileCount);
        Tick(body, 3);
        Assert.Equal(Shot.None, body.Projectile);
        Assert.Equal(8, body.Animation);
        body.Step(Room);
        Assert.Equal(Phase.IdleStart, body.Phase);
    }

    [Fact]
    public void LandingDrawsOnceAndEmptyVolleyKeepsTheCueWithoutRepeatingIt()
    {
        var body = AtFirstLanding();
        Tick(body, 23);
        int draws = 0;
        bool Draw() { draws++; return true; }
        body.Step(Room with { FloorY = 280 }, nextRandom: Draw);
        for (int i = 0; i < 7; i++)
            body.Step(Room, nextRandom: Draw);
        Assert.Equal(0, draws);
        Assert.Equal(0, body.Pose);
        body.Step(Room, nextRandom: Draw);
        Assert.Equal(Phase.VolleyStart, body.Phase);
        for (int i = 0; i < 8; i++)
            body.Step(Room, nextRandom: Draw);
        Assert.Equal(1, draws);
        Assert.Equal(17, body.Pose);
        Assert.Equal(0, body.Sound);
        body.Step(Room with { Damage = 1 });
        Assert.Equal(0x3C, body.Sound);
        Assert.Equal(0x21, body.HitSound);
        Assert.Equal(0, body.ProjectileCount);
        for (int i = 0; i < 6; i++)
        {
            body.Step(Room with { FreeProjectileSlots = 3 });
            Assert.Equal(0, body.Sound);
            Assert.Equal(Shot.None, body.Projectile);
        }
        Assert.Equal(Phase.WaitForSecond, body.Phase);
    }

    [Fact]
    public void VolleyRequiresFacingInwardAndWaitsForChildAcknowledgements()
    {
        var wrongSide = AfterBounce(true);
        wrongSide.Step(Room with { PlayerX = 319 });
        Assert.Equal(Phase.JumpStart, wrongSide.Phase);

        var body = AfterBounce(true);
        Tick(body, 8);
        Assert.Equal(9, body.Animation);
        body.Step(Room with { FreeProjectileSlots = 2 });
        Assert.Equal(Shot.FirstVolley, body.Projectile);
        Assert.Equal(2, body.ProjectileCount);
        Assert.Equal(2, body.ProjectileIndex(0));
        Assert.Equal(1, body.ProjectileIndex(1));
        Tick(body, 6);
        Assert.Equal(Phase.WaitForSecond, body.Phase);
        Assert.Equal(Shot.None, body.Projectile);
        body.Step(Room with { Signals = VoltCatfishSignal.First });
        Tick(body, 7);
        body.Step(Room with { FreeProjectileSlots = 3 });
        Assert.Equal(Shot.SecondVolley, body.Projectile);
        Assert.Equal(0x3D, body.Sound);
        Assert.Equal(0, body.ProjectileIndex(2));
        Tick(body, 4);
        Assert.Equal(Phase.WaitForPull, body.Phase);
        body.Step(Room with { Signals = VoltCatfishSignal.Second });
        Assert.Equal(18, body.Pose);
        Tick(body, 9);
        Assert.Equal(19, body.Pose);
        Tick(body, 30);
        Assert.Equal(34, body.Pose);
        Tick(body, 2);
        Assert.Equal(19, body.Pose);
        body.Step(Room with { PlayerX = 321 });
        Assert.Equal(-1, body.PlayerDeltaX);
        body.Step(Room with { PlayerX = 321, PullBlocked = true });
        Assert.Equal(0, body.PlayerDeltaX);
        body.Step(Room with { Signals = VoltCatfishSignal.Finish, FreeProjectileSlots = 3 });
        Assert.Equal(Shot.Finisher, body.Projectile);
        Assert.Equal(0x3E, body.Sound);
        Assert.Equal(35, body.Pose);
        Assert.Equal(2, body.ProjectileCount);
        Tick(body, 23);
        Assert.Equal(Phase.FinishVolley, body.Phase);
        body.Step(Room);
        Assert.Equal(Phase.IdleStart, body.Phase);
    }

    [Fact]
    public void SaveDuringTheFirstVolleyPreservesAnEarlyChildSignalAndTheNextRelease()
    {
        var body = AfterBounce(true);
        Tick(body, 8);
        body.Step(Room with { FreeProjectileSlots = 3 });
        body.Step(Room with { Signals = VoltCatfishSignal.First });
        var restored = BossSnapshot.Restore(body);
        for (int i = 0; i < 14; i++)
        {
            var input = Room with { FreeProjectileSlots = 3 };
            body.Step(input);
            restored.Step(input);
            Assert.Equal(body.Phase, restored.Phase);
            Assert.Equal(body.AnimationAge, restored.AnimationAge);
            Assert.Equal(body.Pose, restored.Pose);
            Assert.Equal(body.FrameTime, restored.FrameTime);
            Assert.Equal(body.Sound, restored.Sound);
            Assert.Equal(body.Origin, restored.Origin);
            Assert.Equal(body.Velocity, restored.Velocity);
            Assert.Equal(body.Projectile, restored.Projectile);
            Assert.Equal(body.ProjectileCount, restored.ProjectileCount);
        }
        Assert.Equal(Shot.SecondVolley, restored.Projectile);
        Assert.Equal(3, restored.ProjectileCount);
    }

    private static VoltCatfishControl AfterIdle(byte damage, byte playerState = 0)
    {
        var body = AfterBounce();
        Tick(body, 13);
        body.Step(Room with { Damage = damage });
        Assert.Equal(60, body.Timer);
        Tick(body, 60);
        Assert.Equal(Phase.Idle, body.Phase);
        Assert.Equal(0, body.Timer);
        body.Step(Room with { PlayerState = playerState });
        return body;
    }

    [Fact]
    public void IdleDecidesOnUnderflowAndLowHealthUsesTheCenterJumpThenEightPulseGroups()
    {
        Assert.Equal(Phase.JumpStart, AfterIdle(16).Phase);
        Assert.Equal(Phase.IdleStart, AfterIdle(17, 0x74).Phase);
        var body = AfterIdle(17);
        Assert.Equal(Phase.ChargeStart, body.Phase);
        body.Step(Room);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(320), -7), body.Velocity);
        Tick(body, 5);
        Assert.Equal(new Vector(320, 280), body.Origin);
        bool probed = false;
        body.Step(Room with
        {
            Terrain = (position, velocity, airborne) =>
            {
                Assert.True(airborne);
                Assert.Equal(new Vector(320, 280) + velocity, position);
                probed = true;
                return new(position);
            }
        });
        Assert.True(probed);
        Assert.Equal(Phase.ChargeJump, body.Phase);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(321 * 256 + 64),
            FixedSingle.FromSubpixels(273 * 256 + 64)), body.Origin);
        Tick(body, 28);
        Assert.Equal(4, body.Animation);
        body.Step(Room);
        Assert.Equal(5, body.Animation);
        Tick(body, 25);
        body.Step(Room with { FloorY = 280 });
        Assert.Equal(Phase.ChargeLanding, body.Phase);
        Tick(body, 8);
        Assert.True(body.ChargeEffect);
        Assert.Equal(0x74, body.Sound);
        Tick(body, 19);
        Assert.Equal(0x16, body.Receiver);
        body.Step(Room);
        Assert.Equal(0x0D, body.Receiver);
        Assert.Equal(0x70, body.Sound);
        Tick(body, 71);
        Assert.Equal(Shot.None, body.Projectile);
        body.Step(Room with { FreeProjectileSlots = 1 });
        Assert.Equal(Shot.ChargePair, body.Projectile);
        Assert.Equal(1, body.ProjectileCount);
        Assert.Equal(0, body.ProjectileIndex(0));
        Tick(body, 20);
        Assert.Equal(Phase.Pulsing, body.Phase);
        Assert.Equal(0x71, body.Sound);
        Assert.Equal(40, body.Pose);
        for (int group = 0; group < 8; group++)
        {
            for (int remaining = 39; remaining >= 0; remaining--)
            {
                body.Step(Room with { FreeProjectileSlots = 1 });
                Assert.Equal(0, body.Sound);
                Assert.Equal(remaining is 32 or 16 or 0 ? Shot.Pulse : Shot.None, body.Projectile);
            }
            Assert.Equal(Phase.Pulsing, body.Phase);
            body.Step(Room);
            Assert.Equal(0x48, body.Sound);
        }
        Assert.Equal(Phase.DashStart, body.Phase);
        body.Step(Room);
        Assert.Equal(6, body.ContactDamage);
        Assert.Equal(-3, body.Velocity.X.Floor());
        Vector dashOrigin = body.Origin;
        body.Step(Room);
        Assert.Equal(dashOrigin + (-3, 0), body.Origin);
        var beforeWall = BossSnapshot.Restore(body);
        beforeWall.Step(Room with
        {
            Terrain = (position, movement, airborne) =>
            {
                Assert.False(airborne);
                Assert.Equal(new Vector(-3, 0), movement);
                Assert.Equal(dashOrigin + (-6, 0), position);
                return new(position + (1, 0), 2);
            }
        }, () =>
        {
            Assert.Equal(Phase.IdleStart, beforeWall.Phase);
            Assert.Equal(0x16, beforeWall.Receiver);
            Assert.Equal(dashOrigin + (-5, 0), beforeWall.Origin);
            return VoltCatfishContact.ResolveHit(beforeWall.Receiver, 0x17);
        });
        Assert.Equal(12, beforeWall.Health);
        Assert.Equal(Phase.StunStart, beforeWall.Phase);
        body.Step(Room with { WallX = 376 });
        Assert.Equal(Phase.IdleStart, body.Phase);
        Assert.Equal(0x16, body.Receiver);
        Assert.Equal(2, body.ContactDamage);
    }

    [Fact]
    public void DeflectedWeaknessStunsAndLethalDamageHandsOffAfterTheAction()
    {
        var body = AfterBounce();
        body.Step(Room with { Weakness = true, Deflected = true });
        Assert.Equal(30, body.Health);
        Assert.Equal(Phase.StunStart, body.Phase);
        Assert.Equal(16, body.Animation);
        Assert.Equal(1, body.Receiver);
        body.Step(Room);
        Tick(body, 59);
        Assert.Equal(Phase.Stunned, body.Phase);
        body.Step(Room);
        Assert.Equal(Phase.IdleStart, body.Phase);
        Tick(body, 120);
        Assert.Equal(0x16, body.Receiver);
        body.Step(Room with { Damage = 30 });
        Assert.Equal(Phase.Defeated, body.Phase);
        Assert.Equal(0, body.Health);
        Assert.Equal(16, body.Animation);
    }
}
