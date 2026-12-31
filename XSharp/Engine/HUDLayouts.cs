using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Text.Json.Serialization;
using XSharp.Engine.IO;
using System.Text.Json;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Menus;
using XSharp.Engine.Stages;
using XSharp.Graphics;
using XSharp.Math.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private Stage liveStage;
    internal bool IsInterfaceEntity(XSharp.Engine.Entities.Entity entity) => liveStage?.IsInterfaceEntity(entity) ?? entity is MenuHUD;
    internal bool CanUpdateGameplayEntity(XSharp.Engine.Entities.Entity entity) => entity is not XSharp.Engine.Entities.Sprite { IsWorldGeometry: true } && !IsPlayerUpdateHeld(entity) && !IsRecoveryPassHeld(entity) && !IsInterfaceEntity(entity) &&
        CrystalHunterAllowsUpdate(entity) &&
        liveStage?.WasEntityUpdated(entity) != true &&
        entity is not XSharp.Engine.Entities.Enemies.Enemy { WeaponHoldsActor: true } &&
        entity is not XSharp.Engine.Entities.IEntityUpdateOwner { UpdateOwner: XSharp.Engine.Entities.Enemies.Enemy { WeaponHoldsActor: true } };
    internal long EntityLifecycleFrame(XSharp.Engine.Entities.Entity entity) => liveStage?.EntityFrame(entity) ?? FrameCounter;
    internal XSharp.Math.Fixed.Geometry.Vector HUDScreenOrigin(HUD hud) => IsInterfaceEntity(hud) ? XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR : Camera?.LeftTop ?? XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR;
    internal MenuLayout EntityLayout(XSharp.Engine.Entities.Entity entity) => liveStage?.EntityLayout(entity);
    internal bool EntityPhysicsEnabled(XSharp.Engine.Entities.Entity entity) => EntityLayout(entity)?.PhysicsEnabled ?? true;
    internal RNG EntityRandom(XSharp.Engine.Entities.Entity entity) => EntityLayout(entity)?.Random ?? RNG;
    private MenuLayout executingLayout;
    internal void WithLayoutExecution(MenuLayout layout, Action action)
    {
        var previous = executingLayout;
        executingLayout = layout;
        try { WithEntityOutputs(layout.Outputs, action); }
        finally { executingLayout = previous; }
    }
    internal void InheritEntityLayout(XSharp.Engine.Entities.Entity entity)
    {
        // Projectiles, effects and scripts created by a layout callback stay in its domain.
        executingLayout?.Attach(entity);
    }
    internal void ForgetHUDLayout(XSharp.Engine.Entities.Entity entity) => liveStage?.ForgetEntity(entity);
    public Stage Stage => liveStage ??= new Stage(this);
    internal IEnumerable<MenuLayout> MenuLayouts => liveStage?.Layouts.OfType<MenuLayout>() ?? [];
    private MenuLayout renderingMenuLayout;
    internal float AnimationDrawScale => renderingMenuLayout?.ToScreen(0, 0, 1, 1).Width ?? (float) DrawScale;
    private readonly Dictionary<string, ITexture> menuImages = new(StringComparer.Ordinal);
    private bool GameplayLayerVisible(string name) => Stage.Gameplay is not { Active: false } and not { Visible: false } &&
        (Stage.Gameplay?.Layers.FirstOrDefault(layer => layer.Name == name)?.Visible ?? true);
    public void PrecacheMenuImage(string asset)
    {
        RequireAssetPrecache(asset);
        if (!menuImages.ContainsKey(asset)) menuImages.Add(asset, CreateImageTextureFromAsset(asset, systemMemory: false));
    }
    internal void DrawMenuImage(string asset, float x, float y, float width, float height)
    {
        if (!menuImages.TryGetValue(asset, out var texture))
            throw new InvalidOperationException($"Menu image '{asset}' was not precached.");
        var rect = renderingMenuLayout.ToScreen(x, y, width, height);
        // Texture backends take logical stage coordinates, unlike rectangle/text primitives.
        float sx = (float)StageSize.X / RenderRectangle.Width, sy = (float)StageSize.Y / RenderRectangle.Height;
        DrawTexture(new XSharp.Math.Fixed.Geometry.Box((rect.Left - RenderRectangle.Left) * sx,
            (rect.Top - RenderRectangle.Top) * sy, rect.Width * sx, rect.Height * sy), texture);
    }
    internal void PrepareLayoutEntity(XSharp.Engine.Entities.Entity entity)
    {
        if (entity is XSharp.Engine.Entities.Logical.LogicScript script && string.IsNullOrEmpty(script.Source) && !string.IsNullOrEmpty(script.ScriptId))
        {
            var asset = Scripts.Get(script.ScriptId);
            script.ApplyLevelProperty(nameof(script.Source), asset.Source);
            script.ApplyLevelProperty(nameof(script.Language), asset.Language);
        }
        if (entity is MenuImageHUD image && !menuImages.ContainsKey(image.Asset)) PrecacheMenuImage(image.Asset);
    }
    public MenuLayout LoadMenuLayoutAsset(string asset)
    {
        using var definition = OpenAssetForPrecache(asset);
        return LoadMenuLayout(definition);
    }
    public MenuLayout LoadMenuLayout(Stream definition)
    {
        RequireAssetPrecache(nameof(LoadMenuLayout));
        using var document = JsonDocument.Parse(definition);
        var root = document.RootElement;
        string name = root.GetProperty("name").GetString();
        var schema = EntitySchema.Classes().ToDictionary(item => item.ClassName);
        var prepared = root.GetProperty("entities").EnumerateArray().Select(item =>
        {
            string classname = item.GetProperty("classname").GetString();
            if (!schema.TryGetValue(classname, out var entity)) throw new InvalidDataException($"Unknown entity classname '{classname}'.");
            return (Schema: entity, Values: EntitySchema.ReadProperties(entity, item.GetProperty("properties")),
                Layer: item.TryGetProperty("layer", out var layer) ? layer.GetString() : null,
                Order: item.TryGetProperty("order", out var order) ? (int?)order.GetInt32() : null);
        }).ToArray();
        int rows = root.TryGetProperty("sceneRows", out var rowCount) ? rowCount.GetInt32() : 1;
        int columns = root.TryGetProperty("sceneColumns", out var columnCount) ? columnCount.GetInt32() : 1;
        if (rows < 1 || columns < 1) throw new InvalidDataException("Invalid menu grid size.");
        var layout = Stage.Layouts.OfType<MenuLayout>().FirstOrDefault(value => value.Name == name) ?? Stage.CreateMenuLayout(name, rows, columns);
        if (layout.Entities.Count != 0) throw new InvalidDataException("The menu layout is already populated.");
        if (root.TryGetProperty("layers", out var layers))
            foreach (var layer in layers.EnumerateArray())
            {
                string layerName = layer.GetProperty("name").GetString();
                if (layout.Layers.Any(item => item.Name == layerName)) continue;
                var kind = Enum.Parse<LayoutLayerKind>(layer.GetProperty("kind").GetString(), true);
                layout.AddLayer(layerName, kind, new InterfaceTileLayout(rows, columns));
            }
        layout.PhysicsEnabled = root.TryGetProperty("physicsEnabled", out var physics) && physics.GetBoolean();
        foreach (var item in prepared)
        {
            PrecacheEntityAssets(item.Schema.Type);
            var entity = (XSharp.Engine.Entities.Entity)Entities.Create(item.Schema.Type, null);
            entity.ApplyLevelProperties(item.Values);
            layout.Attach(entity, item.Layer ?? (entity is MenuHUD menu ? menu.LayerName : "hud"), item.Order ?? (entity is MenuHUD ordered ? ordered.Order : 0));
            PrepareLayoutEntity(entity);
            entity.Spawn();
        }
        if (root.TryGetProperty("outputs", out var outputs))
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            options.Converters.Add(new JsonStringEnumConverter());
            layout.Outputs.Configure(JsonSerializer.Deserialize<LevelOutputConnection[]>(outputs.GetRawText(), options));
        }
        layout.Active = !root.TryGetProperty("active", out var active) || active.GetBoolean();
        return layout;
    }
    internal void InitializeMenuSpawns(string name)
    {
        foreach (var entity in spawnedEntities.Where(entity => Stage.BelongsToMenu(entity, name)).ToArray())
        {
            spawnedEntities.Remove(entity);
            CompleteEntitySpawn(entity);
        }
    }
    internal void CleanupMenuEntities()
    {
        foreach (var entity in removedEntities.Where(IsInterfaceEntity).ToArray())
        {
            removedEntities.Remove(entity);
            RemoveEntity(entity);
        }
    }
    private void AdvanceHUDLayouts(Keys keys)
    {
        if (liveStage == null) return;
        if (PauseMenu?.SourceGame != null) Stage.GetMenuLayout("pause.native").Active = Paused;
        if (PauseMenu?.SourceGame == null && PauseMenu != null) Stage.GetMenuLayout("pause.custom").Active = Paused;
        Stage.AdvanceInterfaces(keys);
    }
    internal void DrawMenuText(string text, RectangleF rect, Color color)
    {
        if (highlightMapTextFont != null)
            DrawText(text, highlightMapTextFont, rect, FontDrawFlags.Top | FontDrawFlags.Left, color);
    }
    internal void RenderMenuLayout(MenuLayout layout, Action render)
    {
        var previous = renderingMenuLayout;
        renderingMenuLayout = layout;
        try { render(); }
        finally { renderingMenuLayout = previous; }
    }
    internal bool RenderNativeMenuLayout() => RenderNativePauseMenu();
    private void EnsureNativeMenuLayout()
    {
        var layout = Stage.GetMenuLayout("pause.native");
        layout.Active = Paused;
        if (layout.Elements.Count != 0) return;
        int order = 0;
        foreach (var element in ((INativePauseMenuComposition)nativePauseRaster).Elements)
            layout.Add<NativeMenuPartHUD>(new { Part = element.Part, Slot = element.Slot, Order = order++, TargetName = $"pause_{element.Part.ToString().ToLowerInvariant()}_{element.Slot}" });
    }
    private void EnsureCustomEquipmentLayout()
    {
        if (PauseMenu == null || PauseMenu.SourceGame != null) return;
        var layout = Stage.GetMenuLayout("pause.custom");
        if (layout.Elements.Count != 0) return;
        layout.Add<MenuPanelHUD>(new { TargetName = "panel", Order = 0 });
        layout.Add<MenuPanelHUD>(new { TargetName = "selection", Order = 1 });
        for (int i = 0; i < 32; i++) layout.Add<MenuTextHUD>(new { TargetName = $"text_{i}", Order = i + 2 });
    }
    private void SetEquipmentPanel(string name, RectangleF rect, Color color)
    {
        var layout = Stage.GetMenuLayout("pause.custom");
        var panel = layout.Elements.OfType<MenuPanelHUD>().First(element => element.TargetName == name);
        float scale = System.Math.Min(RenderRectangle.Width / 256, RenderRectangle.Height / 224);
        panel.X = (rect.Left - RenderRectangle.Left) / scale;
        panel.Y = (rect.Top - RenderRectangle.Top) / scale;
        panel.Width = rect.Width / scale; panel.Height = rect.Height / scale;
        panel.Color = color.ToAbgr(); panel.Visible = true;
    }
    private void SetEquipmentText(string name, string text, RectangleF rect, Color color)
    {
        var layout = Stage.GetMenuLayout("pause.custom");
        var label = layout.Elements.OfType<MenuTextHUD>().FirstOrDefault(element => element.TargetName == name);
        if (label == null) return;
        float scale = System.Math.Min(RenderRectangle.Width / 256, RenderRectangle.Height / 224);
        label.X = (rect.Left - RenderRectangle.Left) / scale;
        label.Y = (rect.Top - RenderRectangle.Top) / scale;
        label.Width = rect.Width / scale; label.Height = rect.Height / scale;
        label.Text = text; label.Color = color.ToAbgr(); label.Visible = true;
    }
    private int lastNativeMenuEntityRevision;
    private int NativeMenuEntityRevision()
    {
        var layout = Stage.GetMenuLayout("pause.native");
        var hash = new HashCode();
        foreach (var layer in layout.Layers) { hash.Add(layer.Name); hash.Add(layer.Visible); }
        foreach (var entity in layout.Elements)
        {
            hash.Add(entity.Index); hash.Add(entity.Order); hash.Add(entity.LayerName);
            hash.Add(entity.Alive); hash.Add(entity.Visible); hash.Add(entity.Enabled);
            if (entity is NativeMenuPartHUD part) { hash.Add(part.Part); hash.Add(part.Slot); }
            else hash.Add(layout.Frame); // Authored animation/drawing can change every interface tick.
        }
        return hash.ToHashCode();
    }
    private NativePauseMenuView composingNativeMenuView;
    internal void DrawNativeMenuPart(NativeMenuElement part)
    {
        if (composingNativeMenuView == null) return;
        if (part.Part == NativeMenuPart.Avatar && Player?.PlayingX3Zero == true)
        {
            drawZeroMenuPose = true;
            // X3's companion icon is in the same OBJ list as the avatar.
            if (composingNativeMenuView is not X3PauseMenuView) return;
        }
        ((INativePauseMenuComposition)nativePauseRaster).Draw(part, composingNativeMenuView);
    }
    private void ComposeNativeMenuEntities(NativePauseMenuView view)
    {
        var composition = (INativePauseMenuComposition)nativePauseRaster;
        composition.Begin(view);
        drawZeroMenuPose = false;
        composingNativeMenuView = view;
        try { Stage.GetMenuLayout("pause.native").RenderNativeParts(this); }
        finally { composingNativeMenuView = null; }
        composition.Complete(nativePausePixels, view);
        if (drawZeroMenuPose) DrawZeroMenuPose();
    }
    private void PrecacheHUDLayoutImages()
    {
        foreach (var image in Entities.OfType<MenuImageHUD>()) PrecacheMenuImage(image.Asset);
        liveStage?.PrecacheInterfaceGeometry();
    }
    private void DisposeHUDLayoutImages()
    {
        foreach (var image in menuImages.Values) DisposeResource(image);
        menuImages.Clear();
    }
    private string CaptureStageLayouts() => liveStage == null ? null : JsonSerializer.Serialize(Stage.Capture());
    private void RestoreStageLayouts(string json)
    {
        Stage.Restore(JsonSerializer.Deserialize<Stage.Snapshot>(json) ?? throw new InvalidDataException("Missing stage layouts."));
    }
}
