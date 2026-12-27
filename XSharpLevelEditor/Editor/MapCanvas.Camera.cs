using System.Text.Json.Nodes;
using XSharp.LevelEditing;

namespace XSharp.Editor;

internal sealed partial class MapCanvas
{
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal int? SelectedCheckpoint
    {
        get => selectedCheckpoint;
        set
        {
            if (selectedCheckpoint == value) return;
            selectedCheckpoint = value;
            if (value.HasValue) ResetPreview();
        }
    }
    private int? selectedCheckpoint;
    private CameraRegion? cameraDrag;
    private CameraRegion cameraBefore;
    private Point cameraStart;
    private int cameraHandle;
    internal void FitCameraRegion()
    {
        if (CurrentCameraRegion() is not CameraRegion region)
            return;
        Zoom = (float) System.Math.Clamp(System.Math.Min((Width - 48) / region.Width, (Height - 48) / region.Height), 0.125, 16);
        CenterAt(region.X + region.Width / 2, region.Y + region.Height / 2);
    }
    private CameraRegion? CurrentCameraRegion()
    {
        if (Document == null)
            return null;
        if (SelectedCheckpoint is int cp && cp >= 0 && cp < Document.Project.Checkpoints.Count)
            return LevelSettingsEditor.Bounds(Document.Project.Checkpoints[cp]!["boundingBox"]);
        if (Document.Project.Entities.FirstOrDefault(e => e.Id == SelectedEntity && e.ClassName == "trigger_camera_lock") is { } entity)
            return Preview.SelectedLock(Document.Project, entity);
        return null;
    }
    private static RectangleF Rect(CameraRegion r)
    {
        return new((float) r.X, (float) r.Y, (float) r.Width, (float) r.Height);
    }

    private IEnumerable<(PointF Point, int Handle)> Handles(CameraRegion r)
    {
        double right = r.X + r.Width, bottom = r.Y + r.Height, cx = r.X + r.Width / 2, cy = r.Y + r.Height / 2;
        return new[] { (new PointF((float)r.X, (float)r.Y), 5), (new PointF((float)cx, (float)r.Y), 4), (new PointF((float)right, (float)r.Y), 6),
            (new PointF((float)r.X, (float)cy), 1), (new PointF((float)right, (float)cy), 2), (new PointF((float)r.X, (float)bottom), 9),
            (new PointF((float)cx, (float)bottom), 8), (new PointF((float)right, (float)bottom), 10) };
    }
    private void DrawCameraOverlay(ViewportGraphics graphics)
    {
        if (Document == null)
            return;
        bool showRegions = ShowEntities && TriggerBounds;
        if (!showRegions && !SelectedCheckpoint.HasValue && Tool != MapTool.CameraBounds) return;
        if (showRegions)
            foreach (var entity in Document.Project.Entities)
                if (IsSplitter(entity)) DrawSplitter(graphics, entity);
                else if (CameraPreview.TriggerBounds(entity) is { } trigger)
                {
                    trigger = DragPreview(entity.Id, trigger);
                    using var triggerPen = new Pen(IsEntitySelected(entity.Id) ? Color.Orange : Color.Cyan, 1 / Zoom);
                    triggerPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    graphics.DrawRectangle(triggerPen, Rect(trigger).X, Rect(trigger).Y, Rect(trigger).Width, Rect(trigger).Height);
                }
        var region = cameraDrag ?? CurrentCameraRegion();
        var selectedLock = showRegions || Tool == MapTool.CameraBounds
            ? Document.Project.Entities.FirstOrDefault(e => e.Id == SelectedEntity && e.ClassName == "trigger_camera_lock") : null;
        if (selectedLock != null)
        {
            var limits = Preview.SelectedLock(Document.Project, selectedLock);
            using var limitPen = new Pen(Color.Yellow, 2 / Zoom);
            graphics.DrawRectangle(limitPen, Rect(limits).X, Rect(limits).Y, (float)limits.Width, (float)limits.Height);
            if (Tool != MapTool.CameraBounds) region = null;
        }
        if (region is CameraRegion box)
        {
            using var fill = new SolidBrush(Color.FromArgb(25, Color.Yellow));
            using var pen = new Pen(Color.Yellow, 2 / Zoom);
            graphics.FillRectangle(fill, Rect(box));
            graphics.DrawRectangle(pen, (float) box.X, (float) box.Y, (float) box.Width, (float) box.Height);
            if (Tool == MapTool.CameraBounds)
                foreach (var (p, _) in Handles(box))
                    graphics.FillRectangle(Brushes.White, p.X - 3 / Zoom, p.Y - 3 / Zoom, 6 / Zoom, 6 / Zoom);
        }
        if (SelectedCheckpoint is int cp && cp >= 0 && cp < Document.Project.Checkpoints.Count)
        {
            var checkpoint = Document.Project.Checkpoints[cp]!;
            void Point(string key, Color color, bool view)
            {
                double x = LevelSettingsEditor.Number(checkpoint[key]?["x"]), y = LevelSettingsEditor.Number(checkpoint[key]?["y"]);
                using var pen = new Pen(color, 2 / Zoom);
                graphics.DrawLine(pen, (float) x - 8, (float) y, (float) x + 8, (float) y);
                graphics.DrawLine(pen, (float) x, (float) y - 8, (float) x, (float) y + 8);
                if (view)
                {
                    pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    graphics.DrawRectangle(pen, (float) x, (float) y, 256, 224);
                }
            }
            Point("spawn", Color.Lime, false);
            Point("camera", Color.Gold, true);
        }
        else if (selectedLock?.Properties["extensions"] is JsonArray points)
            foreach (var point in points)
            {
                var trigger = CameraPreview.TriggerBounds(selectedLock) ?? new CameraRegion(selectedLock.X, selectedLock.Y, 0, 0);
                float x = (float)(trigger.X + trigger.Width / 2 + LevelSettingsEditor.Number(point?["x"])), y = (float)(trigger.Y + trigger.Height / 2 + LevelSettingsEditor.Number(point?["y"]));
                using var pen = new Pen(Color.Violet, 1 / Zoom);
                graphics.DrawEllipse(pen, x - 4, y - 4, 8, 8);
            }
    }
    private bool BeginCameraEdit(Point screen)
    {
        if (Tool is not (MapTool.CameraBounds or MapTool.CheckpointSpawn or MapTool.CheckpointCamera))
            return false;
        if (Document == null)
            return true;
        if (Tool is MapTool.CheckpointSpawn or MapTool.CheckpointCamera)
        {
            if (SelectedCheckpoint is not int checkpoint)
            {
                EditError?.Invoke(new InvalidOperationException("Select a checkpoint in Level settings first."));
                return true;
            }
            var point = Snap(World(screen));
            TryEdit(() => LevelSettingsEditor.SetPoint(Document, checkpoint, Tool == MapTool.CheckpointSpawn ? "spawn" : "camera", point.X, point.Y));
            Invalidate();
            return true;
        }
        if (CurrentCameraRegion() is not CameraRegion region)
        {
            EditError?.Invoke(new InvalidOperationException("Select a checkpoint or camera lock region first."));
            return true;
        }
        cameraBefore = region;
        cameraStart = Snap(World(screen));
        cameraHandle = 0;
        var world = World(screen);
        double tolerance = 7 / Zoom;
        foreach (var (p, handle) in Handles(region))
            if (System.Math.Abs(p.X - world.X) <= tolerance && System.Math.Abs(p.Y - world.Y) <= tolerance)
            {
                cameraHandle = handle;
                break;
            }
        if (cameraHandle == 0)
            cameraHandle = Rect(region).Contains(world) ? 16 : 32;
        cameraDrag = cameraHandle == 32 ? new(cameraStart.X, cameraStart.Y, 1, 1) : region;
        Capture = true;
        Invalidate();
        return true;
    }
    private Point Snap(Point world)
    {
        int step = (ModifierKeys & Keys.Control) != 0 ? 1 : 8;
        return new((int) System.Math.Round(world.X / (double) step) * step, (int) System.Math.Round(world.Y / (double) step) * step);
    }
    private bool MoveCameraEdit(Point screen)
    {
        if (!cameraDrag.HasValue)
            return false;
        var point = Snap(World(screen));
        double dx = point.X - cameraStart.X, dy = point.Y - cameraStart.Y;
        double left = cameraBefore.X, top = cameraBefore.Y, right = left + cameraBefore.Width, bottom = top + cameraBefore.Height;
        if (cameraHandle == 16)
            cameraDrag = cameraBefore with
            {
                X = left + dx,
                Y = top + dy
            };
        else if (cameraHandle == 32)
            cameraDrag = new(System.Math.Min(cameraStart.X, point.X), System.Math.Min(cameraStart.Y, point.Y), System.Math.Max(Preview.Width, System.Math.Abs(dx)), System.Math.Max(Preview.Height, System.Math.Abs(dy)));
        else
        {
            if ((cameraHandle & 1) != 0)
                left = System.Math.Min(right - Preview.Width, left + dx);
            if ((cameraHandle & 2) != 0)
                right = System.Math.Max(left + Preview.Width, right + dx);
            if ((cameraHandle & 4) != 0)
                top = System.Math.Min(bottom - Preview.Height, top + dy);
            if ((cameraHandle & 8) != 0)
                bottom = System.Math.Max(top + Preview.Height, bottom + dy);
            cameraDrag = new(left, top, right - left, bottom - top);
        }
        Cursor = Cursors.SizeAll;
        Invalidate();
        return true;
    }
    private bool EndCameraEdit()
    {
        if (cameraDrag is not CameraRegion region)
            return false;
        cameraDrag = null;
        if (Document != null && region != cameraBefore)
            TryEdit(() => {
                region = LevelSettingsEditor.MinimumCameraBounds(region, Preview.Width, Preview.Height);
                if (SelectedCheckpoint.HasValue) LevelSettingsEditor.SetBounds(Document, SelectedCheckpoint, null, region);
                else if (SelectedEntity is Guid trigger) LevelSettingsEditor.SetCameraLimits(Document, trigger, region, Preview.Width, Preview.Height);
            });
        Capture = false;
        Cursor = Cursors.Default;
        Invalidate();
        return true;
    }
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (CycleEntityPick(keyData)) return true;
        if (keyData == Keys.Escape && CancelPendingSelectionGesture()) return true;
        if (keyData == Keys.Escape && ActiveTool == MapTool.Select && EntitySelectionCount > 1)
        {
            DeselectEntity();
            return true;
        }
        if (keyData == Keys.Escape && cameraDrag.HasValue)
        {
            cameraDrag = null;
            Capture = false;
            Cursor = Cursors.Default;
            Invalidate();
            return true;
        }
        if (keyData == Keys.Escape && !drawing && !panning && (ActiveTool is MapTool.Select or MapTool.Move) && !Selection.IsEmpty)
        {
            ClearTileSelection();
            Invalidate();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}
