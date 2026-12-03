using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;

namespace XSharp.Engine.Stages;

public sealed partial class Stage
{
    private int interfaceTickDepth;
    private readonly HashSet<HUD> updatedHUDs = new(ReferenceEqualityComparer.Instance);
    internal void InterfaceTick(Action action)
    {
        if (interfaceTickDepth++ == 0) updatedHUDs.Clear();
        try { action(); }
        finally { interfaceTickDepth--; }
    }
    internal bool MarkHUDUpdated(HUD hud) => updatedHUDs.Add(hud);
    internal bool WasHUDUpdated(Entity entity) => entity is HUD hud && updatedHUDs.Contains(hud);
    private static void RebaseKillDeadline(HUD hud, long before, long after)
    {
        if (before != after && hud.frameToKill > 0) hud.frameToKill = after + System.Math.Max(1, hud.frameToKill - before);
    }
    private sealed record HUDBinding(string Layout, string Layer, int Order);
    private readonly Dictionary<HUD, HUDBinding> hudBindings = new(ReferenceEqualityComparer.Instance);
    internal sealed record HUDBindingState(int Entity, string Layout, string Layer, int Order);

    internal bool IsInterfaceEntity(Entity entity) => entity is MenuHUD || entity is HUD hud && hudBindings.ContainsKey(hud);
    internal bool BelongsToMenu(Entity entity, string name) => entity is MenuHUD menu ? menu.LayoutName == name :
        entity is HUD hud && hudBindings.TryGetValue(hud, out var binding) && binding.Layout == name;
    internal string HUDLayer(HUD hud) => hud is MenuHUD menu ? menu.LayerName : hudBindings[hud].Layer;
    internal int HUDOrder(HUD hud) => hud is MenuHUD menu ? menu.Order : hudBindings[hud].Order;
    internal bool HUDEnabled(HUD hud) => hud is not MenuHUD menu || menu.Enabled;
    internal long EntityFrame(Entity entity) => entity is MenuHUD menu ? GetMenuLayout(menu.LayoutName).Frame :
        entity is HUD hud && hudBindings.TryGetValue(hud, out var binding) ? GetMenuLayout(binding.Layout).Frame : engine.FrameCounter;

    internal void AttachHUD(MenuLayout layout, HUD hud, string layer, int order)
    {
        ArgumentNullException.ThrowIfNull(hud);
        if (hud.Index < 0 || !ReferenceEquals(engine.Entities[hud.Index], hud))
            throw new ArgumentException("The HUD must belong to this stage's entity factory.", nameof(hud));
        if (!layout.Layers.Any(item => item.Name == layer)) throw new ArgumentException("Unknown menu layer.", nameof(layer));
        if (layout.Name == "pause.native" && hud is not NativeMenuPartHUD)
            throw new NotSupportedException("Native equipment batches accept native menu parts. Use an authored MenuLayout for reusable gameplay HUDs.");
        long previousFrame = EntityFrame(hud);
        if (hud is MenuHUD menu)
        {
            menu.ApplyLevelProperty(nameof(MenuHUD.LayoutName), layout.Name);
            menu.ApplyLevelProperty(nameof(MenuHUD.LayerName), layer);
            menu.ApplyLevelProperty(nameof(MenuHUD.Order), order);
        }
        else hudBindings[hud] = new(layout.Name, layer, order);
        RebaseKillDeadline(hud, previousFrame, EntityFrame(hud));
        if (hud.Alive) hud.RefreshScreenOrigin();
    }
    internal void DetachHUD(MenuLayout layout, HUD hud)
    {
        if (hud is MenuHUD) throw new ArgumentException("A MenuHUD must remain in a menu layout; attach it to a different menu instead.", nameof(hud));
        if (hudBindings.TryGetValue(hud, out var binding) && binding.Layout == layout.Name)
        {
            long previousFrame = EntityFrame(hud);
            hudBindings.Remove(hud);
            RebaseKillDeadline(hud, previousFrame, engine.FrameCounter);
            if (hud.Alive) hud.RefreshScreenOrigin();
        }
    }
    internal void ForgetEntity(Entity entity)
    {
        if (entity is HUD hud) hudBindings.Remove(hud);
    }
    private HUDBindingState[] CaptureHUDBindings() => hudBindings.Where(pair => pair.Key.Index >= 0 &&
        ReferenceEquals(engine.Entities[pair.Key.Index], pair.Key)).Select(pair =>
            new HUDBindingState(pair.Key.Index, pair.Value.Layout, pair.Value.Layer, pair.Value.Order)).ToArray();
    private void RestoreHUDBindings(HUDBindingState[] states)
    {
        if (states.Any(state => state == null || state.Entity < 0 || state.Entity >= engine.Entities.Items.Count ||
            engine.Entities[state.Entity] is not HUD or MenuHUD || string.IsNullOrEmpty(state.Layout) || !layouts.TryGetValue(state.Layout, out var layout) || layout is not MenuLayout || layout.Name == "pause.native" ||
            !layout.Layers.Any(layer => layer.Name == state.Layer)) || states.Select(state => state.Entity).Distinct().Count() != states.Length)
            throw new InvalidDataException("Invalid menu HUD bindings.");
        hudBindings.Clear();
        foreach (var state in states) hudBindings[(HUD)engine.Entities[state.Entity]] = new(state.Layout, state.Layer, state.Order);
    }
}
