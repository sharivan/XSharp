using XSharp.Engine;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3MainInputClockTests
{
    private static ReadOnlySpan<byte> Standard => [0x40, 0x80, 0x20, 8, 4, 1];

    [Fact]
    public void TheActionMapKeepsThePreviousHeldWordUntilTheActorDispatcher()
    {
        var before = new X3MainInput(0x0100, 0x5A5A, 0xA5A5, 0xBF49);
        var input = new X3MainInputClock(0x9180, 0).Advance(before, Standard, out int clocks);
        Assert.Equal(new X3MainInput(0x9180, 0x0100, 0x9080, 0x3D86), input);
        Assert.Equal(2910, clocks);
    }

    [Fact]
    public void InputInhibitRetainsAllThreeWordsButStillAdvancesTheSeed()
    {
        var before = new X3MainInput(0x0100, 0x5A5A, 0xA5A5, 0xBF49);
        var input = new X3MainInputClock(0x9180, 1).Advance(before, Standard, out int clocks);
        Assert.Equal(before with { Seed = 0x3D86 }, input);
        Assert.Equal(866, clocks);
    }

    [Theory]
    [InlineData(0x4180, 0x0180, 0x0080)]
    [InlineData(0x0180, 0x0100, 0x0000)]
    public void ACombinationRequiresEveryEnabledButton(ushort pad, ushort held, ushort pressed)
    {
        var before = new X3MainInput(0x0100, 0x5A5A, 0xA5A5, 0xE7B4);
        var input = new X3MainInputClock(pad, 0).Advance(before, [0, 0, 0x60, 0, 0, 0], out int clocks);
        Assert.Equal(new X3MainInput(held, 0x0100, pressed, 0xB76B), input);
        Assert.Equal(2740, clocks);
    }

    [Fact]
    public void EachDisabledBindingSavesTheSameAmountOfWork()
    {
        var before = new X3MainInput(0x4010, 0x5A5A, 0xA5A5, 0xFFFF);
        var clock = new X3MainInputClock(0xFFF0, 0);
        ReadOnlySpan<ushort> actions = [0x4000, 0x8000, 0x80, 0x20, 0x10, 0x1000];
        for (int enabled = 0; enabled < 64; enabled++)
        {
            ushort held = 0x0F00;
            byte[] masks = Standard.ToArray();
            for (int index = 0; index < masks.Length; index++)
            {
                if ((enabled & (1 << index)) == 0)
                    masks[index] = 0;
                else
                    held |= actions[index];
            }

            var input = clock.Advance(before, masks, out int clocks);
            Assert.Equal(new X3MainInput(held, before.Held, (ushort)(held & ~before.Held), 0xFFFE), input);
            Assert.Equal(2910 - 34 * masks.Count(mask => mask == 0), clocks);
        }

        Assert.Throws<ArgumentException>(() => clock.Advance(before, [1], out _));
    }

    [Fact]
    public void ThePlayableGeneratorAndItsAccumulatorAgreeForEverySeed()
    {
        var rng = new RNG();
        for (int seed = 0; seed <= ushort.MaxValue; seed++)
        {
            rng.UpdateSeed((ushort)seed);
            int triple = 3 * seed;
            int high = (triple >> 8) & 255;
            int low = (seed + high) & 255;
            Assert.Equal(((triple & 255) << 8) | low, rng.NextAccumulatorValue());
            Assert.Equal((high << 8) | low, rng.Value);
        }
    }
}
