using System.Reflection;
using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(32768, 32896)]
    [InlineData(33623, 35553)]
    public void RayBitDropConsumesItsNativeRngStepEvenWhenTheEntityListIsFull(ushort seed, ushort expected)
    {
        var body = PrepareNativeRayBit();
        engine.RNG.UpdateSeed(seed);
        var advances = new List<(ushort Before, ushort After)>();
        engine.RNG.Advanced += (before, after) => advances.Add((before, after));
        var count = typeof(XSharp.Engine.Entities.EntityFactory).GetField("count", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int previous = engine.Entities.Count;
        try
        {
            count.SetValue(engine.Entities, Consts.MAX_ENTITIES);
            body.GetType().GetMethod("DropItems", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(body, null);
        }
        finally { count.SetValue(engine.Entities, previous); }
        Assert.Equal(expected, engine.RNG.Value);
        Assert.Equal((seed, expected), Assert.Single(advances));
        Assert.Equal(previous, engine.Entities.Count);
    }
    [Theory]
    [InlineData(159, typeof(XSharp.Engine.Entities.Items.SmallHealthRecover))]
    [InlineData(198, typeof(XSharp.Engine.Entities.Items.BigHealthRecover))]
    [InlineData(223, typeof(XSharp.Engine.Entities.Items.SmallAmmoRecover))]
    [InlineData(243, typeof(XSharp.Engine.Entities.Items.BigAmmoRecover))]
    [InlineData(253, typeof(XSharp.Engine.Entities.Items.LifeUp))]
    public void RayBitUsesTheNativeDropBandsAndCreatesTheSelectedItemAtItsOrigin(ushort seed, Type expectedType)
    {
        AssertRowOneDrop(PrepareNativeRayBit(), seed, expectedType);
    }

    [Fact]
    public void JammingerDropsLargeHealthFromPenguinPostCapsuleFrame187()
    {
        AssertRowOneDrop(PrepareNativeJamminger((80, 100)), 6029, typeof(XSharp.Engine.Entities.Items.BigHealthRecover));
        Assert.Equal((ushort)18131, engine.RNG.Value);
    }

    private void PrepareDropSheet(Type expectedType)
    {
        Get<Dictionary<string, XSharp.Engine.Graphics.PrecacheAction>>("precacheActions")[expectedType.AssemblyQualifiedName!] =
            new(expectedType) { Called = true };
        var sheet = new MemorySheet();
        foreach (string name in new[] { "SmallHealthRecoverDropping", "SmallHealthRecoverIdle", "BigHealthRecoverDropping", "BigHealthRecoverIdle", "SmallAmmoRecover", "BigAmmoRecover", "LifeUp" })
            sheet.AddFrameSquence(name).AddFrame(new XSharp.Math.Fixed.Geometry.Box(0,0,8,8), new XSharp.Math.Fixed.Geometry.Box(-4,-4,8,8));
        var sheets = Get<List<XSharp.Engine.Graphics.SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["X Weapons"] = sheets.Count;
        sheets.Add(sheet);
    }

    private void AssertRowOneDrop(XSharp.Engine.Entities.Enemies.Enemy body, ushort seed, Type expectedType)
    {
        PrepareDropSheet(expectedType);
        engine.RNG.UpdateSeed(seed);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        body.GetType().GetMethod("DropItems", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(body, null);
        var item = Assert.Single(engine.Entities.OfType<XSharp.Engine.Entities.Items.Item>());
        Assert.Equal(expectedType, item.GetType());
        Assert.Equal(body.Origin, item.Origin);
        Assert.Equal(1, draws);
    }

    [Fact]
    public void NativeNoItemBandStillDrawsOnceAndInvalidRowsLeaveRuntimeStateUntouched()
    {
        PrepareNativeRayBit();
        engine.RNG.UpdateSeed(32768);
        int count = engine.Entities.Count, draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        engine.DropOriginalX1Item((100, 100), 1);
        Assert.Equal((ushort)32896, engine.RNG.Value);
        Assert.Equal(1, draws);
        Assert.Equal(count, engine.Entities.Count);
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.DropOriginalX1Item((100, 100), 2));
        Assert.Equal((ushort)32896, engine.RNG.Value);
        Assert.Equal(1, draws);
    }
    [Fact]
    public void RayBitNonfatalDamageAndSilentRetirementDoNotDrawForDrops()
    {
        var body = PrepareNativeRayBit();
        engine.RNG.UpdateSeed(33623);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        body.Hurt(body, 1);
        Assert.Equal(3, body.Health.Floor());
        body.Kill();
        Assert.Equal(0, draws);
        Assert.Equal((ushort)33623, engine.RNG.Value);
        Assert.Empty(engine.Entities.OfType<XSharp.Engine.Entities.Items.Item>());
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ColumnEventsRecycleRetiredSubpixelsOnlyWithNativeSlots(bool useSlots)
    {
        PrepareEventSpawning();
        PrepareNativeRayBit();
        engine.UseOriginalObjectSlots = useSlots;
        engine.Camera.SetOrigin(128, 128, false);
        var first = engine.AddRayBit(0, (347, 100)).Target;
        var next = engine.AddRayBit(0, (411, 110)).Target;
        var spawner = Assert.Single(engine.Entities.OfType<XSharp.Engine.Entities.CameraEventSpawner>());
        spawner.OnCameraUpdated();
        engine.Camera.SetOrigin(192, 128, false);
        spawner.OnCameraUpdated();
        Assert.True(first.Spawning);
        Assert.False(next.Spawning);
        Assert.Equal(useSlots ? 0x0E68 : 0, first.CameraEventSlotAddress);
        first.Origin = (311.5, 80.75);
        first.Kill();
        Assert.Equal(0, first.CameraEventSlotAddress);
        engine.Camera.SetOrigin(256, 128, false);
        spawner.OnCameraUpdated();
        Assert.True(next.Spawning);
        Assert.Equal(useSlots ? 0x0E68 : 0, next.CameraEventSlotAddress);
        FinishSpawn(next);
        Assert.Equal(new XSharp.Math.Fixed.Geometry.Vector(useSlots ? 411.5 : 411, useSlots ? 110.75 : 110), next.Origin);
    }

    [Fact]
    public void RayBitPlacementUsesTheNativeEnteringColumnBeforeItsBoundsReachTheViewport()
    {
        PrepareEventSpawning();
        PrepareNativeRayBit();
        engine.Camera.SetOrigin(128, 128, false);
        var actor = engine.AddRayBit(0, (347, 100)).Target;
        Assert.True(actor.SpawnOnCameraColumn);
        Assert.True(actor.Respawnable);
        var spawner = Assert.Single(engine.Entities.OfType<XSharp.Engine.Entities.CameraEventSpawner>());
        spawner.OnCameraUpdated();
        Assert.False(actor.Spawning);
        engine.Camera.SetOrigin(191, 128, false);
        spawner.OnCameraUpdated();
        Assert.False(actor.Spawning);
        engine.Camera.SetOrigin(192, 128, false);
        spawner.OnCameraUpdated();
        Assert.True(actor.Spawning);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RayBitNativeContactRunsInItsActorPassAfterPlayerWeaponMotion(bool nativeOrder)
    {
        var body = PrepareNativeRayBit();
        engine.PlayerPhysics = nativeOrder ? PlayerPhysicsProfile.MegaManXStrict : PlayerPhysicsProfile.Legacy;
        var weapon = HitNotificationProbe();
        typeof(XSharp.Engine.Entities.Weapons.Weapon).GetProperty("Shooter")!.SetValue(weapon, engine.Player);
        weapon.Origin = body.Origin;
        bool touching = (bool) weapon.GetType().GetMethod("CheckTouching", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(weapon, new object[] { body })!;
        Assert.Equal(!nativeOrder, touching);
        if (touching)
            typeof(XSharp.Engine.Entities.Weapons.Weapon).GetMethod("OnStartTouch", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(weapon, new object[] { body });
        Assert.Equal(nativeOrder ? 4 : 3, body.Health.Floor());
        TickRayBitActor(body); // Its reviewed root checks weapons after advancing the controller.
        Assert.Equal(3, body.Health.Floor());
        Assert.Equal(1, weapon.HitNotifications);
        Assert.Equal(1, weapon.AcceptedCallbacks);
    }
}
