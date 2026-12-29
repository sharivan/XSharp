using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Graphics.Snes;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X2OstrichLaunchPreservesLowObjectPalettesDuringTheWhiteTransition()
    {
        PrepareEventSpawning();
        Set("customLevel", new JsonLevelLoader(OstrichArrival.Value));
        Set("<CurrentStage>k__BackingField", (ushort)7);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(OverdriveRocket).AssemblyQualifiedName!] =
            new(typeof(OverdriveRocket)) { Called = true };
        var rocket = engine.Entities.Create<OverdriveRocket>(new { Origin = new Vector(7424, 5040) }).Target;
        rocket.Spawn();
        engine.CompleteGameplaySpawns();
        Assert.False(engine.ConfigureX2WorldColor());
        var control = rocket.Control;
        var input = new OverdriveRocketControl.Input(7784, 4972, 7680, 1, OnLaunchPad: true);
        int white = 0, setup = 0;

        void Check(int level)
        {
            Assert.Equal(level, control.WhiteLevel);
            Assert.Equal(level != 0, engine.ConfigureX2WorldColor());
            if (level == 0) return;
            var frame = Get<SnesWindowColorFrame>("snesColor");
            Assert.Equal((0x3F, level, level, level), ((int)frame.MathEnable, (int)frame.Red, (int)frame.Green, (int)frame.Blue));
            foreach (var layer in new[] { SnesColorLayer.Bg1, SnesColorLayer.Bg2, SnesColorLayer.Bg3,
                SnesColorLayer.Backdrop, SnesColorLayer.ObjectLow, SnesColorLayer.ObjectHigh })
            {
                // Unequal channels distinguish fixed-color addition from
                // interpolating toward white. Also check saturation.
                const int source = unchecked((int)0xFFF84008);
                int[] pixels = [source, 0, source];
                frame.Apply(pixels, 3, 1, layer);
                int Add(int n)
                {
                    int value = System.Math.Min(31, n + level);
                    return value << 3 | value >> 2;
                }
                int expected = layer == SnesColorLayer.ObjectLow
                    ? source
                    : unchecked((int)0xFF000000) | Add(31) << 16 | Add(8) << 8 | Add(1);
                Assert.Equal(new[] { expected, 0, expected }, pixels);
            }
        }

        for (int visit = 0; visit < 800 && control.WhiteLevel < 31; visit++)
        {
            bool wasWhitening = control.Mode == OverdriveRocketControl.State.Whitening;
            control.Advance(input);
            // $01:CC42 enables addition three visits before the first
            // nonzero level. The final braking visit does not enable it.
            if (control.Mode == OverdriveRocketControl.State.Whitening && control.WhiteLevel == 0)
            {
                Assert.Equal(wasWhitening, engine.ConfigureX2WorldColor());
                if (wasWhitening)
                {
                    var frame = Get<SnesWindowColorFrame>("snesColor");
                    Assert.Equal((0x3F, 0, 0, 0), ((int)frame.MathEnable, (int)frame.Red, (int)frame.Green, (int)frame.Blue));
                    setup++;
                }
            }
            if (control.WhiteLevel > white) Check(++white);
        }
        Assert.Equal(3, setup);
        Assert.Equal(31, white);
        Assert.Equal(OverdriveRocketControl.State.Falling, control.Mode);
        Assert.False(rocket.ControlsBackground);
        Set("<CurrentStage>k__BackingField", (ushort)8);
        Assert.False(engine.ConfigureX2WorldColor());
        Set("<CurrentStage>k__BackingField", (ushort)7);
        control.Advance(input with { PlayerY = 767 });
        Check(31);
        control.Advance(input with { PlayerY = 768 });
        Check(31);
        for (int level = 30; level >= 0; level--)
        {
            control.Advance(input);
            Check(level);
        }
        Assert.True(control.Advance(input).Remove);
        Assert.False(engine.ConfigureX2WorldColor());
    }
}
