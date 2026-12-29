using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void EarthCommanderAllocatesRotorThenIndividualArcsInProjectileOrder(int free)
    {
        Prepare(typeof(EarthCommander));
        engine.Camera.SetOrigin((128, 112), false);
        var pool = EnableX3ProjectileSlots(free);
        var body = (EarthCommander) Spawn(typeof(EarthCommander));
        CompleteSpawns();
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        if (free == 0)
            Assert.Empty(engine.Entities.OfType<EarthCommanderRotor>());
        else
        {
            var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
            Assert.Equal(-92 - free, rotor.ControllerPriority);
            TickEarthCommander(rotor);
            Assert.False(rotor.Visible);
            Assert.Equal(new Vector(100.25, 100.75), rotor.Origin);
            TickEarthCommander(body);
            TickEarthCommander(rotor);
            Assert.True(rotor.Visible);
            Assert.Equal(4, rotor.CurrentAnimation.CurrentFrame);
            Assert.Equal(new Vector(100.25, 99.75), rotor.Origin);
            TickEarthCommander(rotor);
            Assert.Equal(5, rotor.CurrentAnimation.CurrentFrame);
        }
        TickEarthCommander(body, free == 0 ? 9 : 8);
        Assert.Equal(2, (int) body.ContactDamage);
        Assert.Equal(0x13, Assert.Single(cues).Command);
        CompleteSpawns();
        Assert.False(pool.HasFree);
        var arcs = engine.Entities.OfType<EarthCommanderArc>().OrderBy(a => a.ControllerPriority).ToArray();
        Assert.Equal(System.Math.Max(0, free - 1), arcs.Length);
        for (int i = 0; i < arcs.Length; i++)
        {
            var arc = arcs[i];
            Assert.Equal(-91 - free + i, arc.ControllerPriority);
            Assert.Equal(i == 0, arc.Mirrored);
            TickEarthCommander(arc);
            Assert.False(arc.Visible);
            Assert.Equal(new Vector(100.25, 92.75), arc.Origin);
            for (int pass = 1; pass <= 7; pass++)
            {
                TickEarthCommander(arc);
                Assert.Equal(body.Origin + body.Velocity, arc.Origin);
                Assert.Equal(13 + pass / 2, arc.CurrentAnimation.CurrentFrame);
                Assert.True(arc.Visible);
                Assert.False(arc.MarkedToRemove);
            }
            TickEarthCommander(arc);
            Assert.True(arc.MarkedToRemove);
        }
        Assert.Equal(arcs.Length, pool.FreeCount);
    }

    [Fact]
    public void EarthCommanderUsesPreviousSubmissionForContactsAndReversesRotatingArcsOnFirstUpdate()
    {
        Prepare(typeof(EarthCommander));
        engine.Camera.SetOrigin((128, 112), false);
        var pool = EnableX3ProjectileSlots(5);
        var body = (EarthCommander) Spawn(typeof(EarthCommander));
        CompleteSpawns();
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        Assert.False(rotor.CheckTouchingEntities);
        TickEarthCommander(rotor);
        Assert.False(rotor.CheckTouchingEntities);
        TickEarthCommander(rotor);
        Assert.True(rotor.CheckTouchingEntities);
        TickEarthCommander(body, 9);
        CompleteSpawns();
        var regular = engine.Entities.OfType<EarthCommanderArc>().ToArray();
        Assert.Equal(2, regular.Length);
        foreach (var arc in regular)
        {
            TickEarthCommander(arc, 2);
            Assert.True(arc.CheckTouchingEntities);
        }
        rotor.Break();
        TickEarthCommander(body);
        CompleteSpawns();
        Assert.False(pool.HasFree);
        foreach (var arc in regular)
        {
            TickEarthCommander(arc);
            Assert.True(arc.Visible);
            Assert.False(arc.CheckTouchingEntities);
            TickEarthCommander(arc);
            Assert.True(arc.MarkedToRemove);
        }
        var sparks = engine.Entities.OfType<EarthCommanderArc>().Where(a => a.Rotating).ToArray();
        Assert.Equal(2, sparks.Length);
        foreach (var spark in sparks)
        {
            TickEarthCommander(spark);
            Assert.False(spark.CheckTouchingEntities);
            Assert.Equal(!spark.Mirrored, spark.Direction == body.Direction);
            TickEarthCommander(spark);
            Assert.True(spark.CheckTouchingEntities);
            Assert.Equal(spark.Mirrored, spark.Direction == body.Direction);
            Assert.Equal(!spark.Mirrored, spark.UpsideDown);
            body.Direction = body.Direction == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;
            TickEarthCommander(spark);
            Assert.Equal(spark.Mirrored, spark.Direction == body.Direction);
            body.Direction = body.Direction == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;
        }
    }

    [Fact]
    public void EarthCommanderRotorLossKeepsItsRecordThroughTheExplosionAndLimitsTheSparkPair()
    {
        Prepare(typeof(EarthCommander));
        PrepareVictoroidEffects();
        engine.Camera.SetOrigin((128, 112), false);
        var pool = EnableX3ProjectileSlots(2);
        var body = (EarthCommander) Spawn(typeof(EarthCommander));
        CompleteSpawns();
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        TickEarthCommander(rotor, 2);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        rotor.Break();
        Assert.False(rotor.Visible);
        Assert.Empty(cues);
        TickEarthCommander(body);
        Assert.Equal(3, (int) body.ContactDamage);
        Assert.Equal(9, body.CurrentAnimation.CurrentFrame);
        var spark = Assert.Single(engine.Entities.OfType<EarthCommanderArc>());
        Assert.True(spark.Rotating && spark.Mirrored);
        Assert.Equal(0x13, Assert.Single(cues).Command);
        CompleteSpawns();
        TickEarthCommander(rotor);
        Assert.Equal(0x23, cues.Last().Command);
        Assert.False(pool.HasFree);
        TickEarthCommander(rotor);
        Assert.Equal(1, pool.FreeCount);
        TickEarthCommander(spark);
        Assert.False(spark.Visible);
        TickEarthCommander(spark, 5);
        Assert.Equal(28, spark.CurrentAnimation.CurrentFrame);
        body.Kill();
        TickEarthCommander(spark);
        Assert.False(spark.Visible);
        Assert.Equal(1, pool.FreeCount);
        TickEarthCommander(spark);
        Assert.Equal(2, pool.FreeCount);
    }

    [Theory]
    [InlineData(-32, true)]
    [InlineData(-33, false)]
    [InlineData(287, true)]
    [InlineData(288, false)]
    public void EarthCommanderRotorLeavesTheSubmissionWindowSilently(int x, bool present)
    {
        Prepare(typeof(EarthCommander));
        engine.Camera.SetOrigin((384, 480), false);
        var pool = EnableX3ProjectileSlots(1);
        var body = (EarthCommander) Spawn(typeof(EarthCommander));
        body.Origin = (engine.Camera.Left + x, engine.Camera.Top + 100);
        CompleteSpawns();
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        TickEarthCommander(body);
        TickEarthCommander(rotor, 2);
        Assert.Equal(present, rotor.Visible);
        Assert.False(pool.HasFree);
        TickEarthCommander(rotor);
        Assert.Equal(present ? 0 : 1, pool.FreeCount);
        Assert.Empty(cues);
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(3, 9)]
    [InlineData(8, 0)]
    [InlineData(12, 2)]
    [InlineData(21, 4)]
    [InlineData(38, 1)]
    public void EarthCommanderRotorSelectsReceiver03WithoutApplyingSpecialBytesAsDamage(byte column, int damage)
    {
        Prepare(typeof(EarthCommander));
        Spawn(typeof(EarthCommander));
        CompleteSpawns();
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        Assert.Equal((FixedSingle) damage, rotor.ResolvePersistentWeaponDamage(
            new Receiver02Shot(XSharp.Engine.Content.OriginalGame.X3, column, true), 1));
        Assert.Equal((FixedSingle) 1, rotor.ResolvePersistentWeaponDamage(
            new Receiver02Shot(XSharp.Engine.Content.OriginalGame.X2, column, true), 1));
    }

    private EarthCommander SpawnEarthCommanderForContact()
    {
        Prepare(typeof(EarthCommander));
        engine.Camera.SetOrigin((128, 112), false);
        EnableX3ProjectileSlots(5);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var body = (EarthCommander)Spawn(typeof(EarthCommander));
        CompleteSpawns();
        PrepareVictoroidEffects();
        return body;
    }

    [Fact]
    public void EarthCommanderContactChecksOneShotBeforeThePlayerAndDefersTheBlast()
    {
        var body = SpawnEarthCommanderForContact();
        var player = CreateX3ContactTarget();
        player.Origin = body.Origin;
        var later = ArmNotorProbe(body.Origin, 3);
        var first = ArmNotorProbe(body.Origin);
        Assert.True(engine.X3WeaponPool().Pool.TryAllocateAt(first.Index, 0, out _));
        TickEarthCommander(body);
        Assert.Empty(player.Contacts);
        Assert.Equal(0, first.Hits);
        TickEarthCommander(body);
        Assert.Equal(1, first.Hits);
        Assert.Equal(0, later.Hits);
        Assert.Equal(2, body.Health.Floor());
        Assert.Equal(2, Assert.Single(player.Contacts));
        player.Contacts.Clear();
        first.Kill();
        TickEarthCommander(body);
        Assert.Equal(1, later.Hits);
        Assert.Empty(player.Contacts);
        Assert.Empty(engine.Entities.OfType<X3ShatterPiece>());
        var seed = engine.RNG.Value;
        TickEarthCommander(body);
        Assert.False(body.Visible);
        Assert.False(body.MarkedToRemove);
        Assert.Equal(4, engine.Entities.OfType<X3ShatterPiece>().Count());
        Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
        TickEarthCommander(body);
        Assert.True(body.MarkedToRemove);
        Assert.Equal(seed, engine.RNG.Value);
        Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
    }

    [Theory]
    [InlineData(287, true)]
    [InlineData(288, true)]
    [InlineData(319, true)]
    [InlineData(320, false)]
    public void EarthCommanderContactRotorTestsRangeBeforeShotsAndSubmissionAfter(int edge, bool hit)
    {
        var body = SpawnEarthCommanderForContact();
        CreateX3ContactTarget().Origin = (180, 100);
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        TickEarthCommander(body);
        TickEarthCommander(rotor);
        var shot = ArmNotorProbe(rotor.Origin - (0, 12), 2);
        TickEarthCommander(rotor);
        Assert.Equal(0, shot.Hits);
        rotor.Origin = engine.WorldCameraLeftTop + (edge, 100);
        shot.Origin = rotor.Origin - (0, 12);
        TickEarthCommander(rotor);
        Assert.Equal(hit ? 1 : 0, shot.Hits);
        TickEarthCommander(body);
        Assert.Equal(3, body.ContactDamage.Floor());
        TickEarthCommander(rotor);
        Assert.Equal(!hit, rotor.MarkedToRemove);
        Assert.Equal(hit ? 2 : 0, engine.Entities.OfType<X3ShatterPiece>().Count());
        Assert.Equal(hit ? 1 : 0, engine.Entities.OfType<X3SmallExplosionEffect>().Count());
        TickEarthCommander(rotor);
        Assert.True(rotor.MarkedToRemove);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EarthCommanderContactDrillStopsOnlyTheStruckReceiver(bool propeller)
    {
        var body = SpawnEarthCommanderForContact();
        CreateX3ContactTarget().Origin = (180, 100);
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        TickEarthCommander(body);
        TickEarthCommander(rotor, 2);
        EarthCommanderSprite target = propeller ? rotor : body;
        var shot = ArmNotorProbe(target.Origin - (0, propeller ? 12 : 0), 0x0E);
        TickEarthCommander(target);
        Assert.Equal(1, shot.Hits);
        Assert.Equal(propeller ? 10 : 3, target.Health.Floor());
        var age = target.ControllerAge;
        var receiver = Assert.IsAssignableFrom<IX3WeaponTarget>(target);
        for (int i = 0; i < 17; i++)
        {
            Assert.False(receiver.ActiveForTargeting);
            TickEarthCommander(target);
            Assert.Equal(age, target.ControllerAge);
        }
        Assert.True(receiver.ActiveForTargeting);
        TickEarthCommander(target);
        Assert.Equal(age + 1, target.ControllerAge);
    }

    [Fact]
    public void EarthCommanderContactArcsUsePriorSubmissionIncludingLastProjection()
    {
        var body = SpawnEarthCommanderForContact();
        TickEarthCommander(body, 9);
        CompleteSpawns();
        var player = CreateX3ContactTarget();
        player.Origin = body.Origin;
        var arc = engine.Entities.OfType<EarthCommanderArc>().First();
        TickEarthCommander(arc, 2);
        Assert.Empty(player.Contacts);
        for (int pass = 2; pass <= 7; pass++)
        {
            TickEarthCommander(arc);
            Assert.Equal(3, Assert.Single(player.Contacts));
            player.Contacts.Clear();
        }
        TickEarthCommander(arc);
        Assert.True(arc.MarkedToRemove);
        Assert.Empty(player.Contacts);
    }

    [Fact]
    public void EarthCommanderContactSparkBoxesFollowTheVariantAcrossPoseChanges()
    {
        var body = SpawnEarthCommanderForContact();
        TickEarthCommander(body);
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        TickEarthCommander(rotor, 2);
        rotor.Break();
        TickEarthCommander(body);
        CompleteSpawns();
        var sparks = engine.Entities.OfType<EarthCommanderArc>().ToArray();
        Assert.Equal(2, sparks.Length);
        foreach (var spark in sparks)
        {
            TickEarthCommander(spark);
            for (int pass = 1; pass <= 24; pass++)
            {
                body.Direction = pass % 2 == 0 ? Direction.RIGHT : Direction.LEFT;
                TickEarthCommander(spark);
                var box = spark.Hitbox;
                int width = spark.Mirrored ? 32 : 24;
                Assert.Equal((FixedSingle)width, box.Width);
                Assert.Equal((FixedSingle)(spark.Mirrored ? 12 : 24), box.Height);
                Assert.Equal(spark.Origin.Y - (spark.Mirrored ? 6 : 24), box.Top);
                Assert.Equal(spark.Origin.X, spark.Direction == Direction.LEFT ? box.Left : box.Right);
            }
        }
    }

    private static void TickEarthCommander(Sprite actor, int count = 1)
    {
        for (int tick = 0; tick < count; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Fact]
    public void EarthCommanderLiftsItsRotorAndProjectsOneMirroredPairEveryTwentyFourTicks()
    {
        Prepare(typeof(EarthCommander));
        engine.Camera.SetOrigin((128, 112), false);
        var actor = (EarthCommander) Spawn(typeof(EarthCommander));
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        rotor.NotifySpawn();
        rotor.PostSpawn();
        Assert.Equal(12, (int) rotor.Health);
        Assert.Equal(0, (int) rotor.ContactDamage);
        Assert.Equal(4, rotor.CurrentAnimation.CurrentFrame);
        Assert.False(actor.UsesGenericController);
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;

        TickEarthCommander(actor, 5);
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
        TickEarthCommander(actor);
        Assert.Equal(1, actor.CurrentAnimation.CurrentFrame);
        TickEarthCommander(actor, 2);
        TickEarthCommander(rotor, 2);
        Assert.Equal(5, rotor.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(100, 93.5), actor.Origin);
        Assert.Equal(actor.Origin, rotor.Origin);
        Assert.Equal(new Vector(0, -0.8125), actor.Velocity);
        Assert.Empty(engine.Entities.OfType<EarthCommanderArc>());
        Assert.Empty(sounds);

        TickEarthCommander(actor);
        Assert.Equal(0x13, Assert.Single(sounds).Command);
        var arcs = engine.Entities.OfType<EarthCommanderArc>().ToArray();
        Assert.Equal(2, arcs.Length);
        foreach (var arc in arcs)
        {
            arc.NotifySpawn();
            arc.PostSpawn();
            Assert.Same(actor, arc.Owner.Target);
            Assert.Equal(13, arc.CurrentAnimation.CurrentFrame);
            Assert.Equal(3, (int) arc.ContactDamage);
        }
        Assert.NotEqual(arcs[0].Direction, arcs[1].Direction);
        for (int age = 1; age <= 7; age++)
        {
            TickEarthCommander(actor);
            foreach (var arc in arcs)
            {
                TickEarthCommander(arc);
                Assert.Equal(age == 7, arc.MarkedToRemove);
                if (age == 7) continue;
                Assert.Equal(actor.Origin + actor.Velocity, arc.Origin);
                Assert.Equal(13 + age / 2, arc.CurrentAnimation.CurrentFrame);
            }
        }
        TickEarthCommander(actor, 16);
        Assert.Single(sounds);
        TickEarthCommander(actor);
        Assert.Equal(2, sounds.Count);
    }

    [Fact]
    public void EarthCommanderStreamedInitializationYieldsToTheEarlierCrablasterVolley()
    {
        // Tornado Fang, X3 USA, $0DD8. Translate the body by (1996, 1004).
        Prepare(typeof(EarthCommander));
        engine.Camera.SetOrigin((128, 112), false);
        var pool = EnableX3ProjectileSlots(7); // $1318 belongs to the first rotor.
        Target().Origin = (71.9921875, 100);
        var body = engine.Entities.Create<EarthCommander>(new
        {
            Origin = new Vector(100, 100),
            SpawnOnCameraColumn = true
        }).Target;
        var record = new byte[64];
        record[0] = 1;
        record[10] = 6;
        Assert.True(CameraEventSpawner.X3EnemySlots.TryRestoreUntilDeath(body, 0x0DD8, record));
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        CompleteSpawns();
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        Assert.Equal(0x1358, rotor.CameraEventSlotAddress);

        TickEarthCommander(body); // 1355. $07:99AF creates the rotor, then returns.
        Assert.Equal(new Vector(100, 100), body.Origin);
        Assert.Equal(new Vector(0, -0.8125), body.Velocity);
        Assert.Equal(0, body.ControllerAge);
        Assert.False(body.Submitted);
        TickEarthCommander(body, 8); // 1363. The timer has just reached zero.
        Assert.Equal(new Vector(100, 93.5), body.Origin);
        Assert.Empty(engine.Entities.OfType<EarthCommanderArc>());

        // $0D58 is dispatched earlier on 1364 and claims two spark slots.
        Assert.True(pool.TryAllocate(3000, out var left));
        Assert.True(pool.TryAllocate(3001, out var right));
        Assert.Equal(0x1398, left.Address);
        Assert.Equal(0x13D8, right.Address);
        TickEarthCommander(body);
        Assert.Equal(new Vector(100, 92.6875), body.Origin);
        var arcs = engine.Entities.OfType<EarthCommanderArc>().OrderBy(a => a.CameraEventSlotAddress).ToArray();
        Assert.Equal(2, arcs.Length);
        Assert.Equal(0x1418, arcs[0].CameraEventSlotAddress);
        Assert.Equal(0x1458, arcs[1].CameraEventSlotAddress);
    }

    [Fact]
    public void EarthCommanderFirstSweepUsesTheUpperTurnAndFlooredPlayerDistance()
    {
        // Tornado Fang, $0D98, 1367..1370. At 1368 X is 2000.83984375
        // and the commander is at 2000. Equal integer X selects vector $18.
        Prepare(typeof(EarthCommander));
        engine.Camera.SetOrigin((128, 112), false);
        Target().Origin = (100.83984375, 100);
        var actor = (EarthCommander)Spawn(typeof(EarthCommander));
        TickEarthCommander(actor, 57);
        Assert.Equal(new Vector(100, 53.6875), actor.Origin);
        TickEarthCommander(actor);
        Assert.Equal(new Vector(100, 52.875), actor.Origin);
        Assert.Equal(new Vector(0, 0.8125), actor.Velocity);
        TickEarthCommander(actor);
        Assert.Equal(new Vector(100, 53.6875), actor.Origin);
        Assert.Equal(new Vector(-2, 0), actor.Velocity);
        TickEarthCommander(actor);
        Assert.Equal(new Vector(98, 53.6875), actor.Origin);
    }

    [Theory]
    [InlineData(-65, 0)]
    [InlineData(-64, -2)]
    [InlineData(63, 2)]
    [InlineData(64, 0)]
    public void EarthCommanderMatchesAsymmetricTurnAndSweepGates(int distance, int speed)
    {
        Prepare(typeof(EarthCommander));
        engine.Camera.SetOrigin((128, 112), false);
        Target().Origin = (100 + distance, 100);
        var actor = (EarthCommander) Spawn(typeof(EarthCommander));
        // $07:9C9D subtracts the integer Y after movement. Starting at 100
        // with a step of 208/256, tick 58 already reaches integer Y = 52.
        TickEarthCommander(actor, 57);
        Assert.Equal(new Vector(100, 53.6875), actor.Origin);
        Assert.Equal(new Vector(0, -0.8125), actor.Velocity);
        TickEarthCommander(actor);
        Assert.Equal(new Vector(100, 52.875), actor.Origin);
        Assert.Equal(new Vector(0, 0.8125), actor.Velocity);
        // $07:9A19 checks the incoming native speed, before reversal.
        TickEarthCommander(actor);
        Assert.Equal(new Vector(100, 53.6875), actor.Origin);
        Assert.Equal(new Vector(speed, speed == 0 ? 0.8125 : 0), actor.Velocity);
        TickEarthCommander(actor, 7);
        Assert.Equal((FixedSingle) (100 + 7 * speed), actor.Origin.X);
        if (speed != 0)
        {
            Assert.Equal(FixedSingle.FromSubpixels(System.Math.Sign(speed) * 501), actor.Velocity.X);
            Assert.Equal(FixedSingle.FromSubpixels(99), actor.Velocity.Y);
        }
    }

    [Fact]
    public void EarthCommanderLowerTurnDoesNotStartASweepEvenWhenThePlayerMovesInRange()
    {
        Prepare(typeof(EarthCommander));
        engine.Camera.SetOrigin((128, 112), false);
        var player = Target();
        player.Origin = (164, 100); // Outside the upper turn's half-open interval.
        var actor = (EarthCommander)Spawn(typeof(EarthCommander));
        TickEarthCommander(actor, 58);
        player.Origin = (100, 100);
        // The opposite edge includes -48. Reverse at integer Y = 149.
        TickEarthCommander(actor, 118);
        Assert.Equal(new Vector(100, 148.75), actor.Origin);
        Assert.Equal(new Vector(0, 0.8125), actor.Velocity);
        TickEarthCommander(actor);
        Assert.Equal(new Vector(100, 149.5625), actor.Origin);
        Assert.Equal(new Vector(0, -0.8125), actor.Velocity);
        TickEarthCommander(actor);
        Assert.Equal(new Vector(100, 148.75), actor.Origin);
        Assert.Equal(new Vector(0, -0.8125), actor.Velocity);
    }

    [Fact]
    public void EarthCommanderRotorLossEnablesTheFallingSparkPairAndCancelsFlightArcs()
    {
        Prepare(typeof(EarthCommander));
        Floor();
        PrepareEnemyExplosion();
        Target();
        var actor = (EarthCommander) Spawn(typeof(EarthCommander));
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        rotor.NotifySpawn();
        rotor.PostSpawn();
        TickEarthCommander(actor, 9);
        var first = engine.Entities.OfType<EarthCommanderArc>().ToArray();
        Assert.Equal(2, first.Length);
        foreach (var arc in first)
        {
            arc.NotifySpawn();
            arc.PostSpawn();
        }
        actor.SmallHealthDropOdd = actor.SmallAmmoDropOdd = 0;
        actor.NothingDropOdd = 100;
        rotor.Break();
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        TickEarthCommander(actor);
        Assert.Equal(3, (int) actor.ContactDamage);
        Assert.Equal(9, actor.CurrentAnimation.CurrentFrame);
        Assert.Equal(0x13, Assert.Single(sounds).Command);
        foreach (var arc in first)
        {
            TickEarthCommander(arc);
            Assert.True(arc.MarkedToRemove);
        }
        var sparks = engine.Entities.OfType<EarthCommanderArc>().Where(arc => arc.Rotating).ToArray();
        Assert.Equal(2, sparks.Length);
        foreach (var spark in sparks)
        {
            spark.NotifySpawn();
            spark.PostSpawn();
            Assert.Equal(21, spark.CurrentAnimation.CurrentFrame);
            TickEarthCommander(spark, 5);
            Assert.Equal(28, spark.CurrentAnimation.CurrentFrame);
        }
        Assert.NotEqual(sparks[0].UpsideDown, sparks[1].UpsideDown);
        TickEarthCommander(actor);
        Assert.Equal(new Vector(0, -0.5625), actor.Velocity);
        for (int tick = 0; tick < 50 && actor.Velocity.X == 0; tick++)
            TickEarthCommander(actor);
        Assert.Equal((FixedSingle) 0.125, actor.Velocity.X);
        TickEarthCommander(actor, 79);
        Assert.False(actor.MarkedToRemove);
        TickEarthCommander(actor);
        Assert.True(actor.MarkedToRemove);
        foreach (var spark in sparks)
        {
            TickEarthCommander(spark);
            Assert.True(spark.MarkedToRemove);
        }
    }
}
