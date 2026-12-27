using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2RideChaserDriveTests
{
    // $02:A4EC and $02:A522 test the sign of limit minus speed.
    // Equality takes a different branch on opposite descents.
    [Theory]
    [InlineData(0, -0x480, -0x480)]
    [InlineData(1, 0x480, 0x4A0)]
    [InlineData(2, -0x440, -0x440)]
    [InlineData(3, 0x440, 0x460)]
    public void X2RoadRiderAtTheDescentLimitRetainsTheSignedComparison(int grade, int initial, int expected)
    {
        static CollisionData Floor(Vector point) => point.Y >= 192 ? CollisionData.SOLID : CollisionData.NONE;
        var motion = new RoadRiderMotion();
        int ahead = initial > 0 ? 300 : 0;
        motion.Reset((128, 179), ahead, false, Floor);
        void Set(string name, int value) => typeof(RoadRiderMotion)
            .GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(motion, value);
        Set("horizontal", initial);
        Set("grade", grade);
        Set("previousGrade", grade);
        motion.Advance(ahead, Floor);
        Assert.Equal(FixedSingle.FromSubpixels(expected), motion.Velocity.X);
        Assert.Equal(FixedSingle.FromSubpixels(128 * 256 + expected), motion.Origin.X);
    }
}
