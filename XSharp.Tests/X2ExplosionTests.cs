using XSharp.Enemies.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ExplosionTests
{
    [Fact]
    public void AllSixDeathExplosionsMatchTheOriginalAnimationAndEndBeforeRenderingTheMarker()
    {
        int states = 0, cases = 0;
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "death-explosions-gap.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray());
        foreach (var group in rows.GroupBy(row => row[0]))
        {
            var control = new X2ExplosionControl();
            int age = 0;
            foreach (var row in group)
            {
                if (age++ != 0)
                    Assert.True(control.Step(true));
                int[] actual = [control.Animation.Remaining, control.Animation.Flags, control.Animation.Frame, control.Animation.ScriptAddress];
                Assert.True(row[5..].SequenceEqual(actual), $"Native explosion frame {row[1]} / slot {row[2]:X4}.");
                states++;
                if (age == 1)
                {
                    using var stream = new MemoryStream();
                    using var serializer = new BinarySerializer(stream);
                    serializer.WriteObject(control);
                    stream.Position = 0;
                    control = (X2ExplosionControl) serializer.ReadObject();
                }
            }
            Assert.False(control.Step(true));
            Assert.True(control.Animation.EndMarker);
            cases++;
        }
        Assert.Equal(6, cases);
        Assert.Equal(132, states);
    }

    [Fact]
    public void OffscreenExplosionEndsBeforeAdvancingItsAnimation()
    {
        var control = new X2ExplosionControl();
        Assert.False(control.Step(false));
        Assert.Equal(1, control.Animation.Remaining);
        Assert.Equal(0xA982, control.Animation.ScriptAddress);
    }
}
