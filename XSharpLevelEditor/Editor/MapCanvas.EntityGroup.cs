using XSharp.LevelEditing;

namespace XSharp.Editor;

internal sealed partial class MapCanvas
{
    // The inspector and output grid still have one active entity. Companions
    // participate in map commands only, and never become a persisted group.
    private readonly HashSet<Guid> companions = [];
    internal int EntitySelectionCount => SelectedEntity.HasValue ? companions.Count + 1 : 0;
    internal Guid[] SelectedEntityIds => SelectedEntity is Guid id ? [.. companions, id] : [];
    private bool IsEntitySelected(Guid id) => SelectedEntity == id || companions.Contains(id);

    internal void SelectEntities(Guid[] ids)
    {
        ClearTileSelection();
        Guid? active = ids.Length == 0 ? null : ids[^1];
        // Publishing synchronizes the existing single-selection inspector, which
        // also assigns SelectedEntity. Install the companion set after that echo.
        PublishEntityPick(active);
        if (active == SelectedEntity)
            for (int i = 0; i < ids.Length - 1; i++) companions.Add(ids[i]);
        UpdateToolPresentation();
        Invalidate();
    }

    internal bool TryExtendEntitySelection(Point screen, Keys modifiers)
    {
        if (modifiers != Keys.Shift || ActiveTool != MapTool.Select || !CanSelectEntities) return false;
        var hits = EntitiesAt(screen, out _);
        if (hits.Count == 0) return false;

        // Collect unselected members of a stack from front to back. Once all
        // are included, toggle the active marker or the topmost hit.
        var hit = hits.LastOrDefault(e => !IsEntitySelected(e.Id)) ??
            hits.FirstOrDefault(e => e.Id == SelectedEntity) ?? hits[^1];
        ResetEntityPick();
        var ids = SelectedEntityIds.ToList();
        if (!ids.Remove(hit.Id)) ids.Add(hit.Id);
        SelectEntities(ids.ToArray());
        return true;
    }

    private void PickDragTarget(ProjectEntity? hit)
    {
        if (hit != null && companions.Count != 0 && IsEntitySelected(hit.Id))
        {
            if (hit.Id != SelectedEntity)
                SelectEntities(SelectedEntityIds.Where(id => id != hit.Id).Append(hit.Id).ToArray());
        }
        else if (pendingEntityPick?.ChangesOnRelease != true)
            PublishEntityPick(hit?.Id);
    }

    private void PruneEntitySelection()
    {
        if (selectedEntity is not Guid active || Document == null) return;
        // Undoing a single duplicate must not seed a new Shift selection with
        // an ID that has already left the document.
        if (companions.Count == 0)
        {
            if (!Document.Project.Entities.Any(e => e.Id == active)) selectedEntity = null;
            return;
        }
        var live = Document.Project.Entities.Select(e => e.Id).ToHashSet();
        bool changed = companions.RemoveWhere(id => !live.Contains(id)) != 0;
        if (!live.Contains(active))
        {
            selectedEntity = Document.Project.Entities.LastOrDefault(e => companions.Contains(e.Id))?.Id;
            if (selectedEntity is Guid fallback) companions.Remove(fallback);
            changed = true;
        }
        // DocumentChanged queues the inspector refresh after the active edit.
        if (changed) UpdateToolPresentation();
    }
}
