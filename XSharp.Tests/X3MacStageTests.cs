using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

internal sealed class MacRoomFactAttribute : FactAttribute
{
    public MacRoomFactAttribute()
    {
        var banks = typeof(Mac).Assembly.GetManifestResourceNames()
            .Concat(typeof(X3MacStageTests).Assembly.GetManifestResourceNames()).ToHashSet();
        foreach (string name in new[] { "Mac", "CapturedX", "ZeroBody", "ZeroBlade" })
            if (!banks.Contains($"Objects/X3/{name}.bin"))
            {
                Skip = $"Requires the local X3 {name} bank.";
                break;
            }
    }
}

[Collection("Engine singleton")]
public sealed class X3MacStageTests
{
    [Fact]
    public void MacBelongsToTheIntroEnemyModule()
    {
        var content = new EnemyContentRegistry();
        Assert.Null(content.GetDefaultActorType(OriginalGame.X3, 0x62));
        content.RegisterModule(new X3EnemiesModule());
        Assert.Equal(typeof(Mac), content.GetDefaultActorType(OriginalGame.X3, 0x62));
        Assert.Null(content.GetDefaultActorType(OriginalGame.X1, 0x62));
        Assert.Null(content.GetDefaultActorType(OriginalGame.X2, 0x62));
    }

    internal static void Arrival(PackagedStage stage)
    {
        stage.LoadX3(0, 0);
        var engine = stage.Game;
        for (int turn = 0; turn < 2300; turn++)
        {
            var prior = engine.Entities.OfType<X3IntroScene>().SingleOrDefault();
            stage.Tick(prior?.Flight?.Partner.State == X3IntroPartner.Phase.Talk ? Keys.SHOT : Keys.NONE);
            if (prior?.Flight?.State == X3IntroControl.Phase.Done) break;
        }
        Assert.NotNull(engine.Player);
        Assert.False(engine.Player.InputLocked);
        Assert.True(engine.Player.CanPlayX3Intro);
        Assert.False(engine.Player.PlayingX3Zero);
    }

    private static void CheckWalk(BaseEngine engine, Entity owner)
    {
        var player = engine.Player;
        foreach (var (start, goal, x, fraction, count) in new[]
            { (4352, 4416, 4415, 40, 46), (70, 60, 61, 48, 9), (20, 21, 20, 0, 3),
              (22, 21, 22, 0, 3), (20, 20, 20, 0, 3) })
        {
            Vector point = (start, 20), speed = default;
            var facing = Direction.RIGHT;
            var walk = new X3PlayerApproachControl();
            walk.Begin(engine, owner, goal);
            Assert.True(walk.Controls(player));
            for (int i = 0; i < count; i++)
            {
                var result = walk.Tick(point.X.Floor(), true, speed, facing);
                speed = result.Frame.Velocity;
                facing = result.Direction;
                point += result.Frame.Motion;
                Assert.Equal(i == 0 || i == count - 1 ? PlayerState.STAND : PlayerState.WALK, result.Frame.Pose);
            }
            Assert.Equal((x << 8) + fraction, point.X.RawValue >> 8);
            Assert.Equal(start < goal ? 376 : -376, speed.X.RawValue >> 8);
            Assert.Equal(Direction.RIGHT, facing);
            Assert.Equal(Vector.NULL_VECTOR, walk.Tick(point.X.Floor(), true, speed, facing).Frame.Motion);
            walk.End(owner, cancelled: true);
            Assert.False(player.InputLocked);
        }
    }

    [MacRoomFact]
    public void OnlyTheSceneOwnerCanSwapTheActivePilotAndReturnTheInventory()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        Arrival(stage);
        var engine = stage.Game;
        var player = engine.Player;
        var owner = Assert.Single(engine.Entities.OfType<X3CameraBoundsController>());
        CheckWalk(engine, owner);
        Assert.False(player.TryEnterX3IntroZero(owner, default));
        Assert.False(player.PlayingX3Zero);
        Assert.Null(player.X3ZeroSaberImage);
        Assert.NotEqual(Player.X3ZeroBodySheet, engine.NormalPlayerPalette);
        var health = engine.HealthCapacity;
        var box = player.Hitbox;
        player.Health = 7;
        engine.PlayerHasZSaber = true;
        engine.TryUnlockWeapon("frost_shield");
        Assert.True(engine.TrySelectWeapon("frost_shield"));
        var palette = engine.NormalPlayerPalette;
        Assert.True(player.TryLockSceneInput(owner));
        var fraction = new Vector(FixedSingle.FromSubpixels(241), FixedSingle.FromSubpixels(67));
        player.Origin = new Vector(2700, 1200) + fraction;
        Assert.False(player.TryEnterX3IntroZero(player, default));
        Assert.True(player.TryEnterX3IntroZero(owner, (4464, 1504)));
        Assert.Equal(new Vector(4464, 1504) + fraction, player.Origin);
        Assert.True(player.PlayingX3Zero);
        Assert.True(engine.PlayerHasZSaber);
        Assert.NotNull(engine.GetSpriteSheetByName(Player.X3ZeroBodySheet));
        Assert.Equal(Player.X3ZeroBodySheet, engine.NormalPlayerPalette);
        Assert.Equal(engine.NormalPlayerPalette, player.PaletteName);
        Assert.False(player.TryEnterX3IntroZero(owner, default));
        Assert.Null(engine.SelectedSpecialWeapon);
        Assert.False(engine.TrySelectWeapon("frost_shield"));
        Assert.Equal(28, (int)player.Health);
        Assert.Equal(28, (int)engine.HealthCapacity);
        Assert.Equal(12, (int)player.Hitbox.Width);
        Assert.Equal(36, (int)player.Hitbox.Height);
        Assert.Equal(42, (int)player.CollisionBox.Height);
        Assert.False(player.TryFinishX3Intro(owner));
        player.CancelX3Intro(player);
        Assert.True(player.PlayingX3Zero);
        player.CancelX3Intro(owner);
        Assert.False(player.PlayingX3Zero);
        Assert.Equal(7, (int)player.Health);
        Assert.Equal(health, engine.HealthCapacity);
        Assert.Equal(palette, engine.NormalPlayerPalette);
        Assert.Equal("frost_shield", engine.SelectedSpecialWeapon?.Id);
        Assert.Equal(box.Width, player.Hitbox.Width);
        Assert.Equal(box.Height, player.Hitbox.Height);
        Assert.True(player.TryEnterX3IntroZero(owner, (4464, 1504)));
        Vector captive = (6273.5, 671.5);
        Assert.False(player.TryRestoreX3IntroPilot(player, ref captive));
        Assert.True(player.TryRestoreX3IntroPilot(owner, ref captive));
        Assert.False(player.PlayingX3Zero);
        Assert.Equal(new Vector(6273, 671) + fraction, player.Origin);
        Assert.Equal(new Vector(4464.5, 1504.5), captive);
        Assert.Equal(Direction.LEFT, player.Direction);
        Assert.Equal(28, (int)engine.HealthCapacity);
        Assert.False(player.TryFinishX3Intro(player));
        Assert.True(player.TryFinishX3Intro(owner));
        Assert.False(player.TryFinishX3Intro(owner));
        Assert.Equal(health, engine.HealthCapacity);
        Assert.Equal(health, player.Health);
        Assert.Equal("frost_shield", engine.SelectedSpecialWeapon?.Id);
        Assert.Equal(palette, engine.NormalPlayerPalette);
        Assert.True(engine.PlayerHasZSaber);
        player.ReleaseSceneInput(owner);
        Assert.False(player.InputLocked);
    }

    [MacRoomFact]
    public void TheCaptureUsesTheRealProjectileSlotAndReleasesAPlayablePilot() => Capture(null);

    [MacRoomFact]
    public void MacAlsoCapturesAnX1PilotInTheSandbox() => Capture(PlayerProfile.X1Strict);

    private static void Capture(PlayerProfile? profile)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true) { ProfileOverride = profile };
        Arrival(stage);
        var engine = stage.Game;
        var player = engine.Player;
        var bounds = new Box(4288, 1536, 1024, 256);
        var controller = Assert.Single(engine.Entities.OfType<X3CameraBoundsController>());
        Assert.Equal(player, engine.Camera.FocusOn);
        controller.OnCameraConstraintsRequested(bounds);
        player.Origin = (4352, 1711);
        var camera = engine.Camera;
        camera.SetOrigin(camera.Origin + new Vector(4288, 1536) - camera.LeftTop, false);
        var actor = Assert.Single(engine.Entities.OfType<Mac>());
        // A placement scan needs a real transition. An isolated warp to
        // 4288 has already crossed the event column at X=4400.
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        int edge = actor.ProximitySpawnOrigin.X.Floor() - camera.Width.Floor();
        for (int x = edge - 1; x <= edge; x++)
        {
            camera.SetOrigin(camera.Origin + new Vector(x, 1536) - camera.LeftTop, false);
            scanner.OnCameraUpdated();
        }
        Assert.True(actor.Spawning || actor.Alive, $"Missed placement {actor.ProximitySpawnOrigin} at {camera.LeftTop}");
        camera.SetOrigin(camera.Origin + new Vector(4288, 1536) - camera.LeftTop, false);
        controller.CompleteDoorScroll(true);
        controller.CompleteDoorScroll(false);
        Assert.True(controller.TrySetSceneBounds(bounds, out _));
        var log = new List<string>();
        var previous = "";
        int t = -1;
        int caught = -1, entry = -1;
        bool launch = false;
        for (int i = 0; i < 2000; i++)
        {
            stage.Tick(Keys.SHOT);
            if (!actor.Alive) continue;
            t++;
            string row = $"{actor.Body.Phase}, {actor.Fixed?.Phase}, {player.PlayingX3Zero}, {player.InputLocked}";
            if (previous != row)
            {
                log.Add($"{t} {row} {player.Origin} {engine.Camera.LeftTop}");
                previous = row;
            }
            if (actor.Body.Launch)
            {
                launch = true;
                var projectile = Assert.Single(engine.Entities.OfType<X3MacProjectile>());
                Assert.InRange((int)projectile.CameraEventSlotAddress, 0x1318, 0x14D8);
            }
            if (actor.Fixed?.RetireShot == true) caught = t;
            if (actor.Fixed?.StartEntry == true) entry = t;
            if (actor.Body.Completed) break;
        }
        Assert.True(launch);
        Assert.True(caught > 0);
        Assert.True(entry > caught);
        Assert.True(actor.Body.Completed, string.Join(Environment.NewLine, log));
        Assert.True(player.PlayingX3Zero);
        Assert.False(player.InputLocked);
        Assert.Equal(28, (int)player.Health);
        Assert.False(engine.PlayerHasZSaber);
        Assert.True(player.Landed);
        Assert.True(player.Visible);
        Assert.Single(engine.Entities.OfType<X3ZeroPresentation>());
        Assert.IsType<MegaManX3PhysicsProfile>(player.Physics);
        Assert.True(player.UsesNativeCharge);
        Assert.False(player.UsesX1Charge);
        if (profile != null)
        {
            Assert.Same(profile, engine.PlayerProfile);
            Assert.Equal(profile.Physics, engine.PlayerPhysics);
        }
        var start = player.Origin.X;
        for (int i = 0; i < 10; i++) stage.Tick(Keys.RIGHT);
        Assert.True(player.Origin.X > start);
    }
}
