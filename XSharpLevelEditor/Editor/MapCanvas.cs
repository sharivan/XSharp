using System.Drawing.Drawing2D;
using XSharp.LevelEditing;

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
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal Guid? SelectedEntity
    {
        get; set;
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
    public Rectangle Selection
    {
        get; private set;
    }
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
    private bool drawing, panning;
    private PointF? dragEntity;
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
        Offset = new(Width / 2f - (float) x * Zoom, Height / 2f - (float) y * Zoom);
        Invalidate();
    }
    public void ViewAt(double x, double y)
    {
        Offset = new(24 - (float) x * Zoom, 24 - (float) y * Zoom);
        Invalidate();
    }
    public void ZoomAt(Point screen, float factor)
    {
        float next = System.Math.Clamp(Zoom * factor, 0.125f, 16f);
        var w = new PointF((screen.X - Offset.X) / Zoom, (screen.Y - Offset.Y) / Zoom);
        Zoom = next;
        Offset = new(screen.X - w.X * Zoom, screen.Y - w.Y * Zoom);
        Invalidate();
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
        DrawTileMove(g);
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
        foreach (var entity in Document.Project.Entities.Where(_ => !IsBackground && ShowEntities))
        {
            float x = (float) entity.X, y = (float) entity.Y;
            if (dragEntity.HasValue && SelectedEntity == entity.Id)
            {
                x = dragEntity.Value.X;
                y = dragEntity.Value.Y;
            }
            if (IsSplitter(entity) && TriggerBounds) continue; // The directional line is its editor representation.
            var image = EntitySprites?.Get(entity, Document.Project);
            var bounds = EntityBounds(entity, image, x, y);
            if (bounds.Right < top.X || bounds.Left > bottom.X || bounds.Bottom < top.Y || bounds.Top > bottom.Y)
                continue;
            if (image != null)
            {
                var state = g.Save();
                g.TranslateTransform(x, y);
                g.ScaleTransform(Mirrored(entity) ? -1 : 1, Flipped(entity) ? -1 : 1);
                g.DrawImage(image.Bitmap, (float) -image.PivotX, (float) -image.PivotY, image.Bitmap.Width, image.Bitmap.Height);
                g.Restore(state);
            }
            using var pen = new Pen(SelectedEntity == entity.Id ? Color.Yellow : Color.Cyan, 1 / Zoom);
            if (image == null || SelectedEntity == entity.Id)
            {
                g.DrawRectangle(pen, bounds.X, bounds.Y, bounds.Width, bounds.Height);
                g.DrawLine(pen, x - 6, y, x + 6, y);
                g.DrawLine(pen, x, y - 6, x, y + 6);
            }
            if (Zoom >= 1.5f)
            {
                using var font = new Font(Font.FontFamily, 8 / Zoom);
                g.DrawString(entity.ClassName, font, Brushes.White, bounds.Right + 3, bounds.Top);
            }
        }
        if (!IsBackground && Document.Project.Metadata["spawn"] is { } spawn)
        {
            float x = (float) LevelSettingsEditor.Number(spawn["x"]), y = (float) LevelSettingsEditor.Number(spawn["y"]);
            using var pen = new Pen(Color.Lime, 2 / Zoom);
            g.DrawEllipse(pen, x - 6, y - 10, 12, 20);
        }
        if (!IsBackground) DrawCameraOverlay(g);
        DrawPreviewOverlay(g);
        DrawEntityBounds(g);
        if (!Selection.IsEmpty)
        {
            using var pen = new Pen(Color.Yellow, 1 / Zoom);
            g.DrawRectangle(pen, Selection.X * 16, Selection.Y * 16, Selection.Width * 16, Selection.Height * 16);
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
        if (Document == null)
            return;
        screenStart = e.Location;
        start = last = Cell(e.Location);
        if (e.Button == MouseButtons.Middle || ActiveTool == MapTool.Pan || e.Button == MouseButtons.Left && ModifierKeys == Keys.Alt)
        {
            panning = true;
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
        if (e.Button == MouseButtons.Left && ActiveTool == MapTool.Move && BeginTileMove(e.Location, allowSelection: true)) return;
        if (e.Button == MouseButtons.Right)
        {
            if (Layer != null)
            {
                var (w, h) = Document.Size(Layer);
                if (start.X >= 0 && start.Y >= 0 && start.X < w && start.Y < h)
                    Tile = Layer.Cells[start.Y * w + start.X];
            }
            return;
        }
        if (e.Button != MouseButtons.Left)
            return;
        if (BeginBoundsResize(e.Location)) return;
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
            var world = World(e.Location);
            var hit = IsBackground || !ShowEntities ? null : Document.Project.Entities.LastOrDefault(t => EntityBounds(t, EntitySprites?.Get(t, Document.Project), (float) t.X, (float) t.Y).Contains(world));
            if (hit == null && BeginTileMove(e.Location, allowSelection: false)) return;
            SelectedEntity = hit?.Id;
            EntitySelected?.Invoke(hit?.Id);
            if (hit != null)
            {
                oldX = hit.X;
                oldY = hit.Y;
                dragEntity = new((float) hit.X, (float) hit.Y);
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
        var cell = Cell(e.Location);
        PositionChanged?.Invoke(World(e.Location));
        if (MoveBoundsResize(e.Location)) return;
        if (UpdateTileMove(e.Location)) return;
        if (previewDragging) { MovePreview(World(e.Location)); return; }
        if (MoveCameraEdit(e.Location))
            return;
        if (panning)
        {
            Offset = new(initialOffset.X + e.X - screenStart.X, initialOffset.Y + e.Y - screenStart.Y);
            Invalidate();
            return;
        }
        if (!drawing || Document == null)
        {
            UpdateBoundsCursor(e.Location);
            last = cell;
            return;
        }
        if (dragEntity.HasValue)
        {
            int snap = ModifierKeys == Keys.Control ? 1 : 8;
            dragEntity = new((float) (oldX + System.Math.Round((e.X - screenStart.X) / Zoom / snap) * snap), (float) (oldY + System.Math.Round((e.Y - screenStart.Y) / Zoom / snap) * snap));
        }
        else if (Tool == MapTool.Select)
            Selection = CellRegion(start, cell);
        else if (Tool is MapTool.Pencil or MapTool.Erase or MapTool.Terrain)
            TryEdit(() => PaintAt(last, cell));
        last = cell;
        Invalidate();
    }
    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (EndBoundsResize()) return;
        if (EndTileMove()) return;
        previewDragging = false;
        if (EndCameraEdit())
            return;
        panning = false;
        if (drawing && Document != null)
        {
            TryEdit(() =>
            {
                if (dragEntity.HasValue && SelectedEntity.HasValue)
                {
                    var p = dragEntity.Value;
                    if (p.X != oldX || p.Y != oldY)
                        Document.UpdateEntity(SelectedEntity.Value, t => t.MoveTo(p.X, p.Y), "Move entity");
                }
                else if (Layer != null && Tool == MapTool.Line)
                    Document.Line(Layer.Name, start.X, start.Y, last.X, last.Y, Tile);
                else if (Layer != null && Tool == MapTool.Rectangle)
                    Document.Rectangle(Layer.Name, start.X, start.Y, last.X, last.Y, Tile);
                Document.EndStroke();
            });
        }
        drawing = false;
        dragEntity = null;
        Capture = false;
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
        if (Document != null && Layer != null && !Selection.IsEmpty)
            ClipboardStamp = Document.Copy(Layer.Name, Selection.X, Selection.Y, Selection.Width, Selection.Height);
    }
    public void Paste()
    {
        if (Document == null || Layer == null || ClipboardStamp == null) return;
        var size = Document.Size(Layer);
        var region = Rectangle.Intersect(new(last.X, last.Y, ClipboardStamp.Width, ClipboardStamp.Height), new(0, 0, size.Width, size.Height));
        if (region.IsEmpty) return;
        TryEdit(() => {
            movablePaste = Document.PasteMovable(Layer.Name, last.X, last.Y, ClipboardStamp);
            Selection = region; SelectedEntity = null; EntitySelected?.Invoke(null);
            Tool = MapTool.Move;
        });
        Invalidate();
    }
    public void EraseSelection()
    {
        if (Document != null && Layer != null && !Selection.IsEmpty)
            TryEdit(() => Document.Rectangle(Layer.Name, Selection.Left, Selection.Top, Selection.Right - 1, Selection.Bottom - 1, -1));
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

    private RectangleF EntityBounds(ProjectEntity entity, EntitySprites.Image? image, float x, float y)
    {
        if (TriggerBounds && IsSplitter(entity))
        {
            var (a, b, _) = SplitterLine(entity);
            float tolerance = 5 / Zoom;
            return RectangleF.FromLTRB(System.Math.Min(a.X, b.X) - tolerance, System.Math.Min(a.Y, b.Y) - tolerance, System.Math.Max(a.X, b.X) + tolerance, System.Math.Max(a.Y, b.Y) + tolerance);
        }
        if (TriggerBounds && CameraPreview.TriggerBounds(entity) is { } region) return Rect(DragPreview(entity.Id, region));
        return image == null ? new(x - 8, y - 8, 16, 16) : new(x - (float) (Mirrored(entity) ? image.Bitmap.Width - image.PivotX : image.PivotX),
                y - (float) (Flipped(entity) ? image.Bitmap.Height - image.PivotY : image.PivotY), image.Bitmap.Width, image.Bitmap.Height);
    }
}
