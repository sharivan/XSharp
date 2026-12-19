using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using X2 = XSharp.Enemies.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X2ReviewedEnemyNamedSnapshotKeepsSubpixelExtensionAndPendingVolleyMarker()
    {
        var tip = new X2.BarWayingTipMotion((100, 100), inverted: true);
        var pose = new X2.CroakerHopperPose();
        pose.Set(8);
        for (int tick = 0; tick < 82; tick++)
            pose.Advance();
        tip.Advance(_ => false);
        var restoredTip = RestoreX2ReviewControl(tip);
        var restoredPose = RestoreX2ReviewControl(pose);

        Assert.False(restoredPose.Marker);
        for (int tick = 0; tick < 24; tick++)
        {
            pose.Advance();
            restoredPose.Advance();
            Assert.Equal(tick == 0, restoredPose.Marker);
            Assert.Equal((pose.Frame, pose.Marker, pose.End), (restoredPose.Frame, restoredPose.Marker, restoredPose.End));

            tip.Advance(point => point.Y >= 240);
            restoredTip.Advance(point => point.Y >= 240);
            Assert.Equal((tip.Origin, tip.Velocity, tip.Frame, tip.Extension, tip.Linked),
                (restoredTip.Origin, restoredTip.Velocity, restoredTip.Frame, restoredTip.Extension, restoredTip.Linked));
        }
        Assert.True(restoredTip.Linked);
    }

    [Fact]
    public void X2ReviewedEnemyNamedSnapshotKeepsPrivateCursorAndWeatherTransition()
    {
        var drive = new X2.CrashRoaderMotion((100, 100), Direction.RIGHT);
        var weather = new X2.RightodMotion();
        for (int tick = 0; tick < 73; tick++)
        {
            drive.Advance(_ => CollisionData.NONE);
            weather.Step((3200, 160), (3250, 140), X2.RightodWeather.Rain);
        }
        Assert.False(weather.Charged);
        var restoredDrive = RestoreX2ReviewControl(drive);
        var restoredWeather = RestoreX2ReviewControl(weather);
        for (int tick = 0; tick < 64; tick++)
        {
            drive.Advance(_ => CollisionData.NONE);
            restoredDrive.Advance(_ => CollisionData.NONE);
            Assert.Equal((drive.Age, drive.Phase, drive.Origin, drive.Velocity, drive.Animation.Frame, drive.Animation.Remaining),
                (restoredDrive.Age, restoredDrive.Phase, restoredDrive.Origin, restoredDrive.Velocity,
                    restoredDrive.Animation.Frame, restoredDrive.Animation.Remaining));

            weather.Step((3200, 160), (3250, 140), X2.RightodWeather.Rain);
            restoredWeather.Step((3200, 160), (3250, 140), X2.RightodWeather.Rain);
            Assert.Equal((weather.Age, weather.Phase, weather.Velocity, weather.Charged, weather.Frame),
                (restoredWeather.Age, restoredWeather.Phase, restoredWeather.Velocity, restoredWeather.Charged, restoredWeather.Frame));
        }
        Assert.True(restoredWeather.Charged);
    }

    private static T RestoreX2ReviewControl<T>(T control) where T : class
    {
        using var stream = new MemoryStream();
        using var serializer = new EngineBinarySerializer(stream);
        serializer.WriteSnapshotHeader();
        serializer.WriteObject(control);
        stream.Position = 0;
        Assert.True(serializer.ReadSnapshotHeader());
        var restored = Assert.IsType<T>(serializer.ReadObject());
        serializer.Resolve();
        Assert.NotSame(control, restored);
        Assert.Equal(stream.Length, stream.Position);
        return restored;
    }
}
