using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private ArmorCapsule PlaceGatorCapsule(bool bounded)
    {
        PrepareX2CameraPool(bounded);
        PrepareFacingSprite<ArmorCapsule>(X2CapsulePresentation.BodyKey, "Original", 14);
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(CapsuleSolid), typeof(X2CapsulePlayerScene) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Target().Origin = (1300, 800);
        var capsule = engine.Entities.Create<ArmorCapsule>(new
        {
            Game = OriginalGame.X2, Part = ArmorParts.Arms, Origin = new Vector(1480, 658),
            CameraTarget = (Vector?)new Vector(1280, 512)
        }).Target;
        capsule.Place();
        return capsule;
    }

    private void ScanGatorEntrance(ArmorCapsule capsule, int previousX, int previousY, int x, int y)
    {
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.SetOrigin(previousX + 128, previousY + 128, false);
        scanner.OnCameraUpdated();
        Assert.False(capsule.Alive || capsule.Spawning);
        engine.Camera.SetOrigin(x + 128, y + 128, false);
        scanner.OnCameraUpdated();
    }

    // The four upward camera crossings admitting $4D in Gator Capsule:
    // 1043, 1514, 6134 and 7156. The same $0D58 record had previously
    // held different actors. $29:9300 writes only the two integer words.
    [Theory]
    [InlineData(1269, 692, 1263, 687, 0x40)]
    [InlineData(1259, 691, 1256, 686, 0x40)]
    [InlineData(1263, 694, 1261, 690, 0xC0)]
    [InlineData(1266, 694, 1263, 689, 0xC0)]
    public void X2GatorCapsuleUsesTheFirstFreeEnemySlotAcrossCameraActivation(
        int previousX, int previousY, int x, int y, byte fraction)
    {
        var capsule = PlaceGatorCapsule(true);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        engine.CompleteGameplaySpawns();
        var ram = new byte[8192];
        ram[0xD18] = 1;
        ram[0xD22] = 0x3F;
        ram[0xD5C] = fraction;
        ram[0xD5F] = 0x80;
        dispatcher.ImportInitialEnemyPool(ram);
        ScanGatorEntrance(capsule, previousX, previousY, x, y);
        Assert.True(capsule.Spawning);
        Assert.Equal(0xD58, capsule.CameraEventSlotAddress);
        var origin = new Vector(1480 + fraction / 256.0, 658.5);
        Assert.Equal(origin, capsule.Origin);
        engine.CompleteGameplaySpawns();
        Assert.True(capsule.Alive);
        Assert.Equal(origin, capsule.Origin);
        Assert.Equal(new Vector(1480, 658), capsule.ProximitySpawnOrigin);
        Assert.Equal(101, capsule.ControllerPriority);
        Assert.Equal(X2ArmorCapsuleWorldControl.Phase.Idle, capsule.X2ControlState!.Value.Phase);
        Assert.False(capsule.Visible);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        capsule.PreThink();
        capsule.DoFrame();
        Assert.True(capsule.Visible);
        Assert.Equal(9, capsule.X2ControlState.Value.AnimationRemaining);
        Assert.Equal(1, capsule.CurrentAnimation.CurrentFrame);

        capsule.RetireForProximity();
        Assert.Equal(0, capsule.CameraEventSlotAddress);
        Assert.True(dispatcher.AllocateLinkedEnemy(engine.Player, out var reused));
        Assert.Equal(0xD58, reused.Address);
        Assert.Equal(fraction, reused.FractionX);
        Assert.Equal(128, reused.FractionY);
        dispatcher.ReleaseEnemySlot(engine.Player);
    }

    [Theory]
    [InlineData(false, false, true)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    public void X2GatorCapsuleRespectsFullNativeCapacityAndOptionalContent(
        bool bounded, bool dispatcherLoaded, bool admitted)
    {
        var capsule = PlaceGatorCapsule(bounded);
        if (dispatcherLoaded)
        {
            var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
            engine.CompleteGameplaySpawns();
            var ram = new byte[8192];
            for (int slot = 0; slot < 15; slot++) ram[0xD18 + slot * 64] = 1;
            dispatcher.ImportInitialEnemyPool(ram);
        }
        ScanGatorEntrance(capsule, 1269, 692, 1263, 687);
        Assert.Equal(admitted, capsule.Spawning);
        Assert.Equal(0, capsule.CameraEventSlotAddress);
        Assert.Equal(new Vector(1480, 658), capsule.Origin);
    }
}
