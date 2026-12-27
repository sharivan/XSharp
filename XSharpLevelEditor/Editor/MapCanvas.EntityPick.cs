using XSharp.LevelEditing;

namespace XSharp.Editor;

internal sealed partial class MapCanvas
{
    // A second press can still be the start of a drag on the item we just picked.
    // Only advance through the stack when the button is released without dragging.
    private sealed record EntityPick(Point Anchor, Guid[] Order, int Pressed, int Released)
    {
        public bool IsRepeat => Pressed != Released;
        public Guid Result => Order[Released];
    }

    private EntityPick? lastEntityPick, pendingEntityPick;
    private void ResetEntityPick() => lastEntityPick = pendingEntityPick = null;

    private static bool SamePickPoint(Point a, Point b) =>
        System.Math.Abs(a.X - b.X) <= 3 && System.Math.Abs(a.Y - b.Y) <= 3;

    // Preview coordinates are floats. Rounding a fractional project coordinate to
    // the preview's precision on mouse-down must not turn a click into an edit.
    private bool EntityDragMoved => dragEntity is { } p && (p.X != (float)oldX || p.Y != (float)oldY);

    private ProjectEntity? BeginEntityPick(Point screen)
    {
        var previous = lastEntityPick;
        ResetEntityPick();
        if (Document == null || IsBackground || !ShowEntities) return null;

        // Flooring world coordinates can shift a fractional hit edge by almost 16 screen pixels.
        var world = new PointF((screen.X - Offset.X) / Zoom, (screen.Y - Offset.Y) / Zoom);
        var project = Document.Project;
        var hits = project.Entities.Where(entity =>
            EntityBounds(entity, EntitySprites?.Get(entity, project), (float)entity.X, (float)entity.Y).Contains(world)).ToArray();
        if (hits.Length < 2 || ActiveTool != MapTool.Select || ModifierKeys != Keys.None)
            return hits.LastOrDefault();

        int top = hits.Length - 1;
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
            pendingEntityPick = new(screen, order, first, first);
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
            ActiveTool != MapTool.Select || IsBackground || !ShowEntities || !SamePickPoint(screenStart, e.Location))
            return;
        if (SelectedEntity != pick.Order[pick.Pressed] ||
            Document?.Project.Entities.Any(entity => entity.Id == pick.Result) != true)
            return;

        lastEntityPick = pick;
        if (pick.IsRepeat) PublishEntityPick(pick.Result);
    }
}
