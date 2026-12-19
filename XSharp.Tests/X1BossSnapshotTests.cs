using XSharp.Bosses.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1BossSnapshotTests
{
    [Fact]
    public void ArmoredArmadilloResumesRicochetThroughLandingAndTheFirstVolleyShot()
    {
        var boss = new ArmoredArmadilloControl();
        var room = new ArmoredArmadilloInput(100, 120, 150);
        var floor = room with { Contacts = ArmoredArmadilloContacts.Floor };

        void Run(int count, ArmoredArmadilloInput input)
        {
            for (int i = 0; i < count; i++)
                boss.Step(input);
        }

        Run(60, room);
        Run(2, floor);
        Run(25 + 60, room);
        Run(32, room with { OddGameplayTick = true });
        Run(10 + 1 + 42, room);
        Run(2, floor);
        boss.Step(room with { Contacts = ArmoredArmadilloContacts.Wall, DecisionRoll = 6 });
        Assert.Equal(ArmoredArmadilloState.Ricochet, boss.State);
        Assert.Equal((-0x43B, 0x43B), (boss.VelocityX, boss.VelocityY));

        var copy = BossSnapshot.Restore(boss);
        CheckState();

        // This controller returns 8.8 deltas. The host owns each trajectory and supplies pixel coordinates.
        var position = (X: room.X << 8, Y: room.Y << 8);
        var restoredPosition = position;

        void CheckState()
        {
            Assert.Equal((boss.State, boss.VelocityX, boss.VelocityY, boss.Facing, boss.RoundBounds, boss.Ball),
                (copy.State, copy.VelocityX, copy.VelocityY, copy.Facing, copy.RoundBounds, copy.Ball));
            Assert.Equal((boss.Health, boss.Delay, boss.Selector, boss.PoseAge, boss.ShotsLeft),
                (copy.Health, copy.Delay, copy.Selector, copy.PoseAge, copy.ShotsLeft));
        }

        ArmoredArmadilloResult Resume(ArmoredArmadilloContacts contacts = ArmoredArmadilloContacts.None)
        {
            var expected = boss.Step(room with { X = position.X >> 8, Y = position.Y >> 8, Contacts = contacts });
            var actual = copy.Step(room with { X = restoredPosition.X >> 8, Y = restoredPosition.Y >> 8, Contacts = contacts });
            Assert.Equal(expected, actual);
            position = (position.X + expected.MoveX, position.Y - expected.MoveY);
            restoredPosition = (restoredPosition.X + actual.MoveX, restoredPosition.Y - actual.MoveY);
            Assert.Equal(position, restoredPosition);
            CheckState();
            for (int i = 0; i < expected.ShotCount; i++)
                Assert.Equal(expected.Shot(i), actual.Shot(i));
            return actual;
        }

        Resume();
        Resume(ArmoredArmadilloContacts.Ceiling);
        Resume();
        Assert.True(Resume(ArmoredArmadilloContacts.Floor).UsedDecisionRoll);
        Resume(ArmoredArmadilloContacts.Floor);
        Assert.Equal(ArmoredArmadilloState.Land, copy.State);
        for (int i = 0; i < 25 + 1 + 30 + 1 + 23; i++)
            Assert.False(Resume().Fired);
        var shot = Resume();
        Assert.Equal(ArmoredArmadilloState.Volley, copy.State);
        Assert.Equal(1, shot.ShotCount);
        Assert.Equal(((position.X >> 8) + 15, (position.Y >> 8) - 14), (shot.Shot(0).X >> 8, shot.Shot(0).Y >> 8));
    }

    [Fact]
    public void BoomerKuwangerRestoresTheThrowAndThePendingHornAcrossSeparateSlotUpdates()
    {
        var boss = new BoomerKuwangerControl(1200, 24);
        var room = new KuwangerInput(1100, 128, 1024);

        void Run(int count, KuwangerInput input)
        {
            for (int i = 0; i < count; i++)
                boss.Advance(input, () => 0);
        }

        Run(60 + 1 + 28 + 45 + 28 + 48, room);
        Run(32, room with { OddFrame = true });
        Run(30 + 1 + 6 + 8 + 20, room);
        Assert.Equal(KuwangerPhase.StartThrow, boss.Phase);
        Run(1 + 33, room);
        Assert.Equal(KuwangerPhase.Throw, boss.Phase);
        var copy = BossSnapshot.Restore(boss);

        void CheckState()
        {
            Assert.Equal((boss.Phase, boss.X, boss.Y, boss.Horizontal, boss.Upward, boss.Timer),
                (copy.Phase, copy.X, copy.Y, copy.Horizontal, copy.Upward, copy.Timer));
            Assert.Equal((boss.Health, boss.FacingRight, boss.Animation, boss.AnimationAge, boss.HornAway),
                (copy.Health, copy.FacingRight, copy.Animation, copy.AnimationAge, copy.HornAway));
            Assert.Equal((boss.HornX, boss.HornY, boss.HornHorizontal, boss.HornUpward, boss.Outbound, boss.Heading),
                (copy.HornX, copy.HornY, copy.HornHorizontal, copy.HornUpward, copy.Outbound, copy.Heading));
        }

        CheckState();
        int draws = 0, restoredDraws = 0;
        for (int tick = 1; tick <= 50; tick++)
        {
            var expected = boss.Advance(room, () => { draws++; return 0; });
            var actual = copy.Advance(room, () => { restoredDraws++; return 0; });
            Assert.Equal(draws, restoredDraws);
            Assert.Equal(expected, actual);
            Assert.Equal(tick switch
            {
                5 => KuwangerEvent.SpawnHorn,
                40 => KuwangerEvent.RequestTrail,
                _ => KuwangerEvent.None
            }, actual);
            CheckState();

            // Save after allocation but before the first projectile update has selected its heading.
            if (tick == 5)
                copy = BossSnapshot.Restore(copy);
            boss.AdvanceHorn(room.PlayerX, room.PlayerY);
            copy.AdvanceHorn(room.PlayerX, room.PlayerY);
            CheckState();
            if (tick == 45)
                Assert.Equal((1040 << 8, 0, (byte) 24), (copy.HornX, copy.Outbound, copy.Heading));
        }
        Assert.Equal(1, draws);
        Assert.True(copy.X < 1200);
        Assert.NotEqual((byte) 24, copy.Heading);
    }

    [Fact]
    public void SparkMandrillResumesMidLeapAndDischargesAfterRecovery()
    {
        var boss = new SparkMandrillControl(SparkMandrillEncounter.FortressRefight, 100 << 8, 150 << 8);
        var room = new SparkMandrillInput(164);
        var end = room with { AfterAdvance = 0x80 };
        var floor = room with { Terrain = new(Floor: true, CorrectedY: 160 << 8) };

        void Run(int count, SparkMandrillInput input)
        {
            for (int i = 0; i < count; i++)
                boss.Advance(input);
        }

        Run(60, room);
        boss.Advance(room with { AfterAdvance = 1 });
        boss.Advance(end);
        boss.Advance(floor);
        Run(2, end);
        Run(32, room with { OddFrame = true });
        Run(29, room);
        boss.Advance(room with { RandomSample = 3 });
        boss.Advance(room);
        boss.Advance(end);
        Run(7, room);
        Assert.Equal(SparkMandrillState.LeapFlight, boss.State);
        Assert.True(boss.Airborne);
        var copy = BossSnapshot.Restore(boss);

        void CheckState()
        {
            Assert.Equal((boss.X, boss.Y, boss.VelocityX, boss.VelocityY, boss.FacingRight, boss.Airborne),
                (copy.X, copy.Y, copy.VelocityX, copy.VelocityY, copy.FacingRight, copy.Airborne));
            Assert.Equal((boss.Encounter, boss.State, boss.Action, boss.Timer, boss.Animation, boss.Health),
                (copy.Encounter, copy.State, copy.Action, copy.Timer, copy.Animation, copy.Health));
        }

        SparkMandrillStep Resume(SparkMandrillInput input)
        {
            var expected = boss.Advance(input);
            var actual = copy.Advance(input);
            Assert.Equal(expected, actual);
            CheckState();
            return actual;
        }

        CheckState();
        for (int i = 7; i < 55; i++)
            Resume(room);
        Assert.True(copy.VelocityY < 0);
        Assert.Equal(30, Resume(floor).VerticalShake);
        Assert.Equal((156 << 8, 160 << 8), (copy.X, copy.Y));
        Resume(end);
        for (int i = 0; i < 31; i++)
            Assert.False(Resume(room).UsedRandom);
        Assert.True(Resume(room with { RandomSample = 16 }).UsedRandom);
        Resume(room);
        var marker = room with { AfterAdvance = 1, FreeProjectileSlots = 2 };
        var release = Resume(marker);
        Assert.Equal((2, 182, 184), (release.SparkCount, release.SparkOriginX, release.SparkOriginY));
        Assert.Equal(0, Resume(marker).SparkCount);
    }

    [Fact]
    public void StormEaglePreservesWindEffectTimingAndFractionalPositionThroughEggRelease()
    {
        var boss = new StormEagleControl();
        var room = new StormEagleInput(new Vector(400, 230), new Vector(256, 128));
        boss.Initialize(false, new Vector(0.25, 0.5));

        void Run(int count)
        {
            for (int i = 0; i < count; i++)
                boss.Advance(room, () => 0);
        }

        Run(60 + 1 + 99);
        boss.Advance(room, () => 0, position => position);
        Run(47 + 63 + 30 + 1 + 109);
        Assert.Equal(StormEaglePhase.Wind, boss.Phase);
        Assert.Equal(11, boss.Timer);
        var copy = BossSnapshot.Restore(boss);

        void CheckState()
        {
            Assert.Equal((boss.Origin, boss.StoredVelocity, boss.FacesRight, boss.Airborne),
                (copy.Origin, copy.StoredVelocity, copy.FacesRight, copy.Airborne));
            Assert.Equal((boss.Phase, boss.Attack, boss.Timer, boss.Selector, boss.PoseTick, boss.Health),
                (copy.Phase, copy.Attack, copy.Timer, copy.Selector, copy.PoseTick, copy.Health));
        }

        StormEagleStep Resume()
        {
            var expected = boss.Advance(room, () => 0);
            var actual = copy.Advance(room, () => 0);
            Assert.Equal(expected, actual);
            CheckState();
            return actual;
        }

        CheckState();
        for (int tick = 110; tick <= 120; tick++)
        {
            var wind = Resume();
            Assert.Equal(-2, wind.PlayerShiftX);
            Assert.Equal(tick % 3 == 0 ? StormEagleEmission.WindEffect : StormEagleEmission.None, wind.Request);
        }
        Assert.Equal(StormEaglePhase.WindRest, copy.Phase);
        for (int i = 0; i < 40 + 1 + 90 + 77; i++)
            Assert.Equal(StormEagleEmission.None, Resume().Request);
        Assert.Equal(StormEaglePhase.EggRelease, copy.Phase);
        Assert.Equal(new Vector(464.25, 138.5), copy.Origin);
        var egg = Resume();
        Assert.Equal(StormEagleEmission.Egg, egg.Request);
        Assert.Equal(new Vector(446, 132), egg.RequestOrigin);
        Assert.Equal(StormEagleEmission.None, Resume().Request);
    }
}
