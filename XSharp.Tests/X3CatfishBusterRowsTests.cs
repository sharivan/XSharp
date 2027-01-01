using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3CatfishBusterRowsTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 for the independent component walk.";
        }
    }

    [Theory]
    [InlineData(2, 5, 5)]
    [InlineData(3, 6, 5)]
    [InlineData(4, 5, 5)]
    public void FullChargeCellsUseTheirOwnTransferSizes(int pose, byte first, byte second)
    {
        Assert.Equal(new[] { first, second }, X3StageTaskClock.BusterUploads(pose).ToArray());
    }

    [SourceFact]
    public void EveryVerticalOriginUsesTheSameClippingAsTheComponentWalk()
    {
        byte[] source = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        (byte sheet, byte[] poses)[] groups =
        [
            (0x2B, [24, 25, 26, 27]),
            (0x9E, [2, 3, 4, 12, 13, 14, 15])
        ];
        foreach (var (sheet, poses) in groups)
        foreach (byte pose in poses)
        for (int dy = -64; dy < 288; dy++)
        for (int axes = 0; axes < 4; ++axes)
        {
            int count = X3StageTaskClock.Components(sheet, pose);
            var exact = Cx4SpriteWork.Measure(source, 256, 16,
                [new(sheet, pose, (byte)(axes << 6), (ushort)(256 + dy))]);
            bool inverted = (axes & 2) != 0;
            int accepted = X3StageTaskClock.AcceptedComponents(sheet, pose, count, dy, inverted);
            int mirrors = count * ((axes & 1) + (axes >> 1));
            Assert.Equal(exact.Examined, count);
            int work = Cx4SpriteWork.MinimumCycles(16, 1, count, accepted, mirrors);
            Assert.Equal(exact.Accepted, accepted);
            Assert.Equal(exact.DeviceCycles, work);
        }
    }
}
