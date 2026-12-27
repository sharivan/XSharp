using Xunit;

namespace XSharp.Tests;

public sealed partial class SpriteAnimationRuntimeTests
{
    [Theory]
    [InlineData(42, 8, "forward", 0, "001")]
    [InlineData(42, 8, "reverse", 0, "100")]
    [InlineData(42, 8, "forward", 2, "001001")]
    [InlineData(42, 8, "reverse", 2, "100100")]
    [InlineData(42, 8, "pingpong", 0, "001")]
    [InlineData(42, 8, "pingpong_reverse", 0, "100")]
    [InlineData(42, 8, "pingpong_reverse", 2, "101")]
    [InlineData(1, 1, "forward", 2, "0101")]
    [InlineData(1, 1, "pingpong_reverse", 3, "1010")]
    public void WholeTagRoundingReservesOneTickPerVisit(int firstMs, int secondMs, string direction,
        int repeat, string order)
    {
        var input = Manifest with
        {
            Frames = [new(0, 0, firstMs, 0, 0), new(2, 0, secondMs, 0, 0)],
            Tags = [new("Play", 0, 1, direction, repeat)]
        };

        var sequence = Assert.Single(input.BuildSequences());
        Assert.Equal(order.Select(c => c - '0'), sequence.FrameIndices);
        Assert.Equal(repeat == 0 ? 0 : -1, sequence.LoopFromFrame);
    }

    [Fact]
    public void SheetBudgetIncludesTheMinimumTicksOfLaterTags()
    {
        var input = Manifest with
        {
            Frames = [new(0, 0, 16_666_650, 0, 0), new(2, 0, 1, 0, 0), new(4, 0, 1, 0, 0)],
            Tags = [new("Hold", 0, 0), new("Quick", 1, 2)]
        };
        // The first tag uses 999,999 ticks. The other two visits cannot share the last tick.
        Assert.Throws<InvalidDataException>(() => input.Validate());
        (input with { Tags = [new("Hold", 0, 0), new("Quick", 1, 1)] }).Validate();
    }

    [Fact]
    public void MultipleShortTrailingPosesUseTicksFromTheLongPoseBeforeThem()
    {
        var input = Manifest with
        {
            Frames = [new(0, 0, 98, 0, 0), new(2, 0, 1, 0, 0), new(4, 0, 1, 0, 0)],
            Tags = [new("Play", 0, 2), new("Stop", 0, 2, "reverse", 1)]
        };
        using var png = new MemoryStream(Header());
        var sheet = Engine.PrecacheSpriteAnimation("Quick", input, png);
        Check("Play", [0, 0, 0, 0, 1, 2]);
        Check("Stop", [2, 1, 0, 0, 0, 0]);

        void Check(string name, int[] expected)
        {
            var sequence = sheet.GetFrameSequence(name);
            Assert.Equal(expected.Length, sequence.Count);
            for (int i = 0; i < expected.Length; i++)
                Assert.Same(sheet.GetFrame(expected[i]), sequence[i]);
        }
    }
}
