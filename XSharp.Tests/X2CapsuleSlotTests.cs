using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0xD18)]
    [InlineData(0xD58)]
    [InlineData(0x1098)]
    public void X2CapsuleSlotImportBindsTheExactBodyAndReleasesRetainedFractions(int slot)
    {
        var body = PrepareMothCapsule(true);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        engine.CompleteGameplaySpawns();
        var ram = OpenMothCapsule(slot);
        engine.RestoreOpenX2Capsule(ram);
        engine.RestoreOpenX2Capsule(ram);
        var state = X2MovieActor(body, dispatcher);
        Assert.Equal(slot, body.CameraEventSlotAddress);
        Assert.Equal(slot, state.GetProperty("ownedSlots")[0].GetInt32());
        Assert.Equal(0x4D, state.GetProperty("dispatch").GetInt32());
        Assert.Equal("Open", state.GetProperty("controller").GetProperty("phase").GetString());
        Assert.Equal(100 + (slot - 0xD18) / 64, body.ControllerPriority);
        Assert.True(dispatcher.AllocateLinkedEnemy(engine.Player, out var neighbor));
        Assert.Equal(slot == 0xD18 ? 0xD58 : 0xD18, neighbor.Address);
        dispatcher.ReleaseEnemySlot(engine.Player);
        body.RetireForProximity();
        Assert.Equal(0, body.CameraEventSlotAddress);
        if (slot != 0xD18) return;
        Assert.True(dispatcher.AllocateLinkedEnemy(engine.Player, out var reused));
        Assert.Equal(0xD18, reused.Address);
        Assert.Equal(192, reused.FractionY);
        dispatcher.ReleaseEnemySlot(engine.Player);
    }

    [Fact]
    public void X2CapsuleSlotImportNeverMovesALiveOwnerOrSubstitutesAnotherAddress()
    {
        var body = PrepareMothCapsule(true);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        engine.CompleteGameplaySpawns();
        Assert.True(dispatcher.AllocateLinkedEnemy(engine.Player, out var occupied));
        Assert.Equal(0xD18, occupied.Address);
        engine.RestoreOpenX2Capsule(OpenMothCapsule());
        Assert.False(body.Alive || body.Spawning);
        Assert.Equal(0, body.CameraEventSlotAddress);
        Assert.Empty(body.Childs);
        dispatcher.ReleaseEnemySlot(engine.Player);
        engine.RestoreOpenX2Capsule(OpenMothCapsule());
        Assert.Equal(0xD18, body.CameraEventSlotAddress);
    }

    [Theory]
    [InlineData(true, 1600, true)]
    [InlineData(false, 1600, false)]
    [InlineData(true, 1632, false)]
    public void X2CapsuleSlotScansTheNativeMarkerBeforeSetupMovesTheBody(bool native, int bodyX, bool admitted)
    {
        PrepareX2CameraPool(true);
        PrepareFacingSprite<ArmorCapsule>(X2CapsulePresentation.BodyKey, "Original", 14);
        var type = typeof(CapsuleSolid);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Target().Origin = (1400, 1183);
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        fixture["level.json"]["stageId"] = 1;
        fixture["level.json"]["nativeControllers"] = native;
        fixture["events/native.json"] = JsonSerializer.SerializeToNode(new[]
        {
            new { type = 3, id = 0x4D, subtype = 0, x = 1568, y = 1154 }
        });
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = "func_capsule",
            Properties = new { Game = "X2", Part = "Body", origin = new { x = bodyX, y = 1154 },
                CameraTarget = new { x = 1408, y = 1024 } }
        }));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);
        var body = Assert.Single(engine.Entities.OfType<ArmorCapsule>());
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        engine.CompleteGameplaySpawns();
        var memory = new byte[8192];
        memory[0xD1C] = 64;
        memory[0xD1F] = 192;
        dispatcher.ImportInitialEnemyPool(memory);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.SetOrigin(1311 + 128, 1024 + 128, false);
        scanner.OnCameraUpdated();
        Assert.False(body.Spawning);
        engine.Camera.SetOrigin(1314 + 128, 1024 + 128, false);
        scanner.OnCameraUpdated();
        Assert.Equal(admitted, body.Spawning);
        if (!admitted) return;
        Assert.Equal(new Vector(1568.25, 1154.75), body.Origin);
        Assert.Equal(new Vector(1600, 1154), body.ProximitySpawnOrigin);
        engine.CompleteGameplaySpawns();
        Assert.True(body.Alive);
        Assert.Equal(new Vector(1600.25, 1154.75), body.Origin);
        Assert.Equal(new Vector(1600, 1154), body.ProximitySpawnOrigin);
        Assert.Equal(X2ArmorCapsuleWorldControl.Phase.Idle, body.X2ControlState!.Value.Phase);
        Assert.False(body.Visible);
    }

    [Theory]
    [InlineData(0xD18, 0xD58, true)]
    [InlineData(0xD58, 0xD18, false)]
    public void X2CapsuleSlotOverlayTakesTheFirstFreeRecordAndSamplesOnlyAtSetup(
        int bodySlot, int childSlot, bool sameUpdate)
    {
        var body = PrepareMothCapsule(true);
        PrepareFacingSprite<X2ArmorCapsuleOverlayEffect>(X2CapsulePresentation.OverlayKey(ArmorParts.Body), "Original", 31);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        engine.CompleteGameplaySpawns();
        var ram = OpenMothCapsule(bodySlot);
        ram[childSlot + 4] = 64;
        ram[childSlot + 7] = 160;
        engine.RestoreX2EnemySlots(ram);
        engine.RestoreOpenX2Capsule(ram);
        Assert.True(X2CapsuleOverlaySlots.TryCreate(engine.Player, body, ArmorParts.Body, false, out var result));
        var child = result.Target;
        child.Spawn();
        Assert.Equal(childSlot, child.CameraEventSlotAddress);
        Assert.Equal(sameUpdate, child.InitializeInCurrentUpdate);
        engine.Player.Origin = (1600.75, 1169.25);
        engine.CompleteGameplaySpawns();
        Assert.Equal(new Vector(1600.25, 1105.625), child.Origin);
        var state = X2MovieActor(child, dispatcher);
        Assert.Equal(childSlot, state.GetProperty("ownedSlots")[0].GetInt32());
        Assert.Equal(0x4E, state.GetProperty("dispatch").GetInt32());
        Assert.Equal("StartAnimation", state.GetProperty("controller").GetProperty("phase").GetString());
        child.Kill();
        Assert.Equal(0, child.CameraEventSlotAddress);
        Assert.True(dispatcher.AllocateLinkedEnemy(engine.Player, out var reused));
        Assert.Equal(childSlot, reused.Address);
        Assert.Equal(160, reused.FractionY);
        dispatcher.ReleaseEnemySlot(engine.Player);
    }

    [Fact]
    public void X2CapsuleSlotFullBankDoesNotCreateAnOverlayOrAwardThePart()
    {
        var body = PrepareMothCapsule(true);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        engine.CompleteGameplaySpawns();
        var occupied = new byte[8192];
        for (int slot = 0xD58; slot < 0x10D8; slot += 64)
            occupied[slot] = 1;
        dispatcher.ImportInitialEnemyPool(occupied);
        engine.RestoreOpenX2Capsule(OpenMothCapsule());
        Assert.False(X2CapsuleOverlaySlots.TryCreate(engine.Player, body, ArmorParts.Body, false, out _));
        Assert.False(X2CapsuleOverlaySlots.TryCreate(engine.Player, body, ArmorParts.Body, true, out _));
        Assert.Empty(engine.Entities.OfType<X2ArmorCapsuleOverlayEffect>());
    }
}
