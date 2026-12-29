using Moq;
using Moq.Protected;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class IntroCheckpoint : EntityReference<Checkpoint>
    {
        public IntroCheckpoint(ushort point, System.Text.Json.JsonElement row)
        {
            static Vector ReadPoint(System.Text.Json.JsonElement value) =>
                new(int.Parse(value.GetProperty("x").GetString()!), int.Parse(value.GetProperty("y").GetString()!));
            target = new Checkpoint
            {
                Point = point,
                CharacterPos = ReadPoint(row.GetProperty("spawn")),
                CameraPos = ReadPoint(row.GetProperty("camera")),
                TeleportCollisionDelay = row.GetProperty("teleportCollisionDelay").GetByte()
            };
        }
    }

    private (LadderGapPhysicsTests.Probe Player, X2ActorDispatcher Driver) PrepareIntroRide(ushort point)
    {
        PrepareFortressArt(false);
        Mock.Get(engine).Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
            .Returns(() => new RoomObjectSheet());
        PrepareX2EncounterPlayer();
        var channel = new Mock<SoundChannel>(new object[] { 0f });
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(Mock.Of<ISoundStream>());
        Set("soundChannels", Enumerable.Repeat(channel.Object, 4).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("Enemy Die (1)", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Enemy Die (1)"] = 0 });
        PrepareEventSpawning();
        Set("cameraConstraints", new List<Vector>());
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        var package = X2EncounterTerrain("00", new Box(3584, 512, 768, 512));
        Set("currentCheckpoint", new IntroCheckpoint(point, package.Entries["checkpoints/checkpoints.json"][point]));
        // The terrain fixture bypasses constraints for free placement.
        // A live arrival restores the camera limits when control returns.
        engine.Camera.NoConstraints = false;
        engine.CameraConstraintsBox = new Box(0, 0, 8192, 1024);
        engine.Camera.LeftTop = engine.CurrentCheckpoint.CameraPos;
        var player = NewX2EncounterPlayer();
        player.Alive = false;
        player.Origin = engine.CurrentCheckpoint.CharacterPos;
        var driver = X2EnemyFactories.EnsureDispatcher(engine);
        driver.EnableIntroBike();
        engine.CompleteGameplaySpawns();
        PrepareFacingSprite<ReadyHUD>("Ready", "Ready", 164);
        PrepareFacingSprite<X2EnemyExplosion>("X2 Enemy Explosion", "Original", 9);
        engine.CallPrecacheAction<X2IntroBike>();
        engine.ShowReadyHUD();
        engine.CompleteGameplaySpawns();
        return (player, driver);
    }

    [Theory]
    [InlineData(0, 8)]
    [InlineData(1, 0)]
    [InlineData(2, 0)]
    public void X2IntroStartsScrollingDuringReadyOnlyAtTheInitialCheckpoint(ushort point, int expected)
    {
        using var graphics = new StageGraphics(engine);
        var (player, driver) = PrepareIntroRide(point);
        for (int i = 0; i < 3; i++)
        {
            engine.ReadyHUD.PreThink();
            engine.ReadyHUD.DoFrame();
            engine.ReadyHUD.PostThink();
            driver.PreThink();
            driver.DoFrame();
            driver.PostThink();
        }
        Assert.False(player.Alive);
        Assert.Equal(engine.CurrentCheckpoint.CameraPos + (expected, 0), engine.Camera.LeftTop);
    }

    [Theory]
    [InlineData(1, 4288, 512, 4160, 512)]
    [InlineData(2, 7304, 0, 7168, 0)]
    public void X2IntroLaterPointsSpawnTheBeamWithoutAHiddenBikeOrItsBreakup(
        ushort point, int x, int y, int cameraX, int cameraY)
    {
        using var graphics = new StageGraphics(engine);
        var (player, driver) = PrepareIntroRide(point);
        var spawn = new Vector(x, y);
        var camera = new Vector(cameraX, cameraY);
        Assert.Null(driver.Ride);
        Assert.Equal(spawn, engine.CurrentCheckpoint.CharacterPos);
        Assert.Equal(camera, engine.CurrentCheckpoint.CameraPos);
        var ready = engine.ReadyHUD;
        // An ordinary checkpoint still uses the host READY animation.
        player.Origin = (32, 32);
        engine.Camera.LeftTop = (0, 0);
        typeof(ReadyHUD).GetMethod("OnAnimationEnd",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .Invoke(ready, [ready.CurrentAnimation]);
        engine.CompleteGameplaySpawns();
        Assert.True(player.Alive && player.PlayerSpawning);
        Assert.Equal(spawn, player.Origin);
        Assert.Equal(camera, engine.Camera.LeftTop);
        for (int visit = 0; visit < 6; visit++)
        {
            AdvanceIntroClock();
            driver.PreThink();
            driver.DoFrame();
            driver.PostThink();
            Assert.False(driver.IntroBikeReleased);
            Assert.Null(((IPlayerPoseEffect)driver).GetPlayerPose(player));
            Assert.Empty(engine.Entities.OfType<X2IntroBike>());
        }
    }

    private void AdvanceIntroClock() =>
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);

    private void AdvanceIntroActors()
    {
        var live = engine.Entities.Where(e => e.Alive && !e.MarkedToRemove && e.UpdateAfterCamera).ToArray();
        foreach (var entity in live) entity.PreThink();
        engine.AdvanceAfterCameraControllers(false);
        foreach (var entity in live)
            if (entity.Alive && !entity.MarkedToRemove) entity.PostThink();
        var removed = Get<EntitySet<Entity>>("removedEntities");
        foreach (var entity in removed.ToArray()) FinishRemoval(entity);
        removed.Clear();
        engine.CompleteGameplaySpawns();
    }

    [Fact]
    public void X2IntroCarriesReadyThroughSpawnAndReleasesAfterTheDismount()
    {
        using var graphics = new StageGraphics(engine);
        var (player, driver) = PrepareIntroRide(0);
        var scene = Assert.IsType<X2IntroControl>(driver.Ride);
        engine.RNG.UpdateSeed(0x634B);
        for (int visit = 1; visit <= 164; visit++)
        {
            AdvanceIntroClock();
            engine.ReadyHUD.PreThink();
            engine.ReadyHUD.DoFrame();
            engine.ReadyHUD.PostThink();
            AdvanceIntroActors();
            int left = 4 * (visit - 1);
            Assert.Equal(new Vector(left, 512), engine.Camera.LeftTop);
            Assert.Equal(new Vector(System.Math.Max(128, left + 8), 384), player.Origin);
            Assert.Equal(visit == 164, player.Alive);
            Assert.Equal((ushort)0x634B, engine.RNG.Value);
        }
        Assert.Equal(new Vector(128, 384), engine.CurrentCheckpoint.CharacterPos);
        Assert.Equal(new Vector(0, 512), engine.CurrentCheckpoint.CameraPos);
        Assert.True(player.InputLocked && player.Invincible);
        Assert.False(player.PlayerSpawning || player.CheckCollisionWithWorld);
        Assert.Equal((ushort)0x1818, Assert.Single(engine.Entities.OfType<X2IntroRoad>()).Address);
        using var motion = new MemoryStream();
        using var writer = new BinaryWriter(motion);
        X2IntroBike[] Bikes(X2IntroBike.Actor role) =>
            engine.Entities.OfType<X2IntroBike>().Where(b => b.Role == role && b.Alive && !b.MarkedToRemove).ToArray();
        for (int turn = 0; turn < 692; turn++)
        {
            AdvanceIntroClock();
            engine.RNG.NextValue();
            player.Tick(Keys.LEFT);
            engine.Camera.PostThink();
            AdvanceIntroActors();
            Assert.Equal(turn < 691, player.InputLocked);
            Assert.Equal(turn < 691, player.Invincible);
            Assert.Equal(turn >= 551, player.CheckCollisionWithWorld);
            Assert.Equal(turn >= 555, driver.IntroBikeReleased);
            if (turn is 1 or 153 or 154 or 267 or 268 or 357 or 387)
            {
                var partner = Assert.Single(Bikes(X2IntroBike.Actor.Partner));
                Assert.Equal((ushort)0x1858, partner.Address);
                Assert.Equal(turn >= 154, partner.Visible);
                Assert.Equal((byte)8, partner.ReleasedQueue);
                Assert.Equal(turn switch { 1 => 612, 153 => 1418, 154 => 1426, 267 => 2327, 268 => 2332,
                    357 => 2772, _ => 2917 }, partner.Origin.X.Floor());
            }
            if (turn == 388) Assert.Empty(Bikes(X2IntroBike.Actor.Partner));
            if (turn is 267 or 268)
            {
                var crossing = Assert.Single(Bikes(X2IntroBike.Actor.Crossing));
                Assert.Equal((2316, turn == 267 ? 2 : 4), (crossing.Origin.X.Floor(), crossing.State));
            }
            if (turn is 1 or 455 or 527 or 528 or 554 or 555)
            {
                var bike = Assert.Single(Bikes(X2IntroBike.Actor.Rider));
                Assert.Equal((ushort)0x1838, bike.Address);
                Assert.Equal((byte)4, bike.ReleasedQueue);
                Assert.Equal(turn switch { 1 => 668, 455 => 3392, 527 => 3748, 528 => 3760,
                    554 => 4072, _ => 4084 }, bike.Origin.X.Floor());
                Assert.Equal(turn < 527 ? 0 : 2, bike.Pose);
            }
            if (turn == 556) Assert.Empty(Bikes(X2IntroBike.Actor.Rider));
            if (turn == 570)
                Assert.True(player.Landed);
            if (turn is 571 or 603 or 604 or 691)
            {
                var banner = Assert.Single(Bikes(X2IntroBike.Actor.Landing));
                Assert.Equal(turn >= 604, banner.Visible);
            }
            if (turn < 691)
                Assert.Equal(scene.Pose switch { 104 => 0, 106 => 1, 105 => 2, 23 => 3, 24 => 4, 25 => 5, 0 => 6, _ => -1 },
                    ((IPlayerPoseEffect)driver).GetPlayerPose(player)?.Base ?? -1);

            writer.Write((ushort)player.Origin.X.Floor());
            writer.Write((ushort)(player.Origin.Y.FracPart * 256).Floor());
            writer.Write((ushort)player.Origin.Y.Floor());
            writer.Write((short)(player.Velocity.X * 256).Floor());
            writer.Write((short)(player.Velocity.Y * 256).Floor());
            writer.Write((ushort)(scene.State == X2IntroControl.Phase.Done ? 0 : (int)scene.State));
            writer.Write((ushort)scene.Pose);
            writer.Write((ushort)scene.AnimationTicks);
            writer.Write((ushort)scene.Timer);
            writer.Write((ushort)engine.Camera.Left.Floor());
        }
        // The matching CPU projection is in test_x2_intro_bike.py. Every
        // visit includes both stored speeds, including the stationary wait.
        Assert.Equal("487b49970d30b49677d30e41ce4fa3a4cc1179d26a2cc356c506b1ce3a836b9d",
            Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(motion.ToArray())));
        Assert.Same(player, engine.Camera.FocusOn);
        Assert.False(player.CanGoOutOfCameraBounds);
        Assert.Equal((ushort)0x7CF0, engine.RNG.Value);
        Assert.Null(((IPlayerPoseEffect)driver).GetPlayerPose(player));
        AdvanceIntroClock();
        player.Tick(Keys.NONE);
        Assert.True(player.Standing);
    }

}
