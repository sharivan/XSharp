using XSharp.Bosses.X3;
using Xunit;
using Vector = XSharp.Math.Fixed.Geometry.Vector;

namespace XSharp.Tests;

public sealed class X3CrushCrawfishControlTests
{
    private static readonly CrushCrawfishInput Room = new(new Vector(512, 256), new Vector(600, 400))
    {
        PlayerGrounded = true,
        FloorY = 409
    };

    private static void Run(CrushCrawfishControl body, CrushCrawfishInput input, int updates)
    {
        for (int i = 0; i < updates; i++)
            body.Advance(input);
    }

    private static CrushCrawfishControl EnterFight()
    {
        var body = new CrushCrawfishControl((540, 250));
        Run(body, Room, 2 + 62 + 74 + 1 + 66);
        Assert.Equal(2, body.Mode);
        Assert.Equal(32, body.Health);
        return body;
    }

    private static CrushCrawfishControl ReachWait()
    {
        var body = EnterFight();
        Run(body, Room, 10);
        body.Advance(Room with { WallX = 702 });
        Assert.Equal(8, body.State);
        Assert.Equal(40, body.Timer);
        Assert.Equal(new Vector(702, 409), body.Origin);
        return body;
    }

    [Fact]
    public void RoomGateDropAnimationAndLastHealthPulseHaveSeparateBoundaries()
    {
        var body = new CrushCrawfishControl((540, 250));
        body.Advance(Room);
        Assert.Equal(2, body.State);
        Assert.Equal(0x5B, body.EntryCommand);
        body.Advance(Room with { RoomBusy = true });
        body.Advance(Room with { PlayerGrounded = false });
        Assert.Equal(new Vector(540, 250), body.Origin);
        Assert.Equal(0, body.Health);
        body.Advance(Room);
        Assert.Equal(new Vector(704, 224), body.Origin);
        Assert.True(body.FacingRight);
        Assert.Equal(new Vector(0, 3), body.Velocity);
        Assert.Equal(0x17, body.Receiver);
        Assert.Equal(4, body.State);
        Assert.Equal(2, body.Step);
        Assert.Equal(254, body.AnimationTicks);

        Run(body, Room, 61);
        Assert.Equal(new Vector(704, 407), body.Origin);
        Assert.Equal(2, body.Step);
        body.Advance(Room);
        Assert.Equal(new Vector(704, 409), body.Origin);
        Assert.Equal(4, body.Step);
        Assert.Equal(0, body.Selector);
        Run(body, Room, 73);
        Assert.Equal(4, body.Selector);
        Assert.Equal(6, body.Pose);
        Assert.Equal(0, body.Marker);
        body.Advance(Room);
        Assert.Equal(7, body.Pose);
        Assert.Equal(0x80, body.Marker);
        Assert.Equal(6, body.Step);
        body.Advance(Room);
        Assert.Equal(8, body.Step);
        Assert.Equal(2, body.Timer);
        body.Advance(Room);
        Assert.Equal(0, body.Health);
        body.Advance(Room);
        Assert.Equal(1, body.Health);
        Assert.Equal(0x15, body.SoundCommand);
        Run(body, Room, 62);
        Assert.Equal(32, body.Health);
        Assert.Equal(0, body.Mode);
        body.Advance(Room);
        Assert.Equal(0, body.SoundCommand);
        Assert.Equal(0, body.Mode);
        body.Advance(Room);
        Assert.Equal(2, body.Mode);
        Assert.Equal(0, body.State);
        Assert.Equal(30, body.Timer);
        Assert.False(body.FacingRight);
    }

    [Fact]
    public void FirstDashUsesTheEdgeTurnAndOnlyMovesOnTwentyNineUpdates()
    {
        var body = EnterFight();
        var right = Room with { Player = new Vector(760, 400) };
        Run(body, right, 9);
        Assert.False(body.FacingRight);
        Assert.Equal(new Vector(-3, 3), body.Velocity);
        Assert.Equal(0, body.Marker);
        body.Advance(right);
        Assert.Equal(0x80, body.Marker);
        Assert.Equal(30, body.Timer);
        Assert.Equal(new Vector(704, 409), body.Origin);
        Run(body, right, 29);
        Assert.Equal(1, body.Timer);
        Assert.Equal(new Vector(617, 409), body.Origin);
        body.Advance(right);
        Assert.Equal(8, body.State);
        Assert.Equal(40, body.Timer);
        Assert.Equal(new Vector(617, 409), body.Origin);
        Assert.Equal(0, body.Selector);
    }

    [Theory]
    [InlineData(7, false)]
    [InlineData(8, true)]
    public void GrabChecksTheEscapeCountOnlyAtTheWindowEnd(int presses, bool escapes)
    {
        var body = EnterFight();
        Run(body, Room, 10);
        body.Advance(Room with { PlayerOverlap = true, WallX = 702 });
        Assert.True(body.GrabStarted);
        Assert.Equal(4, body.Step);
        Assert.Equal(191, body.Timer);
        Assert.Equal(1, body.ContactDamage);
        var mash = Room with { EscapeInput = true };
        body.Advance(mash);
        Assert.True(body.HoldPlayer);
        Assert.Equal(new Vector(655, 401), body.HeldPlayerOrigin);
        Run(body, mash, presses - 1);
        Run(body, Room, 29 - presses);
        Assert.False(body.ReleasePlayer);
        body.Advance(Room);
        Assert.Equal(escapes, body.ReleasePlayer);
        Assert.Equal(escapes ? 8 : 0, body.State);
        Assert.Equal(escapes ? 90 : 161, body.Timer);
        Assert.Equal(escapes ? 4 : 1, body.ContactDamage);
        if (!escapes)
        {
            body.Advance(Room);
            Assert.True(body.HurtHeldPlayer);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void HighPlayerAlternatesClawAndTwoShotsAndPoolFailureDoesNotSuppressCues(bool slotFree)
    {
        var body = ReachWait();
        var high = Room with { Player = new Vector(600, 399), ProjectileSlotFree = slotFree };
        Run(body, high, 40);
        Assert.Equal(8, body.State);
        Assert.Equal(0, body.Timer);
        body.Advance(high);
        Assert.Equal(4, body.State);
        Assert.False(body.RandomUsed);
        Run(body, high, 15);
        Assert.Equal(0xC0, body.Marker);
        Assert.Equal(CrushCrawfishProjectile.None, body.ProjectileRequest);
        body.Advance(high);
        Assert.Equal(CrushCrawfishProjectile.Claw, body.ProjectileRequest);
        Assert.Equal(slotFree, body.ProjectileCreated);
        Assert.Equal(0x70, body.SoundCommand);
        Assert.False(body.ClawAttached);
        Assert.Equal(6, body.Selector);
        body.Advance(high);
        Assert.Equal(4, body.State);
        Assert.Equal(CrushCrawfishProjectile.None, body.ProjectileRequest);
        if (!slotFree)
            return;

        body.Advance(high with { ClawReturned = true });
        Assert.Equal(8, body.State);
        Assert.Equal(30, body.Timer);
        Run(body, high, 31);
        Assert.Equal(6, body.State);
        for (int i = 0; i < 2; i++)
        {
            // The second volley already selected and clocked its first pose on cooldown expiry.
            Run(body, high, i == 0 ? 15 : 14);
            Assert.Equal(11, body.Selector);
            Assert.Equal(0x40, body.Marker);
            Assert.Equal(CrushCrawfishProjectile.None, body.ProjectileRequest);
            body.Advance(high);
            Assert.Equal(CrushCrawfishProjectile.Volley, body.ProjectileRequest);
            Assert.Equal(0x72, body.SoundCommand);
            Run(body, high, 4);
            Assert.Equal(0x80, body.Marker);
            body.Advance(high);
            Assert.Equal(30, body.Timer);
            Run(body, high, 30);
        }
        Assert.Equal(8, body.State);
        Assert.Equal(0, body.Timer);
    }

    [Theory]
    [InlineData(16, 1, false, 0)]
    [InlineData(15, 0, true, 0)]
    [InlineData(15, 1, true, 2)]
    public void LowHealthChoiceAtPlayerY90CanReverseAndRequestAContactShot(
        int health, int roll, bool consumesRandom, int expectedState)
    {
        var body = ReachWait();
        body.Advance(Room with { AcceptedDamage = (byte) (32 - health) });
        Run(body, Room, 39);
        Assert.Equal(0, body.Timer);
        body.Advance(Room with { RandomValue = (ushort) roll });
        Assert.Equal(consumesRandom, body.RandomUsed);
        Assert.Equal(expectedState, body.State);
        if (expectedState != 2)
            return;

        Run(body, Room, 10);
        Assert.Equal(0, body.Step);
        Run(body, Room, 15);
        Assert.Equal(0xC0, body.Marker);
        Assert.Equal(new Vector(-5, 3), body.Velocity);
        body.Advance(Room with { PlayerOverlap = true });
        Assert.Equal(new Vector(697, 409), body.Origin);
        Assert.Equal(CrushCrawfishProjectile.Contact, body.ProjectileRequest);
        Assert.Equal(Room.Player, body.ProjectileOrigin);
        Assert.Equal(120, body.Timer);
    }

    [Fact]
    public void LethalHitStartsDefeatAfterTheCurrentStateHandler()
    {
        var body = EnterFight();
        Run(body, Room, 10);
        body.Advance(Room with { AcceptedDamage = 32 });
        Assert.Equal(new Vector(701, 409), body.Origin);
        Assert.Equal(0, body.Health);
        Assert.Equal(4, body.Mode);
        Assert.Equal(12, body.Selector);
        Assert.Equal(0, body.Step);
        body.Advance(Room);
        Assert.Equal(60, body.Timer);
        Run(body, Room, 60);
        Assert.False(body.RequestDefeatEffect);
        body.Advance(Room);
        Assert.True(body.RequestDefeatEffect);
        body.Advance(Room with { DefeatEffectComplete = true });
        Assert.False(body.Removed);
        body.Advance(Room);
        Assert.True(body.Removed);
    }

    [Theory]
    [InlineData(0x09, 10)]
    [InlineData(0x12, 12)]
    public void StaggerBranchesDifferByOneUpdateAtTimerExpiry(int weapon, int state)
    {
        var body = EnterFight();
        body.Advance(Room with { AcceptedDamage = 1, WeaponId = (byte) weapon });
        Assert.Equal(state, body.State);
        Assert.Equal(12, body.Selector);
        Assert.Equal(1, body.Receiver);
        Run(body, Room, 59);
        Assert.Equal(1, body.Timer);
        Assert.Equal(state, body.State);
        body.Advance(Room);
        if (state == 10)
        {
            Assert.Equal(0, body.Timer);
            Assert.Equal(10, body.State);
            body.Advance(Room);
        }
        Assert.Equal(8, body.State);
        Assert.Equal(10, body.Timer);
        Assert.Equal(90, body.HitCooldown);
        Assert.Equal(0x17, body.Receiver);
    }

    [Fact]
    public void StageSixTerrainRunsAfterMovementAndBeforeTheWeaponPass()
    {
        var map = X3BossTerrainFixture.Arena("06");
        var body = new CrushCrawfishControl((6176, 1664));
        var room = new CrushCrawfishInput((6144, 1536), (6224, 1680))
        {
            PlayerGrounded = true,
            Terrain = (position, velocity) => CrushCrawfishTerrain.ResolveBody(position, velocity, map)
        };
        Run(body, room, 2 + 65);
        Assert.Equal(new Vector(6336, 1699), body.Origin);
        Assert.Equal(2, body.Step);
        body.Advance(room);
        Assert.Equal(new Vector(6336, 1703), body.Origin);
        Assert.Equal(4, body.Step);
        Assert.Equal(1, body.AnimationAge);
        Run(body, room, 74 + 1 + 66 + 10);
        Assert.Equal(10, body.AnimationAge);
        int order = 0;
        body.Advance(room with
        {
            FrameCounter = 12,
            Overlap = position =>
            {
                Assert.Equal(0, order++);
                Assert.Equal(new Vector(6333, 1703), position);
                return false;
            },
            Terrain = (position, velocity) =>
            {
                Assert.Equal(1, order++);
                Assert.Equal(new Vector(6333, 1703), position);
                Assert.Equal(new Vector(-3, 3), velocity);
                // Inject a side correction so the three probes see distinct positions.
                return new((6334, 1703), 6);
            }
        }, () =>
        {
            Assert.Equal(2, order++);
            Assert.Equal(new Vector(6334, 1703), body.Origin);
            Assert.Equal(8, body.State);
            return CrushCrawfishContact.ResolveHit(body.Receiver, 0);
        });
        Assert.Equal(3, order);
        Assert.Equal(31, body.Health);
        Assert.True(body.DashEffect);
        Assert.Equal(new Vector(6357, 1727), body.DashEffectOrigin);
        Assert.True(body.DamageAccepted);
        Assert.Equal(0x21, body.HitSound);
        body.Advance(room);
        Assert.False(body.DashEffect);
        Assert.False(body.DamageAccepted);
        Assert.Equal(0, body.HitSound);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CaptureRestoresEscapeProgressAndInterruptsWithoutAStaleHold(bool named)
    {
        var body = EnterFight();
        Run(body, Room, 10);
        body.Advance(Room with
        {
            FrameCounter = 3,
            Overlap = position => position == new Vector(701, 409),
            Terrain = (_, _) => throw new InvalidOperationException("A grab precedes wall probing.")
        });
        Assert.True(body.GrabStarted);
        Assert.False(body.DashEffect);
        Run(body, Room with { EscapeInput = true }, 7);
        var copy = BossSnapshot.Restore(body, named);
        Assert.Equal(body.AnimationAge, copy.AnimationAge);
        copy.Advance(Room with { EscapeInput = true });
        Run(copy, Room, 22);
        Assert.True(copy.ReleasePlayer);
        Assert.Equal(8, copy.State);
        Assert.Equal(4, copy.ContactDamage);

        body.Advance(Room with { AcceptedDamage = 3, WeaponId = 0x09 });
        Assert.True(body.ReleasePlayer);
        Assert.Equal(10, body.State);
        Assert.Equal(1, body.AnimationAge);
        body.Advance(Room);
        Assert.False(body.HoldPlayer);
        Assert.False(body.ReleasePlayer);
    }

    [Fact]
    public void SameTickLethalGrabReleasesAndDefeatNeverPollsCombatServices()
    {
        var body = EnterFight();
        Run(body, Room, 10);
        body.Advance(Room with { PlayerOverlap = true, AcceptedDamage = 32 });
        Assert.True(body.GrabStarted);
        Assert.True(body.ReleasePlayer);
        Assert.True(body.DamageAccepted);
        Assert.Equal(0, body.HitSound);
        Assert.Equal(4, body.Mode);
        Assert.Equal(1, body.AnimationAge);
        body.Advance(Room, () => throw new InvalidOperationException(), () => throw new InvalidOperationException());
        Assert.False(body.ReleasePlayer);
        Assert.False(body.GrabStarted);
        Assert.Equal(1, body.AnimationAge);
        Assert.Equal(60, body.Timer);
    }

    [Fact]
    public void RecoveryRestoresTheReceiverBeforeWeaponsAndOnlyDrawsOnTheLowHealthDecision()
    {
        var body = EnterFight();
        body.Advance(Room with { AcceptedDamage = 17, WeaponId = 0x12 });
        Run(body, Room, 58);
        body.Advance(Room, () =>
        {
            Assert.Equal(1, body.Receiver);
            return CrushCrawfishContact.ResolveHit(body.Receiver, 4);
        });
        Assert.False(body.DamageAccepted);
        Assert.Equal(15, body.Health);
        body.Advance(Room, () =>
        {
            Assert.Equal(0x17, body.Receiver);
            Assert.Equal(90, body.HitCooldown);
            return CrushCrawfishContact.ResolveHit(body.Receiver, 0x09);
        });
        Assert.Equal(12, body.Health);
        Assert.True(body.DamageAccepted);
        Assert.Equal(0, body.HitSound);
        Assert.Equal(8, body.State);
        int draws = 0;
        for (int i = 0; i < 10; i++)
            body.Advance(Room, nextRandom: () => ++draws == 1);
        Assert.Equal(0, draws);
        body.Advance(Room, nextRandom: () => ++draws == 1);
        Assert.Equal(1, draws);
        Assert.Equal(2, body.State);
        Run(body, Room, 10 + 15);
        body.Advance(Room with { FrameCounter = 8 });
        Assert.Equal(new Vector(699, 409), body.Origin);
        Assert.True(body.DashEffect);
        Assert.Equal(new Vector(715, 433), body.DashEffectOrigin);
    }

    [Fact]
    public void RematchSelectionAndPlayerGatePrecedeTheEntryCommand()
    {
        var other = new CrushCrawfishControl((0, 0));
        other.Advance(Room with { Gauntlet = true });
        Assert.True(other.Removed);
        Assert.Equal(0, other.EntryCommand);
        var selected = new CrushCrawfishControl((0, 0));
        var rematch = Room with { Gauntlet = true, SelectedForRematch = true };
        selected.Advance(rematch with { PlayerState = 1 });
        Assert.Equal(0, selected.State);
        selected.Advance(rematch with { RequestMusic = true });
        Assert.Equal(2, selected.State);
        Assert.Equal(0x5B, selected.EntryCommand);
        Assert.Equal(0x27, selected.MusicCommand);
    }
}
