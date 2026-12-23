using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [ContactSourceFact]
    public void X3AlternateLayoutDirectoriesShareTheReviewedBackgroundSources()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        foreach (var (stage, directory) in new[] { (2, 14), (3, 15), (11, 16) })
        {
            // $00:BE98. A different BG layout, scene or block pointer requires a
            // second set of changes in the runtime loader, alongside the FG.
            foreach (int table in new[] { 0x068BDE, 0x068C4D, 0x068CBC })
                Assert.Equal(rom.Read(table + 3 * stage, 3), rom.Read(table + 3 * directory, 3));
        }
    }
}
