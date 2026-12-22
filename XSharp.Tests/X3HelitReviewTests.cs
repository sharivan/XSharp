using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(0, 2)]
    [InlineData(1, 0)]
    [InlineData(1, 1)]
    [InlineData(1, 2)]
    public void HelitReloadsAndRequestsSmokeAndSoundEvenIfNoMissileFits(int free, int freeEffects)
    {
        Target().Origin = (145, 114);
        var pool = EnableX3ProjectileSlots(free);
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40 - freeEffects; i++) Assert.True(effects.TryAllocate(3000 + i, out _));
        var body = CreateReviewHelit(0);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        Assert.Equal(System.Math.Max(0, freeEffects - 1), effects.FreeCount);
        AdvanceReviewHelit(body);
        CompleteSpawns();
        Assert.Equal(0x13, Assert.Single(cues).Command);
        Assert.Equal(0, pool.FreeCount);
        Assert.Equal(0, effects.FreeCount);
        Assert.Equal(free, ReviewHelitShots().Length);
        var smoke = engine.Entities.OfType<X3MovementTrail>();
        if (freeEffects < 2) Assert.Empty(smoke);
        else
        {
            var puff = Assert.Single(smoke);
            AdvanceReviewHelit(puff, 24);
            Assert.Equal(new Vector(100, 111), puff.Origin);
            Assert.Equal(Vector.NULL_VECTOR, puff.Velocity);
            AdvanceReviewHelit(puff);
            Assert.Equal(1, effects.FreeCount);
        }
        AdvanceReviewHelit(body, 2);
        Assert.Equal(1, body.CurrentAnimation.CurrentFrame);
        if (free == 0) pool.Release(2000, (0.25, 0.75));
        AdvanceReviewHelit(body, 24);
        Assert.Single(cues);
        AdvanceReviewHelit(body);
        Assert.Equal(2, cues.Count);
        var missile = Assert.Single(ReviewHelitShots());
        Assert.Equal(free == 0 ? 112.75 : 111.75, (double)missile.Origin.Y);
        Assert.Equal(100.25, (double)missile.Origin.X);
        Assert.Equal(free == 0 ? -100 : -93, missile.ControllerPriority);
        Assert.Equal(8, Assert.IsAssignableFrom<INativeProjectileContact>(missile).NativeProjectileId);
    }

    [Theory]
    [InlineData(false, 288)]
    [InlineData(true, 288)]
    [InlineData(false, 320)]
    [InlineData(true, 320)]
    public void HelitMissileChecksBothBoundsAfterMovementAndFreesSilently(bool descending, int outside)
    {
        Target().Origin = (170, descending ? 210 : 114);
        engine.Camera.SetOrigin((128, 112), false);
        var pool = EnableX3ProjectileSlots(1);
        var body = CreateReviewHelit((ushort)(descending ? 128 : 0));
        AdvanceReviewHelit(body, descending ? 65 : 1);
        CompleteSpawns();
        var missile = Assert.Single(ReviewHelitShots());
        var launch = missile.Origin;
        AdvanceReviewHelit(missile);
        Assert.False(missile.Visible);
        Assert.Equal(launch, missile.Origin);
        AdvanceReviewHelit(missile);
        Assert.True(missile.Visible);
        Assert.Equal(launch + (0, descending ? 1 : 0), missile.Origin);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        foreach (int edge in new[] { 287, outside })
        {
            missile.Origin = engine.WorldCameraLeftTop + (edge, 100) - missile.Velocity;
            AdvanceReviewHelit(missile);
            Assert.Equal(engine.WorldCameraLeftTop + (edge, 100), missile.Origin);
            Assert.Equal(edge < 288, missile.Visible);
            Assert.False(missile.MarkedToRemove);
            Assert.Equal(0, pool.FreeCount);
        }
        AdvanceReviewHelit(missile);
        Assert.True(missile.MarkedToRemove);
        Assert.Equal(1, pool.FreeCount);
        Assert.Empty(cues);
    }

    [Fact]
    public void HelitMissileUsesReceiverThreeAndExplodesOnePassBeforeFreeingItsRecord()
    {
        Target().Origin = (170, 114);
        var pool = EnableX3ProjectileSlots(1);
        var body = CreateReviewHelit(0);
        PrepareEnemyExplosion();
        AdvanceReviewHelit(body);
        CompleteSpawns();
        var missile = Assert.Single(ReviewHelitShots());
        AdvanceReviewHelit(missile, 2);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        Assert.Equal((FixedSingle)2, missile.ResolvePersistentWeaponDamage(new Receiver02Shot(OriginalGame.X3, 12, true), 1));
        Assert.Equal((FixedSingle)0, missile.ResolvePersistentWeaponDamage(new Receiver02Shot(OriginalGame.X3, 8, true), 1));
        body.Hurt(missile, 3);
        Assert.Equal((FixedSingle)3, missile.Health);
        body.Hurt(missile, 3);
        Assert.False(missile.MarkedToRemove);
        AdvanceReviewHelit(missile);
        Assert.Equal(0x23, Assert.Single(cues).Command);
        Assert.Equal(0, pool.FreeCount);
        AdvanceReviewHelit(missile);
        Assert.Equal(1, pool.FreeCount);
        Assert.Single(cues);
    }

    [Fact]
    public void HelitRotorTracksIntegerCoordinatesWithItsOwnPhaseAndFreesOnExit()
    {
        Target().Origin = (170, 50);
        engine.Camera.SetOrigin((128, 112), false);
        EnableX3ProjectileSlots();
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        Assert.True(effects.TryAllocate(3000, out _));
        effects.Release(3000, (0.25, 0.75));
        var body = CreateReviewHelit(0);
        CompleteSpawns();
        var rotor = Assert.Single(engine.Entities.OfType<HelitRotor>());
        Assert.Equal(39, effects.FreeCount);
        for (int i = 0; i < 21; i++)
        {
            Assert.Equal(4 + (i / 2) % 5, rotor.CurrentAnimation.CurrentFrame);
            Assert.Equal(body.Origin.RoundToFloor() + (0.25, 0.75), rotor.Origin);
            Assert.True(rotor.Visible);
            AdvanceReviewHelit(body);
            AdvanceReviewHelit(rotor);
        }
        body.KillOnOffscreen = true;
        body.Origin = engine.WorldCameraLeftTop + (288, 100);
        AdvanceReviewHelit(body);
        AdvanceReviewHelit(rotor);
        Assert.False(body.Visible);
        Assert.False(rotor.Visible);
        Assert.Equal(39, effects.FreeCount);
        AdvanceReviewHelit(rotor);
        Assert.Equal(40, effects.FreeCount);
        AdvanceReviewHelit(body);
        Assert.True(body.MarkedToRemove);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void HelitRequestsThreeDistinctFragmentsBeforeItsRotorReleases(int available)
    {
        Target().Origin = (150, 100);
        EnableX3ProjectileSlots();
        var body = CreateReviewHelit(0);
        PrepareEnemyExplosion();
        CompleteSpawns();
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var rotor = Assert.Single(engine.Entities.OfType<HelitRotor>());
        for (int i = 0; i < 39 - available; i++) Assert.True(effects.TryAllocate(3000 + i, out _));
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = 0;
        body.NothingDropOdd = 100;
        body.Break();
        var pieces = engine.Entities.OfType<X3ShatterPiece>().OrderBy(p => p.Index).ToArray();
        Assert.Equal(available, pieces.Length);
        for (int i = 0; i < available; i++)
        {
            pieces[i].NotifySpawn();
            pieces[i].PostSpawn();
            Assert.Equal(body.SpriteSheetName, pieces[i].SpriteSheetName);
            Assert.Equal(10 + i, pieces[i].CurrentAnimation.CurrentFrame);
            Assert.Equal(body.Direction, pieces[i].Direction);
        }
        Assert.Equal(0, effects.FreeCount);
        AdvanceReviewHelit(rotor);
        Assert.True(rotor.MarkedToRemove);
        Assert.Equal(1, effects.FreeCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HelitMissileSkipsTheExplosionWhenTheCameraLeavesOnItsLastTick(bool outside)
    {
        Target().Origin = (170, 114);
        engine.Camera.SetOrigin((128, 112), false);
        var pool = EnableX3ProjectileSlots(1);
        var body = CreateReviewHelit(0);
        PrepareEnemyExplosion();
        AdvanceReviewHelit(body);
        CompleteSpawns();
        var missile = Assert.Single(ReviewHelitShots());
        AdvanceReviewHelit(missile, 2);
        missile.Origin = engine.WorldCameraLeftTop + (0, 100);
        AdvanceReviewHelit(missile, 119);
        Assert.Equal(engine.WorldCameraLeftTop + (282.625, 100), missile.Origin);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        if (outside) missile.Origin = engine.WorldCameraLeftTop + (288, 100);
        var final = missile.Origin;
        AdvanceReviewHelit(missile);
        Assert.Equal(final, missile.Origin);
        Assert.Empty(cues);
        Assert.Equal(0, pool.FreeCount);
        AdvanceReviewHelit(missile);
        if (outside) Assert.Empty(cues);
        else
        {
            Assert.Equal(0x23, Assert.Single(cues).Command);
            Assert.False(missile.Visible);
            Assert.Equal(0, pool.FreeCount);
            AdvanceReviewHelit(missile);
        }
        Assert.Equal(1, pool.FreeCount);
        Assert.True(missile.MarkedToRemove);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HelitContactTestsPriorSubmissionAndReceiver03BeforeThePlayer(bool slotted)
    {
        var player = CreateX3ContactTarget();
        player.Origin = (100, 100);
        if (slotted) EnableX3ProjectileSlots();
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var body = CreateReviewHelit(0);
        PrepareVictoroidEffects();
        var later = ArmNotorProbe(body.Origin, 3);
        var first = ArmNotorProbe(body.Origin);
        if (slotted)
        {
            Assert.True(engine.X3WeaponPool().Pool.TryAllocateAt(later.Index, 8, out _));
            Assert.True(engine.X3WeaponPool().Pool.TryAllocateAt(first.Index, 0, out _));
        }
        AdvanceReviewHelit(body);
        Assert.Empty(player.Contacts);
        Assert.Equal(0, first.Hits + later.Hits);
        AdvanceReviewHelit(body);
        Assert.Equal(slotted ? 1 : 0, first.Hits);
        Assert.Equal(slotted ? 0 : 1, later.Hits);
        if (slotted)
        {
            Assert.Equal(2, body.Health.Floor());
            Assert.Equal(2, Assert.Single(player.Contacts));
            first.Kill();
            player.Contacts.Clear();
            AdvanceReviewHelit(body);
        }
        Assert.Empty(player.Contacts);
        Assert.Equal(0, body.Health.Floor());
        Assert.False(body.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<X3ShatterPiece>());
        Assert.Empty(engine.Entities.OfType<X3SmallExplosionEffect>());
        var position = body.Origin;
        var seed = engine.RNG.Value;
        AdvanceReviewHelit(body);
        Assert.Equal(position, body.Origin);
        Assert.False(body.Visible);
        Assert.False(body.MarkedToRemove);
        Assert.Equal(3, engine.Entities.OfType<X3ShatterPiece>().Count());
        Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
        AdvanceReviewHelit(body);
        Assert.True(body.MarkedToRemove);
        Assert.Equal(seed, engine.RNG.Value);
        Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
    }

    private ContentEnemy LaunchHelitForContact()
    {
        Target().Origin = (170, 114);
        EnableX3ProjectileSlots(1);
        var body = CreateReviewHelit(0);
        PrepareVictoroidEffects();
        engine.UpdatePlayerPhysicsBeforeActors = true;
        AdvanceReviewHelit(body);
        CompleteSpawns();
        var missile = Assert.Single(ReviewHelitShots());
        AdvanceReviewHelit(missile);
        return missile;
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void HelitContactMissileChecksWeaponBeforeApplyingContactDamage(bool lethal, bool accept)
    {
        var missile = LaunchHelitForContact();
        var player = CreateX3ContactTarget();
        player.Origin = missile.Origin;
        player.AcceptContact = accept;
        var shot = ArmNotorProbe(missile.Origin, (byte)(lethal ? 3 : 0));
        AdvanceReviewHelit(missile);
        Assert.True(missile.Visible);
        Assert.Empty(player.Contacts);
        Assert.Equal(0, shot.Hits);
        AdvanceReviewHelit(missile);
        Assert.Equal(1, shot.Hits);
        Assert.Equal(lethal ? 0 : 3, missile.Health.Floor());
        if (lethal) Assert.Empty(player.Contacts);
        else Assert.Equal(3, Assert.Single(player.Contacts));
        if (!accept)
        {
            Assert.True(missile.Visible);
            return;
        }
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        AdvanceReviewHelit(missile);
        Assert.Equal(0x23, Assert.Single(cues).Command);
        Assert.False(missile.Visible);
        Assert.False(missile.MarkedToRemove);
        AdvanceReviewHelit(missile);
        Assert.True(missile.MarkedToRemove);
        Assert.Single(cues);
    }

    [Theory]
    [InlineData(287, true)]
    [InlineData(288, true)]
    [InlineData(319, true)]
    [InlineData(320, false)]
    public void HelitContactMissileChecksLifetimeBeforeWeaponsAndSubmissionAfterwards(int edge, bool hit)
    {
        var missile = LaunchHelitForContact();
        AdvanceReviewHelit(missile);
        var end = engine.WorldCameraLeftTop + (edge, 100);
        missile.Origin = end - missile.Velocity;
        var shot = ArmNotorProbe(end, 3);
        AdvanceReviewHelit(missile);
        Assert.Equal(end, missile.Origin);
        Assert.Equal(hit ? 1 : 0, shot.Hits);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        AdvanceReviewHelit(missile);
        Assert.Equal(!hit, missile.MarkedToRemove);
        Assert.Equal(hit ? 1 : 0, cues.Count);
    }

    [Theory]
    [InlineData(false, false, 17)]
    [InlineData(true, false, 17)]
    [InlineData(false, true, 16)]
    [InlineData(true, true, 16)]
    public void HelitContactDrillPausesMotionAnimationAndContact(bool projectile, bool selected, int duration)
    {
        ContentEnemy target;
        if (projectile)
        {
            target = LaunchHelitForContact();
        }
        else
        {
            Target().Origin = (190, 180);
            EnableX3ProjectileSlots();
            engine.UpdatePlayerPhysicsBeforeActors = true;
            target = CreateReviewHelit(0);
            PrepareVictoroidEffects();
        }
        AdvanceReviewHelit(target);
        var player = CreateX3ContactTarget();
        player.Origin = target.Origin;
        if (selected)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
                new DemoGameManager("helit", new LevelDefinition("test", () => new MemoryStream())));
            engine.RegisterSpecialWeapon(new(BaseEngine.TornadoFangWeaponId, "Tornado Fang", 7168, 256)
                { SourceGame = OriginalGame.X3 }, _ => false);
            Assert.True(engine.TryUnlockWeapon(BaseEngine.TornadoFangWeaponId));
            Assert.True(engine.TrySelectWeapon(BaseEngine.TornadoFangWeaponId));
        }
        var drill = ArmNotorProbe(target.Origin, 0x0E);
        AdvanceReviewHelit(target);
        Assert.Equal(1, drill.Hits);
        Assert.Equal(projectile ? 4 : 3, target.Health.Floor());
        Assert.Equal(projectile ? 3 : 2, Assert.Single(player.Contacts));
        player.Contacts.Clear();
        var position = target.Origin;
        var velocity = target.Velocity;
        var frame = target.CurrentAnimation.CurrentFrame;
        var receiver = Assert.IsAssignableFrom<IX3WeaponTarget>(target);
        for (int i = 0; i < duration; i++)
        {
            AdvanceReviewHelit(target);
            Assert.True(receiver.Submitted);
            Assert.Equal(i == duration - 1, receiver.ActiveForTargeting);
            Assert.Equal(position, target.Origin);
            Assert.Equal(velocity, target.Velocity);
            Assert.Equal(frame, target.CurrentAnimation.CurrentFrame);
            Assert.Empty(player.Contacts);
            Assert.Equal(1, drill.Hits);
        }
        AdvanceReviewHelit(target);
        Assert.Equal(position + velocity, target.Origin);
        Assert.Equal(2, drill.Hits);
        Assert.Equal(projectile ? 2 : 1, target.Health.Floor());
        Assert.Equal(projectile ? 3 : 2, Assert.Single(player.Contacts));
    }

    private Helit CreateReviewHelit(ushort placement)
    {
        Prepare(typeof(Helit));
        Helit body = engine.Entities.Create<Helit>(Helit.Data.PlacementParameters(placement, (100, 100)));
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        body.KillOnOffscreen = false;
        Assert.False(body.UsesGenericController);
        Assert.Equal((FixedSingle)5, body.Health);
        Assert.Equal((FixedSingle)2, body.ContactDamage);
        Assert.Equal((ushort)0, body.Subtype);
        Assert.Equal((placement & 128) != 0, body.HorizontalApproach);
        return body;
    }

    private static void AdvanceReviewHelit(Sprite actor, int ticks = 1)
    {
        while (ticks-- > 0)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    private ContentEnemy[] ReviewHelitShots() => engine.Entities.OfType<ContentEnemy>().Where(e => e is not Helit).ToArray();

    [Theory]
    [InlineData(112, false)]
    [InlineData(113, true)]
    [InlineData(114, true)]
    [InlineData(115, false)]
    public void HelitSamplesTheTwoIntegerRowsAfterMoving(int playerY, bool fires)
    {
        Target().Origin = (100, playerY);
        var body = CreateReviewHelit(0x40);
        Assert.Equal(Direction.RIGHT, body.Direction);
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(304)), body.Velocity);
        AdvanceReviewHelit(body);
        Assert.Equal(new Vector(100, 100 + FixedSingle.FromSubpixels(304)), body.Origin);
        Assert.Equal(fires ? 1 : 0, ReviewHelitShots().Length);
        if (fires)
        {
            var missile = Assert.Single(ReviewHelitShots());
            Assert.Equal(new Vector(100, 111), missile.Origin);
            Assert.True(missile.Spawning);
        }
    }

    [Fact]
    public void HelitReloadHoldsPositionAndAllowsASecondConsecutiveHeightMatch()
    {
        Target().Origin = (70, 114);
        var body = CreateReviewHelit(0);
        AdvanceReviewHelit(body);
        Assert.Equal(Direction.LEFT, body.Direction);
        Vector first = body.Origin;
        for (int tick = 1; tick <= 26; tick++)
        {
            AdvanceReviewHelit(body);
            Assert.Equal(first, body.Origin);
            Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(304)), body.Velocity);
            Assert.Equal(tick switch { < 2 => 0, < 9 => 1, < 17 => 2, < 25 => 3, _ => 0 }, body.CurrentAnimation.CurrentFrame);
            Assert.Single(ReviewHelitShots());
        }
        AdvanceReviewHelit(body);
        Assert.Equal(2, ReviewHelitShots().Length);
        Assert.Equal(new Vector(100, 100 + FixedSingle.FromSubpixels(608)), body.Origin);
        Vector second = body.Origin;
        AdvanceReviewHelit(body, 26);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        AdvanceReviewHelit(body, 40);
        Assert.Equal(second, body.Origin);
        AdvanceReviewHelit(body);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(-16)), body.Velocity);
        Assert.Equal(second + body.Velocity, body.Origin);
        Assert.Equal(2, ReviewHelitShots().Length);
    }

    [Fact]
    public void HelitReconsidersVerticalDirectionOnlyAfterSixtyFourCountdownTicks()
    {
        Target().Origin = (70, 50);
        var body = CreateReviewHelit(0);
        AdvanceReviewHelit(body, 64);
        Assert.Equal(new Vector(100, 176), body.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(304)), body.Velocity);
        AdvanceReviewHelit(body);
        Assert.Equal(new Vector(100, 176 + FixedSingle.FromSubpixels(304)), body.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(-304)), body.Velocity);
        AdvanceReviewHelit(body);
        Assert.Equal(new Vector(100, 176), body.Origin);
        Assert.Empty(ReviewHelitShots());
    }

    [Theory]
    [InlineData(-97, false)]
    [InlineData(-96, true)]
    [InlineData(95, true)]
    [InlineData(96, false)]
    public void HelitHorizontalGateIsHalfOpenAndUsesPostMoveIntegerCoordinates(int distance, bool fires)
    {
        int x = distance < 0 ? 98 : 101;
        Target().Origin = (x + distance, 210);
        var body = CreateReviewHelit(0x83);
        AdvanceReviewHelit(body, 64);
        Assert.Empty(ReviewHelitShots());
        Assert.Equal(new Vector(100, 176), body.Origin);
        var speed = new Vector(FixedSingle.FromSubpixels(distance < 0 ? -352 : 352), 0);
        Assert.Equal(speed, body.Velocity);
        AdvanceReviewHelit(body);
        Assert.Equal(new Vector(100, 176) + speed, body.Origin);
        Assert.Equal(fires ? 1 : 0, ReviewHelitShots().Length);
    }

    [Fact]
    public void HelitHorizontalPairCopiesSeparateTurnHeightsAndDelaysEscape()
    {
        Target().Origin = (170, 210 + FixedSingle.FromSubpixels(1));
        var body = CreateReviewHelit(0x80);
        AdvanceReviewHelit(body, 65);
        Vector launch = body.Origin;
        var first = Assert.Single(ReviewHelitShots());
        Assert.Equal(new Vector(101, 186), first.Origin);
        first.NotifySpawn();
        first.PostSpawn();
        first.KillOnOffscreen = false;
        AdvanceReviewHelit(first, 23);
        Assert.Equal(new Vector(101, 209), first.Origin);
        Assert.Equal(new Vector(0, 1), first.Velocity);
        AdvanceReviewHelit(first);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(608), 0), first.Velocity);
        AdvanceReviewHelit(body, 26 + 32);
        Assert.Single(ReviewHelitShots());
        Assert.Equal(launch, body.Origin);
        AdvanceReviewHelit(body);
        var second = Assert.Single(ReviewHelitShots(), shot => shot != first);
        Assert.Equal(new Vector(101, 186), second.Origin);
        second.NotifySpawn();
        second.PostSpawn();
        second.KillOnOffscreen = false;
        AdvanceReviewHelit(second);
        Assert.Equal(new Vector(101, 187), second.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(576), 0), second.Velocity);
        AdvanceReviewHelit(body, 26 + 40);
        Assert.Equal(launch, body.Origin);
        AdvanceReviewHelit(body);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(48), 0), body.Velocity);
        Assert.Equal(launch + body.Velocity, body.Origin);
        AdvanceReviewHelit(body, 11);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(510), FixedSingle.FromSubpixels(-66)), body.Velocity);
        var beforeClamp = body.Origin;
        AdvanceReviewHelit(body);
        Assert.Equal(beforeClamp + new Vector(FixedSingle.FromSubpixels(546), FixedSingle.FromSubpixels(-78)), body.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(512), FixedSingle.FromSubpixels(-78)), body.Velocity);
        AdvanceReviewHelit(body, 35);
        Assert.Equal(new Vector(2, -2), body.Velocity);
        AdvanceReviewHelit(body);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(504), -2), body.Velocity);
    }
}
