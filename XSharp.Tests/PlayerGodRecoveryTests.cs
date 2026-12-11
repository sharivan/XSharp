using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using System.Reflection;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("x1")]
    [InlineData("x1-strict")]
    [InlineData("x2")]
    [InlineData("x3")]
    [InlineData("legacy")]
    public void GodModeRecoversFromTheAbyssToTheLastWorldFloorWithoutLosingHealth(string profile)
    {
        var player = CapturePlayer();
        player.CapturePhysics(PlayerPhysicsProfile.FromName(profile));
        var safe = PlaceOnRecoveryFloor(player, 128);
        player.GodMode = true;
        player.Fall();
        player.Origin = (300, engine.Camera.Top + Consts.SCENE_SIZE + 8);
        player.Velocity = (3, 5);
        player.AddExternalVelocity((8, 8));
        player.Tick(Keys.NONE);
        Assert.False(player.Dying);
        Assert.False(player.DeadByAbiss);
        Assert.Equal(16, player.Health.Floor());
        Assert.Equal(safe, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.True(player.Standing);
        Assert.True(player.Landed);
        Assert.True(player.GodMode);
        for (int i = 0; i < 4; i++) player.Tick(Keys.JUMP);
        Assert.True(player.Velocity.Y < 0); // Normal physics remains active.
    }

    [Fact]
    public void NoClipBelowTheCameraDoesNotDieOrReplaceTheLastWorldFloor()
    {
        var player = CapturePlayer();
        var safe = PlaceOnRecoveryFloor(player, 128);
        player.GodMode = true;
        player.NoClip = true;
        player.Origin = (300, engine.Camera.Top + Consts.SCENE_SIZE + 8);
        var air = player.Origin;
        player.Tick(Keys.NONE);
        Assert.False(player.Dying);
        Assert.Equal(air, player.Origin);
        player.NoClip = false;
        player.Tick(Keys.NONE);
        Assert.Equal(safe, player.Origin);
        Assert.False(player.Dying);
    }

    [Fact]
    public void GodModeDoesNotRememberSpikeTilesAsSafeWorldFloor()
    {
        var player = CapturePlayer();
        var safe = PlaceOnRecoveryFloor(player, 128);
        player.GodMode = true;
        engine.World.ForegroundLayout.AddMap((256, 96), CollisionData.LETHAL_SPIKE);
        player.Origin = (264, safe.Y);
        player.Velocity = Vector.NULL_VECTOR;
        player.Tick(Keys.NONE);
        player.Origin = (300, engine.Camera.Top + Consts.SCENE_SIZE + 8);
        player.Tick(Keys.NONE);
        Assert.False(player.Dying);
        Assert.Equal(safe, player.Origin);
    }

    [Fact]
    public void GodModeDoesNotReplaceMapRecoveryWithMovingSpriteSupport()
    {
        var (player, support) = PrepareMovingSupport("x2");
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithWorld))!.SetValue(player, true);
        var safe = PlaceOnRecoveryFloor(player, 128);
        player.GodMode = true;
        player.Origin = support.Origin;
        player.Origin += (0, support.Hitbox.Top - player.Hitbox.Bottom);
        player.Velocity = Vector.NULL_VECTOR;
        support.UpdatePartition(true); player.UpdatePartition(true); support.Observe(player);
        Assert.True(player.SpriteCollider.Landed);
        Assert.False(player.WorldCollider.Landed);
        player.Tick(Keys.NONE);
        player.Fall();
        player.Origin = (400, engine.Camera.Top + Consts.SCENE_SIZE + 8);
        player.Tick(Keys.NONE);
        Assert.False(player.Dying);
        Assert.Equal(safe, player.Origin);
    }

    [Fact]
    public void RespawningResetsGodRecoveryToTheNewSpawnUntilWorldSupportIsFound()
    {
        var player = CapturePlayer();
        PlaceOnRecoveryFloor(player, 128);
        player.GodMode = true;
        player.Origin = (300, 0);
        player.BeginTeleport(14);
        player.Origin = (400, engine.Camera.Top + Consts.SCENE_SIZE + 8);
        player.Tick(Keys.NONE);
        Assert.False(player.Dying);
        Assert.Equal(300, player.Origin.X.Floor());
        Assert.InRange(player.Origin.Y.Floor(), 0, 1);
    }

    [Fact]
    public void GodRecoveryRestoresTheSafeCameraWithoutReenteringItsAbyssBoundary()
    {
        var player = CapturePlayer();
        var safe = PlaceOnRecoveryFloor(player, 128);
        var camera = engine.Camera.Origin;
        player.GodMode = true;
        engine.Camera.SetOrigin((512, 512), false);
        player.Fall();
        player.Origin = (300, engine.Camera.Top + Consts.SCENE_SIZE + 8);
        player.Tick(Keys.NONE);
        Assert.Equal(safe, player.Origin);
        Assert.Equal(camera, engine.Camera.Origin);
        for (int i = 0; i < 4; i++) player.Tick(Keys.NONE);
        Assert.False(player.Dying);
        Assert.Equal(safe, player.Origin);
    }

    [Fact]
    public void TemporaryInvincibilityWithoutGodStillUsesOrdinaryAbyssDeath()
    {
        var player = CapturePlayer();
        PlaceOnRecoveryFloor(player, 128);
        player.Invincible = true;
        player.Fall();
        player.Origin = (300, engine.Camera.Top + Consts.SCENE_SIZE + 8);
        player.Tick(Keys.NONE);
        Assert.True(player.Dying);
        Assert.True(player.DeadByAbiss);
        Assert.False(player.GodMode);
    }

    [Fact]
    public void GodRecoveryUsesAnOptionalSnapshotEnvelopeAndMissingLegacyStateReanchorsTheRestoredPlayer()
    {
        var player = CapturePlayer();
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var first = PlaceOnRecoveryFloor(player, 128);
        player.GodMode = true;
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var capture = typeof(BaseEngine).GetMethod("CapturePlayerGodRecoveryRuntime", flags)!;
        var restore = typeof(BaseEngine).GetMethod("RestorePlayerGodRecoveryRuntime", flags)!;
        var json = Assert.IsType<string>(capture.Invoke(engine, null));
        engine.World.ForegroundLayout.AddMap((256, 96), CollisionData.SOLID);
        var second = first + (128, 0);
        player.Origin = second; // No physics tick: the old anchor is still first.
        restore.Invoke(engine, new object?[] { null });
        player.Fall();
        player.Origin = (400, engine.Camera.Top + Consts.SCENE_SIZE + 8);
        player.Tick(Keys.NONE);
        Assert.Equal(second, player.Origin);
        restore.Invoke(engine, new object[] { json });
        player.Fall();
        player.Origin = (400, engine.Camera.Top + Consts.SCENE_SIZE + 8);
        player.Tick(Keys.NONE);
        Assert.Equal(first, player.Origin);
        foreach (string name in new[] { "godRecoveryInitialized", "godRecoveryOrigin", "godRecoveryCameraOrigin" })
            Assert.NotNull(typeof(Player).GetField(name, flags)!.GetCustomAttribute<XSharp.Serialization.NotSerializableAttribute>());
    }

    private Vector PlaceOnRecoveryFloor(Probe player, int x)
    {
        engine.World.ForegroundLayout.AddMap((x, 96), CollisionData.SOLID);
        player.Origin = (x + 8, 80);
        player.Origin += (0, 95 - player.CollisionBox.Bottom);
        player.Velocity = Vector.NULL_VECTOR;
        for (int i = 0; i < 4; i++) player.Tick(Keys.NONE);
        Assert.True(player.Landed);
        return player.Origin;
    }
}
