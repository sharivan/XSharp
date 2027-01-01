using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, true, false)]
    [InlineData(true, true, false)]
    [InlineData(false, true, true)]
    [InlineData(false, false, false)]
    public void X2CrystalHunterLethalHitReservesTheFlashOnTheNextWeaponPass(
        bool fromRight, bool gameplayModule, bool full)
    {
        // Moth Stage (begin with burner), samples 402..410. Translate both
        // actors together. The other side exercises the reflected shield box.
        PrepareEventSpawning();
        // Disk Boy setup creates the shared effect pool. Its allocation
        // policy is fixed on first creation, before any actor is spawned.
        engine.UseOriginalObjectSlots = true;
        Prepare(typeof(DiskBoy08));
        PrepareFacingSprite<X2CrystalHunterWeapon>(BaseEngine.CrystalHunterSheet, "Original", 16);
        PrepareFacingSprite<NativeImpactSpark>("X Effects", "WallKickEffect", 1);
        var player = Target();
        player.Origin = (fromRight ? 400 : -200, 100);
        var body = (DiskBoy08) Spawn(typeof(DiskBoy08));
        CompleteDiskSpawns();
        TickDisk();
        TickDisk();
        var shield = Assert.Single(engine.Entities.OfType<DiskBoyShield>());
        if (gameplayModule)
        {
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(PlayerWeaponController).AssemblyQualifiedName!] =
                new(typeof(PlayerWeaponController)) { Called = true };
            var controller = engine.Entities.Create<PlayerWeaponController>().Target;
            controller.Spawn();
            controller.NotifySpawn();
            controller.PostSpawn();
        }

        var small = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        Assert.True(small.UsesNativeSlots);
        Assert.Equal(40, small.FreeCount);
        // One standing palette, then a reused effect slot with its own Y fraction.
        Assert.True(small.TryAllocate(1000, out _));
        Assert.True(small.TryAllocate(1001, out _));
        small.Release(1001, new Vector(0, 0.25));
        if (full)
            for (int i = 1; i < 40; i++) Assert.True(small.TryAllocate(1000 + i, out _));
        int available = small.FreeCount;
        var weapons = SnesObjectPoolController.X2PlayerWeapons(engine);
        Assert.True(weapons.Pool.TryAllocate(2000, out _));
        weapons.Pool.Release(2000, new Vector(0.25, 0.0625));
        var shot = engine.Entities.Create<X2CrystalHunterWeapon>(new
        {
            PlayerOwner = player,
            InitialDirection = fromRight ? Direction.LEFT : Direction.RIGHT,
            Origin = body.Origin + new Vector(fromRight ? 26 : -26, 16)
        }).Target;
        shot.SpawnInSlot(weapons);
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.True(shot.CanHit(shield));
        var expected = body.Origin + new Vector(fromRight ? 19 : -19, 11);
        Advance(shield);
        Assert.Equal(CrystalHunterPhase.Retired, shot.OriginalState.Phase);
        Assert.False(shield.IsCrystallized);
        Assert.Equal(16, body.Health.Floor());
        Assert.Empty(engine.Entities.OfType<NativeImpactSpark>());
        Assert.Equal(available, small.FreeCount);

        // The target has already reacted. Use the contact saved before recoil.
        shield.Origin += new Vector(23, -12);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        Advance(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(9, weapons.Pool.FreeCount);
        if (full || !gameplayModule)
        {
            Assert.Empty(engine.Entities.OfType<NativeImpactSpark>());
            Assert.Equal(available, small.FreeCount);
            return;
        }

        var spark = Assert.Single(engine.Entities.OfType<NativeImpactSpark>());
        Assert.True(spark.Spawning && spark.InitializeInCurrentUpdate);
        Assert.Equal(0x10D8, spark.WeaponSlotAddress);
        Assert.Equal(0x1838, spark.NativeSlotAddress);
        Assert.Equal(9, spark.NativeDispatchId);
        spark.NotifySpawn();
        spark.PostSpawn();
        Assert.Equal(expected + new Vector(0, 0.25), spark.Origin);
        X2WallDustOriginalState[] frames =
        [
            new(4, 0, 0, 0xC6B2), new(3, 0, 0, 0xC6B2), new(2, 0, 0, 0xC6B2),
            new(1, 0, 0, 0xC6B2), new(2, 0, 1, 0xC6B5), new(1, 0, 1, 0xC6B5),
            new(2, 128, 2, 0xC6B8)
        ];
        foreach (var frame in frames)
        {
            Assert.Equal(frame, spark.OriginalState);
            Assert.False(spark.MarkedToRemove);
            Assert.Equal(available - 1, small.FreeCount);
            // The camera admits Item Tracer while the contact flash still owns
            // the lower slot. This determines the next effect allocation.
            if (frame is { AnimationFrame: 1, AnimationRemaining: 1 })
            {
                Assert.True(small.TryAllocate(2001, out var target));
                Assert.Equal(0x1858, target.Address);
                small.Release(2001, Vector.NULL_VECTOR);
            }
            Advance(spark);
        }
        Assert.True(spark.MarkedToRemove);
        Assert.Equal(available, small.FreeCount);

        static void Advance(Entity actor)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }
}

[Collection("Engine singleton")]
public sealed class X2ImpactArtTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WallKickUsesTheFirstImpactCellAndFollowsTheSlotFlip(bool right)
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        stage.LoadX2(3, 1);
        var flash = stage.Game.Entities.Create<NativeWallKickDust>().Target;
        flash.FacingRight = right;
        flash.Origin = stage.Game.Camera.Origin;
        flash.Spawn();
        flash.NotifySpawn();
        flash.PostSpawn();
        Assert.Equal("X Weapons", flash.SpriteSheetName);
        Assert.Equal("X2/LemonShotExplode", flash.CurrentAnimationName);
        Assert.Equal(0, flash.CurrentAnimation.CurrentFrame);
        Assert.True(flash.MirrorAnimationFromDirection);
        Assert.Equal(right, flash.Direction != flash.DefaultDirection);
        Assert.False(flash.Visible);
        flash.PreThink();
        flash.DoFrame();
        flash.PostThink();
        Assert.True(flash.Visible);
        Assert.Equal(0, flash.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void ImpactSelectsTheThreeWeaponCellsForFourTwoAndOneTicks()
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        stage.LoadX2(3, 1);
        var host = stage.Game;
        var spark = host.Entities.Create<NativeImpactSpark>().Target;
        spark.Origin = host.Camera.Origin;
        spark.Spawn();
        spark.NotifySpawn();
        spark.PostSpawn();
        Assert.Equal("X Weapons", spark.SpriteSheetName);
        Assert.False(spark.MirrorAnimationFromDirection);
        Assert.Equal("X2/LemonShotExplode", spark.CurrentAnimationName);
        var sequence = spark.SpriteSheet.GetFrameSequence(spark.CurrentAnimationName);
        Assert.Equal(7, sequence.Count);
        for (int age = 0; age < sequence.Count; ++age)
        {
            int image = age < 4 ? 0 : age < 6 ? 1 : 2;
            Assert.Equal(image, spark.OriginalState.AnimationFrame);
            var frame = sequence[spark.CurrentAnimation.CurrentFrame];
            int edge = -6 - image;
            Assert.Equal((edge, edge), (frame.BoundingBox.Mins.X.Floor(), frame.BoundingBox.Mins.Y.Floor()));
            Assert.False(spark.Animating);
            spark.PreThink();
            spark.DoFrame();
            spark.PostThink();
        }
        Assert.True(spark.MarkedToRemove);
    }
}
