using System.Text.Json.Nodes;

namespace XSharp.LevelEditing;

public sealed partial class MapDocument
{
    // Capture only the affected placements. Input order identifies the active
    // pick, while document order controls painting, hit testing and undo.
    private (int[] Indices, ProjectEntity[] Entities) SelectionRows(IReadOnlyCollection<Guid> ids)
    {
        var selected = ids.ToHashSet();
        if (selected.Count == 0 || selected.Count != ids.Count)
            throw new ArgumentException("Select one or more distinct entities.", nameof(ids));
        int[] indices = Enumerable.Range(0, Project.Entities.Count)
            .Where(i => selected.Contains(Project.Entities[i].Id)).ToArray();
        if (indices.Length != selected.Count)
            throw new InvalidOperationException("The selection includes an entity that no longer exists.");
        return (indices, LevelProject.Clone(indices.Select(i => Project.Entities[i]).ToArray()));
    }

    /// <summary>Translate the selection and its world-space volumes in one undo step.</summary>
    public void MoveEntities(IReadOnlyCollection<Guid> ids, int dx, int dy)
    {
        var (indices, before) = SelectionRows(ids);
        if (dx == 0 && dy == 0) return;
        var after = LevelProject.Clone(before);
        var proposed = Project.Entities.ToArray();
        for (int i = 0; i < indices.Length; i++)
        {
            var entity = after[i];
            entity.MoveTo(entity.X + dx, entity.Y + dy);
            proposed[indices[i]] = entity;
        }
        LevelProject.ValidateEntities(proposed, Project.EntityClasses);
        void Apply(ProjectEntity[] snapshot)
        {
            var replacements = LevelProject.Clone(snapshot);
            for (int i = 0; i < indices.Length; i++) Project.Entities[indices[i]] = replacements[i];
        }
        Edit("Move entities", () => Apply(before), () => Apply(after));
    }

    /// <summary>Remove a selection and retain its original positions in the draw order.</summary>
    public void RemoveEntities(IReadOnlyCollection<Guid> ids)
    {
        var (indices, before) = SelectionRows(ids);
        void Remove()
        {
            for (int i = indices.Length - 1; i >= 0; i--) Project.Entities.RemoveAt(indices[i]);
        }
        void Restore()
        {
            var restored = LevelProject.Clone(before);
            for (int i = 0; i < indices.Length; i++) Project.Entities.Insert(indices[i], restored[i]);
        }
        Edit("Delete entities", Restore, Remove);
    }

    /// <summary>Place the last pick at (x, y) and return the new IDs in the original pick order.</summary>
    public Guid[] DuplicateEntities(IReadOnlyList<Guid> ids, double x, double y)
    {
        var (_, copies) = SelectionRows(ids);
        var anchor = copies.Single(e => e.Id == ids[^1]);
        double originX = anchor.X, originY = anchor.Y;
        var keys = copies.ToDictionary(e => e.Id, _ => Guid.NewGuid());
        var result = ids.Select(id => keys[id]).ToArray();
        foreach (var copy in copies)
        {
            copy.MoveTo(x + (copy.X - originX), y + (copy.Y - originY));
            copy.Id = keys[copy.Id];
            RebindSelectionLinks(copy, keys);
        }
        LevelProject.ValidateEntities([.. Project.Entities, .. copies], Project.EntityClasses);
        int start = Project.Entities.Count;
        void Add() => Project.Entities.InsertRange(start, LevelProject.Clone(copies));
        void Remove() => Project.Entities.RemoveRange(start, copies.Length);
        Edit("Duplicate entities", Remove, Add);
        return result;
    }

    private static void RebindSelectionLinks(ProjectEntity copy, IReadOnlyDictionary<Guid, Guid> keys)
    {
        // Rewrite explicit, internal GUID references only. Names and patterns can
        // intentionally address many placements. Opaque adapter data stays intact.
        string? Remap(string? selector)
        {
            if (string.IsNullOrEmpty(selector)) return null;
            bool prefixed = selector.StartsWith('@');
            var value = prefixed ? selector.AsSpan(1) : selector.AsSpan();
            if (!Guid.TryParse(value, out var id) || !keys.TryGetValue(id, out var replacement)) return null;
            return (prefixed ? "@" : "") + replacement.ToString(value.Length == 32 ? "N" : "D");
        }
        foreach (var (key, value) in copy.Properties.ToArray())
            if ((key.Equals("parent", StringComparison.OrdinalIgnoreCase) ||
                key.Equals("parentname", StringComparison.OrdinalIgnoreCase)) &&
                value is JsonValue node && node.TryGetValue<string>(out var text) && Remap(text) is { } parent)
                copy.Properties[key] = parent;
        foreach (var output in copy.Outputs)
        {
            output.Id = Guid.NewGuid();
            if (Remap(output.Target) is { } target) output.Target = target;
            if (string.Equals(output.Input, "SetParent", StringComparison.OrdinalIgnoreCase) &&
                Remap(output.Parameter) is { } parameter) output.Parameter = parameter;
        }
    }
}
