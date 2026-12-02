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

/// <summary>An interface scene shares entity creation, states, outputs and cleanup
/// with gameplay, while owning a clock that runs during gameplay pause.</summary>
public sealed class MenuLayout : StageLayout
{
    private readonly BaseEngine engine;
    private Keys lastKeys;
    public long Frame { get; private set; }
    public EntityOutputSystem Outputs { get; }
    public IReadOnlyList<MenuHUD> Elements => engine.Entities.OfType<MenuHUD>()
        .Where(e => e.LayoutName == Name && !e.MarkedToRemove).OrderBy(e => e.Order).ThenBy(e => e.Index).ToArray();
    internal MenuLayout(BaseEngine engine, string name, int sceneRows = 1, int sceneColumns = 1) : base(name, new InterfaceTileLayout(sceneRows, sceneColumns))
    {
        this.engine = engine;
        Active = false;
        AddLayer("background", LayoutLayerKind.Tiles, Tiles);
        AddLayer("hud", LayoutLayerKind.HUD, Tiles);
        Outputs = new(engine, () => Frame, entity => entity is MenuHUD hud && hud.LayoutName == Name);
    }
    public T Add<T>(object properties = null) where T : MenuHUD, new()
    {
        T element = engine.Entities.Create<T>(properties);
        element.ApplyLevelProperty(nameof(MenuHUD.LayoutName), Name);
        element.Spawn();
        return element;
    }
    internal void Advance(Keys keys) => engine.WithEntityOutputs(Outputs, () => AdvanceEntities(keys));
    private void AdvanceEntities(Keys keys)
    {
        if (!Active || !UpdatesEnabled) { lastKeys = keys; return; }
        Frame++;
        Outputs.Bind(); // Observe OnSpawn before the deferred entities become alive.
        engine.InitializeMenuSpawns(Name);
        Outputs.Bind();
        Outputs.Drain();
        Keys pressed = keys & ~lastKeys;
        lastKeys = keys;
        foreach (var element in Elements)
        {
            if (!element.Alive || !element.Enabled) continue;
            element.PreThink();
            if (ReceivesInput) element.ReadMenuInput(keys, pressed);
            element.DoFrame();
            element.PostThink();
        }
        Outputs.Bind();
        Outputs.Drain();
        engine.CleanupMenuEntities();
    }
    public void Render(IRenderTarget target)
    {
        if (!Active || !Visible) return;
        engine.RenderMenuLayout(this, () =>
        {
            var elements = Elements;
            foreach (var layer in Layers)
            {
                if (!layer.Visible) continue;
                if (layer.Kind is LayoutLayerKind.Tiles or LayoutLayerKind.Background) layer.Tiles.Render(target);
                foreach (var element in elements)
                    if (element.LayerName == layer.Name && element.Alive && element.Visible && element.Enabled) element.Render(target);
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
    internal sealed record State(string Name, bool Active, bool ReceivesInput, long Frame, Keys LastKeys, string Outputs, bool Visible = true, bool UpdatesEnabled = true, int Order = 0, Dictionary<string, bool> Layers = null, Dictionary<string, string> Maps = null, int SceneRows = 1, int SceneColumns = 1);
    internal State Capture() => new(Name, Active, ReceivesInput, Frame, lastKeys, Outputs.Capture(), Visible, UpdatesEnabled, Order,
        Layers.ToDictionary(layer => layer.Name, layer => layer.Visible),
        Layers.ToDictionary(layer => layer.Name, layer => layer.Tiles.CaptureMapChanges()), Tiles.SceneRowCount, Tiles.SceneColCount);
    internal void Restore(State state)
    {
        Active = state.Active; ReceivesInput = state.ReceivesInput;
        Frame = state.Frame; lastKeys = state.LastKeys;
        Visible = state.Visible; UpdatesEnabled = state.UpdatesEnabled; Order = state.Order;
        foreach (var layer in Layers)
        {
            if (state.Layers?.TryGetValue(layer.Name, out bool visible) == true) layer.Visible = visible;
            if (state.Maps?.TryGetValue(layer.Name, out string maps) == true) layer.Tiles.RestoreMapChanges(maps);
        }
        Outputs.Restore(state.Outputs);
    }
}
