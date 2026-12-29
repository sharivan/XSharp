using XSharp.Enemies.X3;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ZeroPoseTests
{
    private sealed class ProgramFact : FactAttribute
    {
        public ProgramFact()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Requires the private X3 USA program.";
        }
    }

    [Fact]
    public void StandingCellsDoNotReadTheScriptOrRetainAnOldRow()
    {
        var control = new X3ZeroPoseControl();
        foreach (byte cell in new byte[] { 0, 2, 51, 81, 112, 125 })
        {
            control.Advance(cell, null, (_, _) => throw new InvalidOperationException());
            Assert.Equal(cell, control.Pose);
            Assert.Equal(0, control.Remaining);
        }
    }

    [ProgramFact]
    public void DashJumpAndReleaseUseTheLongerHairAnimation()
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        int Read(int address, bool one)
        {
            Assert.InRange(address, X3ZeroPoseControl.Scripts, 0x3FD0E7);
            int offset = (address >> 16 & 127) * 32768 + (address & 32767);
            return one ? image[offset] : image[offset] | image[offset + 1] << 8;
        }

        var control = new X3ZeroPoseControl();
        void Check(byte selector, params (int Frame, int Ticks)[] expected)
        {
            foreach (var (frame, ticks) in expected)
            {
                control.Advance(0, selector, Read);
                Assert.Equal((frame, ticks), (control.Pose, (int)control.Remaining));
            }
        }

        Check(0x66, (54, 1), (55, 1), (55, 1), (104, 2), (104, 1));
        for (int i = 0; i < 2; i++)
            Check(0x66, (56, 2), (56, 1), (105, 2), (105, 1), (106, 2), (106, 1), (107, 2), (107, 1));
        control.Advance(0, null, Read);
        Check(0x51, (23, 3), (23, 2), (23, 1), (24, 4), (24, 3), (24, 2), (24, 1),
            (25, 4), (25, 3), (25, 2), (25, 1), (100, 4), (100, 3));
        Check(0x55, (25, 3), (25, 2), (25, 1), (100, 4), (100, 3), (100, 2), (100, 1), (26, 4));
        control.Advance(112, null, Read);
        Check(0x66, (54, 1));
    }
}
