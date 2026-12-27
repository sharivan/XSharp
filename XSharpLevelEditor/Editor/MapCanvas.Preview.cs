using System.Drawing.Drawing2D;
using System.ComponentModel;
using XSharp.LevelEditing;
using XSharp.Engine.World;
using static XSharp.Engine.Consts;

namespace XSharp.Editor;

internal sealed partial class MapCanvas
{
    private bool triggerBounds = true, showEntities = true;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal bool TriggerBounds { get => triggerBounds; set => SetPickVisibility(ref triggerBounds, value); }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal bool ShowEntities { get => showEntities; set => SetPickVisibility(ref showEntities, value); }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal bool ShowConnections { get; set; } = true;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal bool SceneGrid { get; set; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal bool PreviewCamera
    {
        get => previewCamera;
        set
        {
            if (value == previewCamera) return;
            previewCamera = value;
            if (!value) previewPaused = false;
            ResetAnimation();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal bool PreviewPaused
    {
        get => previewPaused;
        set
        {
            if (!previewCamera || previewPaused == value) return;
            previewPaused = value;
            UpdatePreviewTimer();
        }
    }

    private bool previewCamera, previewPaused;
    private readonly System.Windows.Forms.Timer animationTimer = new() { Interval = 16 };
    private readonly System.Diagnostics.Stopwatch animationTime = new();
    private long previousTick;
    internal long PreviewTick { get; private set; }
    internal bool PreviewTimerRunning => animationTimer.Enabled;

    private void UpdatePreviewTimer()
    {
        bool run = previewCamera && !previewPaused && Document != null && Images != null &&
            IsHandleCreated && Visible && !Disposing && !IsDisposed;
        if (run) animationTime.Start();
        else animationTime.Stop();
        animationTimer.Enabled = run;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        UpdatePreviewTimer();
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        UpdatePreviewTimer();
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        animationTimer.Stop();
        animationTime.Stop();
        base.OnHandleDestroyed(e);
    }

    internal void ResetAnimation()
    {
        Images?.ResetAnimation(Surface);
        if (Document != null) Preview.ResetScroll(Document.Project);
        animationTime.Reset();
        previousTick = PreviewTick = 0;
        UpdatePreviewTimer();
        Invalidate();
    }

    private void AnimatePreview(object? sender, EventArgs args)
    {
        if (!animationTimer.Enabled) return;
        long current = animationTime.ElapsedTicks * TICKRATE / System.Diagnostics.Stopwatch.Frequency;
        int ticks = (int)System.Math.Clamp(current - previousTick, 0, TICKRATE);
        previousTick = current;
        if (ticks > 0) AdvancePreview(ticks);
    }

    internal void StepPreview()
    {
        if (previewCamera && previewPaused) AdvancePreview(1);
    }

    private void AdvancePreview(int ticks)
    {
        PreviewTick += ticks;
        bool moved = Preview.AdvanceScroll(ticks);
        // The editor can display world cells beyond the simulated camera's gold rectangle.
        CameraRegion visible = IsBackground || Layer == null ? default
            : new(-Offset.X / Zoom, -Offset.Y / Zoom, Width / Zoom, Height / Zoom);
        bool propChanged = ShowEntities && !IsBackground &&
            Images?.SpriteProps.FrameChanged(PreviewTick - ticks, PreviewTick, Surface, FrameVisible) == true;
        if (Images?.AdvanceAnimation(Preview, Surface, ticks, visible) == true || moved || propChanged) Invalidate();
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal bool IsBackground => Layer != null && (Layer.Name == "BackgroundLayout" || Layer.ParentLayout == "BackgroundLayout");
    internal CameraPreview Preview { get; } = new();
    internal event Action? PreviewChanged;
    private bool previewDragging;
    private readonly Dictionary<string, (float Zoom, PointF Offset)> layerViews = [];
    internal void ResetPreview()
    {
        ResetAnimation();
        if (Document != null) Preview.Reset(Document.Project, SelectedCheckpoint ?? 0);
        PreviewChanged?.Invoke();
        Invalidate();
    }
    internal void SwitchLayer(TileLayer layer)
    {
        if (ReferenceEquals(Layer, layer)) return;
        CancelPointerGesture(); movablePaste = null;
        if (Layer != null) layerViews[Layer.Name] = (Zoom, Offset);
        Layer = layer;
        if (layerViews.TryGetValue(layer.Name, out var view)) { Zoom = view.Zoom; Offset = view.Offset; }
        else { Zoom = 2; Offset = new(24, 24); }
        Selection = Rectangle.Empty;
        ReprojectPointer();
        ActiveToolChanged?.Invoke();
        Invalidate();
    }
    internal void NewProjectView()
    {
        if (Tool == MapTool.Entity) Tool = MapTool.Select;
        outputIndex = null;
        pointerScreen = null;
        PositionChanged?.Invoke(Point.Empty);
        movablePaste = null; layerViews.Clear(); Layer = null; PreviewCamera = false; ResetPreview();
    }
    private void MovePreview(Point world)
    {
        if (Document == null) return;
        if (PreviewCamera && Images != null)
            Images.MoveTarget(Preview, world.X, world.Y);
        else
        {
            Preview.MoveTarget(Document.Project, world.X, world.Y);
            Images?.SelectResources(null);
        }
        PreviewChanged?.Invoke();
        Invalidate();
    }
    private void DrawLayer(ViewportGraphics g, TileLayer layer, Point top, Point bottom, bool? upperPlane = null)
    {
        if (Document == null || Images == null) return;
        var (width, height) = Document.Size(layer);
        var maps = PreviewCamera && layer.Name == "ForegroundLayout" ? Images.MapAnimation : null;
        for (int y = System.Math.Max(0, top.Y / 16); y <= System.Math.Min(height - 1, bottom.Y / 16); y++)
            for (int x = System.Math.Max(0, top.X / 16); x <= System.Math.Min(width - 1, bottom.X / 16); x++)
            {
                if (HideMovingCell(layer, x, y)) continue;
                int index = y * width + x;
                int map = maps?.Resolve(layer, index) ?? layer.Cells[index];
                var image = Images.Get(layer.Tilemap, map, layer.DownLayerVisible && upperPlane != true, layer.UpLayerVisible && upperPlane != false,
                    PreviewCamera ? layer.ParentLayout == "BackgroundLayout" || layer.Name == "BackgroundLayout" : null);
                if (image == null) continue;
                g.DrawImage(image, x * 16, y * 16, 16, 16, layer.Opacity);
                if (upperPlane != true && Collisions && ReferenceEquals(layer, Layer) && Images.Preview(layer.Tilemap).Collision(map) != 0)
                {
                    using var brush = new SolidBrush(Color.FromArgb(80, Color.Orange));
                    g.FillRectangle(brush, x * 16, y * 16, 16, 16);
                }
            }
    }
    private void DrawLayoutGrids(ViewportGraphics g, string parent, Point top, Point bottom)
    {
        if (Document == null) return;
        var owner = Document.Project.Layers.FirstOrDefault(l => l.Name == parent);
        var extra = Document.Project.Layers.Where(l => l.Name != parent && l.ParentLayout == parent && l.Visible).ToArray();
        // Match the runtime passes even when the author reorders a grid before its owner in the source list.
        if (owner?.Visible == true) DrawLayer(g, owner, top, bottom, false);
        foreach (var layer in extra.Where(l => !l.AboveActors)) DrawLayer(g, layer, top, bottom);
        if (owner?.Visible == true) DrawLayer(g, owner, top, bottom, true);
        foreach (var layer in extra.Where(l => l.AboveActors)) DrawLayer(g, layer, top, bottom);
    }
    private int BackgroundPeriod(TileLayer layer)
    {
        int pixels = Document!.Size(layer).Width * MAP_SIZE;
        return new BackgroundRepeat((pixels + SCENE_SIZE - 1) / SCENE_SIZE).Width;
    }

    internal TileLayer? BackgroundForPreview()
    {
        if (Document == null) return null;
        var layers = Document.Project.Layers;
        // The base layout sets the camera transform even if only a decorative grid is visible.
        return layers.Any(l => l.ParentLayout == "BackgroundLayout" && l.Visible)
            ? layers.FirstOrDefault(l => l.Name == "BackgroundLayout") : null;
    }
    private void DrawBackgroundPreview(ViewportGraphics g)
    {
        if (Document == null || Images == null || BackgroundForPreview() is not { } background) return;
        var source = Preview.BackgroundSource(Document.Project); var view = Preview.View;
        var saved = g.Save();
        g.SetClip(Rect(view), CombineMode.Intersect);
        g.FillRectangle(Brushes.Black, Rect(view));
        g.TranslateTransform((float)(view.X - source.X), (float)(view.Y - source.Y));
        var size = Document.Size(background);
        bool repeat = Preview.RepeatsBackground(Document.Project);
        int period = BackgroundPeriod(background);
        int first = repeat ? (int)System.Math.Floor(source.X / period) : 0;
        int last = repeat ? (int)System.Math.Floor((source.X + source.Width) / period) : 0;
        for (int copy = first; copy <= last; copy++)
        {
            var state = g.Save(); g.TranslateTransform(copy * period, 0);
            if (repeat) g.SetClip(new Rectangle(0, 0, System.Math.Min(period, size.Width * 16), size.Height * 16), CombineMode.Intersect);
            DrawLayoutGrids(g, "BackgroundLayout", new((int)source.X - copy * period, (int)source.Y), new((int)(source.X + source.Width) - copy * period, (int)(source.Y + source.Height)));
            g.Restore(state);
        }
        g.Restore(saved);
    }
    private void DrawPreviewOverlay(ViewportGraphics g)
    {
        if (!PreviewCamera || Document == null) return;
        using var pen = new Pen(Color.Gold, 2 / Zoom);
        if (IsBackground)
        {
            var source = Preview.BackgroundSource(Document.Project);
            int period = BackgroundPeriod(Layer!);
            bool repeat = Preview.RepeatsBackground(Document.Project);
            if (!repeat) g.DrawRectangle(pen, Rect(source).X, Rect(source).Y, (float)source.Width, (float)source.Height);
            else
                for (int copy = (int)System.Math.Floor(source.X / period); copy <= (int)System.Math.Floor((source.X + source.Width) / period); copy++)
                {
                    // A wrapped viewport may cover both edges of the authored two-scene background.
                    double left = System.Math.Max(source.X, copy * period), right = System.Math.Min(source.X + source.Width, (copy + 1) * period);
                    if (right > left) g.DrawRectangle(pen, (float)(left - copy * period), (float)source.Y, (float)(right - left), (float)source.Height);
                }
        }
        else
        {
            var view = Preview.View; var bounds = Preview.Bounds;
            pen.DashStyle = DashStyle.Dash;
            g.DrawRectangle(pen, Rect(bounds).X, Rect(bounds).Y, (float)bounds.Width, (float)bounds.Height);
            pen.DashStyle = DashStyle.Solid;
            g.DrawRectangle(pen, Rect(view).X, Rect(view).Y, (float)view.Width, (float)view.Height);
            float x = (float)Preview.TargetX, y = (float)Preview.TargetY;
            g.DrawLine(pen, x - 6, y, x + 6, y); g.DrawLine(pen, x, y - 6, x, y + 6);
        }
    }
    private void DrawSceneGrid(ViewportGraphics g, int width, int height, Point top, Point bottom)
    {
        if (!SceneGrid) return;
        using var pen = new Pen(Color.FromArgb(120, Color.LightSteelBlue), 1 / Zoom);
        for (int x = System.Math.Max(0, top.X / 256 * 256); x <= System.Math.Min(width, bottom.X); x += 256) g.DrawLine(pen, x, System.Math.Max(0, top.Y), x, System.Math.Min(height, bottom.Y));
        for (int y = System.Math.Max(0, top.Y / 256 * 256); y <= System.Math.Min(height, bottom.Y); y += 256) g.DrawLine(pen, System.Math.Max(0, top.X), y, System.Math.Min(width, bottom.X), y);
    }
    internal bool IsSplitter(ProjectEntity entity) => entity.ClassName is "trigger_splitter" or "trigger_checkpoint_splitter" or "trigger_change_dynamic_property" || Document != null && EntitySprites?.IsSplitter(entity, Document.Project) == true;
    private CameraRegion DragPreview(Guid id, CameraRegion region)
    {
        if (entityDragDelta is not Point delta || SelectedEntity != id) return region;
        return region with { X = region.X + delta.X, Y = region.Y + delta.Y };
    }

    internal (PointF Start, PointF End, bool Horizontal) SplitterLine(ProjectEntity entity)
    {
        var orientation = entity.Properties.FirstOrDefault(p => p.Key.Equals("orientation", StringComparison.OrdinalIgnoreCase)).Value?.ToString();
        bool horizontal = orientation?.Equals("horizontal", StringComparison.OrdinalIgnoreCase) == true;
        var box = CameraPreview.TriggerBounds(entity) ?? new CameraRegion(entity.X - 128, entity.Y - 112, 256, 224);
        box = DragPreview(entity.Id, box);
        var origin = SelectedEntity == entity.Id && EntityDragPreview is PointF preview ? preview : new PointF((float)entity.X, (float)entity.Y);
        return horizontal ? (new((float)box.X, origin.Y), new((float)(box.X + box.Width), origin.Y), true)
            : (new(origin.X, (float)box.Y), new(origin.X, (float)(box.Y + box.Height)), false);
    }
    private void DrawSplitter(ViewportGraphics g, ProjectEntity entity)
    {
        var (a, b, horizontal) = SplitterLine(entity);
        using var pen = new Pen(Color.MediumPurple, 2 / Zoom);
        g.DrawLine(pen, a, b);
        using var cap = new AdjustableArrowCap(4, 5); pen.CustomEndCap = cap;
        var center = new PointF((a.X + b.X) / 2, (a.Y + b.Y) / 2);
        bool backwardOnly = entity.Properties["CheckpointDirection"]?.ToString().Equals("BACKWARD", StringComparison.OrdinalIgnoreCase) == true;
        bool checkpoint = entity.ClassName == "trigger_checkpoint_splitter";
        void Arrow(int direction)
        {
            var end = new PointF(center.X + (horizontal ? 0 : direction * 20), center.Y + (horizontal ? direction * 20 : 0));
            g.DrawLine(pen, center, end);
            if (SelectedEntity != entity.Id) return;
            string key = direction > 0 ? "forward" : "backward";
            string? value = entity.Properties.FirstOrDefault(p => p.Key.Equals(key, StringComparison.OrdinalIgnoreCase)).Value?.ToString();
            using var font = new Font(Font.FontFamily, 9 / Zoom);
            g.DrawString(value == null ? key : $"{key}: {value}", font, Brushes.MediumPurple, end.X + 3 / Zoom, end.Y);
        }
        if (!checkpoint || !backwardOnly) Arrow(1);
        if (!checkpoint || backwardOnly) Arrow(-1);
    }
    private ProjectOutputIndex? outputIndex;

    internal ProjectOutputIndex OutputIndex()
    {
        var project = Document!.Project;
        if (outputIndex == null || !outputIndex.IsCurrent(project))
            outputIndex = new ProjectOutputIndex(project, entity => EntitySchema?.Invoke(entity)?.Type);
        return outputIndex;
    }

    private void DrawRelationships(ViewportGraphics g)
    {
        if (!ShowConnections || !ShowEntities || IsBackground || Document == null || SelectedEntity is not Guid selected) return;
        using var pen = new Pen(Color.LimeGreen, 1.5f / Zoom);
        using var arrow = new AdjustableArrowCap(4, 5); pen.CustomEndCap = arrow;
        foreach (var (source, target) in RelationshipsFor(selected))
        {
            var a = EntityCenter(source); var b = EntityCenter(target);
            if (source.Id == target.Id)
            {
                float radius = MathF.Max(16, 16 / Zoom);
                g.DrawArc(pen, a.X - radius, a.Y - 1.5f * radius, 2 * radius, 1.5f * radius, 20, 320);
            }
            else g.DrawLine(pen, a, ConnectionTip(target, a, b));
        }
    }

    internal IEnumerable<(ProjectEntity Source, ProjectEntity Target)> RelationshipsFor(Guid selectedId)
    {
        if (Document == null) yield break;
        var project = Document.Project;
        var selected = project.Entities.FirstOrDefault(entity => entity.Id == selectedId);
        if (selected == null) yield break;

        var index = OutputIndex();
        // Incoming arrows only need a membership check. Hundreds of sources can
        // share a wildcard list, so test it once per draw, not once per output.
        var incoming = new Dictionary<IReadOnlyList<ProjectEntity>, bool>();
        bool IncludesSelection(ProjectEntity source, EntityOutput output)
        {
            var matches = index.ResolveConnection(source, output).Matches;
            if (matches.Count <= 1) return matches.Count == 1 && matches[0] == selected;
            if (!incoming.TryGetValue(matches, out bool found))
                incoming.Add(matches, found = matches.Contains(selected));
            return found;
        }

        foreach (var source in project.Entities)
        {
            IEnumerable<ProjectEntity> References() => EntitySprites?.ReferenceTargets(source, project, index) ?? [];
            if (source == selected)
            {
                var targets = source.Outputs.Select(o => index.ResolveConnection(source, o).Matches)
                    .Distinct().SelectMany(list => list).Concat(References());
                foreach (var target in targets.DistinctBy(entity => entity.Id)) yield return (source, target);
            }
            else if (source.Outputs.Any(o => IncludesSelection(source, o)) || References().Contains(selected))
                yield return (source, selected);
        }
    }
    private PointF EntityCenter(ProjectEntity entity)
    {
        if (TriggerBounds && CameraPreview.TriggerBounds(entity) is { } region)
        {
            var bounds = DragPreview(entity.Id, region);
            return new((float)(bounds.X + bounds.Width / 2), (float)(bounds.Y + bounds.Height / 2));
        }
        return SelectedEntity == entity.Id && EntityDragPreview is PointF preview ? preview : new((float)entity.X, (float)entity.Y);
    }
}
