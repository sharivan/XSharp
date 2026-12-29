using System.Security.Cryptography;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private HellCrusher PrepareHellCrusher(bool draw = false, int fractionX = 0, int fractionY = 0, int moves = 107)
    {
        Floor();
        Target().Origin = (30, 144);
        const string key = nameof(HellCrusher);
        PrepareFacingSprite<HellCrusher>(key, "Original", 24);
        var belt = engine.GetSpriteSheetByName(key).AddFrameSquence("Tracks");
        for (int i = 0; i < 3; i++)
            belt.AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        Get<Dictionary<string, int>>("precachedPalettesByName")[key] = 0;
        foreach (var type in new[] { typeof(X3MovieShake), typeof(HellCrusherPart),
            typeof(HellCrusherDrill), typeof(HellCrusherDebris), typeof(HellCrusherLink) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        EnableX3ProjectileSlots(0);
        ReserveCarrierRecords(0, effects: true);
        engine.Content.RegisterModule(new X3EnemiesModule());
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x30, engine, 0, (128,128), out var placed));
        var body = Assert.IsType<HellCrusher>(placed);
        var fraction = new Vector(FixedSingle.FromSubpixels(fractionX), FixedSingle.FromSubpixels(fractionY));
        body.Origin += fraction;
        body.Spawn();
        if (draw)
            engine.CompleteGameplaySpawns();
        else
        {
            body.NotifySpawn();
            body.PostSpawn();
        }
        StepGansekiCarrier(body, 5);
        Assert.Equal(HellCrusher.Phase.Waiting, body.Action);
        Assert.False(body.Visible);
        Assert.False(engine.Player.InputLocked);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!
            .SetValue(engine, new LevelResourceState(10, 0, 0));
        StepGansekiCarrier(body, 2);
        if (draw) engine.CompleteGameplaySpawns();
        Assert.Equal(HellCrusher.Phase.Breaching, body.Action);
        Assert.True(engine.Player.InputLocked);
        StepGansekiCarrier(body, 59);
        Assert.Equal(5, body.Impacts);
        StepGansekiCarrier(body);
        Assert.Equal(6, body.Impacts);
        Assert.Equal(new Vector(384, 144) + fraction, body.Origin);
        Assert.Equal(new Vector(-2.25, 0), body.Velocity);
        StepGansekiCarrier(body, moves - 1);
        Assert.Equal(HellCrusher.Phase.Entering, body.Action);
        StepGansekiCarrier(body);
        Assert.Equal(new Vector(384 - moves * 2.25, 144) + fraction, body.Origin);
        Assert.Equal(HellCrusher.Phase.Idle, body.Action);
        Assert.False(engine.Player.InputLocked);
        return body;
    }

    [Theory]
    [InlineData(0x00, 0x00, 107, 143, 0x40, 1)]
    [InlineData(0xBF, 0x01, 107, 143, 0xFF, 1)]
    [InlineData(0xC0, 0x03, 108, 141, 0xC0, 0)]
    [InlineData(0xC3, 0x2A, 108, 141, 0xC3, 0)]
    public void HellCrusherKeepsSlotFractionsAndHoldsTheLastEntryPose(
        int x, int y, int moves, int stopX, int stopFraction, int pose)
    {
        var body = PrepareHellCrusher(fractionX: x, fractionY: y, moves: moves);
        Assert.Equal(new Vector(stopX + FixedSingle.FromSubpixels(stopFraction), 144 + FixedSingle.FromSubpixels(y)), body.Origin);
        Assert.Equal(new Vector(stopX, 176), body.BasePosition);
        for (int idle = 0; idle < 60; idle++)
        {
            Assert.Equal(HellCrusher.Phase.Idle, body.Action);
            Assert.Equal((pose, 11), (body.CurrentAnimation.CurrentFrame, body.ArmPose));
            StepGansekiCarrier(body);
        }
        Assert.Equal(HellCrusher.Phase.Recover, body.Action);
    }

    [Theory]
    [InlineData(-130)]
    [InlineData(56)]
    public void HellCrusherReversesWithSeparateCabAndArmScripts(int dx)
    {
        var body = PrepareHellCrusher();
        engine.Player.Origin = body.PixelOrigin + (dx, 0);
        StepGansekiCarrier(body, 59);
        for (int visit = 1; visit <= 26; visit++)
        {
            StepGansekiCarrier(body);
            Assert.Equal(dx < 0 ? HellCrusher.Phase.Recover : HellCrusher.Phase.BackUp, body.Action);
            Assert.Equal(dx < 0 && visit % 4 is 0 or 3 ? 1 : 0, body.BodyPose);
            Assert.Equal(dx < 0 && visit % 4 is 2 or 3 ? 12 : 11, body.ArmPose);
        }
    }

    [Theory]
    [InlineData(1, -54, HellCrusher.Phase.BackUp)]
    [InlineData(0, -55, HellCrusher.Phase.Raise)]
    [InlineData(-96, -54, HellCrusher.Phase.Charge)]
    [InlineData(-96, 53, HellCrusher.Phase.Charge)]
    [InlineData(-97, 53, HellCrusher.Phase.Recover)]
    [InlineData(-97, 54, HellCrusher.Phase.Raise)]
    public void HellCrusherUsesPlayerSideBeforeHalfOpenAttackRanges(int x, int y, HellCrusher.Phase phase)
    {
        var body = PrepareHellCrusher();
        engine.Player.Origin = body.PixelOrigin + (x,y);
        StepGansekiCarrier(body, 59);
        Assert.Equal(HellCrusher.Phase.Idle, body.Action);
        StepGansekiCarrier(body);
        Assert.Equal(phase, body.Action);
    }

    private (HellCrusher Body, HellCrusherPart Tracks, X3ContactTarget Player) PrepareTrackRush()
    {
        var body = PrepareHellCrusher();
        var player = CreateX3ContactTarget();
        typeof(Sprite).GetField("spriteCollider", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .SetValue(player, new XSharp.Engine.Collision.SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        player.Origin = (30, 144);
        StepGansekiCarrier(body, 60);
        Assert.Equal(HellCrusher.Phase.Recover, body.Action);
        var tracks = engine.Entities.OfType<HellCrusherPart>().Single(p => !p.IsArm);
        tracks.NotifySpawn();
        tracks.PostSpawn();
        StepGansekiCarrier(tracks);
        // Step the body while X is clear of the torso. The base still
        // holds its old position until the separate track slot runs.
        StepGansekiCarrier(body);
        return (body, tracks, player);
    }

    [Theory]
    [InlineData(19, -22, 6, 0, Direction.LEFT, false)]
    [InlineData(-19, -22, -6, 0, Direction.RIGHT, true)]
    [InlineData(0, 30, 0, 2, Direction.UP, false)]
    [InlineData(0, 31, 0, 1, Direction.UP, false)]
    [InlineData(0, 32, 0, 0, Direction.NONE, false)]
    [InlineData(26, 0, 0, 0, Direction.LEFT, true)]
    [InlineData(27, 0, 0, 0, Direction.NONE, true)]
    [InlineData(-60, 0, 0, 0, Direction.NONE, true)]  // front moves into range
    [InlineData(46, 0, 0, 0, Direction.NONE, false)] // rear moves out of range
    public void HellCrusherTracksPushBeforeTestingTheMovingEnds(int x, int y, int dx, int dy, Direction side, bool hit)
    {
        var (_, tracks, player) = PrepareTrackRush();
        var start = tracks.Origin + (x + 0.25, y + 0.75);
        player.Origin = start;
        StepGansekiCarrier(tracks);
        Assert.Equal(start + (dx, dy), player.Origin);
        Assert.Equal(new PlayerSolidContact(side), tracks.GetPlayerSolidContact(player));
        if (hit) Assert.Equal(2, Assert.Single(player.Contacts));
        else Assert.Empty(player.Contacts);
    }

    [Theory]
    [InlineData(-30, 0, false)] // one pixel clear
    [InlineData(-29, 0, true)]  // exact support
    [InlineData(-28, -1, true)]
    [InlineData(-23, -2, true)] // capped vertical push
    public void HellCrusherTracksSampleBeforeTravelAndPreserveRiderFractions(int y, int correction, bool supported)
    {
        var (body, tracks, player) = PrepareTrackRush();
        var start = tracks.Origin;
        player.Origin = start + (0.25, y + 0.75);
        StepGansekiCarrier(tracks);
        Assert.Equal(start - (3, 0), tracks.Origin);
        Assert.Equal(start + (supported ? -2.75 : 0.25, y + 0.75 + correction), player.Origin);
        IPlayerSolidContactSource platform = tracks;
        Assert.Equal(new PlayerSolidContact(supported ? Direction.DOWN : Direction.NONE), platform.GetPlayerSolidContact(player));
        Assert.Empty(player.Contacts);
        if (supported)
        {
            player.Origin = tracks.Origin + (0.25, -28.25);
            StepGansekiCarrier(body);
            StepGansekiCarrier(tracks);
            Assert.Equal(start - (5, 0), tracks.Origin);
            Assert.Equal(tracks.Origin + (0.25, -28.25), player.Origin);
        }
        player.NoClip = true;
        var previous = player.Origin;
        StepGansekiCarrier(body);
        StepGansekiCarrier(tracks);
        Assert.Equal(previous, player.Origin);
        Assert.Equal(default, platform.GetPlayerSolidContact(player));
    }

    private static void SetCrusherPlayerState(Player player, PlayerState state) =>
        typeof(Player).GetField("state", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .SetValue(player, state);

    [Fact]
    public void HellCrusherWaitDetachesWallSlideUntilHorizontalClockExpires()
    {
        var body = PrepareHellCrusher();
        var player = engine.Player;
        var shake = Assert.Single(engine.Entities.OfType<X3MovieShake>());
        while (shake.CameraShakeActive) shake.AdvancePulse();
        SetCrusherPlayerState(player, PlayerState.WALL_SLIDE);
        player.Velocity = (0, 1);
        var start = player.Origin;
        engine.BeginX3ImpactShake(false, 20);
        StepGansekiCarrier(body);
        Assert.Null(engine.GetPlayerControlSource(player));
        engine.BeginX3ImpactShake(true, 4);
        var pulse = engine.Entities.OfType<X3MovieShake>().Single(e => !e.MarkedToRemove);
        Assert.Equal(Vector.NULL_VECTOR, pulse.CameraShakeOffset);
        StepGansekiCarrier(body);
        Assert.Equal(start, player.Origin);
        Assert.Equal(new Vector(0, 1), player.Velocity);
        var source = engine.GetPlayerControlSource(player);
        Assert.Same(body, source);
        var first = source!.AdvancePlayerControl(player);
        Assert.Equal(new PlayerControlFrame(Vector.NULL_VECTOR, Vector.NULL_VECTOR, PlayerState.FALL, true), first);
        player.Velocity = first.Velocity;
        SetCrusherPlayerState(player, first.Pose);
        for (int i = 1; i <= 3; i++)
        {
            pulse.AdvancePulse();
            StepGansekiCarrier(body);
            Assert.Same(source, engine.GetPlayerControlSource(player));
            var frame = source.AdvancePlayerControl(player);
            var speed = new Vector(0, FixedSingle.FromSubpixels(64 * i));
            Assert.Equal(i == 3 ? Vector.NULL_VECTOR : speed, frame.Motion);
            Assert.Equal(i == 3 ? PlayerState.STAND : PlayerState.FALL, frame.Pose);
            player.Velocity = frame.Velocity;
        }
        Assert.True(pulse.CameraShakeActive); // Vertical channel still running.
        Assert.Null(engine.GetPlayerControlSource(player));
    }

    [Theory]
    [InlineData(PlayerState.WALL_JUMP, false, false)]
    [InlineData(PlayerState.FALL, false, false)]
    [InlineData(PlayerState.STAND, false, false)]
    [InlineData(PlayerState.WALL_SLIDE, true, false)]
    [InlineData(PlayerState.WALL_SLIDE, false, true)]
    public void HellCrusherWaitChecksActionAndPlayerProtection(PlayerState state, bool god, bool noclip)
    {
        var body = PrepareHellCrusher();
        var player = engine.Player;
        player.GodMode = god;
        player.NoClip = noclip;
        SetCrusherPlayerState(player, state);
        engine.BeginX3ImpactShake(true, 60);
        StepGansekiCarrier(body);
        Assert.Null(engine.GetPlayerControlSource(player));
        Assert.False(player.InputLocked);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HellCrusherDropsOnlyItsOwnWaitOnDefeatOrGodMode(bool godMode)
    {
        var body = PrepareHellCrusher();
        var player = engine.Player;
        SetCrusherPlayerState(player, PlayerState.WALL_SLIDE);
        engine.BeginX3ImpactShake(true, 60);
        StepGansekiCarrier(body);
        Assert.Same(body, engine.GetPlayerControlSource(player));
        var first = body.AdvancePlayerControl(player);
        SetCrusherPlayerState(player, first.Pose);
        if (godMode)
        {
            player.GodMode = true;
            Assert.Null(engine.GetPlayerControlSource(player));
            StepGansekiCarrier(body);
            player.GodMode = false;
        }
        else
        {
            var saber = new GansekiMineAttack(OriginalGame.X3, 2) { Alive = true };
            saber.Hurt(body, 1);
            saber.Hurt(body, 1);
            Assert.Equal(HellCrusher.Phase.Defeat, body.Action);
            Assert.Same(body, engine.GetPlayerControlSource(player));
            Assert.Equal(new PlayerControlFrame(Vector.NULL_VECTOR, Vector.NULL_VECTOR, PlayerState.STAND, true),
                body.AdvancePlayerControl(player));
        }
        Assert.Null(engine.GetPlayerControlSource(player));
        Assert.False(player.InputLocked);
    }

    [Theory]
    [InlineData(true, 34, 36, 39, 72)]
    [InlineData(false, 20, 22, 85, 104)]
    public void HellCrusherAbortsTheExtensionWhenOnlyTheEffectBankIsFull(
        bool vertical, int launch, int firstRequest, int signal, int idle)
    {
        var body = PrepareHellCrusher();
        var shots = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
        shots.Release(2000, Vector.NULL_VECTOR);
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        Assert.False(effects.HasFree);
        engine.Player.Origin = (64, vertical ? 70 : 135);
        var entrance = Assert.Single(engine.Entities.OfType<X3MovieShake>());
        while (entrance.CameraShakeActive) entrance.AdvancePulse();
        StepGansekiCarrier(body, 59);
        HellCrusherDrill? drill = null;
        for (int tick = 1; tick <= idle; tick++)
        {
            if (drill != null && !drill.MarkedToRemove)
                StepGansekiCarrier(drill);
            StepGansekiCarrier(body);
            if (tick < launch)
                Assert.Empty(engine.Entities.OfType<HellCrusherDrill>());
            if (tick == launch)
            {
                drill = Assert.Single(engine.Entities.OfType<HellCrusherDrill>());
                Assert.Equal(vertical, drill.Vertical);
                drill.NotifySpawn();
                drill.PostSpawn();
            }
            if (tick == firstRequest)
            {
                Assert.Equal(vertical ? HellCrusher.Phase.Lower : HellCrusher.Phase.Charge, body.Action);
                Assert.Equal(vertical ? new Vector(124, 91.5) : new Vector(123.5, 155), drill!.Origin);
            }
            Assert.False(effects.HasFree);
            Assert.Equal(144, body.Origin.Y.Floor());
            Assert.False(engine.X3HorizontalImpactActive);
            if (tick == signal) Assert.False(drill!.Visible);
            if (tick == signal + 1) Assert.True(drill!.MarkedToRemove && shots.HasFree);
            if (tick == signal && vertical) Assert.Equal(HellCrusher.Phase.Fold, body.Action);
            if (!vertical && tick >= signal - 1)
                Assert.Equal(tick switch { < 85 => 16, < 90 => 15, < 96 => 14, < 102 => 13, _ => 11 }, body.ArmPose);
            Assert.Equal(tick == idle, body.Action == HellCrusher.Phase.Idle);
        }
    }

    [Theory]
    [InlineData(false, 20, -1)]
    [InlineData(false, 20, 20)]
    [InlineData(false, 20, 21)]
    [InlineData(true, 34, -1)]
    [InlineData(true, 34, 34)]
    [InlineData(true, 34, 35)]
    public void HellCrusherOnlyAcceptsAProjectileSlotOnTheLaunchMarker(bool vertical, int launch, int freeOn)
    {
        var body = PrepareHellCrusher();
        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
        engine.Player.Origin = (64, vertical ? 70 : 135);
        StepGansekiCarrier(body, 59);
        for (int visit = 1; visit <= 640; visit++)
        {
            if (visit == freeOn) pool.Release(2007, Vector.NULL_VECTOR);
            StepGansekiCarrier(body);
            Assert.Equal(vertical ? HellCrusher.Phase.Raise : HellCrusher.Phase.Charge, body.Action);
            Assert.Equal(new Vector(143.25, 144), body.Origin);
            if (visit >= launch)
                Assert.Equal(vertical ? visit == launch ? 9 : 10 : visit == launch ? 15 : 16,
                    vertical ? body.BodyPose : body.ArmPose);
            if (visit == launch && visit == freeOn)
            {
                var drill = Assert.Single(engine.Entities.OfType<HellCrusherDrill>());
                Assert.Equal(vertical, drill.Vertical);
                Assert.Equal(vertical ? new Vector(124, 94) : new Vector(126, 155), drill.Origin);
                Assert.False(pool.HasFree);
                return;
            }
            Assert.Empty(engine.Entities.OfType<HellCrusherDrill>());
        }
        Assert.Equal(freeOn > launch, pool.HasFree);
        // A missed request holds the attack, but the body still takes damage.
        var saber = new GansekiMineAttack(OriginalGame.X3, 2) { Alive = true };
        saber.Hurt(body, 1);
        saber.Hurt(body, 1);
        Assert.Equal(HellCrusher.Phase.Defeat, body.Action);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HellCrusherRaisedArmKeepsItsOwnPositionUntilTheDrillReturnsAndTracksAlign(bool admitSide)
    {
        var body = PrepareHellCrusher();
        // The stage 07 ceiling and left wall samples used by the top drill and tracks.
        engine.World.ForegroundLayout.AddMap((112, 0), CollisionData.SOLID);
        engine.World.ForegroundLayout.AddMap((0, 176), CollisionData.SOLID);
        var shots = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
        shots.Release(2000, Vector.NULL_VECTOR);
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) effects.Release(3000 + i, Vector.NULL_VECTOR);
        var arm = engine.Entities.OfType<HellCrusherPart>().Single(part => part.IsArm);
        arm.NotifySpawn();
        arm.PostSpawn();
        engine.Player.Origin = (64, 70);
        StepGansekiCarrier(body, 59);

        List<HellCrusherDrill> drills = [];
        for (int visit = 1; visit <= 616; visit++)
        {
            if (admitSide && visit == 136) shots.Release(2007, Vector.NULL_VECTOR);
            foreach (var drill in drills)
                if (!drill.MarkedToRemove) StepGansekiCarrier(drill);
            StepGansekiCarrier(body);
            StepGansekiCarrier(arm);
            foreach (var drill in engine.Entities.OfType<HellCrusherDrill>().Where(d => d.Spawning))
            {
                drill.NotifySpawn();
                drill.PostSpawn();
                drills.Add(drill);
            }

            Assert.Equal(body.BodyPose, body.CurrentAnimation.CurrentFrame);
            Assert.Equal(body.ArmPose, arm.CurrentAnimation.CurrentFrame);
            Assert.Equal(visit < 34 ? 0 : visit < 136 || !admitSide ? 1 : 2, drills.Count);
            if (visit == 34) Assert.True(drills[0].Vertical);
            if (visit is 117 or 136) Assert.Equal(new Vector(143.25, 80.875), body.Origin);
            if (visit is >= 116 and < 460 || visit >= 460 && !admitSide)
                Assert.Equal(new Vector(141, 81), arm.Origin);
            if (visit == 136 && admitSide)
            {
                Assert.False(drills[1].Vertical);
                Assert.Equal(new Vector(126, 92), drills[1].Origin);
            }
            if (visit is 135 or 136) Assert.Equal(15, body.ArmPose);
            if (visit >= 137 && (!admitSide || visit < 299)) Assert.Equal(16, body.ArmPose);
            if (visit >= 299 && admitSide)
                Assert.Equal(visit switch { < 304 => 15, < 310 => 14, < 316 => 13, _ => 11 }, body.ArmPose);
            if (visit >= 461 && admitSide) Assert.Equal(body.PixelOrigin - (2, 0), arm.Origin);
            Assert.Equal(visit switch
            {
                < 63 => HellCrusher.Phase.Raise,
                < 117 => HellCrusher.Phase.Lift,
                < 460 => HellCrusher.Phase.Slide,
                < 583 => HellCrusher.Phase.Lower,
                < 616 => HellCrusher.Phase.Fold,
                _ => HellCrusher.Phase.Idle
            }, body.Action);
        }
    }

    [Theory]
    [InlineData(40, 0, 29, 162, 128)]
    [InlineData(4, 0, 26, 151, 0)]
    [InlineData(1, 0, 7, 85, 128)]
    [InlineData(40, 255, 29, 161, 127)]
    public void HellCrusherExtendsUntilTheBodyLimitOrTheFirstRejectedLink(
        int free, int fraction, int hold, int finish, int finalFraction)
    {
        var body = PrepareHellCrusher();
        var shots = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
        shots.Release(2000, (FixedSingle.FromSubpixels(fraction), 0));
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < free; i++) effects.Release(3000 + i, (0.25, 0.75));
        engine.Player.Origin = (64, 135);
        StepGansekiCarrier(body, 59 + 20);
        Assert.Equal(15, body.ArmPose);
        var drill = Assert.Single(engine.Entities.OfType<HellCrusherDrill>());
        drill.NotifySpawn();
        drill.PostSpawn();
        StepGansekiCarrier(drill); // mode 0
        StepGansekiCarrier(body);
        Assert.Equal(16, body.ArmPose);
        int[] requests = [1, 7, 13, fraction == 255 ? 20 : 19, 26];
        List<HellCrusherLink> segments = [];
        var frame = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int tick = 1; tick <= finish; tick++)
        {
            frame.SetValue(engine, (long)tick);
            StepGansekiCarrier(drill);
            StepGansekiCarrier(body);
            int count = System.Math.Min(free, requests.Count(visit => visit <= tick));
            var spawned = engine.Entities.OfType<HellCrusherLink>().Where(link => link.Spawning).ToArray();
            Assert.Equal(count - segments.Count, spawned.Length);
            foreach (var link in spawned)
            {
                int offset = System.Math.Max(1, segments.Count * 16);
                Assert.Equal(new Vector(131.25 - offset, 155.75), link.Origin);
                link.NotifySpawn();
                link.PostSpawn();
                segments.Add(link);
            }
            foreach (var link in segments.Where(link => !link.MarkedToRemove)) StepGansekiCarrier(link);
            Assert.Equal(free - segments.Count(link => !link.MarkedToRemove), effects.FreeCount);
            if (tick >= hold && tick <= hold + 60)
                Assert.Equal(126 + FixedSingle.FromSubpixels(fraction - hold * 640), drill.Origin.X);
            Assert.Equal(tick == finish, body.ArmPose == 15);
        }
        Assert.Equal(126 + FixedSingle.FromSubpixels(finalFraction), drill.Origin.X);
        Assert.False(drill.Visible);
        Assert.Equal(free, effects.FreeCount);
    }

    [Fact]
    public void HellCrusherResolvesAllReceiverColumnsAndDefersRemoval()
    {
        var body = PrepareHellCrusher();
        for (byte i = 0; i < 38; i++)
        {
            var shot = new GansekiMineAttack(OriginalGame.X3, i) { Alive = true };
            body.Health = 32;
            shot.Hurt(body, 1);
            var expected = XSharp.Bosses.X3.NeonTigerContact.Response(0x19, i);
            Assert.Equal(expected == 128, shot.Reflected);
            Assert.Equal(32 - (expected == 128 ? 0 : expected), body.Health.Floor());
        }
        var saber = new GansekiMineAttack(OriginalGame.X3, 2) { Alive = true };
        saber.Hurt(body, 1);
        saber.Hurt(body, 1);
        Assert.Equal(HellCrusher.Phase.Defeat, body.Action);
        Assert.False(body.MarkedToRemove);
        Assert.True(body.IgnoreShots);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
    }

    // VRAM, CGRAM and ordered OAM from the two controller-only routes in
    // docs/parity/cloud-reviews/tunnel-rhino. Keep the actor origin fixed.
    [Theory]
    [InlineData(0, 11, "4502EEAD58CC845BEB3AB13BFB2FA9121E3B8EAAD89DA352B068662C06098FCE")]
    [InlineData(11, 17, "190045040D4277BCE409E80D9861ADF8341F5C0ECE260D83A96B6EC47455E7AD")]
    [InlineData(17, 21, "4115234320BB908B8046E8DD15545B10E69E518D36DF6B6831D03B07E95A8BDE")]
    [InlineData(21, 24, "198F5B1F3136C4809222939C4E182AE96A3C1FA2B2368ABC1D5DFAA3C88B0317")]
    public void HellCrusherComposesOrderedPartsAtTheRecordedOffsets(int first, int end, string expected)
    {
        using var bank = typeof(HellCrusher).Assembly.GetManifestResourceStream("Objects/X3/HellCrusher.bin");
        Assert.NotNull(bank);
        using var reader = new BinaryReader(bank);
        var colors = NativeObjectArt.ReadColors(reader);
        var tiles = reader.ReadBytes(0x1800);
        var poses = NativeObjectArt.ReadGroup(reader, "Original", 24, tiles, colors, 104, 112);
        Assert.Equal(bank.Length, bank.Position);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var canvas = new int[160 * 160];
        foreach (var frame in poses.Frames[first..end])
        {
            Array.Clear(canvas);
            for (int y = 0; y < frame.Height; y++)
                Array.Copy(frame.Pixels, y * frame.Width, canvas, (80 - frame.Y + y) * 160 + 80 - frame.X, frame.Width);
            hash.AppendData(System.Runtime.InteropServices.MemoryMarshal.AsBytes(canvas.AsSpan()));
        }
        Assert.Equal(expected, Convert.ToHexString(hash.GetHashAndReset()));
    }

    private sealed class HellCrusherRomFactAttribute : FactAttribute
    {
        public HellCrusherRomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supplied X3 image.";
        }
    }

    [HellCrusherRomFact]
    public void HellCrusherExporterIncludesEncounterSetAndMatchesSourceRecords()
    {
        string path = Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!;
        var writer = new XSharp.Exporter.LevelWriter();
        writer.Load(path, 7);
        Assert.Contains((10, 0, 0), writer.RequiredResourceStates);
        Assert.Contains((9, 0, 0), writer.RequiredResourceStates);
        var rom = XSharp.Tools.Enemies.RomImage.Load(path);
        void Check(int address, params byte[] expected)
        {
            for (int i = 0; i < expected.Length; i++) Assert.Equal((int)expected[i], rom.Number(address + i, 1));
        }
        Check(0x06E379, 0xB5, 0xA9, 2, 32, 0x19);
        Check(0x06C496, 0, 0, 20, 16, 0);
        Check(0x3CA4D9, 0xA9, 0x80, 0x85, 0x2C, 0x22, 0xAE, 0xBF, 4);
        Check(0x3CA2FE, 0x20, 0xE1, 0xA8);
        Check(0x3CA465, 0x20, 0xE1, 0xA8);
        Check(0x3CA8E1, 0xC2, 0x10, 0x22, 0xDE, 0xD8, 2, 0xD0, 0x4E);
        Check(0x3CA937, 0xE2, 0x10, 0x60);
        Check(0x02D8DE, 0xC2, 0x30, 0xA2, 0x18, 0x13, 0xBD, 0, 0, 0xF0, 0x10);
        Check(0x3CA4E9, 0xA5, 0x2C, 0x89, 1, 0xF0, 4, 0x22, 0x7F, 0xC0, 4);
        Check(0x06C4AA, 184, 0, 104, 0, 168, 0, 120, 0, 152, 0, 136, 0, 6, 7, 6, 12, 6, 6);
        Check(0x00D9BB, 0x20, 0x59, 0xDC);
        Check(0x00D9C8, 0x20, 0xA0, 0xDA);
        Check(0x39B4ED, 0xA9, 60, 0x22, 0x77, 0xD5, 4);
        Check(0x3FAEC6 + 0x76, 6, 0, 11, 6, 0, 13, 6, 0, 14, 1, 1, 15, 5, 128, 15);
        Check(0x3FAEC6 + 0x8C, 6, 0, 15, 6, 0, 14, 6, 0, 13, 6, 128, 11);
        for (int i = 0; i < 6; i++) Assert.Equal(1379 - 16 * i, rom.Number(0x06F375 + 2 * i, 2));
        for (int i = 0; i < 8; i++) Assert.Equal(System.Math.Max(1, 16 * i), rom.Number(0x06F381 + 2 * i, 2));
        Check(0x12DF25, 2, 0, 0, 0xFC, 0xBC, 0, 0xF8, 0xFC, 0xBC);
        Check(0x12DF2E, 2, 0, 0xFC, 0xF8, 0xBD, 0, 0xFC, 0, 0xBD);
        int descriptor = rom.Profile.Graphics + 0xA9 * 5;
        var raw = XSharp.Tools.Enemies.GraphicsDecoder.Decompress(rom.Data.ToArray(),
            rom.Offset(rom.Number(descriptor + 2, 3)), rom.Number(descriptor + 5, 2), "x3").Bytes;
        var tiles = XSharp.Tools.Enemies.GraphicsDecoder.Tiles4Bpp(raw);
        string Digest(int tile) => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(tiles[tile]));
        Assert.Equal("D5D5FDC93AB441C9E9A0BA4709999F4B89D43355A9BD2503CC1587CE2AE42A6E", Digest(0xBC));
        Assert.Equal("16EBBEC2AE5514C103149107AB5B9DEF7B2F760215A869C0B4BF7D395AA994DE", Digest(0xBD));
        Check(0x3CA210, 0x20, 0x84, 0xA8);
        Check(0x3CA884, 0xA5, 0x3C, 0xF0, 12, 0xAD, 0x89, 0x1E, 0xD0, 28, 0x64, 0x3C, 0x22, 0xEF, 0xD1, 4);
        Check(0x3CA894, 0xAD, 0x89, 0x1E, 0xF0, 16, 0xAD, 0xDA, 9, 0xC9, 0x12, 0xD0, 9, 0xA9, 1, 0x85, 0x3C, 0x22, 0xCA, 0xD1, 4);
        Check(0x3CA026, 0xAD, 0x18, 0x1F, 0xC9, 10);
        Check(0x3CA05A, 0xA9, 9, 0x8D, 0x18, 0x1F);
        for (byte column = 0; column < 38; column++)
            Check(0x06E855 + column, XSharp.Bosses.X3.NeonTigerContact.Response(0x19, column));
    }
}
