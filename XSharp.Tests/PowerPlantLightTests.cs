using System;
using XSharp.Engine.Levels;
using XSharp.Gameplay.X1;
using XSharp.Graphics.Snes;
using Xunit;

namespace XSharp.Tests;

public sealed class PowerPlantLightTests
{
    [Fact]
    public void BothWindowPairsGateTileAndBackdropSubtractionWithoutChangingEitherObjectBank()
    {
        var windows = new PowerPlantWindows();
        windows.Begin(22);
        var first = new X1HotarionControl();
        first.Prepare((100, 65));
        first.Advance(200, 0, 0, 0, false);
        Add(first);
        Assert.Equal(0, windows.MathSelect);
        Assert.True(windows.Bands.IsEmpty);
        first.Advance(200, 0, 0, 0, false);
        var second = new X1HotarionControl();
        second.Prepare((120, 88));
        second.Advance(0, 0, 0, 0, false);
        windows.Begin(22);
        Add(second);
        Add(first);
        Assert.Equal(0x20, windows.MathSelect);
        Assert.Equal(0xA0, PowerPlantWindows.WindowSelect);
        Assert.Equal(0, PowerPlantWindows.WindowLogic);
        Assert.Equal(0xAF, PowerPlantWindows.MathEnable);

        // Independent per-pixel PPU reference. Deliberately include the gap
        // between two opposing contours and every inclusive edge at 3x scale.
        var reference = new SnesWindowColorFrame();
        reference.Configure(0x1F, 0, 0, 0, 0xA0, 0, 0, 0x20, 0xAF, 22, 22, 22, Edges(first), Edges(second));
        var exempt = new bool[768 * 672];
        foreach (var band in windows.Bands)
            for (int y = band.Top; y < band.Bottom; y++)
                exempt.AsSpan(y * 768 + band.Left, band.Right - band.Left).Fill(true);
        Assert.Contains(true, exempt);
        Assert.Contains(false, exempt);
        const int source = unchecked((int)0xFFFFB563);
        foreach (var layer in Enum.GetValues<SnesColorLayer>())
        {
            int amount = windows.SubtractionFor(layer);
            Assert.Equal(layer is SnesColorLayer.ObjectHigh or SnesColorLayer.ObjectLow ? 0 : 22, amount);
            int shaded = unchecked((int)SnesTileRenderer.SubtractFixedColor(unchecked((uint)source), amount, amount, amount));
            var expected = new int[exempt.Length];
            Array.Fill(expected, source);
            reference.Apply(expected, 768, 672, layer, viewWidth: 256, viewHeight: 224);
            for (int i = 0; i < expected.Length; i++)
                if (expected[i] != (exempt[i] || amount == 0 ? source : shaded))
                    Assert.Fail($"Color mismatch on {layer} at {i % 768},{i / 768}.");
        }
        windows.Begin(22);
        Assert.True(windows.Bands.IsEmpty);
        Assert.Equal(0, windows.MathSelect);
        Assert.Equal(22, windows.SubtractionFor(SnesColorLayer.Backdrop));

        void Add(X1HotarionControl c) => windows.Add(c.Left, c.RightEdge, c.LightingActive, 255, 256, 224, 768, 672);
        static byte[] Edges(X1HotarionControl c)
        {
            var rows = new byte[448];
            for (int y = 0; y < 224; y++) { rows[2 * y] = c.Left[y]; rows[2 * y + 1] = c.RightEdge[y]; }
            return rows;
        }
    }

    [Theory]
    [InlineData(0, 255, 0)]
    [InlineData(30, 255, 30)]
    [InlineData(22, 128, 11)]
    [InlineData(22, 0, 0)]
    public void FireflyCannotInventSubtractionOrModifyObjectColors(int stageAmount, byte opacity, int expected)
    {
        var windows = new PowerPlantWindows();
        windows.Begin(stageAmount);
        var control = new X1HotarionControl();
        control.Prepare((120, 88));
        control.Advance(0, 0, 0, 0, false);
        control.Advance(0, 0, 0, 0, false);
        windows.Add(control.Left, control.RightEdge, control.LightingActive, opacity, 256, 224, 256, 224);
        Assert.Equal(expected, windows.SubtractionFor(SnesColorLayer.Bg1));
        Assert.Equal(expected, windows.SubtractionFor(SnesColorLayer.Bg2));
        Assert.Equal(expected, windows.SubtractionFor(SnesColorLayer.Backdrop));
        Assert.Equal(0, windows.SubtractionFor(SnesColorLayer.ObjectLow));
        Assert.Equal(0, windows.SubtractionFor(SnesColorLayer.ObjectHigh));
    }

    [Fact]
    public void PoweredCorridorKeepsTheLastColorUntilThePlayerLeaves()
    {
        var light = new PowerPlantLightControl();
        light.Initialize(false);
        for (int tick = 0; tick < 200; tick++)
        {
            light.Advance(true, false, false);
            Assert.Equal(System.Math.Min(22, tick / 2), light.Subtraction);
        }
        for (int tick = 0; tick < 60; tick++)
        {
            light.Advance(false, false, false);
            Assert.Equal(System.Math.Clamp(23 - tick / 2, 0, 22), light.Subtraction);
        }
    }

    [Fact]
    public void OutageAlternatesAfterEachHoldAndRecoversOnExitOrDeath()
    {
        var light = new PowerPlantLightControl();
        light.Initialize(true);
        void Step(int count, bool inside = true, bool dead = false)
        {
            for (int i = 0; i < count; i++)
                light.Advance(inside, true, dead);
        }
        Step(63);
        for (int cycle = 0; cycle < 2; cycle++)
        {
            Assert.Equal(30, light.Subtraction);
            Step(99);
            Assert.Equal(30, light.Subtraction);
            Step(1);
            Assert.Equal(29, light.Subtraction);
            Step(30);
            Assert.Equal(15, light.Subtraction);
            Step(97);
            Assert.Equal(15, light.Subtraction);
            Step(1);
            Assert.Equal(16, light.Subtraction);
            Step(30);
        }
        Step(65, inside: false);
        Assert.Equal(0, light.Subtraction);
        Step(63);
        Assert.Equal(30, light.Subtraction);
        Step(32, dead: true);
        Assert.Equal(0, light.Subtraction);
    }
}
