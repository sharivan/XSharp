using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.GunVolt;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    public sealed class ColumnPlacementProbe : Entity
    {
        protected override Box GetHitbox()
        {
            return Box.EMPTY_BOX;
        }
    }
    public sealed class ColumnSpriteProbe : Sprite
    {
        protected override Box GetHitbox()
        {
            return Box.EMPTY_BOX;
        }

        protected override void OnCreateResources()
        {
        }
    }
    [Fact]
    public void X2DiagonalScanReservesHorizontalColumnBeforeVerticalStrip()
    {
        PrepareEventSpawning();
        PrepareFacingSprite<Aclanda>("Aclanda", "Original", AclandaSpriteFrames.Frames.Length);
        engine.UseOriginalObjectSlots = true;
        Target();
        var later = engine.AddAclanda(0x40, (128, 260)).Target;
        var earlier = engine.AddAclanda(0x40, (64, 260)).Target;
        var corner = engine.AddAclanda(0x40, (288, 245)).Target;
        var dispatcher = engine.Entities.OfType<X2ActorDispatcher>().Single();
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        dispatcher.OnCameraUpdated();
        Assert.False(corner.Spawning || earlier.Spawning || later.Spawning);
        engine.Camera.SetOrigin(160, 129, false);
        dispatcher.OnCameraUpdated();
        Assert.Equal(0x0D18, corner.NativeSlotAddress);
        Assert.Equal(0x0D58, earlier.NativeSlotAddress);
        Assert.Equal(0x0D98, later.NativeSlotAddress);
    }

    private void PrepareEventSpawning()
    {
        Set("aliveEntities", new EntitySet<Entity>());
        Set("sprites", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray());
        Set("huds", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<XSharp.Engine.Entities.HUD.HUD>()).ToArray());
        foreach (var type in new[] { typeof(CameraEventSpawner), typeof(X2ActorDispatcher), typeof(SnesObjectPoolController) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        engine.Camera.SetOrigin(128, 128, false);
    }
    private void FinishSpawn(Entity entity)
    {
        typeof(BaseEngine).GetMethod("CompleteEntitySpawn", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, [entity]);
    }

    private void FinishRemoval(Entity entity)
    {
        typeof(BaseEngine).GetMethod("RemoveEntity", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, [entity, false]);
    }

    private void PrepareGunVoltPlacement()
    {
        PrepareFacingSprite<GunVolt>("GunVolt", "Idle", 1);
        var sheet = Get<List<SpriteSheet>>("spriteSheets").Last();
        foreach (string name in new[] { "PreShooting", "Shooting", "BetweenShootingMissiles", "PostShooting" })
            sheet.AddFrameSquence(name).AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AuthoredColumnActivationCreatesOneControllerWhetherSetBeforeOrAfterPlace(bool before)
    {
        PrepareEventSpawning();
        var actor = engine.Entities.Create<ColumnPlacementProbe>().Target;
        if (before)
            actor.SpawnOnCameraColumn = true;
        actor.Place();
        if (!before)
            actor.SpawnOnCameraColumn = true;
        actor.SpawnOnCameraColumn = true;
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
    }

    [Theory]
    [InlineData(false, Direction.BOTH, true)]
    [InlineData(false, Direction.LEFT | Direction.BOTH_VERTICAL, false)]
    [InlineData(true, Direction.BOTH, false)]
    public void SpriteInitialPlacementRespectsDirectionAndSelectedActivationMode(bool column, Direction sides, bool expected)
    {
        PrepareEventSpawning();
        var actor = engine.Entities.Create<ColumnSpriteProbe>(new
        {
            Origin = new Vector(200, 128),
            SpawnOnCameraColumn = column
        }).Target;
        actor.Place(true, sides);
        Assert.Equal(expected, actor.Spawning);
    }

    [Theory]
    [InlineData(0, 100, true)]
    [InlineData(0, 288, true)]
    [InlineData(0, 400, false)]
    [InlineData(128, 100, true)]
    [InlineData(128, 400, true)]
    public void GunVoltApproachGateIsTranslatedToASemanticProperty(ushort nativeSubtype, int playerX, bool expected)
    {
        PrepareEventSpawning();
        PrepareGunVoltPlacement();
        Target().Origin = (playerX, 128);
        var actor = engine.AddGunVolt(nativeSubtype, (288, 128)).Target;
        Assert.Equal(nativeSubtype != 128, actor.KillOnOffscreen);
        Assert.Equal(expected, actor.CanSpawnFromProximity());
        Assert.False(actor.Respawnable);
        Assert.True(actor.SpawnOnCameraColumn);
        Assert.DoesNotContain(EntitySchema.Describe("enemy_gunvolt", typeof(GunVolt)).Properties, p => p.Name.Equals("subid", StringComparison.OrdinalIgnoreCase) || p.Name is "Subtype" or "PersistentPresence");
    }

    [Fact]
    public void PlainPlacementsUseCameraBandsAndLeaveExplicitSpawnsAlone()
    {
        PrepareEventSpawning();
        var logical = engine.Entities.Create<ColumnPlacementProbe>(new { Origin = new Vector(319, 128) }).Target;
        var sprite = engine.Entities.Create<ColumnSpriteProbe>(new { Origin = new Vector(288, 128) }).Target;
        var manual = engine.Entities.Create<ColumnPlacementProbe>(new { Origin = new Vector(288, 128) }).Target;
        logical.Place();
        sprite.Place();
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        engine.Camera.SetOrigin(159, 128, false);
        scanner.OnCameraUpdated();
        Assert.False(logical.Spawning);
        Assert.False(sprite.Spawning);
        engine.Camera.SetOrigin(160, 128, false);
        scanner.OnCameraUpdated();
        Assert.True(logical.Spawning);
        Assert.True(sprite.Spawning);
        Assert.False(manual.Spawning);
    }

    [Fact]
    public void GunVoltUsesThePreviousSubmissionForWeaponsOnSpawnAndReentry()
    {
        PrepareEventSpawning();
        PrepareGunVoltPlacement();
        Target().Origin = (100, 128);
        var actor = engine.AddGunVolt(0, (200, 128)).Target;
        actor.Spawn();
        FinishSpawn(actor);
        Assert.False(actor.AdvanceWeaponWindow());
        Assert.True(actor.AdvanceWeaponWindow());
        actor.Origin = (engine.Camera.Right + 32, 128);
        Assert.True(actor.AdvanceWeaponWindow());
        Assert.False(actor.AdvanceWeaponWindow());
        actor.Origin -= (1, 0);
        Assert.False(actor.AdvanceWeaponWindow());
        Assert.True(actor.AdvanceWeaponWindow());
    }

    [Fact]
    public void GunVoltActivatesOnTheEnteringColumnAndNotByElapsedTimeOrPlayerDistance()
    {
        PrepareEventSpawning();
        PrepareGunVoltPlacement();
        Target().Origin = (100, 128);
        var actor = engine.AddGunVolt(0, (288, 128)).Target;
        var spawner = engine.Entities.OfType<CameraEventSpawner>().Single();
        spawner.OnCameraUpdated();
        Assert.False(actor.Spawning);
        engine.Camera.SetOrigin(159, 128, false);
        for (int i = 0; i < 12; i++)
            spawner.OnCameraUpdated();
        Assert.False(actor.Spawning);
        engine.Camera.SetOrigin(160, 128, false);
        spawner.OnCameraUpdated();
        Assert.True(actor.Spawning);
    }

    [Theory]
    [InlineData(0, 100, true)]
    [InlineData(0, 400, false)]
    [InlineData(128, 400, true)]
    public void GunVoltUsesPlayerSideEvenWhenCameraCenterHasPassedThePlacement(ushort subtype, int playerX, bool expected)
    {
        PrepareEventSpawning();
        PrepareGunVoltPlacement();
        Target().Origin = (playerX, 128);
        var actor = engine.AddGunVolt(subtype, (200, 128)).Target;
        engine.Camera.SetOrigin(320, 128, false);
        Assert.False(actor.Spawning);
        Assert.Equal(expected, actor.CanSpawnFromProximity());
        engine.Entities.OfType<CameraEventSpawner>().Single().OnCameraUpdated();
        Assert.True(expected == actor.Spawning, $"Spawning={actor.Spawning}, Player={engine.Player.Origin}, Placement={actor.ProximitySpawnOrigin}, Gate={actor.SpawnOnlyOnDirection}, Allowed={actor.CanSpawnFromProximity()}");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GunVoltExistingSettingsControlDistanceRetirement(bool persistent)
    {
        PrepareEventSpawning();
        PrepareGunVoltPlacement();
        Target().Origin = (100, 128);
        var actor = engine.AddGunVolt(persistent ? (ushort) 128 : (ushort) 0, (200, 128)).Target;
        actor.ApplyLevelProperty(nameof(Sprite.CheckCollisionWithWorld), false);
        actor.Spawn();
        FinishSpawn(actor);
        Assert.Equal(!persistent, actor.KillOnOffscreen);
        actor.Origin = (1000, 128);
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
        Assert.Equal(!persistent, actor.MarkedToRemove);
        Assert.Equal(!persistent, actor.KilledOnOffscreen);
        if (!persistent)
        {
            FinishRemoval(actor);
            Assert.Contains(actor, engine.Entities);
            Assert.Equal(new Vector(200, 128), actor.Origin);
        }
    }

    [Theory]
    [InlineData(0, false, false)]
    [InlineData(1, false, true)]
    [InlineData(64, true, false)]
    [InlineData(65, true, true)]
    [InlineData(79, true, true)]
    public void ScriverPlacementDecodesDirectionAndActivation(ushort flags, bool right, bool proximity)
    {
        PrepareEventSpawning();
        PrepareFacingSprite<Scriver>("Scriver", "Original", ScriverSpriteFrames.Frames.Length);
        var sheet = Get<List<SpriteSheet>>("spriteSheets").Last();
        foreach (string name in new[] { "Idle", "Jumping", "Landing", "Drilling", "EndDrilling" })
            sheet.AddFrameSquence(name).AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var actor = engine.AddScriver(flags, (200, 128)).Target;
        Assert.Equal(right, actor.FacesRight);
        Assert.Equal(proximity, actor.WaitForProximity);
        var properties = EntitySchema.Describe("enemy_scriver", typeof(Scriver)).Properties;
        Assert.DoesNotContain(properties, p => p.Name == "Subtype");
        Assert.Contains(properties, p => p.Name == nameof(Scriver.FacesRight));
        Assert.Contains(properties, p => p.Name == nameof(Scriver.WaitForProximity));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AclandaKeepsItsEventAfterDestructionButRearmsAfterDistanceRetirement(bool offscreen)
    {
        PrepareEventSpawning();
        PrepareFacingSprite<Aclanda>("Aclanda", "Original", AclandaSpriteFrames.Frames.Length);
        Target().Origin = (100, 128);
        var actor = engine.AddAclanda(0x40, (200, 128)).Target;
        var dispatcher = engine.Entities.OfType<X2ActorDispatcher>().Single();
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        dispatcher.OnCameraUpdated();
        Assert.True(actor.Spawning);
        FinishSpawn(actor);
        Assert.True(actor.FacesRight);
        Assert.False(actor.Respawnable);
        Assert.DoesNotContain(EntitySchema.Describe("enemy_aclanda", typeof(Aclanda)).Properties, p => p.Name == "Subtype");
        if (offscreen)
        {
            actor.Origin = (1000, 128);
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        else
            actor.Kill();
        Assert.True(actor.MarkedToRemove);
        Assert.Equal(offscreen, actor.KilledOnOffscreen);
        FinishRemoval(actor);
        engine.Camera.SetOrigin(640, 128, false);
        dispatcher.OnCameraUpdated();
        engine.Camera.SetOrigin(320, 128, false);
        dispatcher.OnCameraUpdated();
        if (offscreen)
        {
            Assert.True(actor.Spawning);
            Assert.Equal(new Vector(200, 128), actor.Origin);
        }
        else
            Assert.DoesNotContain(actor, engine.Entities);
    }
}

public sealed class CameraEventScannerTests
{
    [Theory]
    [InlineData(0, 128, true)]
    [InlineData(287, 128, true)]
    [InlineData(288, 128, false)]
    [InlineData(100, 223, true)]
    [InlineData(100, 256, false)]
    public void BootstrapUsesNativeColumnsAndExclusiveVerticalExtent(int x, int y, bool expected)
    {
        Assert.Equal(expected, new CameraEventScanner().Step(0, 0).Any(b => b.Contains((ushort) x, (ushort) y)));
    }

    [Fact]
    public void X2ReadyFillsEightRowsBeforeFollowingTheCamera()
    {
        var scanner = new CameraEventScanner();
        var bands = scanner.Step(512, 5360, preloadX2: true);
        Assert.Equal(80, bands.Length);
        Assert.Equal(new CameraEventBand(480, 5376, 32), bands[0]);
        Assert.Equal(new CameraEventBand(768, 5376, 32), bands[9]);
        Assert.Equal(new CameraEventBand(480, 5408, 32), bands[10]);
        Assert.DoesNotContain(bands, b => b.Contains(596, 5342));
        Assert.True(bands[^1].Contains(799, 5631));
        Assert.False(bands[^1].Contains(799, 5632));
        Assert.Empty(scanner.Step(512, 5360, preloadX2: true));
        Assert.Equal(new CameraEventBand(800, 5328, 288), Assert.Single(scanner.Step(544, 5360, preloadX2: true)));
    }

    [Fact]
    public void SharedScannerAgreesWithTheReviewedX2ScannerAcrossCameraDirectionsAndWrapping()
    {
        var common = new CameraEventScanner();
        var x2 = new X2EventScanner();
        foreach (var (x, y) in new (ushort, ushort)[] { (0, 0), (31, 0), (32, 0), (31, 0), (31, 1), (31, 0), (65535, 65535), (0, 0) })
            Assert.Equal(x2.Step(x, y).Select(b => (b.Column, b.Top, b.Height)), common.Step(x, y).Select(b => (b.Column, b.Top, b.Height)));
    }

    [Fact]
    public void RestoringScannerDoesNotRepeatTheInitialViewportScan()
    {
        var scanner = new CameraEventScanner();
        scanner.Step(5376, 121);
        using var stream = new MemoryStream();
        using var serializer = new XSharp.Serialization.BinarySerializer(stream);
        serializer.WriteObject(scanner);
        stream.Position = 0;
        var restored = (CameraEventScanner) serializer.ReadObject();
        Assert.Empty(restored.Step(5376, 121));
        Assert.Equal(scanner.Step(5376, 120), restored.Step(5376, 120));
    }
}
