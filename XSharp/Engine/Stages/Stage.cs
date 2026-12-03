using XSharp.Engine.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using XSharp.Engine.World;
using XSharp.Graphics;

namespace XSharp.Engine.Stages;

public enum LayoutLayerKind { Background, Tiles, Actors, HUD }
public sealed record LayoutLayer(string Name, LayoutLayerKind Kind, Layout Tiles)
{
    public bool Visible { get; set; } = true;
}

/// <summary>A stage layout has the same scene/block/map/tile hierarchy as map
/// content. Layers declare how their contents are used; menus add their own HUDs.</summary>
public abstract class StageLayout
{
    private readonly List<LayoutLayer> layers = [];
    public string Name { get; }
    public bool Active { get; set; } = true;
    public bool Visible { get; set; } = true;
    public bool UpdatesEnabled { get; set; } = true;
    public bool ReceivesInput { get; set; } = true;
    public int Order { get; set; }
    public Layout Tiles { get; }
    public IReadOnlyList<LayoutLayer> Layers => layers.AsReadOnly();
    public Scene this[int row, int column] => Tiles[row, column];
    protected StageLayout(string name, Layout tiles) { Name = name; Tiles = tiles; }
    public void AddLayer(string name, LayoutLayerKind kind, Layout tiles)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(tiles);
        if (layers.Any(layer => layer.Name == name)) throw new ArgumentException("Duplicate layout layer.", nameof(name));
        layers.Add(new(name, kind, tiles));
    }
}

/// <summary>Compatibility projection of the current gameplay world. Rendering and
/// collision keep the existing backends, while the stage exposes their ownership.</summary>
public sealed class GameLayout : StageLayout
{
    public XSharp.Engine.World.World World { get; }
    internal GameLayout(XSharp.Engine.World.World world) : base("gameplay", world.ForegroundLayout)
    {
        World = world;
        AddLayer("background", LayoutLayerKind.Background, world.BackgroundLayout);
        AddLayer("foreground", LayoutLayerKind.Tiles, world.ForegroundLayout);
        AddLayer("actors", LayoutLayerKind.Actors, world.ForegroundLayout);
        AddLayer("hud", LayoutLayerKind.HUD, world.ForegroundLayout);
    }
}

/// <summary>The live stage owns gameplay and interface layouts. It is unrelated to
/// the source ROM's numeric stage ID exposed by CurrentStage.</summary>
public sealed partial class Stage
{
    private readonly BaseEngine engine;
    private readonly Dictionary<string, StageLayout> layouts = new(StringComparer.Ordinal);
    internal Stage(BaseEngine engine) { this.engine = engine; }
    public IReadOnlyCollection<StageLayout> Layouts { get { BindGameplay(); return layouts.Values.ToArray(); } }
    public GameLayout Gameplay { get { BindGameplay(); return layouts.GetValueOrDefault("gameplay") as GameLayout; } }
    private void BindGameplay()
    {
        if (engine.World != null && (layouts.GetValueOrDefault("gameplay") is not GameLayout current || current.World != engine.World))
            layouts["gameplay"] = new GameLayout(engine.World);
    }
    public MenuLayout GetMenuLayout(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (name == "gameplay") throw new ArgumentException("The gameplay layout name is reserved.", nameof(name));
        if (!layouts.TryGetValue(name, out var layout)) layouts.Add(name, layout = new MenuLayout(engine, name));
        return (MenuLayout)layout;
    }
    public MenuLayout CreateMenuLayout(string name, int sceneRows, int sceneColumns)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (name == "gameplay" || layouts.ContainsKey(name) || sceneRows is < 1 or > 256 || sceneColumns is < 1 or > 256)
            throw new ArgumentException("Invalid menu layout name or grid size.");
        var layout = new MenuLayout(engine, name, sceneRows, sceneColumns);
        layouts.Add(name, layout);
        return layout;
    }
    internal void AdvanceInterfaces(Keys keys)
    {
        BindGameplay();
        InterfaceTick(() =>
        {
            foreach (var layout in layouts.Values.OfType<MenuLayout>().OrderBy(layout => layout.Order).ToArray()) layout.Advance(keys);
        });
    }
    internal void RenderInterfaces(IRenderTarget target)
    {
        foreach (var layout in layouts.Values.OfType<MenuLayout>().OrderBy(layout => layout.Order).ToArray())
            if (layout.Active && layout.Visible)
            {
                if (layout.Name == "pause.native") engine.RenderNativeMenuLayout();
                else layout.Render(target);
            }
    }
    internal void PrecacheInterfaceGeometry()
    {
        foreach (var grid in layouts.Values.OfType<MenuLayout>().SelectMany(layout => layout.Layers).Select(layer => layer.Tiles).Distinct())
            grid.Tesselate();
    }
    internal void OnDisposeDevice()
    {
        foreach (var grid in layouts.Values.OfType<MenuLayout>().SelectMany(layout => layout.Layers).Select(layer => layer.Tiles).Distinct())
            grid.OnDisposeDevice();
    }
    internal void Clear()
    {
        foreach (var menu in layouts.Values.OfType<MenuLayout>()) menu.Outputs.Unbind();
        foreach (var grid in layouts.Values.OfType<MenuLayout>().SelectMany(layout => layout.Layers).Select(layer => layer.Tiles).Distinct()) grid.Dispose();
        layouts.Clear();
        hudBindings.Clear();
        updatedHUDs.Clear();
    }
    internal sealed record GameState(bool Active, bool Visible, bool UpdatesEnabled, bool ReceivesInput, int Order, Dictionary<string, bool> Layers);
    internal sealed record Snapshot(int Version, GameState Gameplay, MenuLayout.State[] Menus, HUDBindingState[] HUDs = null);
    internal Snapshot Capture()
    {
        var game = Gameplay;
        return new(2, game == null ? null : new(game.Active, game.Visible, game.UpdatesEnabled, game.ReceivesInput, game.Order,
            game.Layers.ToDictionary(layer => layer.Name, layer => layer.Visible)),
            layouts.Values.OfType<MenuLayout>().Select(layout => layout.Capture()).ToArray(), CaptureHUDBindings());
    }
    internal void Restore(Snapshot snapshot)
    {
        if (snapshot.Version is not (1 or 2) || snapshot.Menus == null || snapshot.Menus.Select(menu => menu.Name).Distinct().Count() != snapshot.Menus.Length)
            throw new System.IO.InvalidDataException("Invalid stage layout snapshot.");
        if (snapshot.Gameplay is { } state && Gameplay is { } game)
        {
            game.Active = state.Active; game.Visible = state.Visible; game.UpdatesEnabled = state.UpdatesEnabled;
            game.ReceivesInput = state.ReceivesInput; game.Order = state.Order;
            foreach (var layer in game.Layers) if (state.Layers.TryGetValue(layer.Name, out bool visible)) layer.Visible = visible;
        }
        foreach (var menu in snapshot.Menus)
            if (!layouts.ContainsKey(menu.Name)) CreateMenuLayout(menu.Name, menu.SceneRows, menu.SceneColumns);
        RestoreHUDBindings(snapshot.HUDs ?? []);
        foreach (var menu in snapshot.Menus) GetMenuLayout(menu.Name).Restore(menu);
    }
}
