using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Graphics.Snes;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void SpongeStormSubscreenFollowsTheCommandNotTheLastPublishedWeather()
    {
        PrepareX2CameraPool(true);
        using var graphics = new StageGraphics(engine);
        var root = PalettePackage("X2", 2);
        LoadStageGraphics(root, root.DefaultResources);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, root);
        engine.Camera.SetOrigin((128, 880), false);
        Target().Origin = (1431, 870);
        foreach (var type in new[] { typeof(X2WeatherHelper), typeof(X2StormTransfer),
            typeof(WeatherSelectionController), typeof(X2RightodLightning) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new PrecacheAction(type) { Called = true };
        X2EnemyFactories.EnsureDispatcher(engine);
        var owner = engine.Entities.Create<WeatherSelectionController>().Target;
        owner.Spawn();
        engine.CompleteGameplaySpawns();
        owner.AlignLogicClock(0);
        for (int t = 0; t <= 187; t++)
        {
            if (t != 0)
                typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            if (t == 2) owner.RequestClimate(10);
            foreach (var transfer in engine.Entities.OfType<X2StormTransfer>().ToArray())
                if (transfer.Alive && !transfer.MarkedToRemove)
                    StepScenery(transfer);
            if (t == 137)
            {
                // One ordinary wait visit remains in another native slot.
                var ram = new byte[8192];
                ram[0x1FAD] = 2;
                ram[0x0D58] = ram[0x0D58 + 0x33] = 1;
                ram[0x0D58 + 1] = ram[0x0D58 + 3] = 2;
                ram[0x0D58 + 10] = 0x2B;
                ram[0x0D58 + 0x20] = 0x6A;
                ram[0x0D58 + 0x21] = 0xCD;
                engine.RestoreX2RightodControllers(ram);
            }
            if (t >= 137) StepScenery(Assert.Single(engine.Entities.OfType<X2RightodLightning>()));
            StepScenery(owner);
            engine.CompleteGameplaySpawns();
            if (t < 105) continue;
            Assert.Equal((byte)(t < 106 ? 1 : 3), owner.AppliedWeather);
            bool enabled = t is >= 106 and <= 186;
            Assert.Equal(enabled, engine.ConfigureX2WorldColor());
            if (!enabled) continue;
            var frame = Get<SnesWindowColorFrame>("snesColor");
            Assert.Equal((0x1B, 2, 0x13), ((int)frame.MainScreen, (int)frame.MathSelect, (int)frame.MathEnable));
            int light = t switch { 140 => 16, >= 148 and <= 156 => 16 - 2 * (t - 148), _ => 0 };
            Assert.Equal((light, light, light), ((int)frame.Red, (int)frame.Green, (int)frame.Blue));
            var storm = ((IX2StormDisplay)owner).StormFrame!.Value;
            int page = t < 108 ? 0 : 1 + ((t - 107) / 4 & 3);
            Assert.Equal(page, storm.Page);
            Assert.Equal(281 - t, storm.Y);
            Assert.Equal(unchecked((byte)((engine.Camera.EventScroll.X.Floor() >> 1) + t - 105)), storm.X);
            if (t == 140)
            {
                const int black = unchecked((int)0xFF000000);
                int[] bg = Enumerable.Repeat(black, 256 * 224).ToArray();
                int[] sprite = bg.ToArray();
                frame.Apply(bg, 256, 224, SnesColorLayer.Bg2);
                frame.Apply(sprite, 256, 224, SnesColorLayer.ObjectLow);
                Assert.True(sprite.All(p => p == black));
                frame.Apply(sprite, 256, 224, SnesColorLayer.ObjectHigh);
                Assert.True(sprite.SequenceEqual(bg));
                // $2132 contributes level 16 only on the 969 transparent
                // pixels of each 32x32 block. The remaining 55 use BG3.
                Assert.Equal(969 * 56, bg.Count(p => p == unchecked((int)0xFF848484)));
                Assert.Equal(4, bg.Distinct().Count());
            }
            if (t == 150)
            {
                var prepared = Get<X2StormRain>("stormRain");
                Assert.NotNull(prepared);
                typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, true);
                engine.PrepareStormRain();
                Assert.Same(prepared, Get<X2StormRain>("stormRain"));
                Set("stormRain", null!);
                Assert.False(engine.ConfigureX2WorldColor());
                Set("stormRain", prepared);
                typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, false);
                var other = PalettePackage("X2", 1);
                LoadStageGraphics(other, other.DefaultResources);
                typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, other);
                Assert.False(engine.ConfigureX2WorldColor());
                LoadStageGraphics(root, root.DefaultResources);
                typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, root);
                Assert.Same(prepared, Get<X2StormRain>("stormRain"));
                Assert.True(engine.ConfigureX2WorldColor());
            }
        }
    }

    [Fact]
    public void SpongeStormKeepsTheSecondMarkerVerticalByteAndWaitsForAnActualPage()
    {
        PrepareX2CameraPool(true);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)2);
        var root = PalettePackage("X2", 2);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, root);
        engine.Camera.SetOrigin((2688, 384), false);
        Target().Origin = (2688, 384);
        var owner = SpawnTestController<WeatherSelectionController>();
        owner.AlignLogicClock(0);
        for (int t = 0; t <= 106; t++)
        {
            if (t != 0)
                typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            if (t == 2) owner.RequestClimate(8);
            if (t == 50) engine.Camera.SetOrigin((128, 880), false);
            StepScenery(owner);
        }
        var storm = ((IX2StormDisplay)owner).StormFrame!.Value;
        Assert.Equal(127, storm.Y);
        Assert.Equal(0, storm.Page);
        Assert.Empty(engine.Entities.OfType<X2StormTransfer>());
    }
}
