using XSharp.LevelEditing;

namespace XSharp.Editor;

internal sealed partial class MapCanvas
{
    // A second press can still be the start of a drag on the item we just picked.
    // Only advance through the stack when the button is released without dragging.
    private sealed record EntityPick(Point Anchor, Guid[] Order, int Pressed, int Released)
    {
        public bool ChangesOnRelease => Pressed != Released;
        public Guid Result => Order[Released];
    }

    private EntityPick? lastEntityPick, pendingEntityPick;
    private Point lastDragScreen;
    internal (int Index, int Count)? OverlapPosition =>
        lastEntityPick is { } pick && pick.Result == SelectedEntity
            ? (pick.Order.Length - pick.Released, pick.Order.Length) : null;

    private void ResetEntityPick()
    {
        bool hadStack = lastEntityPick != null;
        lastEntityPick = pendingEntityPick = null;
        if (hadStack) ActiveToolChanged?.Invoke();
    }

    private bool CycleEntityPick(Keys key)
    {
        if (key is not (Keys.PageDown or Keys.PageUp) || lastEntityPick is not { } pick ||
            pick.Result != SelectedEntity || Document == null || ActiveTool != MapTool.Select ||
            !CanSelectEntities || Capture || drawing)
            return false;

        // The drawing order is back to front. PgDn follows the same order as a click.
        int next = (pick.Released + pick.Order.Length + (key == Keys.PageDown ? -1 : 1)) % pick.Order.Length;
        if (!Document.Project.Entities.Any(entity => entity.Id == pick.Order[next]))
        {
            ResetEntityPick();
            return false;
        }
        lastEntityPick = pick with { Pressed = next, Released = next };
        PublishEntityPick(pick.Order[next]);
        UpdateToolPresentation();
        Invalidate();
        return true;
    }

    private void SetPickVisibility(ref bool flag, bool value)
    {
        if (flag == value) return;
        flag = value;
        if (entityDragDelta.HasValue || resizeBounds != null) CancelPointerGesture();
        else
        {
            ResetEntityPick();
            UpdateToolPresentation();
            Invalidate();
        }
    }

    private static bool SamePickPoint(Point a, Point b) =>
        System.Math.Abs(a.X - b.X) <= 3 && System.Math.Abs(a.Y - b.Y) <= 3;

    // Keep the snapped offset separate from the viewport's single-precision preview.
    // Moving a marker must preserve the authored subpixel part of both coordinates.
    private PointF EntityPosition(ProjectEntity entity)
    {
        var delta = entityDragDelta is Point move && IsEntitySelected(entity.Id) ? move : Point.Empty;
        return new((float)(entity.X + delta.X), (float)(entity.Y + delta.Y));
    }

    private Point EntityDragOffset(Point origin, Point screen)
    {
        lastDragScreen = screen;
        // At overview zoom even one pixel of click jitter may span a grid step.
        if ((pendingEntityPick != null || EntitySelectionCount > 1) &&
            ModifierKeys == Keys.None && SamePickPoint(origin, screen)) return Point.Empty;
        int snap = ModifierKeys == Keys.Control ? 1 : 8;
        int Units(int pixels) => (int)System.Math.Round(pixels / (double)Zoom / snap) * snap;
        return new(Units(screen.X - origin.X), Units(screen.Y - origin.Y));
    }

    private List<ProjectEntity> EntitiesAt(Point screen, out int activeMarker)
    {
        activeMarker = -1;
        if (Document == null || !CanSelectEntities) return [];

        // Flooring world coordinates can shift a fractional hit edge by almost 16 screen pixels.
        var world = new PointF((screen.X - Offset.X) / Zoom, (screen.Y - Offset.Y) / Zoom);
        var project = Document.Project;
        var hits = new List<ProjectEntity>();
        foreach (var entity in project.Entities)
        {
            var bounds = VisualBounds(entity, EntityVisual(entity), (float)entity.X, (float)entity.Y, out bool point);
            if (!bounds.Contains(world)) continue;
            if (point && entity.Id == SelectedEntity) activeMarker = hits.Count;
            hits.Add(entity);
        }
        return hits;
    }

    private ProjectEntity? BeginEntityPick(Point screen)
    {
        var previous = lastEntityPick;
        ResetEntityPick();
        var hits = EntitiesAt(screen, out int activeMarker);
        if (hits.Count < 2 || ActiveTool != MapTool.Select || ModifierKeys != Keys.None)
            return activeMarker >= 0 && ModifierKeys == Keys.Control ? hits[activeMarker] : hits.LastOrDefault();

        int top = hits.Count - 1;
        var order = hits.Select(entity => entity.Id).ToArray();
        if (previous != null && previous.Result == SelectedEntity && SamePickPoint(previous.Anchor, screen)
            && previous.Order.SequenceEqual(order))
        {
            int current = previous.Released;
            pendingEntityPick = new(previous.Anchor, order, current, current == 0 ? top : current - 1);
        }
        else
        {
            // The selected handle may belong to an entity behind the front item.
            int first = resizeBounds != null && SelectedEntity is Guid id ? Array.IndexOf(order, id) : top;
            if (first < 0) return null;
            // The selected point is painted last, including after an outline
            // reveal. Drag that visible icon, but keep normal click order on release.
            int pressed = resizeBounds == null && activeMarker >= 0 ? activeMarker : first;
            pendingEntityPick = new(screen, order, pressed, first);
        }

        return hits[pendingEntityPick.Pressed];
    }

    private void PublishEntityPick(Guid? id)
    {
        SelectedEntity = id;
        EntitySelected?.Invoke(id);
    }

    private void FinishEntityPick(EntityPick? pick, MouseEventArgs e)
    {
        ResetEntityPick();
        if (pick == null || e.Button != MouseButtons.Left || ModifierKeys != Keys.None ||
            ActiveTool != MapTool.Select || !CanSelectEntities || !SamePickPoint(screenStart, e.Location))
            return;
        if (SelectedEntity != pick.Order[pick.Pressed] ||
            Document?.Project.Entities.Any(entity => entity.Id == pick.Result) != true)
            return;

        lastEntityPick = pick;
        if (pick.ChangesOnRelease) PublishEntityPick(pick.Result);
    }
}
