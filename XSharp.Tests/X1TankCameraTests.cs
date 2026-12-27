using System.Buffers.Binary;
using System.IO.Compression;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareX1TankCamera()
    {
        var player = PinnedX1Player(256);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        Set("aliveEntities", new EntitySet<Entity>());
        Set("huds", Array.Empty<List<HUD>>());
        var fading = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
        fading.SetValue(engine, Activator.CreateInstance(fading.PropertyType));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG());
        engine.HealthCapacity = 16;
        player.Health = 11;
        engine.PlayerProfile = PlayerProfile.X1Strict;
        engine.PauseMenu = null;
        engine.ConsoleAutoConfig = false;
        // Run the real admission branch and logical frame, without a device.
        Mock.Get(engine).CallBase = true;
        return player;
    }

    [Fact]
    public void X1TankCameraFollowsEveryIcelessHoldAndOnlyOnceOnRestoration()
    {
        using var scene = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs/parity/iceless/native/scene.bin.gz")), CompressionMode.Decompress);
        var ram = new byte[8192];
        int Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address));
        // Translate the capture into the 3 by 3 test world. Use the contact
        // sample once, then compare without replacing player or camera state.
        Vector Scroll(int x, int y) => new(Word(x) - 1280, Word(y) - 512);
        Vector Position() => Scroll(0xBAD, 0xBB0) + new Vector(
            FixedSingle.FromSubpixels(ram[0xBAC]), FixedSingle.FromSubpixels(ram[0xBAF]));
        Vector Speed() => new(FixedSingle.FromSubpixels((short)Word(0xBC2)),
            FixedSingle.FromSubpixels(-(short)Word(0xBC4)));

        var player = PrepareX1TankCamera();
        var camera = engine.Camera;
        engine.CameraConstraintsBox = new(0, 0, 512, 768);
        for (int frame = 0; frame <= 229; frame++)
            scene.ReadExactly(ram);
        camera.SetOrigin(Scroll(0x1E6A, 0x1E6C) + new Vector(128, 128), false);
        player.AscendingJump(1);
        player.Origin = Position();
        player.Velocity = Speed();
        var pose = (player.State, player.CurrentAnimationName, player.CurrentAnimation.CurrentFrame);
        engine.StartHeartTankAcquiring();
        camera.PostThink();
        Assert.Equal(Scroll(0x1E6A, 0x1E6C), camera.PreviousScroll);
        Assert.Equal(Scroll(0x1E4D, 0x1E50), camera.LeftTop);
        Assert.NotEqual(camera.PreviousScroll, camera.LeftTop);

        int passes = 0;
        camera.PostThinkEvent += _ => passes++;
        for (int frame = 230; frame <= 318; frame++)
        {
            scene.ReadExactly(ram);
            engine.AdvanceMovieLogic();
            Assert.Equal(Scroll(0x1E6A, 0x1E6C), camera.PreviousScroll);
            Assert.Equal(Scroll(0x1E4D, 0x1E50), camera.LeftTop);
            Assert.Equal(frame - 229, passes);
            Assert.Equal(ram[0x1F13] != 0, engine.Freezing);
            Assert.Equal(0, ram[0x1F19]);
            Assert.Equal((int)ram[0x1F9A], (int)engine.HealthCapacity);
            Assert.Equal(ram[0xBCF] & 127, (int)player.Health);
            Assert.Equal(Position(), player.Origin);
            Assert.Equal(Speed(), player.Velocity);
            // +$02 changes to the hold action while +$6A retains the rising controller.
            // The release visit restores the controller without rebinding its sprite.
            bool held = ram[0x1F13] != 0;
            Assert.Equal(held ? 0x18 : 0x06, ram[0xBAA]);
            Assert.Equal(0x06, ram[0xBA8 + 0x6A]);
            Assert.Equal(held ? PlayerState.HEART_HOLD : pose.State, player.State);
            Assert.Equal(held ? (PlayerState?)pose.State : null, player.X1SavedController);
            Assert.Equal(pose, (player.X1SavedController ?? player.State, player.CurrentAnimationName, player.CurrentAnimation.CurrentFrame));
        }
        Assert.True(engine.IsPlayerUpdateHeld(player));
    }

    [Fact]
    public void X1TankCameraKeepsBothPreviousPulseAxesDuringTheHold()
    {
        var player = PrepareX1TankCamera();
        var camera = engine.Camera;
        player.Origin = (256, 300);
        engine.BeginPillarImpactShake();
        engine.BeginHeadImpactShake();
        engine.StartHeartTankAcquiring();
        camera.PostThink();
        var anchor = camera.LeftTop;
        for (int update = 1; update <= 4; update++)
        {
            var previous = engine.WorldCameraLeftTop;
            engine.AdvanceMovieLogic();
            Assert.Equal(previous, camera.PreviousScroll);
            Assert.Equal(anchor, camera.LeftTop);
            Assert.Equal(update % 2 == 0 ? anchor : anchor + new Vector(6, 3), engine.WorldCameraLeftTop);
        }
    }

    [Theory]
    [InlineData("x1")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void X1TankCameraLeavesOtherHeartProfilesSuspended(string profile)
    {
        var player = PrepareX1TankCamera();
        engine.PlayerProfile = PlayerProfile.FromName(profile);
        engine.PauseMenu = null;
        var camera = engine.Camera;
        var before = (camera.LeftTop, camera.PreviousScroll);
        player.Origin = (256, 240);
        engine.StartHeartTankAcquiring();
        engine.AdvanceMovieLogic();
        Assert.True(engine.Freezing);
        Assert.Equal(before, (camera.LeftTop, camera.PreviousScroll));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1TankCameraContinuesMovingForSubTankButNotDirectHealing(bool tank)
    {
        var player = PrepareX1TankCamera();
        engine.CameraConstraintsBox = new(128, 0, 256, 768);
        player.Origin = (256, 240);
        var camera = engine.Camera;
        camera.SetOrigin((256, 320), false);
        camera.PostThink();
        Assert.Equal(new Vector(128, 192), camera.PreviousScroll);
        Assert.Equal(new Vector(128, 184), camera.LeftTop);

        if (tank)
            engine.StartNativeX1SubTankAcquiring();
        else
            engine.StartHealthRecovering(2);
        for (int tick = 1; tick <= 3; tick++)
        {
            engine.AdvanceMovieLogic();
            Assert.True(engine.Freezing);
            int step = tank ? 8 * tick : 0;
            Assert.Equal(new Vector(128, 192 - step), camera.PreviousScroll);
            Assert.Equal(new Vector(128, 184 - step), camera.LeftTop);
            Assert.Equal(new Vector(256, 240), player.Origin);
        }
    }
}
