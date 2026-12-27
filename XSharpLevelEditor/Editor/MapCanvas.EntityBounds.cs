using XSharp.Engine.IO;
using XSharp.LevelEditing;

namespace XSharp.Editor;

internal sealed partial class MapCanvas
{
    internal Func<ProjectEntity, EntityClassSchema?>? EntitySchema;
    private EditableEntityBounds? resizeBounds;
    private CameraRegion resizedRegion;
    private int resizeHandle;
    private Point resizeStart;
    private EditableEntityBounds? SelectedBounds => SelectionTarget != SelectionTarget.Tiles && SelectedEntity.HasValue &&
        Document?.Project.Entities.FirstOrDefault(e => e.Id == SelectedEntity) is { } entity &&
        (TriggerBounds || CameraPreview.TriggerBounds(entity) == null && !IsSplitter(entity))
        ? EditableEntityBounds.Read(entity, EntitySchema?.Invoke(entity)) : null;
    private int BoundsHandle(Point screen, CameraRegion region)
    {
        // Measure where handles are drawn. Flooring the pointer in world space
        // can put a fractional handle entirely out of reach at high zoom.
        float best = float.PositiveInfinity;
        int result = 0;
        foreach (var (point, handle) in Handles(region))
        {
            float dx = screen.X - (Offset.X + point.X * Zoom), dy = screen.Y - (Offset.Y + point.Y * Zoom);
            float distance = dx * dx + dy * dy;
            if (MathF.Abs(dx) > 7 || MathF.Abs(dy) > 7 || distance >= best) continue;
            best = distance;
            result = handle;
        }
        return result;
    }
    private bool BeginBoundsResize(Point screen)
    {
        if (ActiveTool != MapTool.Select || IsBackground || !ShowEntities || SelectedBounds is not { } bounds) return false;
        resizeHandle = BoundsHandle(screen, bounds.Region); if (resizeHandle == 0) return false;
        resizeBounds = bounds; resizedRegion = bounds.Region; resizeStart = screen; Capture = true; Invalidate(); return true;
    }
    private bool MoveBoundsResize(Point screen)
    {
        if (resizeBounds == null) return false;
        var delta = EntityDragOffset(resizeStart, screen);
        var before = resizeBounds.Region;
        double dx = delta.X, dy = delta.Y;
        double left = before.X, right = before.X + before.Width, top = before.Y, bottom = before.Y + before.Height;
        if ((resizeHandle & 1) != 0) left = System.Math.Min(right - 1, left + dx);
        if ((resizeHandle & 2) != 0) right = System.Math.Max(left + 1, right + dx);
        if ((resizeHandle & 4) != 0) top = System.Math.Min(bottom - 1, top + dy);
        if ((resizeHandle & 8) != 0) bottom = System.Math.Max(top + 1, bottom + dy);
        resizedRegion = new(left, top, right - left, bottom - top); Invalidate(); return true;
    }
    private void UpdateBoundsCursor(Point screen)
    {
        if (ActiveTool != MapTool.Select) return;
        int handle = !IsBackground && ShowEntities && SelectedBounds is { } bounds ? BoundsHandle(screen, bounds.Region) : 0;
        Cursor = handle switch { 5 or 10 => Cursors.SizeNWSE, 6 or 9 => Cursors.SizeNESW, 1 or 2 => Cursors.SizeWE, 4 or 8 => Cursors.SizeNS, _ => Cursors.Default };
    }
    private bool EndBoundsResize()
    {
        if (resizeBounds == null) return false;
        var bounds = resizeBounds; resizeBounds = null;
        if (Document != null && SelectedEntity is Guid id && bounds.Region != resizedRegion) TryEdit(() => bounds.Write(Document, id, resizedRegion));
        Capture = false; UpdateToolPresentation(); Invalidate(); return true;
    }
    private void DrawEntityBounds(ViewportGraphics graphics)
    {
        if (ActiveTool != MapTool.Select || IsBackground || !ShowEntities || SelectedBounds is not { } bounds) return;
        var region = resizeBounds == null ? DragPreview(SelectedEntity!.Value, bounds.Region) : resizedRegion;
        using var pen = new Pen(Color.Orange, 1.5f / Zoom); var r = Rect(region);
        graphics.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);
        foreach (var (point, _) in Handles(region)) graphics.FillRectangle(Brushes.Orange, point.X - 3 / Zoom, point.Y - 3 / Zoom, 6 / Zoom, 6 / Zoom);
    }
}
