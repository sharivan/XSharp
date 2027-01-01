using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1ElectricSparkTests
{
    private static readonly X1ShotgunIceControl.View Screen = new(0, 0);
    private static readonly Lazy<X1ElectricSparkProgram> Source = new(() =>
    {
        using var stream = typeof(X1ElectricSparkTests).Assembly.GetManifestResourceStream("Weapons/X1/ElectricSpark.bin");
        Assert.NotNull(stream);
        return new X1ElectricSparkProgram(stream);
    });
    private static X1ElectricSparkProgram Program => Source.Value;
    private static byte NoSample(Vector _) => throw new InvalidOperationException("Unexpected terrain read.");

    [Theory]
    [InlineData(1, 0, -1373, 686)]
    [InlineData(2, 0, -1373, 686)]
    [InlineData(3, 0, -1373, -686)]
    [InlineData(4, 0, -1373, -686)]
    [InlineData(5, 0, -1490, 372)]
    [InlineData(8, 0, -1490, 372)]
    [InlineData(9, 0, -1490, -372)]
    [InlineData(12, 0, -1490, -372)]
    [InlineData(0x34, 0, 0, 1536)]
    [InlineData(0x39, 1, -1373, 686)]
    [InlineData(0x3A, 4, -1373, -686)]
    [InlineData(0x39, 0, 0, 2570)]
    [InlineData(0x39, 0x34, 0, 4112)]
    [InlineData(0x84, 0, 0, 1536)]
    public void SurfaceSplitReadsTheMapBeforeMovementAndOnlyRechecksTheTwoOverlays(
        byte material, byte above, int vx, int vy)
    {
        var control = new X1ElectricSparkControl();
        control.Begin((144, 109), true, false);
        Assert.False(control.Visible);
        Assert.False(control.CanDamage);
        control.Step(Program, Screen, NoSample);
        Assert.Equal(new Vector(3, 0), control.Velocity);
        Assert.Equal(new Vector(144, 109), control.Origin);
        var points = new List<Vector>();
        byte Sample(Vector point)
        {
            points.Add(point);
            return points.Count == 1 ? material : above;
        }
        for (int t = 2; t <= 9; t++)
        {
            control.Step(Program, Screen, Sample);
            Assert.Equal(new Vector(147, 109), control.Origin);
            Assert.Equal((byte)2, control.Phase);
            Assert.Equal(t == 9 ? 2 : 0, control.Children);
            Assert.Equal(t >= 8 ? 128 : 0, control.Animation.Flags & 128);
        }
        Assert.Equal(new Vector(144, 109), points[0]);
        Assert.Equal(material is 0x39 or 0x3A ? 2 : 1, points.Count);
        if (points.Count == 2) Assert.Equal(new Vector(147, 93), points[1]);
        Vector speed = new(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy));
        Assert.Equal(speed, control.FragmentVelocity);
        foreach (var direction in new[] { speed, -speed })
        {
            var fragment = new X1ElectricSparkControl();
            fragment.Begin(control.Origin, true, false, true, direction);
            Assert.False(fragment.Visible);
            fragment.Step(Program, Screen, NoSample);
            Assert.True(fragment.Visible);
            Assert.Equal(control.Origin, fragment.Origin);
            fragment.Step(Program, Screen, NoSample);
            Assert.Equal(control.Origin + direction, fragment.Origin);
            Assert.Equal(0, fragment.Children);
        }
        control.Step(Program, Screen, NoSample);
        Assert.Equal(0, control.Routine);
        Assert.False(control.Visible);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    [InlineData(51)]
    public void OpenMaterialMovesUntilTheFirstOutOfViewVisit(byte material)
    {
        var control = new X1ElectricSparkControl();
        control.Begin((-29, 50), false, false);
        control.Step(Program, Screen, NoSample);
        control.Step(Program, Screen, _ => material);
        Assert.True(control.Visible);
        Assert.Equal(new Vector(-32, 50), control.Origin);
        control.Step(Program, Screen, _ => material);
        Assert.False(control.Visible);
        Assert.Equal(10, control.Routine);
        control.Step(Program, Screen, NoSample);
        Assert.Equal(0, control.Routine);
    }

    [Theory]
    [InlineData(false, 7)]
    [InlineData(true, 8)]
    public void EnemyContactAndReflectionDoNotShareTheRetirementVisit(bool reflect, int last)
    {
        var shot = new X1ElectricSparkControl();
        shot.Begin((144, 109), true, false);
        shot.Step(Program, Screen, NoSample);
        // Keep the one-argument overload callable as a delegate. Its target
        // is a boxed copy of the mutable controller, so follow that instance.
        Action<bool> contact = shot.Contact;
        contact(reflect);
        shot = Assert.IsType<X1ElectricSparkControl>(contact.Target);
        Assert.False(shot.CanDamage);
        for (int t = 2; t <= last; t++)
        {
            shot.Step(Program, Screen, NoSample);
            Assert.Equal(t == last, shot.Routine == 10);
            Assert.Equal(t == last && reflect ? 2 : 0, shot.Children);
            Assert.Equal(new Vector(144, 109), shot.Origin);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ChargedExpansionKeepsItsPhaseAcrossContactAndLaunchesTwoRays(bool right)
    {
        var primary = new X1ElectricSparkControl();
        var opposite = new X1ElectricSparkControl();
        var start = new Vector(right ? 144 : 112, 109);
        Vector speed = new(right ? 8 : -8, 0);
        primary.Begin(start, right, true);
        int[] flags = [0, 1, 2, 1, 0, 0, 3, 4, 5, 0x85, 0x85, 6, 6];
        int[] heights = [12, 16, 20, 23, 31, 41, 53];
        for (int t = 1; t < flags.Length; t++)
        {
            if (t == 4 || t == 7 || t == 12) primary.Contact(t == 7);
            primary.Step(Program, Screen, NoSample);
            Assert.Equal(flags[t], primary.Animation.Flags);
            Assert.Equal(2 * heights[flags[t] & 15], primary.Hitbox.Height.Floor());
            Assert.Equal(t == 10 ? 1 : 0, primary.Children);
            Assert.Equal(t >= 11 ? speed : Vector.NULL_VECTOR, primary.Velocity);
            Assert.Equal(t == 12 ? start + speed : start, primary.Origin);
            if (t == 10) opposite.Begin(primary.Origin, !right, true, true);
            if (t > 10)
            {
                opposite.Step(Program, Screen, NoSample);
                Assert.Equal(-speed, opposite.Velocity);
                Assert.Equal(t == 12 ? start - speed : start, opposite.Origin);
                Assert.Equal(primary.Image, opposite.Image);
            }
        }
    }
}
