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
    internal bool IsInterfaceEntity(XSharp.Engine.Entities.Entity entity) => entity is MenuHUD || liveStage?.IsInterfaceEntity(entity) == true;
    internal bool CanUpdateGameplayEntity(XSharp.Engine.Entities.Entity entity) => !IsInterfaceEntity(entity) && liveStage?.WasHUDUpdated(entity) != true;
    internal long EntityLifecycleFrame(XSharp.Engine.Entities.Entity entity) => liveStage?.EntityFrame(entity) ?? FrameCounter;
    internal XSharp.Math.Fixed.Geometry.Vector HUDScreenOrigin(HUD hud) => IsInterfaceEntity(hud) ? XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR : Camera?.LeftTop ?? XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR;
    internal void ForgetHUDLayout(XSharp.Engine.Entities.Entity entity) => liveStage?.ForgetEntity(entity);
    public Stage Stage => liveStage ??= new Stage(this);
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
        var schema = EntitySchema.Classes().Where(item => typeof(HUD).IsAssignableFrom(item.Type)).ToDictionary(item => item.ClassName);
        var prepared = root.GetProperty("entities").EnumerateArray().Select(item =>
        {
            string classname = item.GetProperty("classname").GetString();
            if (!schema.TryGetValue(classname, out var entity)) throw new InvalidDataException($"Unknown HUD classname '{classname}'.");
            return (Schema: entity, Values: EntitySchema.ReadProperties(entity, item.GetProperty("properties")));
        }).ToArray();
        if (name == "pause.native" && prepared.Any(item => item.Schema.Type != typeof(NativeMenuPartHUD)))
            throw new InvalidDataException("Use an authored menu layout for non-native HUDs.");
        if (prepared.Length > 256) throw new InvalidDataException("Too many menu entities.");
        int rows = root.TryGetProperty("sceneRows", out var rowCount) ? rowCount.GetInt32() : 1;
        int columns = root.TryGetProperty("sceneColumns", out var columnCount) ? columnCount.GetInt32() : 1;
        if (rows is < 1 or > 256 || columns is < 1 or > 256) throw new InvalidDataException("Invalid menu grid size.");
        var layout = Stage.Layouts.OfType<MenuLayout>().FirstOrDefault(value => value.Name == name) ?? Stage.CreateMenuLayout(name, rows, columns);
        if (layout.HUDs.Count != 0) throw new InvalidDataException("The menu layout is already populated.");
        foreach (var item in prepared)
        {
            PrecacheEntityAssets(item.Schema.Type);
            HUD entity = (HUD)(XSharp.Engine.Entities.Entity)Entities.Create(item.Schema.Type, null);
            entity.ApplyLevelProperties(item.Values);
            layout.Attach(entity, entity is MenuHUD menu ? menu.LayerName : "hud", entity is MenuHUD ordered ? ordered.Order : 0);
            if (entity is MenuImageHUD image) PrecacheMenuImage(image.Asset);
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
    internal void RenderNativeMenuLayout() => RenderNativePauseMenu();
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
        if (composingNativeMenuView != null)
            ((INativePauseMenuComposition)nativePauseRaster).Draw(part, composingNativeMenuView);
    }
    private void ComposeNativeMenuEntities(NativePauseMenuView view)
    {
        var composition = (INativePauseMenuComposition)nativePauseRaster;
        composition.Begin(view);
        composingNativeMenuView = view;
        try { Stage.GetMenuLayout("pause.native").Render(this); }
        finally { composingNativeMenuView = null; }
        composition.Complete(nativePausePixels, view);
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
