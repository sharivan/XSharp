using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("x1")]
    [InlineData("legacy")]
    [InlineData("x1-strict")]
    public void X1ElevatorOpensTheShaftWithOrdinaryPlayerContact(string profile)
    {
        var (player, lift) = PrepareKuwangerElevator(PlayerPhysicsProfile.FromName(profile));
        engine.UpdatePlayerPhysicsBeforeActors = false;
        player.Origin = (1408, lift.Origin.Y - 19 - (player.Hitbox.Bottom - player.Origin.Y));
        player.UpdatePartition(true);
        var camera = engine.Camera;
        camera.FocusOn = player;
        player.ConfirmFloorContact();
        TickKuwangerElevator(lift);
        camera.PostThink();
        Assert.Equal(new Box(1280, 2560, 256, 2016), engine.CameraConstraintsBox);
        for (int t = 1; t <= 1370; t++)
        {
            player.Tick(Keys.NONE);
            TickKuwangerElevator(lift);
            camera.PostThink();
            Assert.InRange((player.Origin.Y - camera.Top).Floor(), 0, 223);
        }
        Assert.True(lift.Arrived);
        Assert.InRange((lift.Origin.Y - player.Hitbox.Bottom).Floor(), 18, 20);
        Assert.Equal(2560, camera.Top.Floor());
        Assert.Equal(new Box(1280, 2560, 512, 224), engine.CameraConstraintsBox);
    }

    [Fact]
    public void X1ElevatorCarriesBothCameraPulsesThroughTheChangingLowerEdge()
    {
        var (player, lift) = PrepareKuwangerElevator();
        player.Origin = (1408, FixedSingle.FromSubpixels(4448 * 256 + 9));
        var camera = engine.Camera;
        camera.FocusOn = player;
        camera.RestoreX1Follow(1024, 1280, 1408, new Vector(1206, 4352), (4352, 4352, 4448));

        using var bytes = new MemoryStream();
        using var output = new BinaryWriter(bytes);
        for (int t = 0; t < 1365; t++)
        {
            TickKuwangerElevator(lift);
            camera.PostThink();
            var view = camera.LeftTop + lift.CameraShakeOffset;
            var history = camera.PreviousScroll;
            // Once a moving edge reaches its request the camera can
            // discard the transient pair. Read the same limits as the pan.
            var active = camera.CaptureX1PanLimits();
            Assert.NotNull(active);
            var limits = active.Value;
            int lower = limits.Bottom.Floor() - camera.Height.Floor();
            if (t is >= 1327 and <= 1331)
            {
                int i = t - 1327;
                Assert.Equal(new[] { 2606, 2608, 2607, 2606, 2604 }[i], view.Y.Floor());
                Assert.Equal(new[] { 4352, 2606, 2605, 2604, 2602 }[i], lower);
                Assert.Equal(new[] { 2606, 2606, 2608, 2607, 2606 }[i], history.Y.Floor());
            }
            output.Write(lift.Origin.Y.RawValue >> 8);
            output.Write(player.Origin.Y.RawValue >> 8);
            output.Write((ushort)view.X.Floor());
            output.Write((ushort)view.Y.Floor());
            output.Write((ushort)history.X.Floor());
            output.Write((ushort)history.Y.Floor());
            output.Write((ushort)limits.Left.Floor());
            output.Write((ushort)(limits.Right - camera.Width).Floor());
            output.Write((ushort)limits.Top.Floor());
            output.Write((ushort)lower);
        }
        Assert.Equal("496EAB086A43CA56A49DAD14F6B01C7609C19B544B9370B68E572325D9EAEEDA",
            Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
    }
}
