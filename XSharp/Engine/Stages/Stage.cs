using XSharp.Engine.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using XSharp.Engine.World;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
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
    public abstract IReadOnlyList<Entity> Entities { get; }
    public virtual T Add<T>(object properties = null) where T : Entity, new()
    {
        T entity = Layout.Engine.Entities.Create<T>(properties);
        Attach(entity);
        Layout.Engine.PrepareLayoutEntity(entity);
        entity.Spawn();
        return entity;
    }
    public abstract void Attach(Entity entity, string layer = null, int order = 0);
    public abstract void Detach(Entity entity);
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
    public override IReadOnlyList<Entity> Entities => Layout.Engine.Entities.Where(entity => !Layout.Engine.IsInterfaceEntity(entity) && !entity.MarkedToRemove).ToArray();
    public override void Attach(Entity entity, string layer = null, int order = 0) =>
        Layout.Engine.Stage.AttachGameplayEntity(this, entity, layer ?? (entity is HUD ? "hud" : "actors"), order);
    public override void Detach(Entity entity) => Attach(entity);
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
    /// <summary>Creates a freely composed layout for menus, demonstrations or cutscenes.</summary>
    public MenuLayout CreateLayout(string name, int sceneRows = 1, int sceneColumns = 1) => CreateMenuLayout(name, sceneRows, sceneColumns);
    public MenuLayout CreateMenuLayout(string name, int sceneRows, int sceneColumns)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (name == "gameplay" || layouts.ContainsKey(name) || sceneRows < 1 || sceneColumns < 1)
            throw new ArgumentException("Invalid menu layout name or grid size.");
        var layout = new MenuLayout(engine, name, sceneRows, sceneColumns);
        layouts.Add(name, layout);
        return layout;
    }
    internal void CancelCallerEvents(Entity caller)
    {
        // Public actions keep the clock they were submitted to, even after
        // the caller and its private rearm input have moved to another layout.
        engine.LevelOutputs.CancelEvents(caller);
        foreach (var layout in layouts.Values)
            if (layout is MenuLayout menu)
                menu.Outputs.CancelEvents(caller);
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
                if (layout.Name != "pause.native" || !engine.RenderNativeMenuLayout()) layout.Render(target);
            }
    }
    private IEnumerable<Layout> AdditionalTileGrids() => layouts.Values.SelectMany(layout => layout.Layers).Select(layer => layer.Tiles)
        .Where(grid => grid != engine.World?.ForegroundLayout && grid != engine.World?.BackgroundLayout).Distinct();
    internal void PrecacheInterfaceGeometry()
    {
        foreach (var grid in AdditionalTileGrids())
            grid.Tesselate();
    }
    internal void OnDisposeDevice()
    {
        foreach (var grid in AdditionalTileGrids())
            grid.OnDisposeDevice();
    }
    internal void Clear()
    {
        // A command can restore a stage while its own menu queue is
        // draining. Invalidate that queue before reusing layout names.
        foreach (var menu in layouts.Values.OfType<MenuLayout>())
            menu.Outputs.Reset();
        foreach (var grid in AdditionalTileGrids()) grid.Dispose();
        layouts.Clear();
        entityBindings.Clear();
        updatedEntities.Clear();
    }
    internal sealed record GameState(bool Active, bool Visible, bool UpdatesEnabled, bool ReceivesInput, int Order, Dictionary<string, bool> Layers);
    internal sealed record Snapshot(int Version, GameState Gameplay, MenuLayout.State[] Menus, EntityBindingState[] HUDs = null, EntityBindingState[] Entities = null);
    internal Snapshot Capture()
    {
        var game = Gameplay;
        return new(3, game == null ? null : new(game.Active, game.Visible, game.UpdatesEnabled, game.ReceivesInput, game.Order,
            game.Layers.ToDictionary(layer => layer.Name, layer => layer.Visible)),
            layouts.Values.OfType<MenuLayout>().Select(layout => layout.Capture()).ToArray(), null, CaptureEntityBindings());
    }
    internal void Restore(Snapshot snapshot)
    {
        if (snapshot.Version is not (1 or 2 or 3) || snapshot.Menus == null || snapshot.Menus.Select(menu => menu.Name).Distinct().Count() != snapshot.Menus.Length)
            throw new System.IO.InvalidDataException("Invalid stage layout snapshot.");
        BindGameplay();
        if (snapshot.Gameplay is { } state && Gameplay is { } game)
        {
            game.Active = state.Active; game.Visible = state.Visible; game.UpdatesEnabled = state.UpdatesEnabled;
            game.ReceivesInput = state.ReceivesInput; game.Order = state.Order;
            foreach (var layer in game.Layers) if (state.Layers.TryGetValue(layer.Name, out bool visible)) layer.Visible = visible;
        }
        foreach (var menu in snapshot.Menus)
            if (!layouts.ContainsKey(menu.Name)) CreateMenuLayout(menu.Name, menu.SceneRows, menu.SceneColumns);
        RestoreEntityBindings(snapshot.Entities ?? snapshot.HUDs ?? []);
        foreach (var menu in snapshot.Menus) GetMenuLayout(menu.Name).Restore(menu);
    }
}
