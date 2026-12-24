using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.World;

namespace XSharp.Engine.Stages;

public sealed partial class Stage
{
    private int interfaceTickDepth;
    private readonly HashSet<Entity> updatedEntities = new(ReferenceEqualityComparer.Instance);
    internal void InterfaceTick(Action action)
    {
        if (interfaceTickDepth++ == 0) updatedEntities.Clear();
        try { action(); }
        finally { interfaceTickDepth--; }
    }
    internal bool MarkEntityUpdated(Entity entity) => updatedEntities.Add(entity);
    internal bool WasEntityUpdated(Entity entity) => updatedEntities.Contains(entity);
    private static void RebaseKillDeadline(Entity hud, long before, long after)
    {
        if (before != after && hud.frameToKill > 0) hud.frameToKill = after + System.Math.Max(1, hud.frameToKill - before);
    }
    private sealed record EntityBinding(string Layout, string Layer, int Order);
    private readonly Dictionary<Entity, EntityBinding> entityBindings = new(ReferenceEqualityComparer.Instance);
    internal sealed record EntityBindingState(int Entity, string Layout, string Layer, int Order);

    internal bool IsInterfaceEntity(Entity entity) => entity != null && (entityBindings.TryGetValue(entity, out var binding) ? binding.Layout != "gameplay" : entity is MenuHUD);
    internal bool BelongsToMenu(Entity entity, string name) => entityBindings.TryGetValue(entity, out var binding) ? binding.Layout == name :
        entity is MenuHUD menu && menu.LayoutName == name;
    internal string EntityLayer(Entity entity) => entityBindings.TryGetValue(entity, out var binding) ? binding.Layer :
        entity is MenuHUD menu ? menu.LayerName : entity is HUD ? "hud" : "actors";
    internal int EntityOrder(Entity entity) => entityBindings.TryGetValue(entity, out var binding) ? binding.Order : entity is MenuHUD menu ? menu.Order : 0;
    internal bool EntityEnabled(Entity hud) => hud is not MenuHUD menu || menu.Enabled;
    internal MenuLayout EntityLayout(Entity entity) => entityBindings.TryGetValue(entity, out var binding) ?
        binding.Layout == "gameplay" ? null : GetMenuLayout(binding.Layout) : entity is MenuHUD menu ? GetMenuLayout(menu.LayoutName) : null;
    internal long EntityFrame(Entity entity) => EntityLayout(entity)?.Frame ?? engine.FrameCounter;

    private void TransferEntity(Entity entity, MenuLayout destination)
    {
        var previous = EntityLayout(entity);
        if (ReferenceEquals(previous, destination)) return;

        previous?.InvalidateContactCandidates();
        destination?.InvalidateContactCandidates();
        var source = previous?.Outputs ?? engine.LevelOutputs;
        var target = destination?.Outputs ?? engine.LevelOutputs;
        source.MoveControllerInputs(entity, target);
        if (entity.contactTriggers != null || entity is BaseTrigger or Player)
        {
            // The old output bindings still own the exit, even while paused.
            engine.WithEntityOutputs(source, () =>
            {
                engine.ReleaseTriggerContacts(entity);
                if (entity is BaseTrigger volume) volume.EndLayoutContacts();
                if (entity is Player)
                    foreach (var item in engine.Entities)
                        if (item is SplitterTrigger line) line.ForgetObservedSide(entity);
            });
        }

        // Exit callbacks may create new links. Break them before changing clocks
        // so that a parent cannot move an actor in a paused layout.
        source.CancelPropertyLink(entity, nameof(Entity.Parent));
        entity.DetachHierarchy();
        entity.OnLayoutOutputsChanged(source, target);
    }

    private void RemoveFromGameplay(Entity entity)
    {
        // An overlay owns cells outside the spatial partition. Release it
        // silently, including persisted placements from older saves.
        if (entity is IWorldPlacement placement) placement.ReleaseGeometry();
        engine.partition?.Remove(entity);
    }

    internal void AttachEntity(MenuLayout layout, Entity hud, string layer, int order)
    {
        ArgumentNullException.ThrowIfNull(hud);
        if (hud.Index < 0 || !ReferenceEquals(engine.Entities[hud.Index], hud))
            throw new ArgumentException("The entity must belong to this stage's entity factory.", nameof(hud));
        if (!layout.Layers.Any(item => item.Name == layer)) throw new ArgumentException("Unknown menu layer.", nameof(layer));
        long previousFrame = EntityFrame(hud);
        TransferEntity(hud, layout);
        RemoveFromGameplay(hud);
        if (hud is MenuHUD menu)
        {
            entityBindings.Remove(hud);
            menu.ApplyLevelProperty(nameof(MenuHUD.LayoutName), layout.Name);
            menu.ApplyLevelProperty(nameof(MenuHUD.LayerName), layer);
            menu.ApplyLevelProperty(nameof(MenuHUD.Order), order);
        }
        else entityBindings[hud] = new(layout.Name, layer, order);
        RebaseKillDeadline(hud, previousFrame, EntityFrame(hud));
        hud.OnLayoutClockChanged(previousFrame, EntityFrame(hud));
        if (hud is HUD visual && hud.Alive) visual.RefreshScreenOrigin();
    }
    internal void DetachEntity(MenuLayout layout, Entity hud)
    {
        if (BelongsToMenu(hud, layout.Name))
            AttachGameplayEntity(Gameplay ?? throw new InvalidOperationException("No gameplay layout is loaded."), hud,
                hud is HUD ? "hud" : "actors", 0);
    }
    internal void AttachGameplayEntity(GameLayout layout, Entity entity, string layer, int order)
    {
        ArgumentNullException.ThrowIfNull(entity);
        if (entity.Index < 0 || !ReferenceEquals(engine.Entities[entity.Index], entity))
            throw new ArgumentException("The entity must belong to this stage's entity factory.", nameof(entity));
        if (!layout.Layers.Any(item => item.Name == layer)) throw new ArgumentException("Unknown gameplay layer.", nameof(layer));
        long previousFrame = EntityFrame(entity);
        TransferEntity(entity, null);
        entityBindings[entity] = new(layout.Name, layer, order);
        RebaseKillDeadline(entity, previousFrame, engine.FrameCounter);
        entity.OnLayoutClockChanged(previousFrame, engine.FrameCounter);
        if (entity.CheckTouchingEntities) entity.UpdatePartition(true);
        if (entity is HUD hud && entity.Alive) hud.RefreshScreenOrigin();
    }
    internal void RenderAdditionalGameplayLayers(XSharp.Engine.Graphics.IRenderTarget target)
    {
        if (Gameplay is not { Active: true, Visible: true } game) return;
        foreach (var layer in game.Layers)
        {
            if (!layer.Visible) continue;
            bool legacy = layer.Name is "background" or "foreground" or "actors" or "hud";
            if (!legacy && (layer.Kind is LayoutLayerKind.Background or LayoutLayerKind.Tiles)) layer.Tiles.Render(target);
            foreach (var entity in game.Entities.Where(entity => EntityLayer(entity) == layer.Name && (!legacy || entity is not Sprite)).OrderBy(EntityOrder))
                if (entity.Alive && entity is XSharp.Engine.Graphics.IRenderable renderable && (entity is not Sprite sprite || sprite.Visible)) renderable.Render(target);
        }
    }
    internal void ForgetEntity(Entity entity)
    {
        string name = entityBindings.Remove(entity, out var binding) ? binding.Layout : (entity as MenuHUD)?.LayoutName;
        if (name != null && layouts.TryGetValue(name, out var layout) && layout is MenuLayout menu)
            menu.InvalidateContactCandidates();
    }
    private EntityBindingState[] CaptureEntityBindings() => entityBindings.Where(pair => pair.Key.Index >= 0 &&
        ReferenceEquals(engine.Entities[pair.Key.Index], pair.Key)).Select(pair =>
            new EntityBindingState(pair.Key.Index, pair.Value.Layout, pair.Value.Layer, pair.Value.Order)).ToArray();
    private void RestoreEntityBindings(EntityBindingState[] states)
    {
        if (states.Any(state => state == null || state.Entity < 0 || state.Entity >= engine.Entities.Items.Count ||
            engine.Entities[state.Entity] is null || string.IsNullOrEmpty(state.Layout) || !layouts.TryGetValue(state.Layout, out var layout) ||
            !layout.Layers.Any(layer => layer.Name == state.Layer)) || states.Select(state => state.Entity).Distinct().Count() != states.Length)
            throw new InvalidDataException("Invalid layout entity bindings.");
        var previous = entityBindings.Keys.ToArray();
        entityBindings.Clear();
        foreach (var state in states)
        {
            var entity = engine.Entities[state.Entity];
            entityBindings[entity] = new(state.Layout, state.Layer, state.Order);
        }
        foreach (var entity in previous.Concat(entityBindings.Keys).Distinct(ReferenceEqualityComparer.Instance).Cast<Entity>())
        {
            if (entity.Index < 0 || !ReferenceEquals(engine.Entities[entity.Index], entity)) continue;
            if (IsInterfaceEntity(entity)) RemoveFromGameplay(entity);
            else if (entity.CheckTouchingEntities) entity.UpdatePartition(true);
        }
    }
}
