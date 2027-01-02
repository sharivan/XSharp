using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private sealed class WaterBossReference : EntityReference<Boss>
    {
        public WaterBossReference(Boss boss) => target = boss;
    }

    private BubbleCrabWater PrepareCrabWater()
    {
        var boss = new BubbleCrab();
        var water = BubbleCrabWater.Start(0);
        for (int i = 0; i < 125; i++) water.Advance(0);
        typeof(BubbleCrab).GetField("water", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(boss, water);
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(boss, true);
        engine.Camera.SetOrigin((256, 256), false);
        Set("boss", new WaterBossReference(boss));
        Assert.Equal(115, boss.Waterline);
        return water;
    }

    [Theory]
    [InlineData(115, 2, 0)]
    [InlineData(117, -2, 1)]
    [InlineData(113, 2, -1)]
    [InlineData(118, -2, -1)]
    public void PlayerWaterCrabCrossingUsesOriginAndTracksMovingSurface(int y, int speed, int expected)
    {
        var player = WaterPlayer();
        var water = PrepareCrabWater();
        player.Origin = (40, y);
        player.Fall();
        player.Velocity = (0, speed);
        player.Tick(Keys.NONE);
        Assert.Equal(y + speed, player.Origin.Y.Floor());
        var effects = engine.Entities.OfType<X3WaterSplash>();
        if (expected < 0)
        {
            Assert.Empty(effects);
            return;
        }
        var splash = Assert.Single(effects);
        Assert.Equal(expected, splash.Selector);
        Assert.Equal(new Vector(40, 115), splash.Origin);
        splash.NotifySpawn();
        Assert.Equal(expected == 0 ? "Original" : "Exit", splash.CurrentAnimationName);
        water.Advance(0);
        splash.AdvanceSplash();
        Assert.Equal(114, splash.Origin.Y.Floor());
    }

    [Fact]
    public void PlayerWaterCrabBubblesUseOriginForMovingWaterAndOffsetForTileWater()
    {
        _ = WaterPlayer();
        PrepareCrabWater();
        var bubble = engine.Entities.Create<X3WaterSplash>().Target;
        bubble.Selector = 2;
        bubble.Origin = (40, 119);
        bubble.Spawn();
        bubble.NotifySpawn();
        Assert.Equal(117, bubble.Origin.Y.Floor());
        Assert.False(bubble.MarkedToRemove);
        bubble.AdvanceSplash();
        Assert.True(bubble.MarkedToRemove);
    }

    [Fact]
    public void PlayerWaterRisingPastStationaryPlayerDoesNotTriggerCrossing()
    {
        var player = WaterPlayer();
        var water = PrepareCrabWater();
        player.Origin = (136, 111);
        player.ConfirmFloorContact();
        for (int i = 0; i < 320 && water.Waterline != 144; i++) water.Advance(0);
        Assert.Equal(144, water.Waterline);
        Assert.False(player.Underwater);
        for (int i = 0; i < 260; i++)
        {
            water.Advance(0);
            player.Tick(Keys.NONE);
        }
        Assert.True(player.Underwater);
        Assert.Empty(engine.Entities.OfType<X3WaterSplash>());
    }

    private Probe WaterPlayer(CollisionData surface = CollisionData.SOLID, string profile = "x1-strict")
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
        var player = SurfacePlayer(surface, profile);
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
