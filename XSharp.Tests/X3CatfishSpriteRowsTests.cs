using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3CatfishSpriteRowsTests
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
    [InlineData(0x10, 6, -7, false, 1)]
    [InlineData(0x10, 6, -8, true, 0)]
    [InlineData(0x60, 11, -12, false, 3)]
    [InlineData(0x60, 11, -13, false, 1)]
    [InlineData(0x60, 11, 219, true, 4)]
    [InlineData(0x60, 11, 220, true, 3)]
    [InlineData(0x10, 19, -11, true, 1)]
    [InlineData(0x10, 19, -12, false, 0)]
    [InlineData(0x20, 17, 228, true, 2)]
    [InlineData(0x20, 17, 228, false, 0)]
    [InlineData(0x20, 18, 227, true, 2)]
    [InlineData(0x20, 18, 228, false, 0)]
    [InlineData(0x20, 19, 223, false, 1)]
    [InlineData(0x20, 19, 223, true, 2)]
    [InlineData(0x20, 20, 232, false, 1)]
    [InlineData(0x20, 20, 232, true, 0)]
    [InlineData(0x20, 33, -7, false, 1)]
    [InlineData(0x20, 33, -8, true, 0)]
    [InlineData(0x2A, 1, 3, false, 17)]
    [InlineData(0x2A, 1, 219, false, 16)]
    [InlineData(0x2A, 1, 244, false, 2)]
    [InlineData(0x2A, 19, 228, false, 2)]
    [InlineData(0x2A, 19, 228, true, 1)]
    [InlineData(0x17, 3, -11, false, 1)]
    [InlineData(0x17, 3, -12, false, 0)]
    [InlineData(0x17, 31, 231, false, 1)]
    [InlineData(0x12, 2, 224, false, 2)]
    [InlineData(0x12, 6, 228, true, 0)]
    [InlineData(0x39, 0, 195, false, 4)]
    [InlineData(0x39, 0, 196, false, 2)]
    [InlineData(0x39, 5, 173, false, 4)]
    [InlineData(0x39, 5, 43, true, 4)]
    [InlineData(0x39, 5, 44, true, 6)]
    [InlineData(0, 8, 0, false, 0)]
    [InlineData(0, 8, 17, true, 5)]
    public void AcceptedRowsIncludeBothClipEdgesAndBothHeights(int sheet, int pose, int dy, bool inverted, int expected)
    {
        int count = X3StageTaskClock.Components(sheet, pose);
        Assert.Equal(expected, X3StageTaskClock.AcceptedComponents(sheet, pose, count, dy, inverted));
    }

    [SourceFact]
    public void EveryVerticalOriginUsesTheSameClippingAsTheComponentWalk()
    {
        byte[] source = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        byte[] player = [0, 1, 2, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 33, 34, 35, 36, 37, 38, 49, 50, 51, 52, 53, 81, 82, 83, 84, 85];
        (byte sheet, byte[] poses)[] groups =
        [
            (0, player), (0x5D, player), (0x5F, player),
            (9, [9, 10, 11, 12, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29]),
            (0x10, [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 23, 38, 39, 40, 41, 42, 43, 44, 50, 51, 52, 53, 58, 59, 60, 61]),
            (0x20, [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 30, 31, 33]),
            (0x2A, [1, 19, 20]),
            (0x39, [0, 1, 2, 3, 4, 5]),
            (0x60, [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12]),
            (0x3A, [7, 8]),
            (0x2B, [12, 13, 14, 15, 16, 17, 20, 21, 22]),
            (0x1F, [5, 6, 22, 23, 24, 26]),
            (0x17, [0, 1, 2, 3, 4, 5, 6, 7, 31]),
            (0x12, [2, 3, 4, 5, 6, 7, 8, 9])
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
