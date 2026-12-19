using XSharp.Engine.Entities.Effects;

using Xunit;

namespace XSharp.Tests;

public sealed class X1HurtPulseTests
{
    [Fact]
    public void RecoilTriggersOnceAndReleasesAfterTheTerminalImage()
    {
        for (int tick = 0; tick < 32; tick++)
            Assert.Equal(tick == 5, X1HurtPulse.Triggered(tick));
        int[] poses = [4, 5, 6, 6, 8, 8, 10, 10, 12, 12, 14, 14, 16, 16, 16, 16, 17];
        for (int age = 0; age < poses.Length; age++)
        {
            var frame = new X1HurtPulseFrame(age);
            Assert.Equal(poses[age], frame.Pose);
            Assert.Equal(age / 4, frame.Image);
            Assert.Equal(4 - age % 4, frame.Remaining);
            Assert.Equal(0xCB64 + age / 4 * 3, frame.Cursor);
            Assert.Equal(age == 16 ? 128 : 0, frame.Flags);
            Assert.Equal(age < 16, frame.CanAdvance(true));
            Assert.False(frame.CanAdvance(false));
        }
    }
}
