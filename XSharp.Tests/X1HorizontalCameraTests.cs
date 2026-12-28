using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PinnedX1Player(FixedSingle x) => PinnedPlayer(x, PlayerPhysicsProfile.MegaManXStrict);

    [Theory]
    [InlineData(-3, -4, 250, 258)]
    [InlineData(-2, -4, 128, 512)]
    [InlineData(-1, 0, 128, 512)]
    [InlineData(0, 3, 128, 512)]
    [InlineData(1, 3, 254, 261)]
    public void X1CapsulePanReleasesOnlyInsideTheFocusBand(int excess, int delta, int minimum, int maximum)
    {
        Assert.Equal(minimum, Camera.X1ScrollEdge(256, 128, true, 256, excess, delta));
        Assert.Equal(maximum, Camera.X1ScrollEdge(256, 512, false, 256, excess, delta));
    }

    [Fact]
    public void X1CapsulePanKeepsMatchedEdgesAndStopsAtTheirDestinations()
    {
        Assert.Equal(128, Camera.X1ScrollEdge(128, 128, true, 256, -4, -4));
        Assert.Equal(512, Camera.X1ScrollEdge(512, 512, false, 256, 4, 4));
        Assert.Equal(258, Camera.X1ScrollEdge(128, 384, true, 256, 0, 3));
        Assert.Equal(254, Camera.X1ScrollEdge(512, 128, false, 256, 0, -4));
        Assert.Equal(257, Camera.X1ScrollEdge(128, 257, true, 256, 4, 3));
        Assert.Equal(255, Camera.X1ScrollEdge(512, 255, false, 256, -4, -4));
    }

    private Probe PinnedPlayer(FixedSingle x, PlayerPhysicsProfile profile)
    {
        for (int column = 6; column < 26; column++)
            engine.World.ForegroundLayout.AddMap((column * 16, 320), CollisionData.SOLID);
        // Prepare enters idle and latches support at the current feet. The
        // walking tests start with floor contact from the preceding update.
        var player = engine.Entities.Create<Probe>(new { Origin = new Vector(x, 303) }).Target;
        player.Prepare(profile);
        Assert.True(player.Landed);
        engine.NoCameraConstraints = false;
        engine.CameraConstraintsBox = new(128, 0, 256, 768);
        var camera = engine.Camera;
        camera.Size = (256, 224);
        camera.NoConstraints = false;
        camera.SetOrigin((256, 303), false);
        camera.FocusOn = player;
        camera.PostThink();
        return player;
    }

    [Theory]
    [InlineData(126, 202, false, true)]
    [InlineData(127, 202, false, true)]
    [InlineData(125, 202, false, false)]
    [InlineData(126, 220, false, false)]
    [InlineData(126, 202, true, false)]
    public void X1CameraImportAllowsOnePendingEncounterScrollOnly(
        int current, int requested, bool inactive, bool pending)
    {
        const int left = 128, right = 202;
        PinnedX1Player(240);
        byte[] ram = new byte[8192];
        void Word(int address, int value) =>
            System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(address), (ushort)value);
        ram[0x1E49] = inactive ? (byte)0 : (byte)2;
        Word(0x1E56, left);
        Word(0x1E58, right);
        Word(0x1E5A, 192);
        Word(0x1E5C, 192);
        Word(0x1E5E, requested);
        Word(0x1E60, requested);
        var initial = engine.CameraConstraintsBox;
        engine.RestoreX1CameraState(ram, current, 192, 240);
        Assert.Equal(pending ? new Box(left, 192, right - left + 256, 224) : initial,
            engine.CameraConstraintsBox);
    }

    [Theory]
    [InlineData(18, 2, 240, 5, 256)]
    [InlineData(4, 3, 213, 0, 0)]
    public void X1CameraImportRestoresBothPairsAndDoesNotApplyThePulseTwice(
        byte remaining, int advance, int screenX, int extra, int target)
    {
        // Intro parts 1 and 2, translated to a screen at (128, 192).
        var player = PinnedX1Player(128 + screenX);
        var camera = engine.Camera;
        byte[] ram = new byte[8192];
        void Word(int address, int value) =>
            System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(address), (ushort)value);
        ram[0x1E49] = 2;
        Word(0x1E56, 126);
        Word(0x1E58, 128 + advance);
        Word(0x1E5A, 192);
        Word(0x1E5C, 192 + extra);
        Word(0x1E60, 512);
        Word(0x1E68, 192);
        Word(0x1E6E, 192 + target);
        ram[0x1E78] = 2;
        ram[0x1E7A] = remaining;
        ram[0x1E7F] = ram[0x1E81] = 1;
        ram[0x1E83] = 3;

        int top = engine.RestoreX1CameraState(ram, 128, 195, player.Origin.X.Floor());
        Assert.Equal(192, top);
        Assert.Equal(new Box(0, 192, 768, 224 + target), engine.CameraConstraintsBox);
        camera.SetOrigin((256, top + 128), false);
        Assert.Equal(new Vector(128, 195), engine.WorldCameraLeftTop);
        var clock = (X1HeadImpactShakeControl)typeof(BaseEngine).GetField("headImpactShake",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(engine)!;
        Assert.Equal(remaining, clock.Snapshot.Remaining);
        clock.Advance();
        camera.PostThink();
        Assert.Equal(new Vector(128 + advance, 192), engine.WorldCameraLeftTop);
        clock.Advance();
        camera.PostThink();
        Assert.Equal(new Vector(130 + advance, 195), engine.WorldCameraLeftTop);

        // Only the active flag distinguishes these dormant work bytes.
        ram[0x1E78] = 0;
        Assert.Equal(192, engine.RestoreX1CameraState(ram, 128, 192, player.Origin.X.Floor()));
        Assert.Equal(default, clock.Snapshot);
    }

    [Theory]
    [InlineData(true, 376, 120, 240, 104)]
    [InlineData(false, 136, 120, 0, 136)]
    public void X1CameraLimitsThePlayerIntegerAfterWalkingWithoutChangingSpeed(
        bool right, int x, int startFraction, int firstFraction, int secondFraction)
    {
        // Right edge is X1 Intro samples 2345..2347 translated by -2436.
        var player = PinnedX1Player(x + FixedSingle.FromSubpixels(startFraction));
        var key = right ? Keys.RIGHT : Keys.LEFT;
        player.Walk(right ? Direction.RIGHT : Direction.LEFT);
        player.PushKeys(key);
        player.PushKeys(key);
        var speed = FixedSingle.FromSubpixels(right ? 376 : -376);
        foreach (int fraction in new[] { firstFraction, secondFraction })
        {
            var before = player.Origin;
            player.Tick(key);
            Assert.Equal(before.X + speed, player.Origin.X);
            engine.Camera.PostThink();
            Assert.Equal(x + FixedSingle.FromSubpixels(fraction), player.Origin.X);
            Assert.Equal(speed, player.ControllerVelocity.X);
            Assert.True(player.WalkingOnly);
            Assert.Equal((FixedSingle)128, engine.Camera.Left);
        }
    }

    [Fact]
    public void X1CameraUsesTheOldLockOnceThenOpensWithThePlayersIntegerMovement()
    {
        // Clip 0 samples 2410..2415. At 2411 the actor releases both limits
        // after player movement but before the camera consumes the old lock.
        var player = PinnedX1Player(376.4375);
        player.Walk(Direction.RIGHT);
        player.PushKeys(Keys.RIGHT);
        player.PushKeys(Keys.RIGHT);
        var samples = new[]
        {
            (Keys.RIGHT, 376.90625, 128),
            (Keys.RIGHT, 378.375, 130),
            (Keys.RIGHT, 379.84375, 134),
            (Keys.RIGHT, 381.3125, 137),
            (Keys.NONE, 381.3125, 141)
        };
        foreach (var (key, x, left) in samples)
        {
            player.Tick(key);
            engine.CameraConstraintsBox = new(0, 0, 768, 768);
            engine.Camera.PostThink();
            Assert.Equal((FixedSingle)x, player.Origin.X);
            Assert.Equal((FixedSingle)left, engine.Camera.Left);
            Assert.Equal(FixedSingle.FromSubpixels(376), player.ControllerVelocity.X);
        }
    }

    [Fact]
    public void X1CameraReleasesLeftAndStopsLimitingFollowWhenCentered()
    {
        var player = PinnedX1Player(136);
        var camera = engine.Camera;
        engine.CameraConstraintsBox = new(0, 0, 768, 768);
        camera.PostThink();
        Assert.Equal((FixedSingle)128, camera.Left);
        player.Origin = (134, 303);
        camera.PostThink();
        Assert.Equal((FixedSingle)126, camera.Left);
        player.Origin = (133, 303);
        camera.PostThink();
        Assert.Equal((FixedSingle)122, camera.Left);
        player.Origin = (250, 303);
        camera.PostThink();
        Assert.Equal((FixedSingle)122, camera.Left);
        player.Origin = (220, 303);
        camera.PostThink();
        Assert.Equal((FixedSingle)114, camera.Left);
    }
}
