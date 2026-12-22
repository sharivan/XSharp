using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe WaterPlayer()
    {
        T Field<T>(string name) => (T)typeof(BaseEngine).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!;
        var sheets = Field<List<SpriteSheet>>("spriteSheets");
        Field<Dictionary<string, int>>("spriteSheetsByName")[X3WaterSplash.Sheet] = sheets.Count;
        var sheet = new Sheet();
        sheets.Add(sheet);
        foreach (string name in new[] { "Original", "Exit", "Bubble" })
            sheet.AddFrameSquence(name).AddFrame(new Box(0, 0, 16, 16), Box.EMPTY_BOX, name == "Bubble" ? 6 : 7, true);
        var type = typeof(X3WaterSplash);
        Field<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var random = typeof(BaseEngine).GetProperty("RNG")!;
        random.SetValue(engine, new RNG());
        var player = SurfacePlayer(CollisionData.SOLID, "x1-strict");
        player.Origin = (136, 104);
        return player;
    }

    [Fact]
    public void PlayerWaterSurfaceCreatesOneSplashWhileOverlappingMarker()
    {
        var player = WaterPlayer();
        engine.World.ForegroundLayout.AddMap((128, 112), CollisionData.WATER_SURFACE);
        player.Tick(Keys.NONE);
        player.Tick(Keys.NONE);
        var splash = Assert.Single(engine.Entities.OfType<X3WaterSplash>());
        Assert.Equal(new Vector(136, 112), splash.Origin);
        splash.NotifySpawn();
        Assert.Equal("Original", splash.CurrentAnimationName);
        Assert.True(splash.Visible);
        player.Tick(Keys.NONE);
        Assert.Single(engine.Entities.OfType<X3WaterSplash>());
        player.Tick(Keys.NONE);
        var bubbles = engine.Entities.OfType<X3WaterSplash>().Where(e => e.Selector == 2).ToArray();
        Assert.Equal(3, bubbles.Length);
        foreach (var bubble in bubbles)
        {
            var initial = bubble.Origin;
            bubble.NotifySpawn();
            Assert.Equal("Bubble", bubble.CurrentAnimationName);
            Assert.Equal(initial.Y - 2, bubble.Origin.Y);
            Assert.InRange(initial.X.Floor(), 128, 143);
        }
    }

    [Fact]
    public void PlayerWaterExitUsesSeparateFramesWithoutEntrySpray()
    {
        var player = WaterPlayer();
        engine.World.ForegroundLayout.AddMap((128, 112), CollisionData.WATER_SURFACE);
        player.Origin = (136, 111);
        player.Velocity = (0, -2);
        player.Fall();
        player.Tick(Keys.NONE);
        var splash = Assert.Single(engine.Entities.OfType<X3WaterSplash>());
        splash.NotifySpawn();
        Assert.Equal("Exit", splash.CurrentAnimationName);
        Assert.Equal(1, splash.Selector);
    }

    [Fact]
    public void PlayerWaterBreathAppearsOnSixtiethSubmergedTick()
    {
        var player = WaterPlayer();
        engine.World.ForegroundLayout.AddMap((128, 96), CollisionData.WATER);
        engine.World.ForegroundLayout.AddMap((128, 112), CollisionData.WATER);
        for (int i = 0; i < 59; i++) player.Tick(Keys.NONE);
        Assert.Empty(engine.Entities.OfType<X3WaterSplash>());
        player.Tick(Keys.NONE);
        var bubble = Assert.Single(engine.Entities.OfType<X3WaterSplash>());
        Assert.Equal(3, bubble.Selector);
        var start = bubble.Origin;
        bubble.NotifySpawn();
        Assert.Equal(start.Y - XSharp.Math.Fixed.FixedSingle.FromSubpixels(320), bubble.Origin.Y);
        Assert.True(bubble.Visible);
        for (int i = 0; i < 20 && !bubble.MarkedToRemove; i++) bubble.AdvanceSplash();
        Assert.True(bubble.MarkedToRemove);
    }
}
