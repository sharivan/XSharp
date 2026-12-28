using System.Drawing.Drawing2D;
using XSharp.LevelEditing;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Editor;

internal enum MapTool
{
    Select, Pencil, Erase, Line, Rectangle, Fill, Terrain, Entity, Spawn, CameraBounds, CheckpointSpawn, CheckpointCamera, Pan, CameraPreview, Move
}

/// <summary>Visible-cell-only canvas. Document commands own all persisted changes and undo history.</summary>
internal sealed partial class MapCanvas : AcceleratedViewport
{
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal MapDocument? Document
    {
        get; set;
    }
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal MapImages? Images
    {
        get; set;
    }
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal EntitySprites? EntitySprites
    {
        get; set;
    }
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal TileLayer? Layer
    {
        get; set;
    }
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal MapTool Tool
    {
        get => selectedTool;
        set
        {
            if (selectedTool == value) return;
            CancelPointerGesture();
            selectedTool = value;
            if (value == MapTool.Select && SelectionTarget == SelectionTarget.Entities) ClearTileSelection();
            if (value == MapTool.CameraPreview) PreviewCamera = true;
            UpdateToolPresentation();
        }
    }
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal int Tile { get; set; } = 1;
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal Guid? Terrain
    {
        get; set;
    }
    private Guid? selectedEntity;
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal Guid? SelectedEntity
    {
        get => selectedEntity;
        set
        {
            bool wasGroup = companions.Count > 0;
            if ((wasGroup || selectedEntity != value) && (entityDragDelta.HasValue || resizeBounds != null))
                CancelPointerGesture();
            companions.Clear();
            selectedEntity = value;
            if (lastEntityPick != null && lastEntityPick.Result != value) ResetEntityPick();
            if (wasGroup) ActiveToolChanged?.Invoke();
        }
    }
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal bool Grid { get; set; } = true;
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal bool Collisions
    {
        get; set;
    }
    public float Zoom { get; private set; } = 2;
    public PointF Offset { get; private set; } = new(24, 24);
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal TileStamp? ClipboardStamp
    {
        get; set;
    }
    public event Action<Guid?>? EntitySelected;
    public event Action<Point>? PlaceEntity;
    public event Action<Point>? SetSpawn;
    public event Action<Point>? PositionChanged;
    public event Action<Exception>? EditError;
    private Point start, last, screenStart;
    private PointF initialOffset;
    private bool drawing;
    private Point? entityDragDelta;
    private double oldX, oldY;
    public MapCanvas()
    {
        animationTimer.Tick += AnimatePreview;
        Disposed += (_, _) => animationTimer.Dispose();
        BackColor = Color.FromArgb(34, 38, 44);
        Dock = DockStyle.Fill;
        TabStop = true;
        SetStyle(ControlStyles.Selectable | ControlStyles.ResizeRedraw, true);
    }
    public Point World(Point pixel)
    {
        return new((int) System.Math.Floor((pixel.X - Offset.X) / Zoom), (int) System.Math.Floor((pixel.Y - Offset.Y) / Zoom));
    }

    private Point Cell(Point pixel)
    {
        var w = World(pixel);
        return new((int) System.Math.Floor(w.X / 16.0), (int) System.Math.Floor(w.Y / 16.0));
    }
    public void CenterAt(double x, double y)
    {
        PrepareViewChange();
        Offset = new(Width / 2f - (float) x * Zoom, Height / 2f - (float) y * Zoom);
        ReprojectPointer();
        Invalidate();
    }
    public void ViewAt(double x, double y)
    {
        PrepareViewChange();
        Offset = new(24 - (float) x * Zoom, 24 - (float) y * Zoom);
        ReprojectPointer();
        Invalidate();
    }
    public void ZoomAt(Point screen, float factor)
    {
        PrepareViewChange();
        float next = System.Math.Clamp(Zoom * factor, 0.125f, 16f);
        var w = new PointF((screen.X - Offset.X) / Zoom, (screen.Y - Offset.Y) / Zoom);
        Zoom = next;
        Offset = new(screen.X - w.X * Zoom, screen.Y - w.Y * Zoom);
        ReprojectPointer();
        Invalidate();
    }
    private void DrawSpritePicture(ViewportGraphics g, ProjectEntity entity, ViewSprite sprite,
        EntitySprites.Image image, float x, float y)
    {
        var state = g.Save();
        g.TranslateTransform(x, y);
        if (sprite.Clip is { Placement: var pose })
        {
            // ViewportGraphics prepends each matrix, so reflect before rotating.
            if (pose.Rotation != NinetyRotation.ANGLE_0) g.RotateTransform(pose.Rotation.ToDegrees());
            g.ScaleTransform(pose.Mirrored ? -1 : 1, pose.Flipped ? -1 : 1);
        }
        else
            g.ScaleTransform(Mirrored(entity) ? -1 : 1, Flipped(entity) ? -1 : 1);
        g.DrawImage(image.Bitmap, (float) -image.PivotX, (float) -image.PivotY, image.Bitmap.Width, image.Bitmap.Height);
        g.Restore(state);
    }

    // In camera preview, insert the low sprite plane between the two tile
    // passes. Selection markers and the full editing view remain unobscured.
    private void DrawLowerSprites(ViewportGraphics g, Point top, Point bottom)
    {
        foreach (var entity in Document!.Project.Entities)
        {
            if (IsSplitter(entity) && TriggerBounds) continue;
            var sprite = EntityVisual(entity);
            if (!sprite.HasImage) continue;
            var origin = EntityPosition(entity);
            float x = origin.X, y = origin.Y;
            var bounds = VisualBounds(entity, sprite, x, y, out _);
            if (bounds.Right < top.X || bounds.Left > bottom.X || bounds.Bottom < top.Y || bounds.Top > bottom.Y ||
                SpriteLayerEditor.PreviewAboveHighTiles(Document.Project, entity))
                continue;
            var image = sprite.Clip is { } clip ? Images!.SpriteProps.Frame(clip, SpriteTick, Surface) : sprite.Native;
            if (image != null) DrawSpritePicture(g, entity, sprite, image, x, y);
        }
    }

    private protected override void DrawViewport(ViewportGraphics g)
    {
        if (Document == null || Images == null)
            return;
        Images.SelectResources(PreviewCamera ? Preview.Resources : null);
        Surface.UseImageSet(Images, Images.Generation);
        g.TranslateTransform(Offset.X, Offset.Y);
        g.ScaleTransform(Zoom, Zoom);
        var top = World(Point.Empty);
        var bottom = World(new(Width, Height));
        if (!IsBackground && PreviewCamera) DrawBackgroundPreview(g);
        if (Layer != null) DrawLayoutGrids(g, IsBackground ? "BackgroundLayout" : "ForegroundLayout", top, bottom);
        var size = Layer == null ? (Document.Project.Width, Document.Project.Height) : Document.Size(Layer);
        DrawTileMove(g, top, bottom);
        int pw = size.Item1 * 16, ph = size.Item2 * 16;
        using var border = new Pen(Color.LightSlateGray, 1 / Zoom);
        g.DrawRectangle(border, 0, 0, pw, ph);
        if (Grid && Zoom >= 1)
        {
            using var pen = new Pen(Color.FromArgb(35, Color.White), 1 / Zoom);
            for (int x = System.Math.Max(0, top.X / 16 * 16); x <= System.Math.Min(pw, bottom.X); x += 16)
                g.DrawLine(pen, x, System.Math.Max(0, top.Y), x, System.Math.Min(ph, bottom.Y));
            for (int y = System.Math.Max(0, top.Y / 16 * 16); y <= System.Math.Min(ph, bottom.Y); y += 16)
                g.DrawLine(pen, System.Math.Max(0, top.X), y, System.Math.Min(pw, bottom.X), y);
        }
        DrawSceneGrid(g, pw, ph, top, bottom);
        DrawRelationships(g);
        (ProjectEntity Entity, RectangleF Bounds)? selectedPoint = null;
        foreach (var entity in Document.Project.Entities.Where(_ => !IsBackground && ShowEntities))
        {
            var origin = EntityPosition(entity);
            float x = origin.X, y = origin.Y;
            if (IsSplitter(entity) && TriggerBounds) continue; // The directional line is its editor representation.
            var sprite = EntityVisual(entity);
            var bounds = VisualBounds(entity, sprite, x, y, out bool point);
            if (bounds.Right < top.X || bounds.Left > bottom.X || bounds.Bottom < top.Y || bounds.Top > bottom.Y)
                continue;
            // Materialize a GDI crop only once the current pose intersects the viewport.
            var image = sprite.Clip is { } clip ? Images.SpriteProps.Frame(clip, SpriteTick, Surface) : sprite.Native;
            if (image != null && (!PreviewCamera || Layer == null || SpriteLayerEditor.PreviewAboveHighTiles(Document.Project, entity)))
                DrawSpritePicture(g, entity, sprite, image, x, y);
            if (point)
            {
                if (SelectedEntity == entity.Id) selectedPoint = (entity, bounds);
                else DrawPointIcon(g, entity, bounds, selected: IsEntitySelected(entity.Id));
            }
            else if (image == null || IsEntitySelected(entity.Id))
            {
                using var pen = new Pen(IsEntitySelected(entity.Id) ? Color.Yellow : Color.Cyan, 1 / Zoom);
                g.DrawRectangle(pen, bounds.X, bounds.Y, bounds.Width, bounds.Height);
                g.DrawLine(pen, x - 6, y, x + 6, y);
                g.DrawLine(pen, x, y - 6, x, y + 6);
                if (image == null) DrawTriggerIcon(g, entity, bounds);
            }
            if (Zoom >= 1.5f)
            {
                using var font = new Font(Font.FontFamily, 8 / Zoom);
                float left = bounds.Right + (point ? 5 / Zoom : 3);
                if (point) g.DrawString(entity.ClassName, font, Brushes.Black, left + 1 / Zoom, bounds.Top + 1 / Zoom);
                g.DrawString(entity.ClassName, font, Brushes.White, left, bounds.Top);
            }
        }
        // Keep the active marker readable when several points share one location.
        if (selectedPoint is { } active) DrawPointIcon(g, active.Entity, active.Bounds, selected: true);
        if (!IsBackground && Document.Project.Metadata["spawn"] is { } spawn)
        {
            float x = (float) LevelSettingsEditor.Number(spawn["x"]), y = (float) LevelSettingsEditor.Number(spawn["y"]);
            using var pen = new Pen(Color.Lime, 2 / Zoom);
            g.DrawEllipse(pen, x - 6, y - 10, 12, 20);
        }
        if (!IsBackground) DrawCameraOverlay(g);
        DrawPreviewOverlay(g);
        DrawEntityBounds(g);
        var selected = Selection;
        if (!selected.IsEmpty)
        {
            using var pen = new Pen(Color.Yellow, 1 / Zoom);
            g.DrawRectangle(pen, selected.X * 16, selected.Y * 16, selected.Width * 16, selected.Height * 16);
        }
        if (drawing && Tool is MapTool.Line or MapTool.Rectangle)
        {
            using var pen = new Pen(Color.Yellow, 1 / Zoom);
            if (Tool == MapTool.Line)
                g.DrawLine(pen, start.X * 16 + 8, start.Y * 16 + 8, last.X * 16 + 8, last.Y * 16 + 8);
            else
            {
                var r = CellRegion(start, last);
                g.DrawRectangle(pen, r.X * 16, r.Y * 16, r.Width * 16, r.Height * 16);
            }
        }
    }
    private static Rectangle CellRegion(Point a, Point b)
    {
        return new(System.Math.Min(a.X, b.X), System.Math.Min(a.Y, b.Y), System.Math.Abs(a.X - b.X) + 1, System.Math.Abs(a.Y - b.Y) + 1);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();
        if (Document == null || panning)
            return;
        if (GestureInProgress)
        {
            if (e.Button != MouseButtons.Middle) return;
            CancelPointerGesture();
        }
        UpdatePointer(e.Location);
        if (e.Button != MouseButtons.Left || ActiveTool != MapTool.Select || ModifierKeys != Keys.None)
            ResetEntityPick();
        lastDragScreen = screenStart = e.Location;
        start = last = Cell(e.Location);
        if (e.Button == MouseButtons.Middle || ActiveTool == MapTool.Pan || e.Button == MouseButtons.Left && ModifierKeys == Keys.Alt)
        {
            panButton = e.Button;
            initialOffset = Offset;
            Capture = true;
            UpdateToolPresentation();
            return;
        }
        if (e.Button == MouseButtons.Left && Tool == MapTool.CameraPreview)
        {
            if (!IsBackground) { PreviewCamera = true; MovePreview(World(e.Location)); previewDragging = true; Capture = true; }
            return;
        }
        // A tile-only gesture takes precedence even over the selected entity's resize handles.
        if (e.Button == MouseButtons.Left && TileSelectionTool)
        {
            BeginTileMove(start);
            return;
        }
        if (e.Button == MouseButtons.Right)
        {
            if (Layer != null && CanSelectTiles)
            {
                var (w, h) = Document.Size(Layer);
                if (start.X >= 0 && start.Y >= 0 && start.X < w && start.Y < h)
                    Tile = Layer.Cells[start.Y * w + start.X];
            }
            return;
        }
        if (e.Button != MouseButtons.Left)
            return;
        if (TryExtendEntitySelection(e.Location, ModifierKeys)) return;
        if (BeginBoundsResize(e.Location))
        {
            // At low zoom the resize handles can cover the entire entity.
            BeginEntityPick(e.Location);
            return;
        }
        if (IsBackground && Tool is MapTool.Entity or MapTool.Spawn or MapTool.CameraBounds or MapTool.CheckpointSpawn or MapTool.CheckpointCamera) return;
        if (BeginCameraEdit(e.Location))
            return;
        if (Tool == MapTool.Entity)
        {
            PlaceEntity?.Invoke(World(e.Location));
            return;
        }
        if (Tool == MapTool.Spawn)
        {
            SetSpawn?.Invoke(World(e.Location));
            return;
        }
        if (Tool == MapTool.Select)
        {
            var hit = BeginEntityPick(e.Location);
            if (hit == null && SelectionTarget == SelectionTarget.Automatic)
            {
                BeginTileMove(start);
                return;
            }
            ClearTileSelection();
            PickDragTarget(hit);
            if (hit != null)
            {
                oldX = hit.X;
                oldY = hit.Y;
                entityDragDelta = Point.Empty;
            }
            else
            {
                Invalidate();
                return;
            }
        }
        if (Layer?.Locked == true && Tool != MapTool.Select)
        {
            EditError?.Invoke(new InvalidOperationException("The selected layer is locked."));
            return;
        }
        drawing = true;
        Capture = true;
        TryEdit(() => { if (Tool is MapTool.Pencil or MapTool.Erase or MapTool.Terrain) { Document.BeginStroke(); PaintAt(start, start); } else if (Tool == MapTool.Fill && Layer != null) Document.Fill(Layer.Name, start.X, start.Y, Tile); });
        Invalidate();
    }
    private void PaintAt(Point from, Point to)
    {
        if (Document == null || Layer == null)
            return;
        if (Tool == MapTool.Terrain && Terrain.HasValue)
        {
            int steps = System.Math.Max(System.Math.Abs(to.X - from.X), System.Math.Abs(to.Y - from.Y));
            for (int i = 0; i <= steps; i++)
                Document.PaintTerrain(Layer.Name, steps == 0 ? to.X : (int) System.Math.Round(from.X + (to.X - from.X) * i / (double) steps), steps == 0 ? to.Y : (int) System.Math.Round(from.Y + (to.Y - from.Y) * i / (double) steps), Terrain.Value);
        }
        else
            Document.Line(Layer.Name, from.X, from.Y, to.X, to.Y, Tool == MapTool.Erase ? -1 : Tile);
    }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        UpdatePointer(e.Location);
        if (panning) return;
        var cell = Cell(e.Location);
        if (pendingEntityPick != null && !SamePickPoint(screenStart, e.Location)) ResetEntityPick();
        if (MoveBoundsResize(e.Location))
        {
            if (resizedRegion != resizeBounds!.Region) ResetEntityPick();
            return;
        }
        if (UpdateTileMove(e.Location)) return;
        if (previewDragging) { MovePreview(World(e.Location)); return; }
        if (MoveCameraEdit(e.Location))
            return;
        if (!drawing || Document == null)
        {
            UpdateBoundsCursor(e.Location);
            last = cell;
            return;
        }
        if (entityDragDelta.HasValue)
        {
            var delta = EntityDragOffset(screenStart, e.Location);
            entityDragDelta = delta;
            if (!delta.IsEmpty) ResetEntityPick();
        }
        else if (Tool is MapTool.Pencil or MapTool.Erase or MapTool.Terrain)
            TryEdit(() => PaintAt(last, cell));
        last = cell;
        Invalidate();
    }
    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button != (panning ? panButton : MouseButtons.Left)) return;
        UpdatePointer(e.Location);
        // Windows may coalesce mouse moves. Sample a new release location, but
        // keep the preview's grid snap if only the modifier key was released.
        if (e.Button == MouseButtons.Left && e.Location != lastDragScreen)
        {
            if (entityDragDelta.HasValue) entityDragDelta = EntityDragOffset(screenStart, e.Location);
            else if (resizeBounds != null) MoveBoundsResize(e.Location);
        }
        // Releasing capture clears gesture state before the click is published.
        var pick = pendingEntityPick;
        if (EndBoundsResize())
        {
            FinishEntityPick(pick, e);
            if (pick != null) UpdateToolPresentation();
            return;
        }
        if (EndTileMove(e.Location)) return;
        previewDragging = false;
        if (EndCameraEdit())
            return;
        panButton = MouseButtons.None;
        if (drawing && Document != null)
        {
            TryEdit(() =>
            {
                if (entityDragDelta is Point delta && SelectedEntity is Guid id)
                {
                    entityDragDelta = null;
                    if (!delta.IsEmpty)
                    {
                        if (EntitySelectionCount > 1) Document.MoveEntities(SelectedEntityIds, delta.X, delta.Y);
                        else Document.UpdateEntity(id, t => t.MoveTo(oldX + delta.X, oldY + delta.Y), "Move entity");
                    }
                }
                else if (Layer != null && Tool == MapTool.Line)
                    Document.Line(Layer.Name, start.X, start.Y, last.X, last.Y, Tile);
                else if (Layer != null && Tool == MapTool.Rectangle)
                    Document.Rectangle(Layer.Name, start.X, start.Y, last.X, last.Y, Tile);
                Document.EndStroke();
            });
        }
        drawing = false;
        entityDragDelta = null;
        Capture = false;
        FinishEntityPick(pick, e);
        UpdateToolPresentation();
        Invalidate();
    }
    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (!Capture)
        {
            CancelPointerGesture();
        }
    }
    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        pointerScreen = e.Location;
        ZoomAt(e.Location, e.Delta > 0 ? 1.25f : 0.8f);
    }
    private void TryEdit(Action action)
    {
        try
        {
            action();
        }
        catch (Exception error) { Document?.EndStroke(); EditError?.Invoke(error); }
    }
    public void Copy()
    {
        var region = Selection;
        if (Document != null && Layer != null && !region.IsEmpty)
            ClipboardStamp = Document.Copy(Layer.Name, region.X, region.Y, region.Width, region.Height);
    }
    public void Paste()
    {
        if (movingTiles || selectingForMove || !CanSelectTiles || Document == null || Layer == null || ClipboardStamp == null) return;
        var cell = pointerScreen is Point screen ? Cell(screen) : Point.Empty;
        if (ClipToLayer(new(cell.X, cell.Y, ClipboardStamp.Width, ClipboardStamp.Height)).IsEmpty) return;
        TryEdit(() => {
            movablePaste = Document.PasteMovable(Layer.Name, cell.X, cell.Y, ClipboardStamp);
            DeselectEntity();
            Tool = MapTool.Move;
        });
        Invalidate();
    }
    public void Cut() => ClearSelectedTiles(cut: true);
    public void EraseSelection() => ClearSelectedTiles(cut: false);

    private void ClearSelectedTiles(bool cut)
    {
        var region = Selection;
        if (movingTiles || selectingForMove || Document == null || Layer == null || region.IsEmpty) return;
        TryEdit(() =>
        {
            if (Layer.Locked) throw new InvalidOperationException("The selected layer is locked.");
            var stamp = cut ? Document.Copy(Layer.Name, region.X, region.Y, region.Width, region.Height) : null;
            Document.Rectangle(Layer.Name, region.Left, region.Top, region.Right - 1, region.Bottom - 1, -1);
            if (stamp != null) ClipboardStamp = stamp;
        });
    }
    private object? KeyValue(ProjectEntity entity, string name)
    {
        var definition = Document?.Project.EntityClasses.FirstOrDefault(c => c.Name == entity.ClassName);
        var key = definition?.KeyValues.FirstOrDefault(k => k.Name == name);
        return key == null ? null : EntityClassKeyValues.Value(entity, definition!, key);
    }
    private bool Mirrored(ProjectEntity entity)
    {
        return KeyValue(entity, "facing") is string facing ? facing == "Right"
        : entity.Properties.FirstOrDefault(p => p.Key.Equals("Direction", StringComparison.OrdinalIgnoreCase)).Value?.ToString().Contains("RIGHT", StringComparison.OrdinalIgnoreCase) == true;
    }

    private bool Flipped(ProjectEntity entity)
    {
        return KeyValue(entity, "upside_down") is bool upsideDown ? upsideDown : entity.Properties.FirstOrDefault(p => p.Key.Equals("Flipped", StringComparison.OrdinalIgnoreCase)).Value?.GetValue<bool>() == true;
    }

    // Painting, hit tests and connection endpoints must all use the same crop and pivot.
    private readonly record struct ViewSprite(EntitySprites.Image? Native, SpriteAnimationClip? Clip)
    {
        public bool HasImage => Native != null || Clip != null;
    }

    private long SpriteTick => PreviewCamera ? PreviewTick : 0;

    private ViewSprite EntityVisual(ProjectEntity entity)
    {
        if (Images != null && Images.SpriteProps.TryGetClip(entity, Surface, out var clip))
            return new(null, PreviewCamera && clip?.Placement.Hidden == true ? null : clip);
        return new(EntitySprites?.Get(entity, Document!.Project), null);
    }

    private RectangleF SpriteBounds(ProjectEntity entity, float x, float y, CameraRegion local) =>
        new(x + (float)(Mirrored(entity) ? -local.X - local.Width : local.X),
            y + (float)(Flipped(entity) ? -local.Y - local.Height : local.Y), (float)local.Width, (float)local.Height);

    // The clip has already projected the rectangle around its own pivot.
    private static RectangleF PropBounds(float x, float y, CameraRegion local) =>
        new(x + (float)local.X, y + (float)local.Y, (float)local.Width, (float)local.Height);

    private bool FrameVisible(ProjectEntity entity, CameraRegion frame)
    {
        var origin = EntityPosition(entity);
        var bounds = PropBounds(origin.X, origin.Y, frame);
        return bounds.Right * Zoom + Offset.X > 0 && bounds.Left * Zoom + Offset.X < Width &&
            bounds.Bottom * Zoom + Offset.Y > 0 && bounds.Top * Zoom + Offset.Y < Height;
    }

    private RectangleF VisualBounds(ProjectEntity entity, ViewSprite sprite, float x, float y, out bool point)
    {
        point = false;
        if (TriggerBounds && IsSplitter(entity))
        {
            var (a, b, _) = SplitterLine(entity);
            float tolerance = 5 / Zoom;
            return RectangleF.FromLTRB(System.Math.Min(a.X, b.X) - tolerance, System.Math.Min(a.Y, b.Y) - tolerance, System.Math.Max(a.X, b.X) + tolerance, System.Math.Max(a.Y, b.Y) + tolerance);
        }
        if (TriggerBounds && CameraPreview.TriggerBounds(entity) is { } region) return Rect(DragPreview(entity.Id, region));
        if (sprite.Clip is { } clip) return PropBounds(x, y, clip.BoundsAtTick(SpriteTick));
        if (sprite.Native is { } image)
            return SpriteBounds(entity, x, y, new(-image.PivotX, -image.PivotY, image.Bitmap.Width, image.Bitmap.Height));
        point = true;
        float side = IconPixels / Zoom;
        return new(x - side / 2, y - side / 2, side, side);
    }
}
