using System.Collections.Generic;
using System.Linq;
using XSharp.Bosses.X1;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Entities.Enemies.Snowball;
using XSharp.Engine.Entities.Objects;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static List<Sprite> ObjectsBackToFront(params Sprite[] source)
    {
        List<Sprite> result = [];
        foreach (var actor in source)
        {
            int index = actor.GetSpawnPriority(result);
            result.Insert(index < 0 ? result.Count : index, actor);
        }
        return result;
    }

    [Theory]
    [InlineData(8, 2, 0x20, 0x2B, 0)]
    [InlineData(3, 0, 0xF0, 0x7A, 0x40)]
    [InlineData(10, 1, 0x20, 0x29, 0)]
    public void X1ObjectOrderBattonTrailRetainsAttributesAndRetiresAfterTheTerminalImage(
        int stage, int group, byte before, byte after, byte tile)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        SelectX1SlotResources(stage, group);
        Prepare(typeof(BattonBone));
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31);
        var ram = new byte[8192];
        ram[0x1928 + 17] = before;
        effects.Pool.RestoreVacantRecords(ram);
        engine.Camera.SetOrigin(128, 128, false);
        BattonBoneTrail trail = engine.Entities.Create<BattonBoneTrail>();
        trail.Origin = (80, 80);
        engine.RetainX1SmallEffectPosition(trail, 0);
        trail.Spawn();
        engine.spawnedEntities.Remove(trail);
        FinishSpawn(trail);
        Assert.Equal(after, effects.Pool.ReadRetainedByte(trail.Index, 17));
        Assert.Equal(6, effects.Pool.ReadRetainedByte(trail.Index, 18));
        Assert.Equal(tile, effects.Pool.ReadRetainedByte(trail.Index, 24));
        Assert.Equal<byte?>((byte)((after >> 1) & 7), trail.OriginalObjectPalette);
        Assert.Equal<byte?>((byte)((after >> 4) & 3), trail.OriginalObjectPriority);
        Assert.Equal((after & 64) == 0 ? Direction.LEFT : Direction.RIGHT, trail.Direction);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int age = 0; age <= 19; age++)
        {
            if (age > 0) clock.SetValue(engine, engine.FrameCounter + 1);
            TickRecoveryActor(trail);
            Assert.Equal(age == 19, trail.MarkedToRemove);
            if (age == 19) break;
            Assert.Equal(age > 0, trail.Visible);
            Assert.Equal(9 + age / 6, trail.CurrentAnimation.CurrentFrame);
            Assert.Equal(new XSharp.Math.Fixed.Geometry.Vector(80, 80), trail.Origin);
        }
    }

    [Fact]
    public void SigmaThreeBossesRespectTheSameLayerWhenLowBurstSlotsAreReused()
    {
        PrepareEventSpawning();
        var smoke = new X1BossSmoke { NativeSlot = 1 };
        var early = new X1SmallExplosionEffect { NativeSlot = 0 };
        var late = new X1SmallExplosionEffect { NativeSlot = 2 };
        var player = Target();
        var octopus = new Octopus();
        Sprite[] order = [octopus, player, late, early, smoke];
        Assert.Equal(order, ObjectsBackToFront(smoke, early, player, octopus, late));
        Assert.Equal(order, ObjectsBackToFront(octopus, late, player, smoke, early));

        var mammoth = new Mammoth();
        var trunk = new MammothTrunk();
        Assert.Equal(new Sprite[] { mammoth, trunk, player, late, early, smoke },
            ObjectsBackToFront(late, player, trunk, smoke, mammoth, early));
    }

    [Fact]
    public void X1ObjectOrderPacksSmokeAheadOfExplosionsAndOrdinaryEnemiesBehindX()
    {
        PrepareEventSpawning();
        var smoke = new X1BossSmoke();
        var burst = new X1SmallExplosionEffect();
        var dust = new X1DashDust();
        var boss = new ChillPenguin();
        var capsule = new ArmorCapsule();
        var image = new X1ArmorCapsuleHologramEffect();
        var igloo = new Igloo();
        var platform = new HoverPlatform();
        var player = Target();
        boss.CameraEventSlotAddress = 0xE68;
        image.CameraEventSlotAddress = 0xEA8;
        platform.CameraEventSlotAddress = 0xEE8;
        Sprite[] expected = [igloo, platform, image, boss, player, capsule, burst, smoke];
        Assert.Equal(expected, ObjectsBackToFront(smoke, player, boss, capsule, image, igloo, platform, burst));
        Assert.Equal(expected, ObjectsBackToFront(expected.Reverse().ToArray()));
        Assert.Equal(new Sprite[] { igloo, dust, smoke }, ObjectsBackToFront(smoke, dust, igloo));
    }

    [Fact]
    public void X1ObjectOrderUsesTheWeaponAndEnemySweepsBeforeTheSmallEffectSweep()
    {
        PrepareEventSpawning();
        var full = new XSharp.Engine.Entities.Weapons.X1FullCharge();
        var early = new X1SmallExplosionEffect { NativeSlot = 0 };
        var late = new X1DashDust { NativeSlot = 1 };
        var ball = new Snowball { CameraEventSlotAddress = 0x1068 };
        Sprite[] expected = [late, early, ball, full];
        Assert.Equal(expected, ObjectsBackToFront(full, early, late, ball));
        Assert.Equal(expected, ObjectsBackToFront(ball, late, early, full));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    [InlineData(6)]
    [InlineData(255)]
    [InlineData(2)]
    public void X1ObjectOrderDashSparkAndSnowballRetainTheirOwnSlotSelector(byte selector)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31);
        var enemies = SnesObjectPoolController.GetOrCreate(engine, 0xE68, 64, 15);
        var ram = new byte[8192];
        ram[0x1928 + 18] = ram[0x1948 + 18] = selector;
        ram[0xE68 + 18] = selector;
        effects.Pool.RestoreVacantRecords(ram);
        enemies.Pool.RestoreVacantRecords(ram);
        var spark = new X1MovementFlash { Index = 20 };
        var snow = new Snowball { Index = 21 };
        var pulse = new X1HurtPulse { Index = 22 };
        effects.ReserveAtUntilDeath(spark, 0);
        effects.ReserveAtUntilDeath(pulse, 1);
        Assert.Equal(selector, pulse.ReleasedQueue);
        Assert.True(enemies.TryReserveUntilDeath(snow, out var slot));
        snow.CameraEventSlotAddress = slot.Address;
        var player = Target();
        foreach (Sprite actor in new Sprite[] { spark, snow, pulse })
        {
            var ordered = selector is 4 or 6 ? new Sprite[] { actor, player } : [player, actor];
            Assert.Equal(ordered, ObjectsBackToFront(player, actor));
            Assert.Equal(ordered, ObjectsBackToFront(actor, player));
        }
    }
}
