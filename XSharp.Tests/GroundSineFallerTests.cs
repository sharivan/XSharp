using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class GroundSineFallerTests
{
    private static X1TerrainResult Air(GroundSineFallerQuery q)
    {
        return new(q.Moved, 0, 0, 0, 255, q.Gravity);
    }

    [Fact]
    public void DescentCrossesTheCameraGateThenPursuitAcceleratesBeforeClamping()
    {
        var b = new GroundSineFallerMotion((100, 30));
        b.Advance((300, 30), 0, Air);
        Assert.Equal(2, b.Mode);
        Assert.Equal(new Vector(100, 32), b.Origin);
        b.Advance((300, 30), 0, Air);
        Assert.Equal(4, b.Mode);
        Assert.Equal(new Vector(100, 34), b.Origin);
        b.Advance((300, 30), 0, Air);
        Assert.Equal(new Vector(100, 34), b.Origin);
        Assert.Equal(2, b.Phase);
        for (int i = 0; i < 16; i++)
            b.Advance((300, 30), 0, Air);
        Assert.Equal(1024, b.Horizontal);
        var previous = b.Origin;
        b.Advance((300, 30), 0, Air);
        Assert.Equal(new Vector(4.25, 0.25), b.Origin - previous);
        Assert.Equal(1024, b.Horizontal);
    }
    [Fact]
    public void CrossingThePlayerStartsHalfRateDecelerationAndReacquiresDirection()
    {
        var b = new GroundSineFallerMotion((100, 34));
        b.Advance((101, 34), 0, Air);
        b.Advance((101, 34), 0, Air);
        for (int i = 0; i < 10 && b.Phase != 4; i++)
            b.Advance((101, 34), 0, Air);
        Assert.Equal(4, b.Phase);
        short speed = b.Horizontal;
        b.Advance((101, 34), 0, Air);
        Assert.Equal(speed - 32, b.Horizontal);
        for (int i = 0; i < 40 && b.Phase != 0; i++)
            b.Advance((101, 34), 0, Air);
        Assert.Equal(0, b.Phase);
        Assert.Equal(0, b.Horizontal);
    }
    [Fact]
    public void PlayerContactRequestsEscapeBeforeMotionAndEscapeRisesFourPixels()
    {
        var b = new GroundSineFallerMotion((100, 34));
        b.Advance((100, 34), 0, Air);
        b.HurtPlayer();
        var p = b.Origin;
        b.Advance((100, 34), 0, Air);
        Assert.Equal(6, b.Mode);
        Assert.Equal(p, b.Origin);
        b.Advance((100, 34), 0, Air);
        Assert.Equal(p + (0, -4), b.Origin);
        Assert.Equal(1024, b.Upward);
    }
    [Fact]
    public void SideContactFallsWithNativeGravityAndFloorContactStartsTheLandingScript()
    {
        var b = new GroundSineFallerMotion((100, 34));
        b.Advance((100, 34), 0, Air);
        b.Advance((100, 34), 0, q => new(q.Moved, 1, 0, 59, 255, q.Gravity));
        Assert.Equal(8, b.Mode);
        var p = b.Origin;
        b.Advance((100, 34), 0, Air);
        Assert.Equal(p + (0, 0.25), b.Origin);
        Assert.Equal(-64, b.Upward);
        b.Advance((100, 34), 0, q => new(q.Moved, 4, 59, 0, 0, q.Gravity));
        Assert.Equal(10, b.Mode);
        Assert.Equal(2, b.Phase);
        Assert.Equal(14, b.Animation.Frame);
        for (int i = 0; i < 40 && b.Phase != 4; i++)
            b.Advance((100, 34), 0, Air);
        Assert.Equal(4, b.Phase);
        Assert.Equal(48, b.Wait);
        p = b.Origin;
        for (int i = 0; i < 48; i++)
            b.Advance((100, 34), 0, Air);
        Assert.Equal(6, b.Phase);
        Assert.Equal(p + (0, 12), b.Origin);
        for (int i = 0; i < 40; i++)
            b.Advance((100, 34), 0, Air);
        Assert.Equal(24, b.Animation.Frame);
        Assert.Equal(p + (0, 12), b.Origin);
    }
    [Fact]
    public void DistantPlayerSelectsEscapeAndWeaponHitStopsHorizontalSpeed()
    {
        var b = new GroundSineFallerMotion((100, 34));
        b.Advance((200, 34), 0, Air);
        b.Advance((200, 34), 0, Air);
        b.Advance((200, 34), 0, Air);
        Assert.NotEqual(0, b.Horizontal);
        b.WeaponHit();
        Assert.Equal(0, b.Horizontal);
        b.Advance((500, 34), 0, Air);
        Assert.Equal(6, b.Mode);
    }
    [Fact]
    public void SaveStateRetainsPursuitAndGroundAnimationContinuation()
    {
        var b = new GroundSineFallerMotion((100, 34));
        for (int i = 0; i < 12; i++)
            b.Advance((200, 34), 0, Air);
        using var buffer = new MemoryStream();
        using var writer = new BinarySerializer(buffer);
        writer.WriteObject(b);
        string[] expected = Observe();
        buffer.Position = 0;
        b = (GroundSineFallerMotion) writer.ReadObject();
        Assert.Equal(expected, Observe());
        string[] Observe()
        {
            var rows = new List<string>();
            for (int i = 0; i < 100; i++)
            {
                b.Advance((130, 34), 0, i == 40 ? q => new(q.Moved, 4, 59, 0, 0, q.Gravity) : Air);
                rows.Add($"{b.Origin}:{b.Mode}:{b.Phase}:{b.Horizontal}:{b.Upward}:{b.Animation.Frame}");
            }
            return rows.ToArray();
        }
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void GroundSineFallerUsesItsOwnTwentyFiveFrameGroundSheetAndSharesTheNativeInstanceLimit()
    {
        Prepare(typeof(GroundSineFaller));
        Target().NoClip = true;
        var first = (GroundSineFaller) Spawn(typeof(GroundSineFaller));
        var second = (GroundSineFaller) Spawn(typeof(GroundSineFaller));
        var third = (GroundSineFaller) Spawn(typeof(GroundSineFaller));
        Assert.False(first.UsesGenericController);
        Assert.Equal(25, GroundSineFaller.Data.Art.Frames.Length);
        Assert.Equal((ushort) 0, first.Subtype); // The actor type already selects the ground controller.
        Assert.False(first.MarkedToRemove);
        Assert.False(second.MarkedToRemove);
        Assert.True(third.MarkedToRemove);
        Assert.Equal(1, first.Health.Floor());
        Assert.Equal(2, first.ContactDamage.Floor());
    }
}
