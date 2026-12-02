using System.Text;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Stages;
using XSharp.Engine.World;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    public sealed class MenuTickProbe : MenuHUD
    {
        public int Thinks { get; private set; }
        public bool OwnOutputDomain { get; private set; }
        protected override void OnThink() { base.OnThink(); Thinks++; OwnOutputDomain = ReferenceEquals(Engine.EntityOutputs, MenuLayout.Outputs); }
    }
    private void PrepareMenuHost()
    {
        Set("aliveEntities", new EntitySet<Entity>());
        Set("huds", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<HUD>()).ToArray());
        Set("sprites", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray());
    }
    [Fact]
    public void StageExposesGameplayAndMenuLayersWithTheSameSpatialHierarchy()
    {
        var gameplay = engine.Stage.Gameplay!;
        var menu = engine.Stage.GetMenuLayout("test");
        Assert.Same(engine.World.ForegroundLayout, gameplay.Tiles);
        Assert.Same(engine.World.BackgroundLayout, gameplay.Layers.Single(layer => layer.Name == "background").Tiles);
        Assert.IsAssignableFrom<Layout>(menu.Tiles);
        var scene = menu.Tiles.AddScene(0, 0);
        Assert.Same(scene, menu[0, 0]);
        Assert.Equal(new[] { scene }, menu.Tiles.ToArray());
        Assert.Equal(new[] { "background", "hud" }, menu.Layers.Select(layer => layer.Name));
        Assert.Contains(gameplay, engine.Stage.Layouts);
        Assert.Contains(menu, engine.Stage.Layouts);
        Assert.Throws<ArgumentException>(() => menu.AddLayer("hud", LayoutLayerKind.HUD, menu.Tiles));
        Assert.Throws<ArgumentException>(() => engine.Stage.GetMenuLayout("gameplay"));
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MenuEntitiesAdvanceOnceOnTheirOwnClockIncludingDuringGameplayPause(bool paused)
    {
        PrepareMenuHost();
        Set("paused", paused);
        OutputFrame(900);
        var menu = engine.Stage.GetMenuLayout("test");
        var hud = menu.Add<MenuTickProbe>();
        menu.Active = true;
        menu.Advance(Keys.NONE);
        Assert.True(hud.Alive);
        Assert.Equal(1, hud.Thinks);
        Assert.True(hud.OwnOutputDomain);
        Assert.NotSame(menu.Outputs, engine.EntityOutputs);
        Assert.Equal(1, hud.FrameCounter);
        Assert.Equal(1, menu.Frame);
        Assert.Equal(900, engine.FrameCounter);
        Assert.False(hud.CheckCollisionWithWorld);
        Assert.False(hud.CheckTouchingEntities);
        menu.UpdatesEnabled = false;
        menu.Advance(Keys.NONE);
        Assert.Equal(1, hud.Thinks);
        menu.UpdatesEnabled = true;
        menu.Visible = false; // Hidden layouts can still update, like display-list objects.
        menu.Advance(Keys.NONE);
        Assert.Equal(2, hud.Thinks);
        hud.KillOnNextFrame();
        menu.Advance(Keys.NONE);
        Assert.False(hud.Alive);
        Assert.Empty(menu.Elements);
    }
    [Fact]
    public void MenuInputsAndDelayedOutputsAreLocalAndKeepRunningWhileGameplayIsPaused()
    {
        PrepareMenuHost();
        Set("paused", true);
        OutputFrame(100);
        var menu = engine.Stage.GetMenuLayout("test");
        var button = menu.Add<MenuButtonHUD>(new { TargetName = "button" });
        var label = menu.Add<MenuTextHUD>(new { TargetName = "label", Text = "before" });
        var other = engine.Stage.GetMenuLayout("other").Add<MenuTextHUD>(new { TargetName = "label", Text = "isolated" });
        menu.Outputs.Configure([new(Guid.NewGuid(), "button", "OnPressed", "label", "SetText", "after", 3.0 / Consts.TICKRATE)]);
        menu.Active = true;
        menu.Advance(Keys.SHOT);
        Assert.Equal("before", label.Text);
        menu.Advance(Keys.SHOT);
        string state = menu.Outputs.Capture();
        menu.Outputs.Restore(state); // Rebinding must not duplicate an output.
        menu.Advance(Keys.SHOT);
        Assert.Equal("before", label.Text);
        menu.Advance(Keys.SHOT);
        Assert.Equal("after", label.Text);
        Assert.Equal("isolated", other.Text);
        Assert.Equal(100, engine.FrameCounter);
        Assert.Equal(0, menu.Outputs.PendingCount);
    }
    [Fact]
    public void PreparedMenuEntitiesCanBeCreatedAtRuntimeWithoutLoadingAssets()
    {
        PrepareMenuHost();
        engine.PrecacheEntityAssets<MenuTextHUD>();
        typeof(BaseEngine).GetProperty("LevelAssetsPrecached")!.SetValue(engine, true);
        var menu = engine.Stage.GetMenuLayout("runtime");
        var label = menu.Add<MenuTextHUD>(new { Text = "runtime" });
        menu.Active = true;
        menu.Advance(Keys.NONE);
        Assert.True(label.Alive);
        Assert.Equal("runtime", label.Text);
        Assert.Equal(1, label.FrameCounter);
    }
    [Fact]
    public void MenuSpawnOutputsAreBoundBeforeTheFirstEntityLifecycleCallback()
    {
        PrepareMenuHost();
        var menu = engine.Stage.GetMenuLayout("test");
        menu.Add<MenuButtonHUD>(new { TargetName = "button" });
        var label = menu.Add<MenuTextHUD>(new { TargetName = "label", Text = "before" });
        menu.Outputs.Configure([new(Guid.NewGuid(), "button", "OnSpawn", "label", "SetText", "spawned")]);
        menu.Active = true;
        menu.Advance(Keys.NONE);
        Assert.Equal("spawned", label.Text);
        Assert.Equal(0, menu.Outputs.PendingCount);
    }
    [Fact]
    public void MenuDefinitionsUseEditorClassnamesTypedPropertiesAndSourceOutputs()
    {
        PrepareMenuHost();
        using var json = new MemoryStream(Encoding.UTF8.GetBytes("""
        {"name":"example","entities":[
          {"classname":"hud_panel","properties":{"targetname":"background","Width":256,"Height":224}},
          {"classname":"hud_button","properties":{"targetname":"button","Text":"Select","TriggerKey":"SHOT"}},
          {"classname":"hud_text","properties":{"targetname":"status","Text":"Ready"}}],
         "outputs":[{"Id":"12345678-1234-1234-1234-123456789012","Source":"button","Output":"OnPressed","Target":"status","Input":"SetText","Parameter":"Selected"}]}
        """));
        var menu = engine.LoadMenuLayout(json);
        Assert.Equal(3, menu.Elements.Count);
        Assert.All(menu.Elements, element => Assert.Equal("example", element.LayoutName));
        menu.Advance(Keys.SHOT);
        Assert.Equal("Selected", menu.Elements.OfType<MenuTextHUD>().Single(element => element.TargetName == "status").Text);
        Assert.All(menu.Elements, element => Assert.True(element.Alive));
        Assert.Equal(0, menu.Outputs.IsolatedCount);
    }
    [Fact]
    public void StageSnapshotRestoresLayoutClocksFlagsAndPendingMenuOutputs()
    {
        PrepareMenuHost();
        var menu = engine.Stage.GetMenuLayout("test");
        var button = menu.Add<MenuButtonHUD>(new { TargetName = "button" });
        var label = menu.Add<MenuTextHUD>(new { TargetName = "label", Text = "before" });
        menu.Outputs.Configure([new(Guid.NewGuid(), "button", "OnPressed", "label", "SetText", "after", 3.0 / Consts.TICKRATE)]);
        menu.Active = true;
        menu.Advance(Keys.SHOT);
        engine.Stage.Gameplay!.UpdatesEnabled = false;
        menu.Visible = false;
        menu.Layers[0].Visible = false;
        var state = engine.Stage.Capture();
        menu.Advance(Keys.SHOT);
        engine.Stage.Gameplay.UpdatesEnabled = true;
        menu.Visible = true;
        menu.Layers[0].Visible = true;
        engine.Stage.Restore(state);
        Assert.Equal(1, menu.Frame);
        Assert.False(engine.Stage.Gameplay.UpdatesEnabled);
        Assert.False(menu.Visible);
        Assert.False(menu.Layers[0].Visible);
        Assert.Equal(1, menu.Outputs.PendingCount);
        menu.Advance(Keys.SHOT);
        menu.Advance(Keys.SHOT);
        Assert.Equal("before", label.Text);
        menu.Advance(Keys.SHOT);
        Assert.Equal("after", label.Text);
    }
    [Fact]
    public void MenuDrawCoordinatesIgnoreGameplayCameraAndPreserveSpriteProportions()
    {
        var menu = engine.Stage.GetMenuLayout("test");
        typeof(BaseEngine).GetProperty("DrawBox")!.SetValue(engine, new XSharp.Math.Fixed.Geometry.Box(0, 0, 1024, 896));
        var first = menu.ToScreen(12, 15, 16, 24);
        engine.Camera.SetOrigin((600, 700), false);
        Assert.Equal(first, menu.ToScreen(12, 15, 16, 24));
        Assert.Equal(first.Width * 1.5f, first.Height);
    }
}

public class NativeMenuEntityCompositionTests
{
    [Theory]
    [InlineData("X1")]
    [InlineData("X2")]
    [InlineData("X3")]
    public void HiddenLivesDoNotRemainBakedIntoTheMenuBackground(string game)
    {
        using var stream = typeof(NativeMenuEntityCompositionTests).Assembly.GetManifestResourceStream($"Menus/{game}/equipment.xmenu")!;
        var package = XSharp.Graphics.Snes.SnesMenuPackage.Load(stream);
        XSharp.Engine.Menus.INativePauseMenuComposition renderer = game switch
        {
            "X1" => new XSharp.Engine.Menus.X1PauseMenuRaster(package),
            "X2" => new XSharp.Engine.Menus.X2PauseMenuRaster(package),
            _ => new XSharp.Engine.Menus.X3PauseMenuRaster(package)
        };
        XSharp.Engine.Menus.NativePauseMenuView view = game switch
        {
            "X1" => new XSharp.Engine.Menus.X1PauseMenuView(),
            "X2" => new XSharp.Engine.Menus.X2PauseMenuView(),
            _ => new XSharp.Engine.Menus.X3PauseMenuView()
        };
        var expected = new uint[256 * 224];
        renderer.Render(expected, view);
        var hidden = new uint[expected.Length];
        renderer.Begin(view);
        foreach (var part in renderer.Elements)
            if (part.Part != XSharp.Engine.Menus.NativeMenuPart.Lives) renderer.Draw(part, view);
        renderer.Complete(hidden, view);
        Assert.False(expected.SequenceEqual(hidden));
        renderer.Render(hidden, view);
        Assert.Equal(expected, hidden);
    }
}
