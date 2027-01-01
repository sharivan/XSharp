using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3StagingWorkerTests
{
    // Yield is the CPU boundary before the player passes control. The post
    // clear and the previous worker entry fixtures are now both assertions.
    // New selectors are event requests, not completed package markers.
    private readonly record struct Grant(int Display, long Yield, long Cleared, byte? Selector = null)
    {
        public SnesNtscCpuClock Verify(byte[] captures, byte[] image, long at, int id, bool restored)
        {
            // Start with the preceding display only. A worker running there
            // has since suspended on the post. Task zero is now executing.
            var ram = captures.AsSpan((Display - 1) * 8192, 8192).ToArray();
            ram[0x30] = 3;
            ram[0xA0] = 0;
            ram[0x9CE] = 255;
            if (ram[0x90] == 3) ram[0x90] = 2;
            if (Selector is byte selector)
            {
                Assert.Equal(0, ram[0x40]);
                ram[0x40] = 1;
                ram[0x1F18] = selector;
            }

            var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(Yield);
            var result = X3TaskReturnClock.GrantStaging(clock, ram, image);
            Assert.Equal(Cleared, result.PostClearedAt);
            Assert.Equal(at, clock.MasterCycles);
            Assert.Equal(id, result.Request);
            Assert.Equal(restored ? (0x8159, 0x2BA) : (0xB730, 0x2BF), (result.EntryPc, result.StackPointer));
            return clock;
        }
    }
}
