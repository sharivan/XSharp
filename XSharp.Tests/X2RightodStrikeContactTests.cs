using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (X2ActorDispatcher Dispatcher, X2RightodLightning Bolt, Player Victim, Rightod Original)
        PrepareRightodStrike(int age = 2, int cameraTop = 0, bool noArt = false)
    {
        var (dispatcher, bolt, weather) = StartRightodGate();
        engine.PlayerProfile = PlayerProfile.X2;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        Floor();
        engine.Camera.SetOrigin(128, 128 + cameraTop, false);
        var player = PrepareX2Captive();
        player.Origin = (80, 179);
        var selected = RightodAt(dispatcher, 40, 179);
        BeginRightodSelection(bolt, weather);
        dispatcher.ReleaseEnemySlot(selected);
        var original = RightodAt(dispatcher, 40, -200);
        if (noArt)
            Assert.True(Get<Dictionary<string, int>>("spriteSheetsByName").Remove(Rightod.Data.Key));
        StepScenery(bolt);
        CompleteSpawns();
        for (int n = 0; n < age; ++n)
            StepScenery(bolt);
        return (dispatcher, bolt, player, original);
    }

    private static Vector RightodStrikeAfterThree(int dx, int dy) => new(120 + dx, -7 + dy);

    [Theory]
    [InlineData(-15, 0, false)]
    [InlineData(-14, 0, true)]
    [InlineData(16, 0, true)]
    [InlineData(17, 0, false)]
    [InlineData(0, -27, false)]
    [InlineData(0, -26, true)]
    [InlineData(0, 38, true)]
    [InlineData(0, 39, false)]
    [InlineData(-14, 38, true)]
    [InlineData(16, -26, true)]
    public void RightodStrikeUsesTheInclusivePlayerCentersAfterMotion(int dx, int dy, bool hit)
    {
        var (_, bolt, victim, _) = PrepareRightodStrike();
        victim.Origin = RightodStrikeAfterThree(dx, dy);
        StepScenery(bolt);
        Assert.Equal(new Vector(120, (FixedSingle)(-6.5)), bolt.Origin);
        Assert.Equal(hit ? 12 : 16, victim.Health.Floor());
        Assert.False(victim.TakingDamage);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, false)]
    [InlineData(2, true)]
    [InlineData(18, true)]
    [InlineData(29, true)]
    [InlineData(30, false)]
    public void RightodStrikeChecksThePreviousSubmissionThroughTheImpactMarker(int age, bool hit)
    {
        var (_, bolt, victim, _) = PrepareRightodStrike(age, -19);
        victim.Origin = bolt.Origin;
        StepScenery(bolt);
        Assert.Equal(hit ? 12 : 16, victim.Health.Floor());
    }

    [Theory]
    [InlineData(false, false, false, 12)]
    [InlineData(false, false, true, 13)]
    [InlineData(true, false, false, 16)]
    [InlineData(false, true, false, 16)]
    public void RightodStrikeRespectsPlayerInvincibilityAndArmor(bool immune, bool noClip, bool armor, int hp)
    {
        var (dispatcher, bolt, victim, _) = PrepareRightodStrike();
        victim.Origin = RightodStrikeAfterThree(0, 0);
        if (armor)
        {
            var session = new DemoGameManager("lightning", new LevelDefinition("test", () => new MemoryStream()));
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, session);
            engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X2));
        }
        victim.Invincible = immune;
        victim.NoClip = noClip;
        StepScenery(bolt);
        Assert.Equal(hp, victim.Health.Floor());
        victim.Origin = bolt.Origin;
        StepScenery(bolt);
        Assert.Equal(hp, victim.Health.Floor());
        Assert.DoesNotContain(engine.Entities.OfType<X2EnemyExplosion>(), x => x.Alive || x.Spawning);
        var image = X2MovieActor(bolt, dispatcher).GetProperty("controller").GetProperty("imageIndex").GetInt32();
        Assert.False(engine.Entities[image].CheckTouchingEntities);
    }

    private Rightod RightodInHunt(X2ActorDispatcher dispatcher, int dx = 0, int dy = 0)
    {
        var target = RightodAt(dispatcher, 30, 100);
        for (int n = 0; n < 57; ++n)
            StepScenery(target);
        Assert.Equal(55, target.CurrentAnimation.CurrentFrame);
        target.Origin = RightodStrikeAfterThree(dx, dy);
        Assert.Equal(new Vector(18, 20), new Vector(target.Hitbox.Width, target.Hitbox.Height));
        return target;
    }

    [Theory]
    [InlineData(-18, 0, false)]
    [InlineData(-17, 0, true)]
    [InlineData(19, 0, true)]
    [InlineData(20, 0, false)]
    [InlineData(0, -23, false)]
    [InlineData(0, -22, true)]
    [InlineData(0, 34, true)]
    [InlineData(0, 35, false)]
    [InlineData(-17, 34, true)]
    [InlineData(19, -22, true)]
    public void RightodStrikeUsesTheFirstOverlappingDescriptorNotTheMarkedAddress(int dx, int dy, bool hit)
    {
        var (dispatcher, bolt, _, original) = PrepareRightodStrike();
        PrepareFacingSprite<X2EnemyExplosion>("X2 Enemy Explosion", "Original", 9);
        var first = RightodInHunt(dispatcher, dx, dy);
        var next = RightodInHunt(dispatcher);
        Assert.Equal(0xD18, X2MovieActor(bolt, dispatcher).GetProperty("controller").GetProperty("target").GetInt32());
        Assert.NotEqual(first.Index, original.Index);
        Assert.NotEqual(next.Index, original.Index);
        StepScenery(bolt);
        Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
        var receiver = hit ? first : next;
        var survivor = hit ? next : first;
        var origin = receiver.Origin;
        StepScenery(receiver);
        var explosion = Assert.Single(engine.Entities.OfType<X2EnemyExplosion>());
        Assert.Equal(0x1818, explosion.NativeSlotAddress);
        Assert.Equal(origin, explosion.Origin);
        Assert.Equal((FixedSingle)1, receiver.Health);
        Assert.False(receiver.MarkedToRemove);
        Assert.False(receiver.Visible);

        survivor.Origin = bolt.Origin;
        StepScenery(bolt);
        StepScenery(survivor);
        Assert.Single(engine.Entities.OfType<X2EnemyExplosion>());
        Assert.False(survivor.MarkedToRemove);
        Assert.True(survivor.Visible);
        StepScenery(receiver);
        Assert.True(receiver.MarkedToRemove);
        Assert.False(original.MarkedToRemove);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public void RightodStrikeBlocksLaterReceiversOnlyForAnEligibleEarlierNonReceiver(bool invincible, bool hit)
    {
        var (dispatcher, bolt, _, original) = PrepareRightodStrike();
        PrepareFacingSprite<X2EnemyExplosion>("X2 Enemy Explosion", "Original", 9);
        Prepare(typeof(WeatherSeed));
        var blocker = (WeatherSeed)Spawn(typeof(WeatherSeed));
        blocker.Origin = RightodStrikeAfterThree(0, 0);
        blocker.Invincible = invincible;
        Assert.True(dispatcher.AllocateLinkedEnemy(blocker, out _));
        var target = RightodInHunt(dispatcher);
        target.Visible = false;
        StepScenery(bolt);
        StepScenery(target);
        Assert.Equal(hit ? 1 : 0, engine.Entities.OfType<X2EnemyExplosion>().Count());
        if (hit)
            return;

        // A different type blocks one search only. Its +$30 becoming
        // nonzero reopens the lane without changing the first owner link.
        blocker.Invincible = true;
        target.Origin = bolt.Origin;
        StepScenery(bolt);
        StepScenery(target);
        Assert.Single(engine.Entities.OfType<X2EnemyExplosion>());
        Assert.False(original.MarkedToRemove);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void RightodStrikeHandlesThePlayerAndAReceiverIndependently(bool immunePlayer, bool immuneReceiver)
    {
        var (dispatcher, bolt, player, _) = PrepareRightodStrike();
        PrepareFacingSprite<X2EnemyExplosion>("X2 Enemy Explosion", "Original", 9);
        var target = RightodInHunt(dispatcher);
        player.Origin = target.Origin;
        player.Invincible = immunePlayer;
        target.Invincible = immuneReceiver;
        StepScenery(bolt);
        Assert.Equal(immunePlayer ? 16 : 12, player.Health.Floor());
        StepScenery(target);
        Assert.Equal(immuneReceiver ? 0 : 1, engine.Entities.OfType<X2EnemyExplosion>().Count());
        if (!immuneReceiver)
        {
            Assert.False(target.Visible);
            Assert.False(target.MarkedToRemove);
        }
    }

    [Fact]
    public void RightodStrikeCanStillHurtThePlayerAfterClaimingOneEnemy()
    {
        var (dispatcher, bolt, player, _) = PrepareRightodStrike();
        PrepareFacingSprite<X2EnemyExplosion>("X2 Enemy Explosion", "Original", 9);
        var target = RightodInHunt(dispatcher);
        StepScenery(bolt);
        StepScenery(target);
        Assert.Single(engine.Entities.OfType<X2EnemyExplosion>());
        Assert.Equal(16, player.Health.Floor());
        player.Origin = bolt.Origin;
        StepScenery(bolt);
        Assert.Equal(12, player.Health.Floor());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RightodStrikeChecksTheActiveBurnerAndNotTheOngoingDashAfterImmersion(bool water)
    {
        var (_, bolt, player, _) = PrepareRightodStrike(10);
        PrepareFacingSprite<X2SpeedBurnerWeapon>(BaseEngine.SpeedBurnerSheet, "Original", 32);
        PrepareFacingSprite<X2SpeedBurnerWeapon>(BaseEngine.SpeedBurnerAuraSheet, "Original", 32);
        if (water)
            engine.World.ForegroundLayout.AddMap((112, 48), CollisionData.WATER);
        ((LadderGapPhysicsTests.Probe)player).EnableVehicleCollisions();
        player.Origin = bolt.Origin.RoundToFloor();
        engine.AllowSimultaneousWeaponFamilies = true;
        var aura = engine.Entities.Create<X2SpeedBurnerWeapon>(new
        {
            Origin = player.Origin, PlayerOwner = player, Charged = true, InitialDirection = Direction.RIGHT
        }).Target;
        aura.Spawn();
        FinishSpawn(aura);
        Assert.True(aura.ControlsPlayer(player));
        Assert.Equal(!water, aura.Visible);
        StepScenery(bolt);
        Assert.Equal(water ? 12 : 16, player.Health.Floor());
    }

    [Fact]
    public void RightodStrikeSuppressesOnlyTheEnemySearchDuringTheSendersInvincibility()
    {
        var (dispatcher, bolt, player, _) = PrepareRightodStrike();
        PrepareFacingSprite<X2EnemyExplosion>("X2 Enemy Explosion", "Original", 9);
        var target = RightodInHunt(dispatcher);
        var index = X2MovieActor(bolt, dispatcher).GetProperty("controller").GetProperty("imageIndex").GetInt32();
        var head = Assert.IsAssignableFrom<Sprite>(engine.Entities[index]);
        head.Invincible = true;
        player.Origin = target.Origin;
        StepScenery(bolt);
        Assert.Equal(12, player.Health.Floor());
        Assert.Equal(0, target.LightningReaction);
        head.Invincible = false;
        target.Origin = bolt.Origin;
        StepScenery(bolt);
        Assert.Equal(6, target.LightningReaction);
        Assert.Equal(12, player.Health.Floor());
    }

    [Fact]
    public void RightodStrikeDoesNotFilterZeroHpOrHiddenActiveDescriptors()
    {
        var (dispatcher, bolt, _, _) = PrepareRightodStrike();
        var target = RightodInHunt(dispatcher);
        typeof(Sprite).GetMethod("InitializeHealth", System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)!.Invoke(target, [(FixedSingle)0]);
        target.Visible = false;
        Assert.True(target.Alive);
        Assert.Equal(0, target.Health.Floor());
        StepScenery(bolt);
        Assert.Equal(6, target.LightningReaction);
    }

    [Fact]
    public void RightodStrikeHoldsTheTwoFlagsThroughTheFlashAndResetsAtTheNextWait()
    {
        var (dispatcher, bolt, _, _) = PrepareRightodStrike(2, -19);
        PrepareFacingSprite<X2EnemyExplosion>("X2 Enemy Explosion", "Original", 9);
        var target = RightodInHunt(dispatcher);
        target.Origin = bolt.Origin;
        target.MarkForLightning();
        StepScenery(bolt);
        Assert.Equal(6, target.LightningReaction);
        Assert.True(target.Marker.Marked);
        StepScenery(target);
        Assert.Equal(4, target.LightningReaction);
        Assert.True(target.Marker.Marked);
        StepScenery(target);
        Assert.True(target.MarkedToRemove);
        for (int age = 3; age <= 48; ++age)
        {
            if (age > 3) StepScenery(bolt);
            var control = X2MovieActor(bolt, dispatcher).GetProperty("controller");
            Assert.Equal(age < 48, control.GetProperty("energized").GetBoolean());
            Assert.Equal(age < 48, control.GetProperty("struckReceiver").GetBoolean());
        }
        Assert.Equal(120, bolt.Remaining);
    }

    [Fact]
    public void RightodStrikeKeepsTheContactAndStageSlotsWithoutAResidentImage()
    {
        var (dispatcher, bolt, player, _) = PrepareRightodStrike(noArt: true);
        player.Origin = RightodStrikeAfterThree(0, 0);
        StepScenery(bolt);
        Assert.Equal(12, player.Health.Floor());
        var owner = X2MovieActor(bolt, dispatcher).GetProperty("controller");
        Assert.True(owner.GetProperty("drawRequested").GetBoolean());
        var index = owner.GetProperty("imageIndex").GetInt32();
        var source = Assert.IsAssignableFrom<Sprite>(engine.Entities[index]);
        Assert.False(source.Visible);
        Assert.Null(source.CurrentAnimation);
        Assert.False(source.CheckTouchingEntities);

        var trail = Assert.Single(engine.Entities.OfType<X2RightodTrail>());
        StepScenery(trail);
        CompleteSpawns();
        Assert.Equal(7, engine.Entities.OfType<X2RightodTrail>().Count());
        foreach (var part in engine.Entities.OfType<X2RightodTrail>())
        {
            StepScenery(part);
            Assert.False(part.Visible);
            Assert.False(part.CheckTouchingEntities);
            Assert.Null(part.CurrentAnimation);
        }
        Assert.Equal(12, player.Health.Floor());
    }

    private sealed class EmptyLightningDescriptor : Sprite
    {
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    [Fact]
    public void RightodStrikeSkipsAnActiveSlotWithoutADescriptor()
    {
        var (dispatcher, bolt, _, _) = PrepareRightodStrike();
        var type = typeof(EmptyLightningDescriptor);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new(type) { Called = true };
        var empty = engine.Entities.Create<EmptyLightningDescriptor>().Target;
        empty.Alive = true;
        empty.Origin = RightodStrikeAfterThree(0, 0);
        Assert.True(dispatcher.AllocateLinkedEnemy(empty, out _));
        var target = RightodInHunt(dispatcher);
        StepScenery(bolt);
        Assert.Equal(6, target.LightningReaction);
    }
}
