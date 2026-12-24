using XSharp.Engine.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.IO;
using XSharp.Graphics;
using XSharp.Math.Geometry;

namespace XSharp.Engine.Stages;

/// <summary>A general-purpose presentation layout shares entity creation, states, outputs and cleanup
/// with gameplay, while owning a clock that runs during gameplay pause.</summary>
public sealed class MenuLayout : StageLayout
{
    private readonly BaseEngine engine;
    private Keys lastKeys;
    // Share the update snapshot only until membership changes. Later queries in
    // that tick must see arrivals and departures without updating actors twice.
    private IReadOnlyList<Entity> contactCandidates;
    internal IReadOnlyList<Entity> ContactCandidates => contactCandidates ?? Entities;
    internal void InvalidateContactCandidates() => contactCandidates = null;

    // A borrowed gameplay bank is read-only on the menu clock.
    internal Palette AnimationPalette
    {
        get
        {
            var palette = Tiles.Palette;
            return ReferenceEquals(palette, engine.ForegroundPalette) || ReferenceEquals(palette, engine.BackgroundPalette)
                ? null : palette;
        }
    }

    public long Frame { get; private set; }
    public EntityOutputSystem Outputs { get; }
    public RNG Random { get; } = new();
    /// <summary>Presentation layouts opt into physics explicitly; entity types are unrestricted.</summary>
    public bool PhysicsEnabled { get; set; }
    public override IReadOnlyList<Entity> Entities => engine.Entities
        .Where(e => engine.Stage.BelongsToMenu(e, Name) && !e.MarkedToRemove)
        .OrderBy(e => engine.Stage.EntityOrder(e)).ThenBy(e => e.Index).ToArray();
    public IReadOnlyList<HUD> HUDs => Entities.OfType<HUD>().ToArray();
    public IReadOnlyList<MenuHUD> Elements => HUDs.OfType<MenuHUD>().ToArray();
    internal MenuLayout(BaseEngine engine, string name, int sceneRows = 1, int sceneColumns = 1) : base(name, new InterfaceTileLayout(sceneRows, sceneColumns))
    {
        this.engine = engine;
        Active = false;
        AddLayer("background", LayoutLayerKind.Tiles, Tiles);
        AddLayer("hud", LayoutLayerKind.HUD, Tiles);
        Outputs = new(engine, () => Frame, entity => engine.Stage.BelongsToMenu(entity, Name));
    }
    public override T Add<T>(object properties = null) => AddEntity<T>(properties);
    /// <summary>Reuse existing HUD classes with this layout's clock and screen coordinates.</summary>
    public T AddHUD<T>(object properties = null) where T : HUD, new()
        => AddEntity<T>(properties);
    private T AddEntity<T>(object properties) where T : Entity, new()
    {
        T element = null;
        engine.WithLayoutExecution(this, () =>
        {
            element = engine.Entities.Create<T>(properties);
            Attach(element, element is MenuHUD menu ? menu.LayerName : "hud", element is MenuHUD ordered ? ordered.Order : 0);
            engine.PrepareLayoutEntity(element);
            element.Spawn();
        });
        return element;
    }
    public override void Attach(Entity hud, string layer = null, int order = 0) => engine.Stage.AttachEntity(this, hud, layer ?? "hud", order);
    public override void Detach(Entity hud) => engine.Stage.DetachEntity(this, hud);
    internal void Advance(Keys keys) => engine.Stage.InterfaceTick(() => engine.WithLayoutExecution(this, () => AdvanceEntities(keys)));
    private void AdvanceEntities(Keys keys)
    {
        if (!Active || !UpdatesEnabled) { lastKeys = keys; return; }
        Frame++;
        Random.NextValue();
        Outputs.Bind(); // Observe OnSpawn before the deferred entities become alive.
        engine.InitializeMenuSpawns(Name);
        Outputs.Bind();
        Outputs.Drain();
        Keys pressed = keys & ~lastKeys;
        lastKeys = keys;
        contactCandidates = Entities;
        try
        {
            foreach (var element in contactCandidates)
            {
                if (!element.Alive || !engine.Stage.EntityEnabled(element) || !engine.Stage.MarkEntityUpdated(element)) continue;
                if (!engine.Stage.BelongsToMenu(element, Name)) continue;
                element.PreThink();
                if (ReceivesInput) element.ReadLayoutInput(keys, pressed);
                element.DoFrame();
                element.PostThink();
            }
        }
        finally { contactCandidates = null; }
        Outputs.Bind();
        Outputs.Drain();
        engine.CleanupMenuEntities();
    }
    public void Render(IRenderTarget target) => RenderParts(target, false, false);
    internal void RenderNativeParts(IRenderTarget target) => RenderParts(target, true, false);
    internal void RenderNativeOverlay(IRenderTarget target) => RenderParts(target, false, true);
    private void RenderParts(IRenderTarget target, bool nativeOnly, bool overlayOnly)
    {
        if (!Active || !Visible) return;
        engine.RenderMenuLayout(this, () =>
        {
            var elements = Entities.OfType<IRenderable>().Cast<Entity>().ToArray();
            foreach (var layer in Layers)
            {
                if (!layer.Visible) continue;
                if (!nativeOnly && (layer.Kind is LayoutLayerKind.Tiles or LayoutLayerKind.Background)) layer.Tiles.Render(target);
                foreach (var element in elements.Where(e => !nativeOnly || e is NativeMenuPartHUD).Where(e => !overlayOnly || e is not NativeMenuPartHUD))
                    if (engine.Stage.BelongsToMenu(element, Name) && engine.Stage.EntityLayer(element) == layer.Name && element.Alive && (element is not Sprite sprite || sprite.Visible) && engine.Stage.EntityEnabled(element)) ((IRenderable)element).Render(target);
            }
        });
    }
    /// <summary>Logical pixels scale uniformly; a wide window exposes extra
    /// logical area instead of stretching glyphs or sprites.</summary>
    public RectangleF ToScreen(float x, float y, float width, float height)
    {
        var rect = engine.RenderRectangle;
        float scale = System.Math.Min(rect.Width / 256, rect.Height / 224);
        return new(rect.Left + x * scale, rect.Top + y * scale, width * scale, height * scale);
    }
    public (float Width, float Height) Canvas
    {
        get
        {
            var rect = engine.RenderRectangle;
            float scale = System.Math.Min(rect.Width / 256, rect.Height / 224);
            return (rect.Width / scale, rect.Height / scale);
        }
    }
    internal sealed record State(string Name, bool Active, bool ReceivesInput, long Frame, Keys LastKeys, string Outputs, bool Visible = true, bool UpdatesEnabled = true, int Order = 0, Dictionary<string, bool> Layers = null, Dictionary<string, string> Maps = null, int SceneRows = 1, int SceneColumns = 1, ushort RandomSeed = RNG.INITIAL_SEED, bool PhysicsEnabled = false);
    internal State Capture() => new(Name, Active, ReceivesInput, Frame, lastKeys, Outputs.Capture(), Visible, UpdatesEnabled, Order,
        Layers.ToDictionary(layer => layer.Name, layer => layer.Visible),
        Layers.ToDictionary(layer => layer.Name, layer => layer.Tiles.CaptureMapChanges()), Tiles.SceneRowCount, Tiles.SceneColCount, Random.Value, PhysicsEnabled);
    internal void Restore(State state)
    {
        Active = state.Active; ReceivesInput = state.ReceivesInput;
        Frame = state.Frame; lastKeys = state.LastKeys;
        Random.UpdateSeed(state.RandomSeed); PhysicsEnabled = state.PhysicsEnabled;
        Visible = state.Visible; UpdatesEnabled = state.UpdatesEnabled; Order = state.Order;
        foreach (var layer in Layers)
        {
            if (state.Layers?.TryGetValue(layer.Name, out bool visible) == true) layer.Visible = visible;
            if (state.Maps?.TryGetValue(layer.Name, out string maps) == true) layer.Tiles.RestoreMapChanges(maps);
        }
        Outputs.Restore(state.Outputs);
    }
}
