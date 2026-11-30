using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public class SineFallerTests
{
    private static void Tick(SineFallerMotion motion, ref Vector origin, Vector player, FixedSingle cameraTop = default)
    {
        motion.Step(origin, player, cameraTop);
        if (motion.MoveThisFrame)
            origin += motion.Displacement;
    }

    private static SineFallerMotion BeginChasing(ref Vector origin, Vector player)
    {
        var motion = new SineFallerMotion();
        motion.Reset(origin);
        Tick(motion, ref origin, player);
        Assert.Equal(SineFallerState.CHASING, motion.State);
        Tick(motion, ref origin, player);
        Assert.False(motion.MoveThisFrame);
        return motion;
    }

    [Theory]
    [InlineData(-10, 100)]
    [InlineData(0, 0)]
    [InlineData(20, 1000)]
    public void FallingStopsTwoPixelsBelowCameraThreshold(int x, int cameraTop)
    {
        Vector origin = (x, cameraTop + 28);
        Vector player = (x, cameraTop + 64);
        var motion = new SineFallerMotion();
        motion.Reset(origin);
        Tick(motion, ref origin, player, cameraTop);
        Assert.Equal(SineFallerState.FALLING, motion.State);
        Assert.Equal((FixedSingle) (cameraTop + 30), origin.Y);
        Tick(motion, ref origin, player, cameraTop);
        Assert.Equal(SineFallerState.FALLING, motion.State);
        Tick(motion, ref origin, player, cameraTop);
        Assert.Equal(SineFallerState.CHASING, motion.State);
        Assert.Equal((FixedSingle) (cameraTop + 34), origin.Y);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void ChasingUsesQuarterPixelAccelerationAndClampsAfterMovement(int direction)
    {
        Vector origin = (0, 33);
        Vector player = (255 * direction, 33);
        var motion = BeginChasing(ref origin, player);
        for (int frame = 1; frame <= 32; frame++)
        {
            Tick(motion, ref origin, player);
            int expectedSpeed = direction * System.Math.Min(64 * frame, 1024);
            int expectedMovement = direction * System.Math.Min(64 * frame, 1088);
            Assert.Equal(FixedSingle.FromSubpixels(expectedSpeed), motion.Velocity.X);
            Assert.Equal(FixedSingle.FromSubpixels(expectedMovement), motion.Displacement.X);
            Assert.Equal(FixedSingle.FromSubpixels(64), motion.Displacement.Y);
        }
    }

    [Fact]
    public void CrossingPlayerUsesOriginalEighthPixelBrakingBeforeTurning()
    {
        Vector origin = (0, 33);
        Vector player = (4, 33);
        var motion = BeginChasing(ref origin, player);
        // Independently transcribed from the USA ROM at 81:D3C2..D444, expressed in subpixels.
        int[] expectedX = [64, 192, 384, 640, 960, 1344, 1696, 2016, 2304,
            2560, 2784, 2976, 3136, 3264, 3360, 3424, 3456, 3456, 3456, 3456, 3392];
        foreach (int x in expectedX)
        {
            Tick(motion, ref origin, player);
            Assert.Equal(FixedSingle.FromSubpixels(x), origin.X);
        }
    }

    [Theory]
    [InlineData(255, 191, false)]
    [InlineData(256, 0, true)]
    [InlineData(-256, 0, true)]
    [InlineData(0, 192, true)]
    [InlineData(0, -192, true)]
    public void EscapeDistanceUsesSpawnPositionAndExclusiveLimits(int x, int y, bool escaping)
    {
        Vector origin = (0, 33);
        var motion = new SineFallerMotion();
        motion.Reset(origin);
        Tick(motion, ref origin, (x, 33 + y));
        Assert.Equal(escaping, motion.State == SineFallerState.ESCAPING);
        if (escaping)
        {
            Tick(motion, ref origin, (x, 33 + y));
            Assert.Equal(new Vector(0, -4), motion.Displacement);
        }
    }

    [Fact]
    public void HurtingPlayerEscapesOnFollowingChaseTick()
    {
        Vector origin = (0, 33);
        Vector player = (100, 33);
        var motion = BeginChasing(ref origin, player);
        Tick(motion, ref origin, player);
        motion.HurtPlayer();
        var beforeContact = origin;
        Tick(motion, ref origin, player);
        Assert.Equal(SineFallerState.ESCAPING, motion.State);
        Assert.Equal(beforeContact, origin);
        Tick(motion, ref origin, player);
        Assert.Equal(beforeContact + new Vector(0, -4), origin);
    }

    [Fact]
    public void ResetClearsContactAndPreviousFlightState()
    {
        Vector origin = (0, 33);
        Vector player = (100, 33);
        var motion = BeginChasing(ref origin, player);
        motion.HurtPlayer();
        Tick(motion, ref origin, player);
        motion.Reset((10, 0));
        Assert.Equal(SineFallerState.FALLING, motion.State);
        Assert.Equal(new Vector(0, 2), motion.Velocity);
        motion.Step((10, 0), player, 0);
        Assert.Equal(SineFallerState.FALLING, motion.State);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(12)]
    [InlineData(19)]
    [InlineData(60)]
    public void SaveStateRestoresFlightAndRemainingReversal(int captureFrame)
    {
        Vector origin = (0, 33);
        Vector player = (4, 33);
        var motion = BeginChasing(ref origin, player);
        for (int i = 0; i < captureFrame; i++)
            Tick(motion, ref origin, player);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(motion);
        stream.Position = 0;
        var restored = (SineFallerMotion) serializer.ReadObject();
        var restoredOrigin = origin;
        for (int frame = 0; frame < 600; frame++)
        {
            Tick(motion, ref origin, player);
            Tick(restored, ref restoredOrigin, player);
            Assert.Equal(origin, restoredOrigin);
            Assert.Equal(motion.State, restored.State);
            Assert.Equal(motion.Velocity, restored.Velocity);
            Assert.Equal(motion.MoveThisFrame, restored.MoveThisFrame);
        }
    }

    [Fact]
    public void OriginalInitializationUsesOneHpTwoDamageAndNoGravity()
    {
        Assert.Equal(1, SineFaller.HEALTH);
        Assert.Equal((FixedSingle) 2, SineFaller.CONTACT_DAMAGE);
        Assert.Equal((FixedSingle) 0, new SineFaller().GetGravity());
        Assert.Equal(new Box(new Vector(0, -2), new Vector(-11, -11), new Vector(11, 11)), SineFaller.HITBOX);
    }
}
