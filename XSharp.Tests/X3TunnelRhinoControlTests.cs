using XSharp.Bosses.X3;
using XSharp.Math.Fixed;
using XSharp.Tools.Enemies;
using Xunit;
using Vector = XSharp.Math.Fixed.Geometry.Vector;
using static XSharp.Bosses.X3.TunnelRhinoControl;

namespace XSharp.Tests;

public class X3TunnelRhinoControlTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supplied X3 image.";
        }
    }

    [SourceFact]
    public void BothDrillHandlersSubmitAfterContactsAndBeforeAnimation()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        foreach (int scan in new[] { 0x08ABEF, 0x08AD51 })
        {
            Assert.Equal(0x04CB74, rom.Number(scan + 1, 3));
            Assert.Equal(0x04CB31, rom.Number(scan + 7, 3));
            Assert.Equal(0x02D636, rom.Number(scan + 11, 3));
            Assert.Equal(0x04B94A, rom.Number(scan + 15, 3));
        }
        Assert.Equal(0x1E5D, rom.Number(0x02D63C, 2));
        Assert.Equal(0x1E60, rom.Number(0x02D64B, 2));
        int padX = rom.Number(0x02D640, 2), padY = rom.Number(0x02D64F, 2);
        int width = rom.Number(0x02D643, 2), height = rom.Number(0x02D652, 2);
        for (int i = 0; i <= ushort.MaxValue; i++)
        {
            Assert.Equal(unchecked((ushort)(i + padX)) < width,
                X3ProjectileWindow.Contains((i, 0), Vector.NULL_VECTOR));
            Assert.Equal(unchecked((ushort)(i + padY)) < height,
                X3ProjectileWindow.Contains((0, i), Vector.NULL_VECTOR));
        }
    }

    [Fact]
    public void SubmissionUsesTheLastScrollIncludingThePulseAndFloorsEachWordSeparately()
    {
        Vector camera = (5888.75, 256.75);
        Assert.True(X3ProjectileWindow.Contains((5856, 224), camera));
        Assert.False(X3ProjectileWindow.Contains((5856, 224), camera + (2, 0)));
        Assert.False(X3ProjectileWindow.Contains((5856, 224), camera + (0, 3)));
        Assert.False(X3ProjectileWindow.Contains((6176, 512), camera));
        Assert.True(X3ProjectileWindow.Contains((6176, 512), camera + (2, 3)));
        Assert.True(X3ProjectileWindow.Contains((6175.75, 511.75), camera));
    }

    [SourceFact]
    public void RushRotatesOnlyVisibleColorsAndFinishesOneTickAfterTheLastComponent()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var row = new TunnelRhinoPalette();
        int maxDistance = 0;
        for (int i = 0; i < 16; i++)
            Assert.Equal(rom.Number(0x0CE628 + 2 * i, 2), row[i]);
        Assert.False(row.Advance(Phase.RushStart));
        Assert.Equal(rom.Number(0x0CE628, 2), row[0]);
        for (int i = 1; i < 16; i++)
        {
            int source = rom.Number(0x0CE628 + 2 * (i == 1 ? 15 : i - 1), 2);
            int goal = rom.Number(0x0CE628 + 2 * i, 2);
            Assert.Equal(source, row[i]);
            for (int shift = 0; shift <= 10; shift += 5)
                maxDistance = System.Math.Max(maxDistance, System.Math.Abs(((goal >> shift) & 31) - ((source >> shift) & 31)));
        }
        for (int i = 0; i < maxDistance; i++) Assert.True(row.Advance(Phase.RushEnd));
        Assert.False(row.Advance(Phase.RushEnd));
        for (int i = 0; i < 16; i++)
            Assert.Equal(rom.Number(0x0CE628 + 2 * i, 2), row[i]);
    }

    [SourceFact]
    public void BodyAndDrillScriptsMatchEveryPoseDurationThroughTheFirstEndMarker()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        const int table = 0x3FB8D8;
        for (int selector = 0; selector < 16; selector++)
        {
            int script = table + rom.Number(table + 2 * selector, 2);
            int age = 0;
            for (int address = script; ; address += 3)
            {
                int duration = rom.Number(address);
                int flags = rom.Number(address + 1);
                int pose = rom.Number(address + 2);
                int start = age;
                for (int tick = 0; tick < duration; tick++)
                {
                    Assert.Equal(start + tick, age);
                    Assert.Equal(pose, GetFrame(selector, age));
                    age = AdvanceSelector(selector, age);
                }
                if ((flags & 0x80) == 0)
                    continue;
                // Selector 1 transitions on the first marked step, before the duplicate.
                if (selector != 1)
                {
                    int target = address + 3 + unchecked((short)rom.Number(address + 3, 2));
                    Assert.Equal(target == script ? 0 : start, age);
                }
                break;
            }
        }
    }

    [Theory]
    [InlineData(0, 255, 0, 0)]
    [InlineData(1, 20, 14, 5)]
    [InlineData(2, 12, 0, 9)]
    [InlineData(3, 8, 0, 9)]
    [InlineData(4, 20, 14, 0)]
    [InlineData(5, 83, 0, 0)]
    [InlineData(6, 34, 0, 24)]
    [InlineData(7, 62, 0, 0)]
    [InlineData(8, 255, 0, 1)]
    [InlineData(9, 255, 0, 25)]
    [InlineData(10, 255, 0, 25)]
    [InlineData(11, 331, 76, 11)]
    [InlineData(12, 9, 0, 28)]
    [InlineData(13, 9, 0, 31)]
    [InlineData(14, 9, 0, 34)]
    [InlineData(15, 6, 0, 36)]
    public void AnimationAdvancesThroughTheLastPoseThenLoopsOrHolds(int selector, int duration, int restart, int last)
    {
        int age = 0;
        for (int i = 0; i < duration - 1; i++)
            Assert.Equal(i + 1, age = AdvanceSelector(selector, age));
        Assert.Equal(last, GetFrame(selector, age));
        Assert.Equal(restart, AdvanceSelector(selector, age));
    }

    [Fact]
    public void EntrySamplesFloorAtMovedPositionAndIssuesAudioOncePerMilestone()
    {
        var body = new TunnelRhinoControl((160, 128));
        var gated = new Input { RequestMusic = true, TransitionBusy = true };
        var admitted = body.Tick(gated);
        Assert.Equal(0x5D, admitted.EntryCommand);
        Assert.Equal(0x27, admitted.Music);
        Assert.Null(body.Tick(gated).Music);
        body.Tick(new Input { PlayerGrounded = true });
        Assert.Equal(1, body.Frame);
        Advance(body, 61);
        body.Tick(new Input
        {
            Probe = point =>
            {
                Assert.Equal(new Vector(208, 154), point);
                return new Terrain(true, false, (0, -1));
            }
        });
        Assert.Equal(new Vector(208, 153), body.Origin);
        Advance(body, 21);
        Assert.Equal(1, body.SelectorAge);
        Assert.Equal(0, body.Frame);
        Advance(body, 67);
        Assert.Equal(37, body.Frame);
        Advance(body, 8);
        Assert.Equal(11, body.Frame);
        body.Tick();
        for (int i = 1; i <= 32; i++)
        {
            Assert.Empty(body.Tick(gated).Sounds);
            Assert.Equal(0x15, Assert.Single(body.Tick(gated).Sounds));
            Assert.Equal(i, body.Health);
        }
        Assert.Null(body.Tick(gated).Music);
        Assert.Equal(0x1A, body.Tick(gated).Music);
        Assert.Null(body.Tick(gated).Music);
    }

    [Fact]
    public void LiveInputsSampleRushOverlapBeforeWallAndResolveWeaponsAfterCorrection()
    {
        var body = Active();
        var hit = body.Tick(new Input { Weapon = 7, Damage = 21 });
        Assert.Equal(0x21, Assert.Single(hit.Sounds));
        Assert.Equal(25, body.Frame);
        Advance(body, 29);
        int reads = 0;
        var input = new Input
        {
            Player = (250, 153),
            NextRandom = () => ++reads,
            ResolveHit = receiver =>
            {
                Assert.Equal(0x0D, receiver);
                return default;
            }
        };
        body.Tick(input with { ResolveHit = null });
        Assert.Equal(Phase.RushStart, body.State);
        Assert.Equal(0, reads);
        body.Tick(input);
        Advance(body, 14);
        int step = 0;
        var impact = body.Tick(input with
        {
            FrameCounter = 4,
            FreeSlots = 1,
            Overlap = point =>
            {
                Assert.Equal(0, step++);
                Assert.Equal(new Vector(213, 153), point);
                return true;
            },
            Probe = point =>
            {
                Assert.Equal(1, step++);
                Assert.Equal(new Vector(213, 153), point);
                return new Terrain(false, true, (-2, 0));
            },
            ResolveHit = receiver =>
            {
                Assert.Equal(2, step++);
                Assert.Equal(0x0D, receiver);
                Assert.Equal(new Vector(211, 153), body.Origin);
                return default;
            }
        });
        Assert.Equal(3, step);
        Assert.Equal(60, impact.ShakeTicks);
        Assert.Equal(0x49, Assert.Single(impact.Sounds));
        Assert.True(impact.DashEffect);
        Assert.Equal(new Vector(213, 153), impact.DashEffectOrigin);
        Assert.Equal(input.Player, Assert.Single(impact.Drills).Origin);
        Advance(body, 60 + 13);
        body.Tick(input with { PaletteBusy = true });
        body.Tick(input with
        {
            ResolveHit = receiver =>
            {
                Assert.Equal(0x18, receiver);
                return (0, 1);
            }
        });
        Assert.Equal(10, body.Health);
        Assert.Equal(1, body.Receiver);
    }

    [Fact]
    public void ChargeCorrectsBeforeHitAndConsumesOnlyRequestedRandomBytes()
    {
        var body = Active();
        var bytes = new Queue<int>(new[] { 0, 3, 1 });
        var input = new Input { NextRandom = bytes.Dequeue, FrameCounter = 3 };
        Assert.Equal(1, body.Tick(input).RandomReads);
        Advance(body, 14);
        var impact = body.Tick(input with
        {
            Probe = point => new Terrain(false, true, (1, 0)),
            ResolveHit = receiver =>
            {
                Assert.Equal(0x18, receiver);
                Assert.Equal(new Vector(205, 153), body.Origin);
                return (0, 1);
            }
        });
        Assert.False(impact.DashEffect);
        Assert.Equal(new[] { 0x49, 0x21 }, impact.Sounds);
        Advance(body, 59);
        Assert.Equal(1, body.FlashTicks);
        body.Tick(input with
        {
            ResolveHit = receiver =>
            {
                Assert.Equal(0x18, receiver);
                return default;
            }
        });
        Advance(body, 30);
        Assert.Equal(2, body.Tick(input).RandomReads);
        Assert.Empty(bytes);
        Assert.Equal(0, body.Tick(input).RandomReads);
    }

    private static void Advance(TunnelRhinoControl body, int count)
    {
        for (int i = 0; i < count; i++)
            body.Tick();
    }

    private static TunnelRhinoControl Enter()
    {
        var body = new TunnelRhinoControl((180, 150));
        Assert.True(body.Tick().LockPlayer);
        body.Tick(new Input { PlayerGrounded = true });
        return body;
    }

    private static TunnelRhinoControl Active()
    {
        var body = Enter();
        Advance(body, 61);
        body.Tick(new Input { Ground = true, Correction = (0, -1) });
        Advance(body, 21 + 76 + 66);
        Assert.Equal(Phase.ChargeStart, body.State);
        return body;
    }

    private static void StartCharge(TunnelRhinoControl body, bool brake)
    {
        var result = body.Tick(new Input { Roll = brake ? 1 : 0 });
        Assert.Equal(1, result.RandomReads);
        Assert.Equal(Phase.Windup, body.State);
        Assert.Equal(new Vector(-4, 3), body.StoredVelocity);
        Advance(body, 13);
        Assert.True(body.EndMarker);
        Assert.Equal(Phase.Windup, body.State);
        body.Tick();
        Assert.Equal(Phase.Charge, body.State);
        Assert.Equal(2, body.Selector);
        Assert.Equal(new Vector(208, 153), body.Origin);
    }

    [Fact]
    public void RoomChecksAndFacingPrecedeCameraPlacement()
    {
        var body = new TunnelRhinoControl((180, 150));
        var rematch = new Input { Rematch = true, CorrectRoom = true, PlayerState = 1 };
        Assert.False(body.Tick(rematch).LockPlayer);
        Assert.Equal(Phase.Room, body.State);
        Assert.True(body.Tick(rematch with { PlayerState = 0 }).LockPlayer);
        body.Tick(new Input { TransitionBusy = true, PlayerGrounded = true });
        body.Tick();
        Assert.Equal(Phase.WaitForPlayer, body.State);
        Assert.Equal(new Vector(180, 150), body.Origin);
        body.Tick(new Input { Camera = (256, 96), Player = (180, 0), PlayerGrounded = true });
        Assert.Equal(Phase.Drop, body.State);
        Assert.True(body.FacingRight);
        Assert.Equal(new Vector(464, 64), body.Origin);
        Assert.Equal(new Vector(0, 3), body.StoredVelocity);
        Assert.Equal(8, body.Selector);
        Assert.Equal(0, body.Health);

        var other = new TunnelRhinoControl();
        other.Tick(new Input { Rematch = true });
        Assert.Equal(Phase.Dismissed, other.State);
    }

    [Fact]
    public void EntryProbesAfterThresholdAndFillsEverySecondUpdateIncludingFinalWait()
    {
        var body = Enter();
        Advance(body, 60);
        Assert.False(body.Tick(new Input { Ground = true }).ProbeTerrain);
        Assert.Equal(new Vector(208, 151), body.Origin);
        Assert.True(body.Tick(new Input { Ground = true, Correction = (0, -1) }).ProbeTerrain);
        Assert.Equal(Phase.Landing, body.State);
        Assert.Equal(new Vector(208, 153), body.Origin);
        Advance(body, 20);
        Assert.Equal(Phase.Landing, body.State);
        Assert.Equal(0, body.TicksLeft);
        body.Tick();
        Assert.Equal(11, body.Selector);
        Advance(body, 74);
        Assert.False(body.EndMarker);
        body.Tick();
        Assert.True(body.EndMarker);
        Assert.Equal(Phase.Display, body.State);
        body.Tick();
        Assert.Equal(Phase.Fill, body.State);
        Assert.False(body.Tick().HealthPulse);
        Assert.True(body.Tick().HealthPulse);
        Advance(body, 61);
        Assert.Equal(31, body.Health);
        Assert.True(body.Tick().HealthPulse);
        Assert.Equal(32, body.Health);
        Assert.False(body.Tick().ReleasePlayer);
        Assert.True(body.Tick().ReleasePlayer);
        Assert.Equal(Phase.ChargeStart, body.State);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ImpactRestrainsWallSlideUntilLandingOrTimeout(bool ground)
    {
        var body = Active();
        StartCharge(body, false);
        body.Tick(new Input { Wall = true });
        Assert.Equal(Phase.Impact, body.State);
        Assert.False(body.Tick(new Input { PlayerState = 0x10 }).LockPlayer);
        Assert.True(body.Tick(new Input { PlayerState = 0x12 }).LockPlayer);
        Assert.False(body.Tick(new Input { PlayerState = 0x1E }).ReleasePlayer);
        if (!ground)
            while (body.TicksLeft > 1)
                Assert.False(body.Tick(new Input { PlayerState = 0x1E }).ReleasePlayer);
        Assert.True(body.Tick(new Input { PlayerState = 0x1E, PlayerGrounded = ground }).ReleasePlayer);
        Assert.False(body.Tick().ReleasePlayer);
    }

    [Fact]
    public void WallImpactWaitsForRecoveryAndUsesTwoIndependentDecisionRolls()
    {
        var body = Active();
        StartCharge(body, false);
        body.Tick();
        Assert.Equal(new Vector(204, 153), body.Origin);
        var hit = body.Tick(new Input { Wall = true, Correction = (2, 0) });
        Assert.Equal(50, hit.ShakeTicks);
        Assert.Equal(Phase.Impact, body.State);
        Assert.Equal(new Vector(202, 153), body.Origin);
        Assert.Equal(new Vector(-4, 3), body.StoredVelocity);
        Advance(body, 59);
        Assert.Equal(1, body.TicksLeft);
        body.Tick();
        body.Tick(new Input { PlayerState = 0x74 });
        body.Tick(new Input { PlayerBusy = true });
        Assert.Equal(Phase.Wait, body.State);
        body.Tick();
        Advance(body, 29);
        Assert.Equal(Phase.Delay, body.State);
        var choose = body.Tick(new Input { Roll = 1, SecondRoll = 1 });
        Assert.Equal(2, choose.RandomReads);
        Assert.Equal(Phase.ChargeStart, body.State);
        Assert.Equal(0, body.Tick().RandomReads);
        Assert.False(body.FacingRight);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(2, 2)]
    [InlineData(3, 3)]
    public void BrakingUsesStoredQuarterPixelStepsAndCountsThreeDrillsEvenIfSlotsRunOut(int slots, int count)
    {
        var body = Active();
        StartCharge(body, true);
        Advance(body, 20);
        Assert.Equal(new Vector(128, 153), body.Origin);
        Assert.Equal(Phase.Charge, body.State);
        var brake = body.Tick(new Input { Probe = _ => throw new System.InvalidOperationException() });
        Assert.False(brake.ProbeTerrain);
        Assert.Equal(0x72, Assert.Single(brake.Sounds));
        Assert.Equal(Phase.Brake, body.State);
        Assert.Equal(new Vector(124, 153), body.Origin);
        body.Tick();
        Assert.Equal(new Vector(120, 153), body.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(-960), body.StoredVelocity.X);
        Advance(body, 15);
        Assert.Equal(new Vector(90, 153), body.Origin);
        Assert.Equal(Phase.Brake, body.State);
        body.Tick();
        Assert.Equal(Phase.SpreadStart, body.State);
        body.Tick(new Input { Player = (200, 0) });
        Advance(body, 12);
        Assert.False(body.FireMarker);
        body.Tick();
        Assert.True(body.FireMarker);
        var result = body.Tick(new Input { FreeSlots = slots });
        Assert.Equal(0x70, Assert.Single(result.Sounds));
        Assert.Equal(13, body.Frame);
        Assert.Equal(count, result.Drills.Count);
        Assert.Equal(3, body.OutstandingDrills);
        Assert.Equal(Phase.SpreadEnd, body.State);
        Assert.Empty(body.Tick(new Input { FreeSlots = 3 }).Drills);
        if (count == 0)
            return;

        var drill = result.Drills[0];
        Assert.Equal(3, drill.Number);
        Assert.Equal(new Vector(94, 153), drill.Origin);
        drill.Tick();
        drill.Tick();
        Assert.Equal(new Vector(76, 129), drill.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(-361), drill.Velocity.X);
        drill.Tick(new DrillInput { Terrain = true });
        Assert.Equal(FixedSingle.FromSubpixels(-91), drill.Velocity.X);
        Assert.Equal(FixedSingle.FromSubpixels(-90), drill.Velocity.Y);
    }

    [Fact]
    public void VolleyFiresOncePerMarkerAcrossLoopAndLineDrillRunsIndependentTimers()
    {
        var body = Active();
        StartCharge(body, false);
        body.Tick(new Input { Wall = true });
        Advance(body, 60 + 1 + 29);
        Assert.Equal(1, body.Tick().RandomReads);
        Assert.Equal(Phase.VolleyStart, body.State);
        Advance(body, 28);
        Assert.True(body.EndMarker);
        body.Tick();
        Assert.Equal(7, body.Selector);
        Advance(body, 5);
        Assert.True(body.FireMarker);
        var shot = Assert.Single(body.Tick(new Input { FreeSlots = 1 }).Drills);
        Assert.Equal(3, shot.Number);
        Assert.Empty(body.Tick(new Input { FreeSlots = 2 }).Drills);
        Advance(body, 48);
        Assert.True(body.EndMarker);
        body.Tick();
        Advance(body, 11);
        Assert.True(body.FireMarker);
        var pair = body.Tick(new Input { FreeSlots = 2 }).Drills;
        Assert.Equal(new[] { 2, 1 }, pair.Select(d => d.Number).ToArray());
        Advance(body, 50);
        Assert.Equal(Phase.ChargeStart, body.State);

        Assert.Equal(new Vector(204, 153), shot.Origin);
        shot.Tick();
        shot.Tick();
        Assert.Equal(new Vector(158, 145), shot.Origin);
        for (int i = 0; i < 159; i++)
            shot.Tick();
        Assert.Equal(15, shot.Selector);
        shot.Tick();
        Assert.Equal(12, shot.Selector);
        Assert.Equal(Vector.NULL_VECTOR, shot.Velocity);
        shot.Tick();
        Assert.Equal(FixedSingle.FromSubpixels(-64), shot.Velocity.X);
        for (int i = 0; i < 15; i++)
            shot.Tick();
        Assert.Equal(new Vector(-4, 0), shot.Velocity);
        shot.Tick(new DrillInput { Terrain = true });
        Assert.Equal(FixedSingle.FromSubpixels(-176), shot.Velocity.X);
        Assert.Equal(DrillEffect.Pulse, shot.Tick());
        Assert.Equal(DrillEffect.Release, shot.Tick(new DrillInput { Offscreen = true }));
        body.NotifyDrillRemoved();
        Assert.Equal(2, body.OutstandingDrills);
        Assert.Equal(DrillEffect.None, shot.Tick());
    }

    [Theory]
    [InlineData(6, false)]
    [InlineData(7, true)]
    [InlineData(0x10, true)]
    [InlineData(0x11, false)]
    [InlineData(0x18, true)]
    [InlineData(0x21, true)]
    public void ResolvedWeaponHitDistinguishesStaggerFromFlash(int weapon, bool stagger)
    {
        var body = Active();
        body.Tick(new Input { Damage = 1, Weapon = weapon });
        Assert.Equal(stagger ? Phase.Stagger : Phase.Windup, body.State);
        Assert.Equal(stagger ? 10 : 1, body.Selector);
        Assert.Equal(31, body.Health);
        Assert.Equal(1, body.Receiver);
        Assert.Equal(60, body.FlashTicks);
    }

    [Theory]
    [InlineData(12, Phase.VolleyStart)]
    [InlineData(11, Phase.RushStart)]
    public void LowHealthSkipsRandomChoiceAndRushEmitsPlayerCarry(int health, Phase expected)
    {
        var body = Active();
        // Resolved damage is supplied by the host. Exercise both sides of the HP branch.
        body.Tick(new Input { Damage = 32 - health, Weapon = 7 });
        Advance(body, 29);
        Assert.Equal(Phase.Stagger, body.State);
        Assert.Equal(health == 12 ? 1 : 0, body.Tick().RandomReads);
        Assert.Equal(expected, body.State);
        if (expected != Phase.RushStart)
            return;

        body.Tick(new Input { Player = (250, 153) });
        Assert.Equal(5, body.ContactDamage);
        Assert.Equal(13, body.Receiver);
        Advance(body, 14);
        Assert.Equal(Phase.Rush, body.State);
        var contact = body.Tick(new Input { OverlapsPlayer = true, Player = (220, 152), FreeSlots = 1, Wall = true });
        Assert.Equal(new Vector(213, 153), body.Origin);
        Assert.Equal(60, contact.ShakeTicks);
        var carry = Assert.Single(contact.Drills);
        carry.Tick();
        carry.Tick();
        Assert.Equal(DrillEffect.MovePlayer, carry.Tick());
        Assert.Equal(new Vector(221, FixedSingle.FromSubpixels(152 * 256 - 960)), carry.Origin);
        Assert.Equal(DrillEffect.Retire, carry.Tick(new DrillInput { Ground = true }));
        Advance(body, 60);
        Assert.Equal(Phase.RushEnd, body.State);
        Advance(body, 13);
        body.Tick(new Input { PaletteBusy = true });
        Assert.Equal(13, body.Receiver);
        body.Tick();
        Assert.Equal(24, body.Receiver);
        Assert.Equal(3, body.ContactDamage);
        Assert.Equal(Phase.Wait, body.State);
    }

    [Fact]
    public void DefeatReturnsOneHandoffAndStopsMotion()
    {
        var body = Active();
        Assert.True(body.Tick(new Input { Damage = 32 }).BeginDefeat);
        Assert.Equal(Phase.Defeated, body.State);
        Assert.Equal(10, body.Selector);
        var origin = body.Origin;
        Assert.False(body.Tick().BeginDefeat);
        Assert.Equal(origin, body.Origin);
    }
}
