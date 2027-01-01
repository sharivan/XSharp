using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Engine.Demos;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(255, 255, false)]
    [InlineData(255, 80, true)]
    [InlineData(80, 80, false)]
    [InlineData(80, 79, false)]
    public void ReplacingTheArrivalMarkerWithIdleSetsThePendingBitOnce(byte marker, byte ticks, bool pending)
    {
        var parts = new X3ArmorFollowers();
        parts.Seed(BizHawkStart.DecodeArmor(OriginalGame.X3, 10, 0));
        parts.Advance((4, 8), true, true, 62, 1, false, false);
        parts.Advance((4, 8), true, true, 0, marker, false, false);
        Assert.False(parts.PlayerPending);
        parts.Advance((4, 8), true, true, 0, ticks, false, false);
        Assert.Equal(pending, parts.PlayerPending);
        Assert.Equal(pending, parts.Arms.Pose.Pending);
        Assert.Equal(pending, parts.Legs.Pose.Pending);
        parts.Advance((4, 8), true, true, 54, 1, false, false);
        Assert.False(parts.PlayerPending);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void PlacedX3HealthUsesTheItemWalkBeforeSmallEffects(bool large)
    {
        var item = PlaceX3Health(large, reuseSlot: true);
        var later = new BigHealthRecover { SpawnOnNear = true, DurationFrames = 0, CameraEventSlotAddress = 0x1548 };
        var flash = new X3WallKickFlash { CameraEventSlotAddress = 0x1858 };
        Assert.Equal((byte)0, item.ReleasedQueue);
        Assert.Equal((byte)0, later.ReleasedQueue);
        Assert.Equal(-1, item.GetSpawnPriority([flash, engine.Player]));
        Assert.Equal(-1, item.GetSpawnPriority([flash, later]));
        Assert.Equal(1, later.GetSpawnPriority([flash, item]));
        Assert.Null(new BigHealthRecover().ReleasedQueue);
    }

    private HeadGunnerShot FirstPooledGunnerShot()
    {
        var gun = SpawnHeadGunner(true);
        var core = new MMXCoreLoader();
        typeof(MMXCore).GetProperty("Type")!.SetValue(core, (byte)OriginalGame.X3);
        Set("mmx", core);
        EnableX3ProjectileSlots();
        engine.Camera.SetOrigin((128, 112), false);
        StepHeadGunner(gun, 60);
        CompleteSpawns();
        return Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
    }

    [Fact]
    public void HeadGunnerShotAndPuffsKeepTheSeparateProjectileAndEffectWalks()
    {
        var shot = FirstPooledGunnerShot();
        StepHeadGunner(shot, 6);
        CompleteSpawns();
        var trail = Assert.Single(engine.Entities.OfType<X3MovementTrail>());
        var later = new HeadGunnerShot { SlotAddress = 0x1358 };
        var flash = new X3WallKickFlash { CameraEventSlotAddress = 0x1878 };
        Assert.Equal((byte)4, shot.ReleasedQueue);
        Assert.Equal(0, later.GetSpawnPriority([shot]));
        Assert.Equal(-1, shot.GetSpawnPriority([later]));
        Assert.Equal((byte)2, trail.ReleasedQueue);
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        Assert.True(effects.TryGetOwnedSlot(trail.Index, out var slot));
        Assert.Equal(0x1818, slot.Address);
        Assert.Equal(-1, trail.GetSpawnPriority([flash, shot]));
        Assert.Equal(0, flash.GetSpawnPriority([trail]));
        Assert.Equal(0, shot.GetSpawnPriority([flash]));
        Assert.Null(new X3MovementTrail().ReleasedQueue);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GunnerRetirementRequestsOneSmallExplosionEvenWhenTheLastSlotIsOccupied(bool occupied)
    {
        Floor();
        PrepareEnemyExplosion();
        var type = typeof(X3SmallExplosionEffect);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var shot = FirstPooledGunnerShot();
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var ram = new byte[8192];
        for (int i = 0; i < (occupied ? 40 : 39); i++) ram[0x1818 + i * 32] = 1;
        ram[0x1CF8 + 4] = 85;
        ram[0x1CF8 + 7] = 61;
        effects.ImportInitialState(ram);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        engine.World.ForegroundLayout.AddMap((128, 80), XSharp.Engine.Collision.CollisionData.SOLID);
        StepHeadGunner(shot, 5);
        Assert.False(shot.Visible);
        Assert.Empty(cues);
        Assert.Empty(engine.Entities.OfType<X3SmallExplosionEffect>());
        StepHeadGunner(shot, 1);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(0x23, Assert.Single(cues).Command);
        Assert.False(effects.HasFree);
        if (occupied)
        {
            Assert.Empty(engine.Entities.OfType<X3SmallExplosionEffect>());
            return;
        }
        var effect = Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
        Assert.Equal(0x1CF8, effect.CameraEventSlotAddress);
        Assert.Equal((byte)0, effect.ReleasedQueue);
        Assert.Equal((shot.Origin.X.Floor() << 8) + 85, effect.Origin.X.RawValue >> 8);
        Assert.Equal((shot.Origin.Y.Floor() << 8) + 61, effect.Origin.Y.RawValue >> 8);
    }
}
